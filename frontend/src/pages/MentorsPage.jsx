import { useEffect, useState } from "react";
import { ROLES, useAuth } from "../auth/AuthContext";
import { mentorsApi, usersApi } from "../api/endpoints";
import Icon from "../components/Icon";
import Modal, { useConfirm } from "../components/Modal";
import { EmptyState, ErrorBox, Field, PageHeader, Pagination, SearchInput, Spinner, StatCard, Table } from "../components/ui";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { useDebounced, useLoad } from "../utils/hooks";
import { errorText, formatMoney } from "../utils/format";

const empty = { fullName: "", phone: "", specialization: "", salary: "", userId: "" };

export default function MentorsPage() {
  const { t } = useI18n();
  const toast = useToast();
  const confirm = useConfirm();
  const { hasRole } = useAuth();
  const isAdmin = hasRole([ROLES.Admin]);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState(null);
  const [form, setForm] = useState(empty);
  const [formError, setFormError] = useState("");
  const [busy, setBusy] = useState(false);
  const [stats, setStats] = useState(null);
  const [mentorUsers, setMentorUsers] = useState([]);
  const debounced = useDebounced(search);

  const { data, loading, error, reload } = useLoad(() => mentorsApi.list({ search: debounced, pageNumber: page, pageSize: 10 }), [debounced, page]);

  useEffect(() => {
    if (!isAdmin) return;
    usersApi
      .list({ role: "Mentor", pageSize: 100 })
      .then((r) => setMentorUsers(r.data ?? []))
      .catch(() => setMentorUsers([]));
  }, [isAdmin]);

  const usersById = Object.fromEntries(mentorUsers.map((u) => [u.id, u]));

  const open = (m) => {
    setFormError("");
    setForm(m ? { fullName: m.fullName, phone: m.phone, specialization: m.specialization, salary: m.salary, userId: m.userId ?? "" } : empty);
    setEditing(m ?? { id: null });
  };

  const set = (name) => (e) => setForm((f) => ({ ...f, [name]: e.target.value }));

  const save = async (e) => {
    e.preventDefault();
    setBusy(true);
    setFormError("");
    const dto = { ...form, salary: Number(form.salary), userId: form.userId ? Number(form.userId) : null };
    try {
      const res = editing.id ? await mentorsApi.update(editing.id, dto) : await mentorsApi.create(dto);
      toast.success(res.message || t("common.saved"));
      setEditing(null);
      reload();
    } catch (err) {
      setFormError(errorText(err, t));
    } finally {
      setBusy(false);
    }
  };

  const remove = async (m) => {
    if (!(await confirm(`${t("common.confirmDelete")} — ${m.fullName}`))) return;
    try {
      const res = await mentorsApi.remove(m.id);
      toast.success(res.message || t("common.deleted"));
      reload();
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  const showStats = async (m) => {
    try {
      const res = await mentorsApi.statistics(m.id);
      setStats(res.data);
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  const columns = [
    { key: "fullName", title: t("common.fullName"), render: (m) => <span className="strong">{m.fullName}</span> },
    { key: "phone", title: t("common.phone"), className: "nowrap" },
    { key: "specialization", title: t("mentors.specialization") },
    { key: "salary", title: t("mentors.salary"), className: "num", render: (m) => formatMoney(m.salary) },
    { key: "groupsCount", title: t("mentors.groupsCount"), className: "num" },
    {
      key: "user",
      title: t("mentors.user"),
      render: (m) => (m.userId ? usersById[m.userId]?.userName ?? `#${m.userId}` : <span className="muted">—</span>),
    },
    {
      key: "actions",
      title: "",
      render: (m) => (
        <div className="row-actions">
          <button className="icon-btn" onClick={() => showStats(m)} title={t("mentors.statistics")}>
            <Icon name="stats" />
          </button>
          {isAdmin && (
            <>
              <button className="icon-btn" onClick={() => open(m)} title={t("common.edit")}>
                <Icon name="edit" />
              </button>
              <button className="icon-btn danger" onClick={() => remove(m)} title={t("common.delete")}>
                <Icon name="trash" />
              </button>
            </>
          )}
        </div>
      ),
    },
  ];

  return (
    <>
      <PageHeader
        title={t("mentors.title")}
        actions={
          isAdmin && (
            <button className="btn btn-primary" onClick={() => open(null)}>
              <Icon name="plus" /> {t("mentors.new")}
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
        title={editing?.id ? `${t("common.edit")}: ${editing.fullName}` : t("mentors.new")}
        onClose={() => setEditing(null)}
        footer={
          <>
            <button className="btn btn-ghost" onClick={() => setEditing(null)}>
              {t("common.cancel")}
            </button>
            <button className="btn btn-primary" form="mentor-form" disabled={busy}>
              {t("common.save")}
            </button>
          </>
        }
      >
        <form id="mentor-form" className="form-grid" onSubmit={save}>
          {formError && <div className="field-full"><ErrorBox text={formError} /></div>}
          <Field label={t("common.fullName")} full>
            <input value={form.fullName} onChange={set("fullName")} required autoFocus />
          </Field>
          <Field label={t("common.phone")}>
            <input value={form.phone} onChange={set("phone")} required />
          </Field>
          <Field label={t("mentors.specialization")}>
            <input value={form.specialization} onChange={set("specialization")} required />
          </Field>
          <Field label={t("mentors.salary")}>
            <input type="number" min="0" step="0.01" value={form.salary} onChange={set("salary")} required />
          </Field>
          <Field label={t("mentors.user")}>
            <select value={form.userId} onChange={set("userId")}>
              <option value="">{t("mentors.noUser")}</option>
              {mentorUsers.map((u) => (
                <option key={u.id} value={u.id}>
                  {u.fullName} ({u.userName})
                </option>
              ))}
            </select>
          </Field>
        </form>
      </Modal>

      <Modal open={Boolean(stats)} title={`${t("mentors.statistics")}: ${stats?.fullName ?? ""}`} onClose={() => setStats(null)}>
        {stats && (
          <div className="stats" style={{ marginBottom: 0 }}>
            <StatCard label={t("mentors.groupsCount")} value={stats.groupsCount} icon="groups" tone="blue" />
            <StatCard label={t("mentors.activeGroups")} value={stats.activeGroupsCount} icon="check" tone="green" />
            <StatCard label={t("mentors.studentsCount")} value={stats.studentsCount} icon="students" tone="indigo" />
          </div>
        )}
      </Modal>
    </>
  );
}
