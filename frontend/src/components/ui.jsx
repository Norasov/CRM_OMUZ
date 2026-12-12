import { useI18n } from "../i18n/I18nContext";
import Icon from "./Icon";

export function PageHeader({ title, subtitle, actions, back }) {
  return (
    <div className="page-header">
      <div>
        {back}
        <h1>{title}</h1>
        {subtitle && <p className="muted">{subtitle}</p>}
      </div>
      {actions && <div className="page-actions">{actions}</div>}
    </div>
  );
}

export function Field({ label, error, hint, children, full = false }) {
  return (
    <label className={`field ${full ? "field-full" : ""}`}>
      <span className="field-label">{label}</span>
      {children}
      {hint && !error && <span className="field-hint">{hint}</span>}
      {error && <span className="field-error">{error}</span>}
    </label>
  );
}

export function Spinner() {
  const { t } = useI18n();
  return (
    <div className="state">
      <span className="spinner" aria-hidden="true" />
      <span>{t("common.loading")}</span>
    </div>
  );
}

export function EmptyState({ text }) {
  const { t } = useI18n();
  return <div className="state muted">{text ?? t("common.empty")}</div>;
}

export function ErrorBox({ text }) {
  if (!text) return null;
  return (
    <div className="alert alert-error">
      <Icon name="debtors" />
      <span>{text}</span>
    </div>
  );
}

const tones = {
  Active: "green",
  Waiting: "amber",
  Finished: "gray",
  New: "blue",
  Called: "amber",
  TrialLesson: "purple",
  Enrolled: "green",
  Rejected: "red",
  Present: "green",
  Absent: "red",
  Late: "amber",
  true: "green",
  false: "gray",
  Admin: "purple",
  Manager: "blue",
  Mentor: "green",
  Student: "amber",
};

export function Badge({ value, label, tone }) {
  return <span className={`badge badge-${tone ?? tones[String(value)] ?? "gray"}`}>{label ?? String(value)}</span>;
}

export function EnumBadge({ type, value }) {
  const { t } = useI18n();
  return <Badge value={value} label={t(`enums.${type}.${value}`)} />;
}

export function ActiveBadge({ active }) {
  const { t } = useI18n();
  return <Badge value={Boolean(active)} label={active ? t("common.active") : t("common.inactive")} />;
}

export function Pagination({ page, totalPages, totalRecords, onChange }) {
  const { t } = useI18n();
  if (!totalPages || totalPages <= 1) {
    return totalRecords ? <div className="pagination muted">{t("common.total")}: {totalRecords}</div> : null;
  }
  return (
    <div className="pagination">
      <span className="muted">
        {t("common.total")}: {totalRecords}
      </span>
      <div className="pagination-controls">
        <button className="btn btn-ghost btn-sm" disabled={page <= 1} onClick={() => onChange(page - 1)}>
          {t("common.prev")}
        </button>
        <span>
          {t("common.page")} {page} {t("common.of")} {totalPages}
        </span>
        <button className="btn btn-ghost btn-sm" disabled={page >= totalPages} onClick={() => onChange(page + 1)}>
          {t("common.next")}
        </button>
      </div>
    </div>
  );
}

export function SearchInput({ value, onChange, placeholder }) {
  const { t } = useI18n();
  return (
    <div className="search">
      <Icon name="search" size={16} />
      <input value={value} onChange={(e) => onChange(e.target.value)} placeholder={placeholder ?? t("common.search")} />
    </div>
  );
}

export function Table({ columns, rows, rowKey = "id", onRowClick }) {
  return (
    <div className="table-wrap">
      <table className="table">
        <thead>
          <tr>
            {columns.map((c) => (
              <th key={c.key} className={c.className}>
                {c.title}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {rows.map((row) => (
            <tr
              key={typeof rowKey === "function" ? rowKey(row) : row[rowKey]}
              className={onRowClick ? "clickable" : ""}
              onClick={onRowClick ? () => onRowClick(row) : undefined}
            >
              {columns.map((c) => (
                <td key={c.key} className={c.className}>
                  {c.render ? c.render(row) : row[c.key]}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export function StatCard({ label, value, icon, tone = "indigo", hint }) {
  return (
    <div className={`stat-card stat-${tone}`}>
      <div className="stat-icon">
        <Icon name={icon} size={22} />
      </div>
      <div>
        <div className="stat-label">{label}</div>
        <div className="stat-value">{value}</div>
        {hint && <div className="stat-hint">{hint}</div>}
      </div>
    </div>
  );
}
