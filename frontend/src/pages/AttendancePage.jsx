import { useEffect, useMemo, useState } from "react";
import { useSearchParams } from "react-router-dom";
import { ADMIN_OR_MENTOR, useAuth } from "../auth/AuthContext";
import { attendanceApi, groupsApi, studentGroupsApi } from "../api/endpoints";
import { EmptyState, EnumBadge, ErrorBox, Field, PageHeader, Spinner, Table } from "../components/ui";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { useLoad } from "../utils/hooks";
import { dayOfDate, errorText, formatDate, parseDays, todayIso } from "../utils/format";

const STATUSES = ["Present", "Late", "Absent"];
const SYMBOL = { Present: "✓", Late: "!", Absent: "✗" };

function lastLessonDay(group) {
  const days = parseDays(group?.lessonDays);
  if (!days.length) return todayIso();
  const d = new Date();
  for (let i = 0; i < 7; i++) {
    const pad = (n) => String(n).padStart(2, "0");
    const iso = `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
    if (days.includes(dayOfDate(iso)) && (!group.startDate || iso >= group.startDate)) return iso;
    d.setDate(d.getDate() - 1);
  }
  return todayIso();
}

export default function AttendancePage() {
  const { t } = useI18n();
  const toast = useToast();
  const { hasRole } = useAuth();
  const canMark = hasRole(ADMIN_OR_MENTOR);
  const [params, setParams] = useSearchParams();
  const [groupId, setGroupId] = useState(params.get("groupId") ?? "");
  const [date, setDate] = useState(todayIso());
  const [marks, setMarks] = useState({});
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  const groups = useLoad(() => groupsApi.list("Active"), []);
  const group = (groups.data?.data ?? []).find((g) => String(g.id) === String(groupId));

  useEffect(() => {
    if (group) setDate(lastLessonDay(group));
  }, [group?.id]); // eslint-disable-line react-hooks/exhaustive-deps

  const members = useLoad(() => (groupId ? studentGroupsApi.byGroup(groupId) : Promise.resolve({ data: [] })), [groupId]);
  const day = useLoad(() => (groupId ? attendanceApi.byGroup(groupId, date) : Promise.resolve({ data: [] })), [groupId, date]);
  const history = useLoad(() => (groupId ? attendanceApi.byGroup(groupId) : Promise.resolve({ data: [] })), [groupId]);

  const students = useMemo(() => (members.data?.data ?? []).filter((m) => m.isActive), [members.data]);
  const existing = useMemo(() => Object.fromEntries((day.data?.data ?? []).map((a) => [a.studentId, a.status])), [day.data]);

  useEffect(() => {
    setMarks(Object.fromEntries(students.map((s) => [s.studentId, existing[s.studentId] ?? "Present"])));
  }, [students, existing]);

  useEffect(() => {
    setError(day.error ? errorText(day.error, t) : "");
  }, [day.error, t]);

  const selectGroup = (value) => {
    setGroupId(value);
    setParams(value ? { groupId: value } : {}, { replace: true });
  };

  const isLessonDay = !group || parseDays(group.lessonDays).includes(dayOfDate(date));

  const save = async () => {
    setBusy(true);
    setError("");
    try {
      const res = await attendanceApi.mark({
        groupId: Number(groupId),
        lessonDate: date,
        students: students.map((s) => ({ studentId: s.studentId, status: marks[s.studentId] })),
      });
      toast.success(res.message || t("common.saved"));
      day.reload();
      history.reload();
    } catch (err) {
      setError(errorText(err, t));
    } finally {
      setBusy(false);
    }
  };

  const markColumns = [
    { key: "studentFullName", title: t("common.fullName"), render: (s) => <span className="strong">{s.studentFullName}</span> },
    {
      key: "status",
      title: t("common.status"),
      className: "num",
      render: (s) =>
        canMark ? (
          <div className="att-options" role="radiogroup" aria-label={s.studentFullName}>
            {STATUSES.map((st) => (
              <button
                key={st}
                type="button"
                className={marks[s.studentId] === st ? `on-${st}` : ""}
                aria-pressed={marks[s.studentId] === st}
                onClick={() => setMarks((m) => ({ ...m, [s.studentId]: st }))}
              >
                {t(`enums.AttendanceStatus.${st}`)}
              </button>
            ))}
          </div>
        ) : existing[s.studentId] ? (
          <EnumBadge type="AttendanceStatus" value={existing[s.studentId]} />
        ) : (
          "—"
        ),
    },
  ];

  const records = history.data?.data ?? [];
  const journalDates = [...new Set(records.map((a) => a.lessonDate))].sort().slice(-10);
  const cell = Object.fromEntries(records.map((a) => [`${a.studentId}|${a.lessonDate}`, a.status]));
  const journalStudents = [
    ...new Map(
      [...students.map((s) => [s.studentId, s.studentFullName]), ...records.map((a) => [a.studentId, a.studentName])]
    ).entries(),
  ].map(([id, name]) => ({ id, name }));
  const percentOf = (id) => {
    const own = records.filter((a) => a.studentId === id);
    if (!own.length) return "—";
    return `${Math.round((own.filter((a) => a.status !== "Absent").length * 100) / own.length)}%`;
  };
  const journalColumns = [
    { key: "name", title: t("common.fullName"), render: (r) => <span className="strong">{r.name}</span> },
    ...journalDates.map((d) => ({
      key: d,
      title: formatDate(d).slice(0, 5),
      className: "mark",
      render: (r) => {
        const st = cell[`${r.id}|${d}`];
        return st ? (
          <span className={`dot dot-${st}`} title={t(`enums.AttendanceStatus.${st}`)}>
            {SYMBOL[st]}
          </span>
        ) : (
          <span className="muted">·</span>
        );
      },
    })),
    { key: "percent", title: "%", className: "num strong", render: (r) => percentOf(r.id) },
  ];

  return (
    <>
      <PageHeader title={t("attendance.title")} />
      <div className="card" style={{ marginBottom: 16 }}>
        <div className="toolbar">
          <Field label={t("attendance.group")}>
            <select value={groupId} onChange={(e) => selectGroup(e.target.value)}>
              <option value="">{t("common.choose")}</option>
              {(groups.data?.data ?? []).map((g) => (
                <option key={g.id} value={g.id}>
                  {g.name}
                </option>
              ))}
            </select>
          </Field>
          <Field label={t("attendance.lessonDate")}>
            <input type="date" value={date} max={todayIso()} onChange={(e) => setDate(e.target.value)} />
          </Field>
        </div>
        {groupId && (
          <div className="card-body stack">
            {!isLessonDay && <div className="alert alert-info">{t("attendance.notLessonDay")}</div>}
            <ErrorBox text={error} />
            {members.loading || day.loading ? (
              <Spinner />
            ) : students.length ? (
              <>
                {canMark && (
                  <div className="page-actions">
                    <button className="btn btn-ghost btn-sm" onClick={() => setMarks(Object.fromEntries(students.map((s) => [s.studentId, "Present"])))}>
                      {t("attendance.markAll")}
                    </button>
                  </div>
                )}
                <Table columns={markColumns} rows={students} rowKey="studentId" />
                {canMark && (
                  <div>
                    <button className="btn btn-primary" onClick={save} disabled={busy}>
                      {t("attendance.saveAll")}
                    </button>
                  </div>
                )}
              </>
            ) : (
              <EmptyState text={t("attendance.noStudents")} />
            )}
          </div>
        )}
      </div>

      {groupId && (
        <div className="card">
          <div className="card-header">
            <h2>{t("attendance.journal")}</h2>
            <div className="page-actions">
              {STATUSES.map((st) => (
                <span key={st} className="check-row muted">
                  <span className={`dot dot-${st}`}>{SYMBOL[st]}</span> {t(`enums.AttendanceStatus.${st}`)}
                </span>
              ))}
            </div>
          </div>
          {history.loading ? <Spinner /> : records.length ? <div className="journal"><Table columns={journalColumns} rows={journalStudents} /></div> : <EmptyState />}
        </div>
      )}
    </>
  );
}
