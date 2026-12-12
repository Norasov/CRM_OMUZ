export const WEEK_DAYS = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];

export const parseDays = (value) =>
  !value || value === "None"
    ? []
    : String(value)
        .split(",")
        .map((d) => d.trim())
        .filter(Boolean);

export const joinDays = (days) =>
  WEEK_DAYS.filter((d) => days.includes(d)).join(", ") || "None";

export const dayOfDate = (isoDate) => {
  const jsDay = new Date(`${isoDate}T00:00:00`).getDay();
  return WEEK_DAYS[(jsDay + 6) % 7];
};

export const formatDays = (value, t) =>
  parseDays(value)
    .map((d) => t(`enums.WeekDays.${d}`))
    .join(", ");

export const formatTime = (value) => (value ? String(value).slice(0, 5) : "");

export const formatDate = (value) => {
  if (!value) return "";
  const s = String(value);
  const date = s.length === 10 ? new Date(`${s}T00:00:00`) : new Date(s);
  if (Number.isNaN(date.getTime())) return s;
  return date.toLocaleDateString("ru-RU");
};

export const formatDateTime = (value) => {
  if (!value) return "";
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? String(value) : date.toLocaleString("ru-RU", { dateStyle: "short", timeStyle: "short" });
};

export const formatMoney = (value) =>
  new Intl.NumberFormat("ru-RU", { maximumFractionDigits: 2 }).format(Number(value ?? 0));

export const todayIso = () => {
  const d = new Date();
  const pad = (n) => String(n).padStart(2, "0");
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
};

export const currentMonth = () => todayIso().slice(0, 7);

export const errorText = (err, t) => {
  if (!err) return "";
  if (err.code === 0 || err.message === "NETWORK") return t("common.networkError");
  if (err.errors?.length) return err.errors.join(" • ");
  return err.message || t("common.networkError");
};
