import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { ADMIN_OR_MANAGER, useAuth } from "../auth/AuthContext";
import { groupsApi } from "../api/endpoints";
import Icon from "../components/Icon";
import Modal, { useConfirm } from "../components/Modal";
import { EmptyState, EnumBadge, ErrorBox, Field, PageHeader, Spinner, Table } from "../components/ui";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { byId, useLoad, useOptions } from "../utils/hooks";
import { WEEK_DAYS, errorText, formatDate, formatDays, formatTime, joinDays, parseDays, todayIso } from "../utils/format";

const empty = {
  name: "",
  courseId: "",
  mentorId: "",
  days: [],
  startTime: "10:00",
  endTime: "12:00",
  room: "",
  startDate: todayIso(),
  endDate: "",
  status: "Waiting",
  maxStudents: 15,
};

export function DaysPicker({ value, onChange }) {
  const { t } = useI18n();
  const toggle = (d) => onChange(value.includes(d) ? value.filter((x) => x !== d) : [...value, d]);
  return (
    <div className="days-picker">
      {WEEK_DAYS.map((d) => (
        <button type="button" key={d} className={value.includes(d) ? "on" : ""} onClick={() => toggle(d)}>
          {t(`enums.WeekDays.${d}`)}
        </button>
      ))}
    </div>
  );
}

export function GroupForm({ open, group, onClose, onSaved }) {
  const { t } = useI18n();
  const toast = useToast();
  const courses = useOptions("courses", open);
  const mentors = useOptions("mentors", open);
  const [form, setForm] = useState(empty);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    if (!open) return;
    setError("");
    setForm(
      group
        ? {
            ...group,
            days: parseDays(group.lessonDays),
            startTime: formatTime(group.startTime),
            endTime: formatTime(group.endTime),
            endDate: group.endDate ?? "",
          }
        : { ...empty, startDate: todayIso() }
    );
  }, [open, group]);

  const set = (name) => (e) => setForm((f) => ({ ...f, [name]: e.target.value }));

  const save = async (e) => {
    e.preventDefault();
    setBusy(true);
    setError("");
    const dto = {
      name: form.name,
      courseId: Number(form.courseId),
      mentorId: Number(form.mentorId),
      lessonDays: joinDays(form.days),
      startTime: form.startTime,
      endTime: form.endTime,
      room: form.room,
      startDate: form.startDate,
      endDate: form.endDate || null,
      maxStudents: Number(form.maxStudents),
    };
    if (!group) dto.status = form.status;
    try {
      const res = group ? await groupsApi.update(group.id, dto) : await groupsApi.create(dto);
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
      wide
      title={group ? `${t("common.edit")}: ${group.name}` : t("groups.new")}
      onClose={onClose}
      footer={
        <>
          <button className="btn btn-ghost" onClick={onClose}>
            {t("common.cancel")}
          </button>
          <button className="btn btn-primary" form="group-form" disabled={busy}>
            {t("common.save")}
          </button>
        </>
      }
    >
      <form id="group-form" className="form-grid" onSubmit={save}>
        {error && <div className="field-full"><ErrorBox text={error} /></div>}
        <Field label={t("common.name")}>
          <input value={form.name} onChange={set("name")} maxLength={100} required autoFocus />
        </Field>
        <Field label={t("groups.room")}>
          <input value={form.room} onChange={set("room")} maxLength={50} required />
        </Field>
        <Field label={t("groups.course")}>
          <select value={form.courseId} onChange={set("courseId")} required>
            <option value="">{t("common.choose")}</option>
            {courses.map((c) => (
              <option key={c.id} value={c.id}>
                {c.name}
              </option>
            ))}
          </select>
        </Field>
        <Field label={t("groups.mentor")}>
          <select value={form.mentorId} onChange={set("mentorId")} required>
            <option value="">{t("common.choose")}</option>
            {mentors.map((m) => (
              <option key={m.id} value={m.id}>
                {m.fullName} — {m.specialization}
              </option>
            ))}
          </select>
        </Field>
        <Field label={t("groups.days")} full>
          <DaysPicker value={form.days} onChange={(days) => setForm((f) => ({ ...f, days }))} />
        </Field>
        <Field label={t("groups.startTime")}>
          <input type="time" value={form.startTime} onChange={set("startTime")} required />
        </Field>
        <Field label={t("groups.endTime")}>
          <input type="time" value={form.endTime} onChange={set("endTime")} required />
        </Field>
        <Field label={t("groups.startDate")}>
          <input type="date" value={form.startDate} onChange={set("startDate")} required />
        </Field>
        <Field label={t("groups.endDate")}>
          <input type="date" value={form.endDate} onChange={set("endDate")} />
        </Field>
        <Field label={t("groups.maxStudents")}>
          <input type="number" min="1" value={form.maxStudents} onChange={set("maxStudents")} required />
        </Field>
        {!group && (
          <Field label={t("common.status")}>
            <select value={form.status} onChange={set("status")}>
              {["Waiting", "Active"].map((s) => (
                <option key={s} value={s}>
                  {t(`enums.GroupStatus.${s}`)}
                </option>
              ))}
            </select>
          </Field>
        )}
      </form>
    </Modal>
  );
}

export function useGroupActions(onDone) {
  const { t } = useI18n();
  const toast = useToast();
  const confirm = useConfirm();

  const run = async (action) => {
    try {
      const res = await action();
      toast.success(res.message || t("common.saved"));
      onDone?.(res);
      return res;
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  return {
    activate: async (g) => (await confirm(`${t("groups.activateConfirm")} — ${g.name}`, { danger: false })) && run(() => groupsApi.setStatus(g.id, "Active")),
    finish: async (g) => (await confirm(`${t("groups.finishConfirm")} — ${g.name}`)) && run(() => groupsApi.setStatus(g.id, "Finished")),
    remove: async (g) => (await confirm(`${t("common.confirmDelete")} — ${g.name}`)) && run(() => groupsApi.remove(g.id)),
  };
}

export function GroupStatusActions({ group, actions, compact = false }) {
  const { t } = useI18n();
  const button = (icon, label, onClick) =>
    compact ? (
      <button className="icon-btn" onClick={onClick} title={label} aria-label={label}>
        <Icon name={icon} size={16} />
      </button>
    ) : (
      <button className="btn btn-ghost btn-sm" onClick={onClick}>
        <Icon name={icon} size={14} /> {label}
      </button>
    );
  return (
    <>
      {group.status === "Waiting" && button("play", t("groups.activate"), () => actions.activate(group))}
      {group.status !== "Finished" && button("stop", t("groups.finish"), () => actions.finish(group))}
    </>
  );
}

export default function GroupsPage() {
  const { t } = useI18n();
  const navigate = useNavigate();
  const { hasRole } = useAuth();
  const canEdit = hasRole(ADMIN_OR_MANAGER);
  const [status, setStatus] = useState("");
  const [editing, setEditing] = useState(undefined);
  const courses = byId(useOptions("courses"));
  const mentors = byId(useOptions("mentors", canEdit));

  const { data, loading, error, reload } = useLoad(() => groupsApi.list(status), [status]);
  const actions = useGroupActions(reload);

  const columns = [
    { key: "name", title: t("common.name"), render: (g) => <span className="strong">{g.name}</span> },
    { key: "course", title: t("groups.course"), render: (g) => courses[g.courseId]?.name ?? `#${g.courseId}` },
    { key: "mentor", title: t("groups.mentor"), render: (g) => mentors[g.mentorId]?.fullName ?? `#${g.mentorId}` },
    { key: "days", title: t("groups.days"), render: (g) => formatDays(g.lessonDays, t) },
    { key: "time", title: t("groups.time"), className: "nowrap", render: (g) => `${formatTime(g.startTime)}–${formatTime(g.endTime)}` },
    { key: "room", title: t("groups.room") },
    { key: "startDate", title: t("groups.startDate"), className: "nowrap", render: (g) => formatDate(g.startDate) },
    { key: "status", title: t("common.status"), render: (g) => <EnumBadge type="GroupStatus" value={g.status} /> },
  ];

  if (canEdit) {
    columns.push({
      key: "actions",
      title: "",
      render: (g) => (
        <div className="row-actions" onClick={(e) => e.stopPropagation()}>
          <GroupStatusActions group={g} actions={actions} compact />
          <button className="icon-btn" onClick={() => setEditing(g)} title={t("common.edit")}>
            <Icon name="edit" />
          </button>
          <button className="icon-btn danger" onClick={() => actions.remove(g)} title={t("common.delete")}>
            <Icon name="trash" />
          </button>
        </div>
      ),
    });
  }

  return (
    <>
      <PageHeader
        title={t("groups.title")}
        actions={
          canEdit && (
            <button className="btn btn-primary" onClick={() => setEditing(null)}>
              <Icon name="plus" /> {t("groups.new")}
            </button>
          )
        }
      />
      <div className="card">
        <div className="toolbar">
          <select value={status} onChange={(e) => setStatus(e.target.value)} aria-label={t("common.status")}>
            <option value="">{t("common.all")}</option>
            {["Waiting", "Active", "Finished"].map((s) => (
              <option key={s} value={s}>
                {t(`enums.GroupStatus.${s}`)}
              </option>
            ))}
          </select>
        </div>
        {loading ? (
          <Spinner />
        ) : error ? (
          <div className="card-body"><ErrorBox text={errorText(error, t)} /></div>
        ) : data?.data?.length ? (
          <Table columns={columns} rows={data.data} onRowClick={(g) => navigate(`/groups/${g.id}`)} />
        ) : (
          <EmptyState />
        )}
      </div>
      <GroupForm
        open={editing !== undefined}
        group={editing}
        onClose={() => setEditing(undefined)}
        onSaved={() => {
          setEditing(undefined);
          reload();
        }}
      />
    </>
  );
}
