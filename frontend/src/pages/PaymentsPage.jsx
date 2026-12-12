import { useEffect, useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { ROLES, useAuth } from "../auth/AuthContext";
import { paymentsApi, studentGroupsApi } from "../api/endpoints";
import Icon from "../components/Icon";
import Modal, { useConfirm } from "../components/Modal";
import { EmptyState, ErrorBox, Field, PageHeader, Pagination, Spinner, Table } from "../components/ui";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { byId, useLoad, useOptions } from "../utils/hooks";
import { currentMonth, errorText, formatDate, formatMoney } from "../utils/format";

const METHODS = ["Cash", "Card", "Transfer"];

export function PaymentForm({ open, initialStudentId, initialGroupId, initialMonth, initialAmount, onClose, onSaved }) {
  const { t } = useI18n();
  const toast = useToast();
  const students = useOptions("students", open);
  const groups = byId(useOptions("groups", open));
  const courses = byId(useOptions("courses", open));
  const empty = { studentId: "", groupId: "", amount: "", forMonth: currentMonth(), method: "Cash", paidAt: "", comment: "" };
  const [form, setForm] = useState(empty);
  const [memberships, setMemberships] = useState([]);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    if (!open) return;
    setError("");
    setForm({
      ...empty,
      studentId: initialStudentId ?? "",
      groupId: initialGroupId ?? "",
      forMonth: initialMonth ?? currentMonth(),
      amount: initialAmount ?? "",
    });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [open, initialStudentId, initialGroupId, initialMonth, initialAmount]);

  useEffect(() => {
    if (!open || !form.studentId) return setMemberships([]);
    studentGroupsApi
      .byStudent(form.studentId)
      .then((r) => setMemberships((r.data ?? []).filter((m) => m.isActive)))
      .catch(() => setMemberships([]));
  }, [open, form.studentId]);

  const set = (name) => (e) => setForm((f) => ({ ...f, [name]: e.target.value }));

  const chooseGroup = (e) => {
    const value = e.target.value;
    const price = courses[groups[value]?.courseId]?.price;
    setForm((f) => ({ ...f, groupId: value, amount: f.amount || price || "" }));
  };

  const save = async (e) => {
    e.preventDefault();
    setBusy(true);
    setError("");
    try {
      const res = await paymentsApi.create({
        studentId: Number(form.studentId),
        groupId: Number(form.groupId),
        amount: Number(form.amount),
        forMonth: form.forMonth,
        method: form.method,
        paidAt: form.paidAt ? new Date(`${form.paidAt}T12:00:00`).toISOString() : null,
        comment: form.comment || null,
      });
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
      title={t("payments.new")}
      onClose={onClose}
      footer={
        <>
          <button className="btn btn-ghost" onClick={onClose}>
            {t("common.cancel")}
          </button>
          <button className="btn btn-primary" form="payment-form" disabled={busy}>
            {t("common.save")}
          </button>
        </>
      }
    >
      <form id="payment-form" className="form-grid" onSubmit={save}>
        {error && <div className="field-full"><ErrorBox text={error} /></div>}
        <Field label={t("payments.student")} full>
          <select value={form.studentId} onChange={(e) => setForm((f) => ({ ...f, studentId: e.target.value, groupId: "" }))} required>
            <option value="">{t("common.choose")}</option>
            {students.map((s) => (
              <option key={s.id} value={s.id}>
                {s.fullName} — {s.phone}
              </option>
            ))}
          </select>
        </Field>
        <Field label={t("payments.group")} full>
          <select value={form.groupId} onChange={chooseGroup} required disabled={!form.studentId}>
            <option value="">{t("common.choose")}</option>
            {memberships.map((m) => (
              <option key={m.groupId} value={m.groupId}>
                {m.groupName}
              </option>
            ))}
          </select>
        </Field>
        <Field label={t("payments.amount")}>
          <input type="number" min="0.01" step="0.01" value={form.amount} onChange={set("amount")} required />
        </Field>
        <Field label={t("payments.forMonth")}>
          <input type="month" value={form.forMonth} onChange={set("forMonth")} required />
        </Field>
        <Field label={t("payments.method")}>
          <select value={form.method} onChange={set("method")}>
            {METHODS.map((m) => (
              <option key={m} value={m}>
                {t(`enums.PaymentMethod.${m}`)}
              </option>
            ))}
          </select>
        </Field>
        <Field label={t("payments.paidAt")}>
          <input type="date" value={form.paidAt} onChange={set("paidAt")} />
        </Field>
        <Field label={t("common.comment")} full>
          <textarea value={form.comment} onChange={set("comment")} maxLength={500} />
        </Field>
      </form>
    </Modal>
  );
}

export default function PaymentsPage() {
  const { t } = useI18n();
  const toast = useToast();
  const confirm = useConfirm();
  const { hasRole } = useAuth();
  const isAdmin = hasRole([ROLES.Admin]);
  const [params, setParams] = useSearchParams();
  const [filters, setFilters] = useState({ from: "", to: "", groupId: "" });
  const [page, setPage] = useState(1);
  const [open, setOpen] = useState(false);
  const groups = useOptions("groups");

  const { data, loading, error, reload } = useLoad(() => paymentsApi.list({ ...filters, pageNumber: page, pageSize: 15 }), [filters, page]);

  useEffect(() => {
    if (params.get("new")) {
      setOpen(true);
      setParams({}, { replace: true });
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const setFilter = (name) => (e) => {
    setFilters((f) => ({ ...f, [name]: e.target.value }));
    setPage(1);
  };

  const remove = async (p) => {
    if (!(await confirm(`${t("common.confirmDelete")} — ${p.studentName}, ${formatMoney(p.amount)}`))) return;
    try {
      const res = await paymentsApi.remove(p.id);
      toast.success(res.message || t("common.deleted"));
      reload();
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  const pageTotal = (data?.data ?? []).reduce((sum, p) => sum + Number(p.amount), 0);

  const columns = [
    { key: "paidAt", title: t("payments.paidAt"), className: "nowrap", render: (p) => formatDate(p.paidAt) },
    { key: "studentName", title: t("payments.student"), render: (p) => <Link to={`/students/${p.studentId}`}>{p.studentName}</Link> },
    { key: "groupName", title: t("payments.group") },
    { key: "forMonth", title: t("payments.forMonth"), className: "nowrap" },
    { key: "method", title: t("payments.method"), render: (p) => t(`enums.PaymentMethod.${p.method}`) },
    { key: "amount", title: t("payments.amount"), className: "num strong", render: (p) => formatMoney(p.amount) },
    { key: "comment", title: t("common.comment"), render: (p) => p.comment || <span className="muted">—</span> },
  ];
  if (isAdmin) {
    columns.push({
      key: "actions",
      title: "",
      render: (p) => (
        <div className="row-actions">
          <button className="icon-btn danger" onClick={() => remove(p)} title={t("common.delete")}>
            <Icon name="trash" />
          </button>
        </div>
      ),
    });
  }

  return (
    <>
      <PageHeader
        title={t("payments.title")}
        actions={
          <button className="btn btn-primary" onClick={() => setOpen(true)}>
            <Icon name="plus" /> {t("payments.pay")}
          </button>
        }
      />
      <div className="card">
        <div className="toolbar">
          <Field label={t("payments.from")}>
            <input type="date" value={filters.from} onChange={setFilter("from")} />
          </Field>
          <Field label={t("payments.to")}>
            <input type="date" value={filters.to} onChange={setFilter("to")} />
          </Field>
          <Field label={t("payments.group")}>
            <select value={filters.groupId} onChange={setFilter("groupId")}>
              <option value="">{t("common.all")}</option>
              {groups.map((g) => (
                <option key={g.id} value={g.id}>
                  {g.name}
                </option>
              ))}
            </select>
          </Field>
          <div className="topbar-spacer" />
          {data?.data?.length > 0 && (
            <div className="muted">
              {t("common.total")}: <strong>{formatMoney(pageTotal)}</strong> {t("common.somCurrency")}
            </div>
          )}
        </div>
        {loading ? <Spinner /> : error ? <div className="card-body"><ErrorBox text={errorText(error, t)} /></div> : data?.data?.length ? <Table columns={columns} rows={data.data} /> : <EmptyState />}
        <Pagination page={page} totalPages={data?.totalPages} totalRecords={data?.totalRecords} onChange={setPage} />
      </div>
      <PaymentForm
        open={open}
        onClose={() => setOpen(false)}
        onSaved={() => {
          setOpen(false);
          reload();
        }}
      />
    </>
  );
}
