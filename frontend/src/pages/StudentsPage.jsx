import { useEffect, useState } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import { studentsApi } from "../api/endpoints";
import Icon from "../components/Icon";
import Modal, { useConfirm } from "../components/Modal";
import { ActiveBadge, EmptyState, ErrorBox, Field, PageHeader, Pagination, SearchInput, Spinner, Table } from "../components/ui";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { useDebounced, useLoad } from "../utils/hooks";
import { errorText, formatDate } from "../utils/format";

const empty = { fullName: "", phone: "", birthDate: "", address: "" };

export function StudentForm({ open, student, onClose, onSaved }) {
  const { t } = useI18n();
  const toast = useToast();
  const [form, setForm] = useState(empty);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    if (!open) return;
    setError("");
    setForm(
      student
        ? { fullName: student.fullName, phone: student.phone, birthDate: student.birthDate ?? "", address: student.address ?? "" }
        : empty
    );
  }, [open, student]);

  const set = (name) => (e) => setForm((f) => ({ ...f, [name]: e.target.value }));

  const save = async (e) => {
    e.preventDefault();
    setBusy(true);
    setError("");
    const dto = { ...form, birthDate: form.birthDate || null, address: form.address || null };
    try {
      const res = student ? await studentsApi.update(student.id, dto) : await studentsApi.create(dto);
      toast.success(res.message || t("common.saved"));
      onSaved?.(res.data);
    } catch (err) {
      setError(errorText(err, t));
    } finally {
      setBusy(false);
    }
  };

  return (
    <Modal
      open={open}
      title={student ? `${t("common.edit")}: ${student.fullName}` : t("students.new")}
      onClose={onClose}
      footer={
        <>
          <button className="btn btn-ghost" onClick={onClose}>
            {t("common.cancel")}
          </button>
          <button className="btn btn-primary" form="student-form" disabled={busy}>
            {t("common.save")}
          </button>
        </>
      }
    >
      <form id="student-form" className="form-grid" onSubmit={save}>
        {error && <div className="field-full"><ErrorBox text={error} /></div>}
        <Field label={t("common.fullName")} full>
          <input value={form.fullName} onChange={set("fullName")} required autoFocus />
        </Field>
        <Field label={t("common.phone")}>
          <input value={form.phone} onChange={set("phone")} placeholder="+992 90 000 00 00" required />
        </Field>
        <Field label={t("students.birthDate")}>
          <input type="date" value={form.birthDate} onChange={set("birthDate")} />
        </Field>
        <Field label={t("students.address")} full>
          <input value={form.address} onChange={set("address")} />
        </Field>
      </form>
    </Modal>
  );
}

export default function StudentsPage() {
  const { t } = useI18n();
  const toast = useToast();
  const confirm = useConfirm();
  const navigate = useNavigate();
  const [params, setParams] = useSearchParams();
  const [search, setSearch] = useState("");
  const [isActive, setIsActive] = useState("true");
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState(undefined);
  const debounced = useDebounced(search);

  const { data, loading, error, reload } = useLoad(
    () => studentsApi.list({ search: debounced, isActive, pageNumber: page, pageSize: 10 }),
    [debounced, isActive, page]
  );

  useEffect(() => {
    if (params.get("new")) {
      setEditing(null);
      setParams({}, { replace: true });
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  useEffect(() => setPage(1), [debounced, isActive]);

  const remove = async (s) => {
    if (!(await confirm(`${t("common.confirmDelete")} — ${s.fullName}`))) return;
    try {
      const res = await studentsApi.remove(s.id);
      toast.success(res.message || t("common.deleted"));
      reload();
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  const activate = async (s) => {
    if (!(await confirm(`${t("students.activateConfirm")} — ${s.fullName}`, { danger: false }))) return;
    try {
      const res = await studentsApi.activate(s.id);
      toast.success(res.message);
      reload();
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  const columns = [
    { key: "fullName", title: t("common.fullName"), render: (s) => <span className="strong">{s.fullName}</span> },
    { key: "phone", title: t("common.phone"), className: "nowrap" },
    { key: "birthDate", title: t("students.birthDate"), className: "nowrap", render: (s) => formatDate(s.birthDate) || "—" },
    { key: "isActive", title: t("common.status"), render: (s) => <ActiveBadge active={s.isActive} /> },
    { key: "createdAt", title: t("common.createdAt"), className: "nowrap", render: (s) => formatDate(s.createdAt) },
    {
      key: "actions",
      title: "",
      render: (s) => (
        <div className="row-actions" onClick={(e) => e.stopPropagation()}>
          <button className="icon-btn" onClick={() => navigate(`/students/${s.id}`)} title={t("common.open")}>
            <Icon name="eye" />
          </button>
          <button className="icon-btn" onClick={() => setEditing(s)} title={t("common.edit")}>
            <Icon name="edit" />
          </button>
          {s.isActive ? (
            <button className="icon-btn danger" onClick={() => remove(s)} title={t("common.delete")}>
              <Icon name="trash" />
            </button>
          ) : (
            <button className="icon-btn" onClick={() => activate(s)} title={t("students.activate")}>
              <Icon name="check" />
            </button>
          )}
        </div>
      ),
    },
  ];

  return (
    <>
      <PageHeader
        title={t("students.title")}
        actions={
          <button className="btn btn-primary" onClick={() => setEditing(null)}>
            <Icon name="plus" /> {t("students.new")}
          </button>
        }
      />
      <div className="card">
        <div className="toolbar">
          <SearchInput value={search} onChange={setSearch} />
          <select value={isActive} onChange={(e) => setIsActive(e.target.value)} aria-label={t("common.status")}>
            <option value="">{t("common.all")}</option>
            <option value="true">{t("common.active")}</option>
            <option value="false">{t("common.inactive")}</option>
          </select>
        </div>
        {loading ? (
          <Spinner />
        ) : error ? (
          <div className="card-body"><ErrorBox text={errorText(error, t)} /></div>
        ) : data?.data?.length ? (
          <Table columns={columns} rows={data.data} onRowClick={(s) => navigate(`/students/${s.id}`)} />
        ) : (
          <EmptyState />
        )}
        <Pagination page={page} totalPages={data?.totalPages} totalRecords={data?.totalRecords} onChange={setPage} />
      </div>
      <StudentForm
        open={editing !== undefined}
        student={editing}
        onClose={() => setEditing(undefined)}
        onSaved={() => {
          setEditing(undefined);
          reload();
        }}
      />
    </>
  );
}
