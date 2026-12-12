import { useState } from "react";
import { ADMIN_OR_MANAGER, useAuth } from "../auth/AuthContext";
import { coursesApi } from "../api/endpoints";
import Icon from "../components/Icon";
import Modal, { useConfirm } from "../components/Modal";
import { ActiveBadge, EmptyState, ErrorBox, Field, PageHeader, Pagination, SearchInput, Spinner, Table } from "../components/ui";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { useDebounced, useLoad } from "../utils/hooks";
import { errorText, formatMoney } from "../utils/format";

const empty = { name: "", description: "", price: "", durationMonths: "", isActive: true };

export default function CoursesPage() {
  const { t } = useI18n();
  const toast = useToast();
  const confirm = useConfirm();
  const { hasRole } = useAuth();
  const canEdit = hasRole(ADMIN_OR_MANAGER);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState(null);
  const [form, setForm] = useState(empty);
  const [formError, setFormError] = useState("");
  const [busy, setBusy] = useState(false);
  const debounced = useDebounced(search);

  const { data, loading, error, reload } = useLoad(() => coursesApi.list({ search: debounced, pageNumber: page, pageSize: 10 }), [debounced, page]);

  const open = (course) => {
    setFormError("");
    setForm(course ? { ...course, description: course.description ?? "" } : empty);
    setEditing(course ?? { id: null });
  };

  const set = (name) => (e) => setForm((f) => ({ ...f, [name]: e.target.type === "checkbox" ? e.target.checked : e.target.value }));

  const save = async (e) => {
    e.preventDefault();
    setBusy(true);
    setFormError("");
    const dto = {
      name: form.name,
      description: form.description || null,
      price: Number(form.price),
      durationMonths: Number(form.durationMonths),
      isActive: form.isActive,
    };
    try {
      const res = editing.id ? await coursesApi.update(editing.id, dto) : await coursesApi.create(dto);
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
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  const remove = async (c) => {
    if (await confirm(`${t("common.confirmDelete")} — ${c.name}`)) run(() => coursesApi.remove(c.id));
  };

  const columns = [
    {
      key: "name",
      title: t("common.name"),
      render: (c) => (
        <div>
          <div className="strong">{c.name}</div>
          {c.description && <div className="muted">{c.description}</div>}
        </div>
      ),
    },
    { key: "price", title: t("courses.price"), className: "num", render: (c) => `${formatMoney(c.price)} ${t("common.somCurrency")}` },
    { key: "durationMonths", title: t("courses.duration"), className: "num", render: (c) => `${c.durationMonths} ${t("courses.months")}` },
    { key: "isActive", title: t("common.status"), render: (c) => <ActiveBadge active={c.isActive} /> },
  ];

  if (canEdit) {
    columns.push({
      key: "actions",
      title: "",
      render: (c) => (
        <div className="row-actions">
          <button className="btn btn-ghost btn-sm" onClick={() => run(() => coursesApi.setActive(c.id, !c.isActive))}>
            {c.isActive ? t("courses.deactivate") : t("courses.activate")}
          </button>
          <button className="icon-btn" onClick={() => open(c)} title={t("common.edit")}>
            <Icon name="edit" />
          </button>
          <button className="icon-btn danger" onClick={() => remove(c)} title={t("common.delete")}>
            <Icon name="trash" />
          </button>
        </div>
      ),
    });
  }

  return (
    <>
      <PageHeader
        title={t("courses.title")}
        actions={
          canEdit && (
            <button className="btn btn-primary" onClick={() => open(null)}>
              <Icon name="plus" /> {t("courses.new")}
            </button>
          )
        }
      />
      <div className="card">
        <div className="toolbar">
          <SearchInput
            value={search}
            onChange={(v) => {
              setSearch(v);
              setPage(1);
            }}
          />
        </div>
        {loading ? <Spinner /> : error ? <div className="card-body"><ErrorBox text={errorText(error, t)} /></div> : data?.data?.length ? <Table columns={columns} rows={data.data} /> : <EmptyState />}
        <Pagination page={page} totalPages={data?.totalPages} totalRecords={data?.totalRecords} onChange={setPage} />
      </div>

      <Modal
        open={Boolean(editing)}
        title={editing?.id ? `${t("common.edit")}: ${editing.name}` : t("courses.new")}
        onClose={() => setEditing(null)}
        footer={
          <>
            <button className="btn btn-ghost" onClick={() => setEditing(null)}>
              {t("common.cancel")}
            </button>
            <button className="btn btn-primary" form="course-form" disabled={busy}>
              {t("common.save")}
            </button>
          </>
        }
      >
        <form id="course-form" className="form-grid" onSubmit={save}>
          {formError && <div className="field-full"><ErrorBox text={formError} /></div>}
          <Field label={t("common.name")} full>
            <input value={form.name} onChange={set("name")} required autoFocus />
          </Field>
          <Field label={t("courses.price")}>
            <input type="number" min="0" step="0.01" value={form.price} onChange={set("price")} required />
          </Field>
          <Field label={t("courses.duration")}>
            <input type="number" min="1" value={form.durationMonths} onChange={set("durationMonths")} required />
          </Field>
          <Field label={t("courses.description")} full>
            <textarea value={form.description} onChange={set("description")} />
          </Field>
          <label className="check-row field-full">
            <input type="checkbox" checked={form.isActive} onChange={set("isActive")} /> {t("common.active")}
          </label>
        </form>
      </Modal>
    </>
  );
}
