import { useEffect, useState } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import { leadsApi } from "../api/endpoints";
import Icon from "../components/Icon";
import Modal, { useConfirm } from "../components/Modal";
import { EmptyState, EnumBadge, ErrorBox, Field, PageHeader, Pagination, Spinner, Table } from "../components/ui";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { byId, useLoad, useOptions } from "../utils/hooks";
import { errorText, formatDate } from "../utils/format";

const STATUSES = ["New", "Called", "TrialLesson", "Enrolled", "Rejected"];
const SOURCES = ["Instagram", "Telegram", "Friend", "Website", "Other"];
const empty = { fullName: "", phone: "", source: "Instagram", comment: "", courseId: "" };

export default function LeadsPage() {
  const { t } = useI18n();
  const toast = useToast();
  const confirm = useConfirm();
  const navigate = useNavigate();
  const [params, setParams] = useSearchParams();
  const [page, setPage] = useState(1);
  const [status, setStatus] = useState("");
  const [editing, setEditing] = useState(null);
  const [form, setForm] = useState(empty);
  const [formError, setFormError] = useState("");
  const [busy, setBusy] = useState(false);
  const courses = useOptions("courses");
  const courseMap = byId(courses);

  const { data, loading, error, reload } = useLoad(() => leadsApi.list({ status, pageNumber: page, pageSize: 10 }), [status, page]);

  useEffect(() => {
    if (params.get("new")) {
      openCreate();
      setParams({}, { replace: true });
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const openCreate = () => {
    setForm(empty);
    setFormError("");
    setEditing({ id: null });
  };

  const openEdit = (lead) => {
    setForm({ fullName: lead.fullName, phone: lead.phone, source: lead.source, comment: lead.comment ?? "", courseId: lead.courseId ?? "" });
    setFormError("");
    setEditing(lead);
  };

  const save = async (e) => {
    e.preventDefault();
    setBusy(true);
    setFormError("");
    const dto = { ...form, courseId: form.courseId ? Number(form.courseId) : null, comment: form.comment || null };
    try {
      const res = editing.id ? await leadsApi.update(editing.id, dto) : await leadsApi.create(dto);
      toast.success(res.message || t("common.saved"));
      setEditing(null);
      reload();
    } catch (err) {
      setFormError(errorText(err, t));
    } finally {
      setBusy(false);
    }
  };

  const run = async (action) => {
    try {
      const res = await action();
      toast.success(res.message || t("common.saved"));
      reload();
      return res;
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  const changeStatus = (lead, value) => run(() => leadsApi.setStatus(lead.id, value));

  const convert = async (lead) => {
    if (!(await confirm(t("leads.convertConfirm"), { danger: false, confirmText: t("leads.convert") }))) return;
    const res = await run(() => leadsApi.convert(lead.id));
    if (res?.data?.id) navigate(`/students/${res.data.id}`);
  };

  const remove = async (lead) => {
    if (!(await confirm(`${t("common.confirmDelete")} — ${lead.fullName}`))) return;
    run(() => leadsApi.remove(lead.id));
  };

  const set = (name) => (e) => setForm((f) => ({ ...f, [name]: e.target.value }));

  const columns = [
    { key: "fullName", title: t("common.fullName"), render: (l) => <span className="strong">{l.fullName}</span> },
    { key: "phone", title: t("common.phone"), className: "nowrap" },
    { key: "source", title: t("leads.source"), render: (l) => t(`enums.LeadSource.${l.source}`) },
    { key: "course", title: t("leads.course"), render: (l) => courseMap[l.courseId]?.name ?? "—" },
    {
      key: "status",
      title: t("common.status"),
      render: (l) =>
        l.studentId ? (
          <EnumBadge type="LeadStatus" value={l.status} />
        ) : (
          <select value={l.status} onChange={(e) => changeStatus(l, e.target.value)} aria-label={t("leads.changeStatus")}>
            {STATUSES.filter((s) => s !== "Enrolled").map((s) => (
              <option key={s} value={s}>
                {t(`enums.LeadStatus.${s}`)}
              </option>
            ))}
          </select>
        ),
    },
    { key: "createdAt", title: t("common.createdAt"), className: "nowrap", render: (l) => formatDate(l.createdAt) },
    {
      key: "actions",
      title: "",
      render: (l) => (
        <div className="row-actions">
          {l.studentId ? (
            <button className="btn btn-ghost btn-sm" onClick={() => navigate(`/students/${l.studentId}`)}>
              <Icon name="eye" size={15} /> {t("leads.converted")}
            </button>
          ) : (
            <button className="btn btn-ghost btn-sm" onClick={() => convert(l)}>
              <Icon name="convert" size={15} /> {t("leads.convert")}
            </button>
          )}
          <button className="icon-btn" onClick={() => openEdit(l)} title={t("common.edit")}>
            <Icon name="edit" />
          </button>
          <button className="icon-btn danger" onClick={() => remove(l)} title={t("common.delete")}>
            <Icon name="trash" />
          </button>
        </div>
      ),
    },
  ];

  return (
    <>
      <PageHeader
        title={t("leads.title")}
        actions={
          <button className="btn btn-primary" onClick={openCreate}>
            <Icon name="plus" /> {t("leads.new")}
          </button>
        }
      />
      <div className="card">
        <div className="toolbar">
          <select
            value={status}
            onChange={(e) => {
              setStatus(e.target.value);
              setPage(1);
            }}
            aria-label={t("common.status")}
          >
            <option value="">{t("common.all")}</option>
            {STATUSES.map((s) => (
              <option key={s} value={s}>
                {t(`enums.LeadStatus.${s}`)}
              </option>
            ))}
          </select>
        </div>
        {loading ? <Spinner /> : error ? <div className="card-body"><ErrorBox text={errorText(error, t)} /></div> : data?.data?.length ? <Table columns={columns} rows={data.data} /> : <EmptyState />}
        <Pagination page={page} totalPages={data?.totalPages} totalRecords={data?.totalRecords} onChange={setPage} />
      </div>

      <Modal
        open={Boolean(editing)}
        title={editing?.id ? `${t("common.edit")}: ${editing.fullName}` : t("leads.new")}
        onClose={() => setEditing(null)}
        footer={
          <>
            <button className="btn btn-ghost" onClick={() => setEditing(null)}>
              {t("common.cancel")}
            </button>
            <button className="btn btn-primary" form="lead-form" disabled={busy}>
              {t("common.save")}
            </button>
          </>
        }
      >
        <form id="lead-form" className="form-grid" onSubmit={save}>
          {formError && <div className="field-full"><ErrorBox text={formError} /></div>}
          <Field label={t("common.fullName")} full>
            <input value={form.fullName} onChange={set("fullName")} required autoFocus />
          </Field>
          <Field label={t("common.phone")}>
            <input value={form.phone} onChange={set("phone")} placeholder="+992 90 000 00 00" required />
          </Field>
          <Field label={t("leads.source")}>
            <select value={form.source} onChange={set("source")}>
              {SOURCES.map((s) => (
                <option key={s} value={s}>
                  {t(`enums.LeadSource.${s}`)}
                </option>
              ))}
            </select>
          </Field>
          <Field label={t("leads.course")} full>
            <select value={form.courseId} onChange={set("courseId")}>
              <option value="">{t("common.choose")}</option>
              {courses.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.name}
                </option>
              ))}
            </select>
          </Field>
          <Field label={t("common.comment")} full>
            <textarea value={form.comment} onChange={set("comment")} />
          </Field>
        </form>
      </Modal>
    </>
  );
}
