import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { dashboardApi, groupsApi, leadsApi, paymentsApi, studentsApi } from "../api/endpoints";
import { PageHeader, Spinner, StatCard } from "../components/ui";
import Icon from "../components/Icon";
import { useI18n } from "../i18n/I18nContext";
import { currentMonth, formatMoney } from "../utils/format";

async function loadFallback() {
  const month = currentMonth();
  const year = Number(month.slice(0, 4));
  const monthIndex = Number(month.slice(5, 7));
  const safe = (p, fallback) => p.catch(() => fallback);

  const [students, groups, income, debtors, leads] = await Promise.all([
    safe(studentsApi.list({ isActive: true, pageSize: 1 }), { totalRecords: 0 }),
    safe(groupsApi.list("Active"), { data: [] }),
    safe(paymentsApi.income(year), { data: [] }),
    safe(paymentsApi.debtors(month), { data: [] }),
    safe(leadsApi.list({ pageSize: 100 }), { data: [] }),
  ]);

  return {
    activeStudents: students.totalRecords ?? 0,
    activeGroups: groups.data?.length ?? 0,
    monthIncome: income.data?.find((x) => x.month === monthIndex)?.amount ?? 0,
    debtorsCount: new Set((debtors.data ?? []).map((d) => d.studentId)).size,
    newLeadsThisMonth: (leads.data ?? []).filter((l) => String(l.createdAt).startsWith(month)).length,
  };
}

function IncomeChart({ year }) {
  const { t } = useI18n();
  const [rows, setRows] = useState(null);

  useEffect(() => {
    paymentsApi
      .income(year)
      .then((r) => setRows(r.data ?? []))
      .catch(() => setRows([]));
  }, [year]);

  if (!rows) return <Spinner />;
  const months = t("enums.Months");
  const values = Array.from({ length: 12 }, (_, i) => rows.find((r) => r.month === i + 1)?.amount ?? 0);
  const max = Math.max(...values, 1);

  return (
    <div className="bar-chart" role="img" aria-label={t("dashboard.incomeByMonth")}>
      {values.map((v, i) => (
        <div className="bar-col" key={i} title={`${months[i]}: ${formatMoney(v)}`}>
          {v > 0 && <span className="bar-value">{formatMoney(v)}</span>}
          <div className={`bar ${v === 0 ? "zero" : ""}`} style={{ height: `${Math.max((v / max) * 100, 1)}%` }} />
          <span className="bar-label">{months[i].slice(0, 3)}</span>
        </div>
      ))}
    </div>
  );
}

export default function DashboardPage() {
  const { t, lang } = useI18n();
  const [data, setData] = useState(null);
  const [fallback, setFallback] = useState(false);
  const year = new Date().getFullYear();

  useEffect(() => {
    dashboardApi
      .summary()
      .then((r) => setData(r.data))
      .catch(async () => {
        setFallback(true);
        setData(await loadFallback());
      });
  }, []);

  return (
    <>
      <PageHeader title={t("dashboard.title")} subtitle={(() => { const d = new Date(); return lang === "ru" ? d.toLocaleDateString("ru-RU", { dateStyle: "long" }) : `${d.getDate()} ${t("enums.Months")[d.getMonth()]} ${d.getFullYear()}`; })()} />
      {!data ? (
        <Spinner />
      ) : (
        <>
          {fallback && (
            <div className="alert alert-info" style={{ marginBottom: 16 }}>
              {t("dashboard.notReadyText")}
            </div>
          )}
          <div className="stats">
            <StatCard label={t("dashboard.activeStudents")} value={data.activeStudents ?? 0} icon="students" tone="indigo" />
            <StatCard label={t("dashboard.activeGroups")} value={data.activeGroups ?? 0} icon="groups" tone="blue" />
            <StatCard
              label={t("dashboard.monthIncome")}
              value={formatMoney(data.monthIncome)}
              hint={t("common.somCurrency")}
              icon="payments"
              tone="green"
            />
            <StatCard label={t("dashboard.debtors")} value={data.debtorsCount ?? 0} icon="debtors" tone="red" />
            <StatCard label={t("dashboard.newLeads")} value={data.newLeadsThisMonth ?? 0} icon="leads" tone="amber" />
          </div>
        </>
      )}
      <div className="grid grid-3" style={{ gridTemplateColumns: "2fr 1fr" }}>
        <div className="card">
          <div className="card-header">
            <h2>
              {t("dashboard.incomeByMonth")} — {year}
            </h2>
          </div>
          <div className="card-body">
            <IncomeChart year={year} />
          </div>
        </div>
        <div className="card">
          <div className="card-header">
            <h2>{t("dashboard.quick")}</h2>
          </div>
          <div className="card-body stack">
            <Link className="btn btn-ghost" to="/leads?new=1">
              <Icon name="plus" /> {t("leads.new")}
            </Link>
            <Link className="btn btn-ghost" to="/students?new=1">
              <Icon name="plus" /> {t("students.new")}
            </Link>
            <Link className="btn btn-ghost" to="/payments?new=1">
              <Icon name="payments" /> {t("payments.pay")}
            </Link>
            <Link className="btn btn-ghost" to="/debtors">
              <Icon name="debtors" /> {t("nav.debtors")}
            </Link>
          </div>
        </div>
      </div>
    </>
  );
}
