import { useNavigate } from "react-router-dom";
import { groupsApi } from "../api/endpoints";
import { ErrorBox, PageHeader, Spinner } from "../components/ui";
import { useI18n } from "../i18n/I18nContext";
import { byId, useLoad, useOptions } from "../utils/hooks";
import { WEEK_DAYS, dayOfDate, errorText, formatTime, parseDays, todayIso } from "../utils/format";

export default function SchedulePage() {
  const { t } = useI18n();
  const navigate = useNavigate();
  const courses = byId(useOptions("courses"));
  const { data, loading, error } = useLoad(() => groupsApi.schedule(), []);
  const today = dayOfDate(todayIso());

  if (loading) return <Spinner />;

  const groups = data?.data ?? [];
  const byDay = Object.fromEntries(
    WEEK_DAYS.map((d) => [
      d,
      groups.filter((g) => parseDays(g.lessonDays).includes(d)).sort((a, b) => String(a.startTime).localeCompare(b.startTime)),
    ])
  );

  return (
    <>
      <PageHeader title={t("schedule.title")} />
      <ErrorBox text={error && errorText(error, t)} />
      <div className="week">
        {WEEK_DAYS.map((d) => (
          <div key={d} className={`week-day ${d === today ? "today" : ""}`}>
            <div className="week-day-title">{t(`enums.WeekDaysFull.${d}`)}</div>
            <div className="week-day-body">
              {byDay[d].length === 0 && <span className="muted">{t("schedule.noLessons")}</span>}
              {byDay[d].map((g) => (
                <div
                  key={g.id}
                  className={`lesson ${g.status === "Waiting" ? "waiting" : ""}`}
                  onClick={() => navigate(`/groups/${g.id}`)}
                  role="button"
                  tabIndex={0}
                  onKeyDown={(e) => e.key === "Enter" && navigate(`/groups/${g.id}`)}
                >
                  <div className="lesson-time">
                    {formatTime(g.startTime)}–{formatTime(g.endTime)}
                  </div>
                  <div>{g.name}</div>
                  <div className="lesson-meta">
                    {courses[g.courseId]?.name ?? ""} · {t("groups.room")} {g.room}
                  </div>
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>
    </>
  );
}
