import { useState } from "react";
import { Link } from "react-router-dom";
import { paymentsApi } from "../api/endpoints";
import { EmptyState, ErrorBox, Field, PageHeader, Spinner, StatCard, Table } from "../components/ui";
import { useI18n } from "../i18n/I18nContext";
import { useLoad } from "../utils/hooks";
import { currentMonth, errorText, formatMoney } from "../utils/format";
import { PaymentForm } from "./PaymentsPage";

export default function DebtorsPage() {
  const { t } = useI18n();
  const [month, setMonth] = useState(currentMonth());
  const [paying, setPaying] = useState(null);
  const { data, loading, error, reload } = useLoad(() => paymentsApi.debtors(month), [month]);

  const rows = data?.data ?? [];
  const totalDebt = rows.reduce((s, d) => s + Number(d.debt), 0);

  const columns = [
    { key: "studentName", title: t("payments.student"), render: (d) => <Link to={`/students/${d.studentId}`}>{d.studentName}</Link> },
    { key: "groupName", title: t("payments.group") },
    { key: "coursePrice", title: t("payments.coursePrice"), className: "num", render: (d) => formatMoney(d.coursePrice) },
    { key: "amountPaid", title: t("payments.paid"), className: "num", render: (d) => formatMoney(d.amountPaid) },
    { key: "debt", title: t("payments.debt"), className: "num strong", render: (d) => <span style={{ color: "var(--danger)" }}>{formatMoney(d.debt)}</span> },
    {
      key: "actions",
      title: "",
      render: (d) => (
        <div className="row-actions">
          <button className="btn btn-primary btn-sm" onClick={() => setPaying(d)}>
            {t("payments.pay")}
          </button>
        </div>
      ),
    },
  ];

  return (
    <>
      <PageHeader title={t("payments.debtorsTitle")} />
      <div className="stats">
        <StatCard label={t("dashboard.debtors")} value={new Set(rows.map((d) => d.studentId)).size} icon="debtors" tone="red" />
        <StatCard label={t("payments.debt")} value={formatMoney(totalDebt)} hint={t("common.somCurrency")} icon="payments" tone="amber" />
      </div>
      <div className="card">
        <div className="toolbar">
          <Field label={t("common.month")}>
            <input type="month" value={month} onChange={(e) => setMonth(e.target.value)} />
          </Field>
        </div>
        {loading ? <Spinner /> : error ? <div className="card-body"><ErrorBox text={errorText(error, t)} /></div> : rows.length ? <Table columns={columns} rows={rows} rowKey={(d) => `${d.studentId}-${d.groupId}`} /> : <EmptyState />}
      </div>
      <PaymentForm
        open={Boolean(paying)}
        initialStudentId={paying?.studentId}
        initialGroupId={paying?.groupId}
        initialMonth={month}
        initialAmount={paying?.debt}
        onClose={() => setPaying(null)}
        onSaved={() => {
          setPaying(null);
          reload();
        }}
      />
    </>
  );
}
