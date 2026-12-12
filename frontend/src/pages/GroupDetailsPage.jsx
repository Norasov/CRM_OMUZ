import { useState } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
import { ADMIN_OR_MANAGER, useAuth } from "../auth/AuthContext";
import { coursesApi, groupsApi, mentorsApi, studentGroupsApi } from "../api/endpoints";
import Icon from "../components/Icon";
import Modal, { useConfirm } from "../components/Modal";
import { ActiveBadge, EmptyState, EnumBadge, ErrorBox, Field, PageHeader, Spinner, Table } from "../components/ui";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { useLoad, useOptions } from "../utils/hooks";
import { errorText, formatDate, formatDays, formatMoney, formatTime } from "../utils/format";
import { GroupForm, GroupStatusActions, useGroupActions } from "./GroupsPage";

export default function GroupDetailsPage() {
  const { id } = useParams();
  const { t } = useI18n();
  const toast = useToast();
  const confirm = useConfirm();
  const navigate = useNavigate();
  const { hasRole } = useAuth();
  const canEdit = hasRole(ADMIN_OR_MANAGER);
  const [editOpen, setEditOpen] = useState(false);
  const [addOpen, setAddOpen] = useState(false);
  const [studentId, setStudentId] = useState("");
  const [addError, setAddError] = useState("");
  const [showAll, setShowAll] = useState(false);
  const students = useOptions("students", addOpen);

  const group = useLoad(() => groupsApi.get(id), [id]);
  const members = useLoad(() => studentGroupsApi.byGroup(id), [id]);
  const g = group.data?.data;
  const course = useLoad(() => (g ? coursesApi.get(g.courseId) : Promise.resolve(null)), [g?.courseId]);
  const mentor = useLoad(() => (g && canEdit ? mentorsApi.get(g.mentorId) : Promise.resolve(null)), [g?.mentorId, canEdit]);

  const reloadAll = () => {
    group.reload();
    members.reload();
  };
  const actions = useGroupActions((res) => (res?.data === true ? navigate("/groups") : reloadAll()));

  if (group.loading && !g) return <Spinner />;
  if (group.error) return <ErrorBox text={errorText(group.error, t)} />;

  const allMembers = members.data?.data ?? [];
  const active = allMembers.filter((m) => m.isActive);
  const rows = showAll ? allMembers : active;
  const memberIds = new Set(active.map((m) => m.studentId));

  const add = async (e) => {
    e.preventDefault();
    setAddError("");
    try {
      const res = await studentGroupsApi.add(Number(studentId), Number(id));
      toast.success(res.message);
      setStudentId("");
      setAddOpen(false);
      members.reload();
    } catch (err) {
      setAddError(errorText(err, t));
    }
  };

  const removeMember = async (m) => {
    if (!(await confirm(`${t("groups.removeConfirm")} — ${m.studentFullName}`))) return;
    try {
      const res = await studentGroupsApi.remove(m.id);
      toast.success(res.message);
      members.reload();
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  const columns = [
    {
      key: "studentFullName",
      title: t("common.fullName"),
      render: (m) => (canEdit ? <Link to={`/students/${m.studentId}`}>{m.studentFullName}</Link> : m.studentFullName),
    },
    { key: "joinedAt", title: t("students.joinedAt"), render: (m) => formatDate(m.joinedAt) },
    { key: "isActive", title: t("common.status"), render: (m) => <ActiveBadge active={m.isActive} /> },
  ];
  if (canEdit) {
    columns.push({
      key: "actions",
      title: "",
      render: (m) =>
        m.isActive && (
          <div className="row-actions">
            <button className="btn btn-ghost btn-sm" onClick={() => removeMember(m)}>
              {t("groups.removeStudent")}
            </button>
          </div>
        ),
    });
  }

  return (
    <>
      <PageHeader
        back={
          <Link to="/groups" className="back-link">
            <Icon name="arrowLeft" size={15} /> {t("groups.title")}
          </Link>
        }
        title={g.name}
        subtitle={<EnumBadge type="GroupStatus" value={g.status} />}
        actions={
          <>
            {g.status === "Active" && (
              <Link className="btn btn-primary" to={`/attendance?groupId=${g.id}`}>
                <Icon name="attendance" /> {t("nav.attendance")}
              </Link>
            )}
            {canEdit && (
              <>
                <GroupStatusActions group={g} actions={actions} />
                <button className="btn btn-ghost" onClick={() => setEditOpen(true)}>
                  <Icon name="edit" /> {t("common.edit")}
                </button>
                <button className="btn btn-ghost" onClick={() => actions.remove(g)}>
                  <Icon name="trash" /> {t("common.delete")}
                </button>
              </>
            )}
          </>
        }
      />

      <div className="grid grid-2" style={{ gridTemplateColumns: "1fr 1.6fr" }}>
        <div className="card">
          <div className="card-body">
            <dl className="kv">
              <dt>{t("groups.course")}</dt>
              <dd>
                {course.data?.data?.name ?? `#${g.courseId}`}
                {course.data?.data && (
                  <div className="muted">
                    {formatMoney(course.data.data.price)} {t("common.somCurrency")}
                  </div>
                )}
              </dd>
              <dt>{t("groups.mentor")}</dt>
              <dd>{mentor.data?.data?.fullName ?? `#${g.mentorId}`}</dd>
              <dt>{t("groups.days")}</dt>
              <dd>{formatDays(g.lessonDays, t)}</dd>
              <dt>{t("groups.time")}</dt>
              <dd>
                {formatTime(g.startTime)}–{formatTime(g.endTime)}
              </dd>
              <dt>{t("groups.room")}</dt>
              <dd>{g.room}</dd>
              <dt>{t("groups.startDate")}</dt>
              <dd>{formatDate(g.startDate)}</dd>
              <dt>{t("groups.endDate")}</dt>
              <dd>{formatDate(g.endDate) || "—"}</dd>
              <dt>{t("groups.seats")}</dt>
              <dd>
                <strong>{active.length}</strong> / {g.maxStudents}
              </dd>
            </dl>
          </div>
        </div>

        <div className="card">
          <div className="card-header">
            <h2>
              {t("groups.students")} ({active.length})
            </h2>
            <div className="page-actions">
              <label className="check-row muted">
                <input type="checkbox" checked={showAll} onChange={(e) => setShowAll(e.target.checked)} /> {t("common.all")}
              </label>
              {canEdit && g.status !== "Finished" && (
                <button className="btn btn-primary btn-sm" onClick={() => setAddOpen(true)} disabled={active.length >= g.maxStudents}>
                  <Icon name="plus" size={15} /> {t("groups.addStudent")}
                </button>
              )}
            </div>
          </div>
          {members.loading ? <Spinner /> : rows.length ? <Table columns={columns} rows={rows} /> : <EmptyState />}
        </div>
      </div>

      <GroupForm
        open={editOpen}
        group={g}
        onClose={() => setEditOpen(false)}
        onSaved={() => {
          setEditOpen(false);
          reloadAll();
        }}
      />

      <Modal
        open={addOpen}
        title={t("groups.addStudent")}
        onClose={() => setAddOpen(false)}
        footer={
          <>
            <button className="btn btn-ghost" onClick={() => setAddOpen(false)}>
              {t("common.cancel")}
            </button>
            <button className="btn btn-primary" form="add-student-form" disabled={!studentId}>
              {t("common.add")}
            </button>
          </>
        }
      >
        <form id="add-student-form" className="stack" onSubmit={add}>
          <ErrorBox text={addError} />
          <Field label={t("payments.student")}>
            <select value={studentId} onChange={(e) => setStudentId(e.target.value)} required>
              <option value="">{t("common.choose")}</option>
              {students
                .filter((s) => !memberIds.has(s.id))
                .map((s) => (
                  <option key={s.id} value={s.id}>
                    {s.fullName} — {s.phone}
                  </option>
                ))}
            </select>
          </Field>
        </form>
      </Modal>
    </>
  );
}
