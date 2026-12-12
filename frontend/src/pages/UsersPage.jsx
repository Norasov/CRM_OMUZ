import { useState } from "react";
import { useAuth } from "../auth/AuthContext";
import { authApi, usersApi } from "../api/endpoints";
import Icon from "../components/Icon";
import Modal, { useConfirm } from "../components/Modal";
import { ActiveBadge, Badge, EmptyState, ErrorBox, Field, PageHeader, Pagination, SearchInput, Spinner, Table } from "../components/ui";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { useDebounced, useLoad } from "../utils/hooks";
import { errorText, formatDate } from "../utils/format";

const ROLE_LIST = ["Admin", "Manager", "Mentor", "Student"];
const empty = { fullName: "", userName: "", email: "", phoneNumber: "", password: "", role: "Manager" };

export default function UsersPage() {
  const { t } = useI18n();
  const toast = useToast();
  const confirm = useConfirm();
  const { user: me } = useAuth();
  const [search, setSearch] = useState("");
  const [role, setRole] = useState("");
  const [page, setPage] = useState(1);
  const [open, setOpen] = useState(false);
  const [form, setForm] = useState(empty);
  const [formError, setFormError] = useState("");
  const [busy, setBusy] = useState(false);
  const debounced = useDebounced(search);

  const { data, loading, error, reload } = useLoad(() => usersApi.list({ search: debounced, role, pageNumber: page, pageSize: 10 }), [debounced, role, page]);

  const set = (name) => (e) => setForm((f) => ({ ...f, [name]: e.target.value }));

  const create = async (e) => {
    e.preventDefault();
    setBusy(true);
    setFormError("");
    try {
      const res = await authApi.register({ ...form, phoneNumber: form.phoneNumber || null });
      toast.success(res.message || t("common.saved"));
      setOpen(false);
      reload();
    } catch (err) {
      setFormError(errorText(err, t));
    } finally {
      setBusy(false);
    }
  };

  const toggle = async (u) => {
    if (u.isActive && !(await confirm(`${t("users.block")} — ${u.fullName}?`))) return;
    try {
      const res = await usersApi.setActive(u.id, !u.isActive);
      toast.success(res.message || t("common.saved"));
      reload();
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  const columns = [
    {
      key: "fullName",
      title: t("common.fullName"),
      render: (u) => (
        <div>
          <div className="strong">{u.fullName}</div>
          <div className="muted">{u.userName}</div>
        </div>
      ),
    },
    { key: "email", title: t("common.email") },
    { key: "phoneNumber", title: t("common.phone"), render: (u) => u.phoneNumber || "—" },
    { key: "role", title: t("auth.role"), render: (u) => <Badge value={u.role} label={t(`roles.${u.role}`)} /> },
    { key: "isActive", title: t("common.status"), render: (u) => <ActiveBadge active={u.isActive} /> },
    { key: "createdAt", title: t("common.createdAt"), className: "nowrap", render: (u) => formatDate(u.createdAt) },
    {
      key: "actions",
      title: "",
      render: (u) =>
        u.id !== me?.id && (
          <div className="row-actions">
            <button className={`btn btn-sm ${u.isActive ? "btn-ghost" : "btn-success"}`} onClick={() => toggle(u)}>
              <Icon name="lock" size={14} /> {u.isActive ? t("users.block") : t("users.unblock")}
            </button>
          </div>
        ),
    },
  ];

  return (
    <>
      <PageHeader
        title={t("users.title")}
        actions={
          <button
            className="btn btn-primary"
            onClick={() => {
              setForm(empty);
              setFormError("");
              setOpen(true);
            }}
          >
            <Icon name="plus" /> {t("users.new")}
          </button>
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
          <select
            value={role}
            onChange={(e) => {
              setRole(e.target.value);
              setPage(1);
            }}
            aria-label={t("auth.role")}
          >
            <option value="">{t("common.all")}</option>
            {ROLE_LIST.map((r) => (
              <option key={r} value={r}>
                {t(`roles.${r}`)}
              </option>
            ))}
          </select>
        </div>
        {loading ? <Spinner /> : error ? <div className="card-body"><ErrorBox text={errorText(error, t)} /></div> : data?.data?.length ? <Table columns={columns} rows={data.data} /> : <EmptyState />}
        <Pagination page={page} totalPages={data?.totalPages} totalRecords={data?.totalRecords} onChange={setPage} />
      </div>

      <Modal
        open={open}
        title={t("users.new")}
        onClose={() => setOpen(false)}
        footer={
          <>
            <button className="btn btn-ghost" onClick={() => setOpen(false)}>
              {t("common.cancel")}
            </button>
            <button className="btn btn-primary" form="user-form" disabled={busy}>
              {t("common.create")}
            </button>
          </>
        }
      >
        <form id="user-form" className="form-grid" onSubmit={create}>
          {formError && <div className="field-full"><ErrorBox text={formError} /></div>}
          <div className="field-full alert alert-info">{t("users.createdHint")}</div>
          <Field label={t("common.fullName")} full>
            <input value={form.fullName} onChange={set("fullName")} required autoFocus />
          </Field>
          <Field label={t("users.userName")}>
            <input value={form.userName} onChange={set("userName")} required pattern="[a-zA-Z0-9_.]{3,50}" />
          </Field>
          <Field label={t("auth.role")}>
            <select value={form.role} onChange={set("role")}>
              {ROLE_LIST.map((r) => (
                <option key={r} value={r}>
                  {t(`roles.${r}`)}
                </option>
              ))}
            </select>
          </Field>
          <Field label={t("common.email")}>
            <input type="email" value={form.email} onChange={set("email")} required />
          </Field>
          <Field label={t("common.phone")}>
            <input value={form.phoneNumber} onChange={set("phoneNumber")} />
          </Field>
          <Field label={t("users.password")} hint={t("auth.passwordRule")} full>
            <input type="password" value={form.password} onChange={set("password")} required minLength={6} autoComplete="new-password" />
          </Field>
        </form>
      </Modal>
    </>
  );
}
