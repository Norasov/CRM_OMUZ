import { useState } from "react";
import { Link, useParams } from "react-router-dom";
import { attendanceApi, studentGroupsApi, studentsApi } from "../api/endpoints";
import Icon from "../components/Icon";
import Modal, { useConfirm } from "../components/Modal";
import { ActiveBadge, EmptyState, EnumBadge, ErrorBox, Field, PageHeader, Spinner, Table } from "../components/ui";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { useLoad, useOptions } from "../utils/hooks";
import { errorText, formatDate, formatMoney } from "../utils/format";
import { StudentForm } from "./StudentsPage";
import { PaymentForm } from "./PaymentsPage";

export default function StudentProfilePage() {
  const { id } = useParams();
  const { t } = useI18n();
  const toast = useToast();
  const confirm = useConfirm();
  const [tab, setTab] = useState("groups");
  const [editOpen, setEditOpen] = useState(false);
  const [addOpen, setAddOpen] = useState(false);
  const [payOpen, setPayOpen] = useState(false);
  const [groupId, setGroupId] = useState("");
  const [addError, setAddError] = useState("");
  const groups = useOptions("groups", addOpen);

  const profile = useLoad(() => studentsApi.profile(id), [id]);
  const memberships = useLoad(() => studentGroupsApi.byStudent(id), [id]);
  const percent = useLoad(() => attendanceApi.percent(id), [id]);

  const reloadAll = () => {
    profile.reload();
    memberships.reload();
    percent.reload();
  };

  if (profile.loading && !profile.data) return <Spinner />;
  if (profile.error) return <ErrorBox text={errorText(profile.error, t)} />;

  const s = profile.data.data;
  const groupNames = Object.fromEntries((s.groups ?? []).map((g) => [g.groupId, g.groupName]));
  const activeMemberships = (memberships.data?.data ?? []).filter((m) => m.isActive);
  const p = percent.data?.data;

  const addToGroup = async (e) => {
    e.preventDefault();
    setAddError("");
    try {
      const res = await studentGroupsApi.add(Number(id), Number(groupId));
      toast.success(res.message);
      setAddOpen(false);
      setGroupId("");
      reloadAll();
    } catch (err) {
      setAddError(errorText(err, t));
    }
  };

  const activate = async () => {
    if (!(await confirm(`${t("students.activateConfirm")} — ${s.fullName}`, { danger: false }))) return;
    try {
      const res = await studentsApi.activate(s.id);
      toast.success(res.message);
      reloadAll();
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  const leaveGroup = async (m) => {
    if (!(await confirm(`${t("groups.removeConfirm")} — ${m.groupName}`))) return;
    try {
      const res = await studentGroupsApi.remove(m.id);
      toast.success(res.message);
      reloadAll();
    } catch (err) {
      toast.error(errorText(err, t));
    }
  };

  const groupColumns = [
    { key: "groupName", title: t("groups.title"), render: (g) => <Link to={`/groups/${g.groupId}`}>{g.groupName}</Link> },
    { key: "courseName", title: t("groups.course") },
    { key: "joinedAt", title: t("students.joinedAt"), render: (g) => formatDate(g.joinedAt) },
    { key: "isActive", title: t("common.status"), render: (g) => <ActiveBadge active={g.isActive} /> },
    {
      key: "actions",
      title: "",
      render: (g) => {
        const m = activeMemberships.find((x) => x.groupId === g.groupId);
        return m ? (
          <div className="row-actions">
            <button className="btn btn-ghost btn-sm" onClick={() => leaveGroup(m)}>
              {t("groups.removeStudent")}
            </button>
          </div>
        ) : null;
      },
    },
  ];

  const paymentColumns = [
    { key: "forMonth", title: t("payments.forMonth") },
    { key: "group", title: t("payments.group"), render: (x) => groupNames[x.groupId] ?? `#${x.groupId}` },
    { key: "amount", title: t("payments.amount"), className: "num", render: (x) => formatMoney(x.amount) },
    { key: "method", title: t("payments.method"), render: (x) => t(`enums.PaymentMethod.${x.method}`) },
    { key: "paidAt", title: t("payments.paidAt"), render: (x) => formatDate(x.paidAt) },
  ];

  const attendanceColumns = [
    { key: "lessonDate", title: t("attendance.lessonDate"), render: (x) => formatDate(x.lessonDate) },
    { key: "group", title: t("attendance.group"), render: (x) => groupNames[x.groupId] ?? `#${x.groupId}` },
    { key: "status", title: t("common.status"), render: (x) => <EnumBadge type="AttendanceStatus" value={x.status} /> },
  ];

  const tabs = {
    groups: { rows: s.groups ?? [], columns: groupColumns, key: "groupId" },
    payments: { rows: s.payments ?? [], columns: paymentColumns, key: "id" },
    attendance: {
      rows: [...(s.attendances ?? [])].sort((a, b) => String(b.lessonDate).localeCompare(a.lessonDate)),
      columns: attendanceColumns,
      key: (x) => `${x.groupId}-${x.lessonDate}`,
    },
  };

  return (
    <>
      <PageHeader
        back={
          <Link to="/students" className="back-link">
            <Icon name="arrowLeft" size={15} /> {t("students.title")}
          </Link>
        }
        title={s.fullName}
        subtitle={t("students.profile")}
        actions={
          <>
            <button className="btn btn-ghost" onClick={() => setEditOpen(true)}>
              <Icon name="edit" /> {t("common.edit")}
            </button>
            {!s.isActive && (
              <button className="btn btn-success" onClick={activate}>
                <Icon name="check" /> {t("students.activate")}
              </button>
            )}
            {s.isActive && (
              <>
                <button className="btn btn-ghost" onClick={() => setAddOpen(true)}>
                  <Icon name="groups" /> {t("students.addToGroup")}
                </button>
                <button className="btn btn-primary" onClick={() => setPayOpen(true)}>
                  <Icon name="payments" /> {t("payments.pay")}
                </button>
              </>
            )}
          </>
        }
      />

      <div className="grid grid-2" style={{ marginBottom: 16 }}>
        <div className="card">
          <div className="card-body">
            <dl className="kv">
              <dt>{t("common.phone")}</dt>
              <dd>{s.phone}</dd>
              <dt>{t("students.birthDate")}</dt>
              <dd>{formatDate(s.birthDate) || "—"}</dd>
              <dt>{t("students.address")}</dt>
              <dd>{s.address || "—"}</dd>
              <dt>{t("common.status")}</dt>
              <dd>
                <ActiveBadge active={s.isActive} />
              </dd>
              <dt>{t("common.createdAt")}</dt>
              <dd>{formatDate(s.createdAt)}</dd>
            </dl>
          </div>
        </div>
        <div className="card">
          <div className="card-header">
            <h2>{t("students.percent")}</h2>
            <strong style={{ fontSize: 22 }}>{p ? `${Math.round(p.percent)}%` : "—"}</strong>
          </div>
          <div className="card-body stack">
            <div className="progress">
              <span style={{ width: `${p?.percent ?? 0}%` }} />
            </div>
            {p && (
              <div className="page-actions">
                <EnumBadge type="AttendanceStatus" value="Present" /> {p.present}
                <EnumBadge type="AttendanceStatus" value="Late" /> {p.late}
                <EnumBadge type="AttendanceStatus" value="Absent" /> {p.absent}
                <span className="muted">
                  / {t("common.total")}: {p.totalLessons}
                </span>
              </div>
            )}
          </div>
        </div>
      </div>

      <div className="card">
        <div className="tabs">
          {["groups", "payments", "attendance"].map((k) => (
            <button key={k} className={tab === k ? "active" : ""} onClick={() => setTab(k)}>
              {t(`students.${k}`)} ({tabs[k].rows.length})
            </button>
          ))}
        </div>
        {tabs[tab].rows.length ? <Table columns={tabs[tab].columns} rows={tabs[tab].rows} rowKey={tabs[tab].key} /> : <EmptyState />}
      </div>

      <StudentForm
        open={editOpen}
        student={s}
        onClose={() => setEditOpen(false)}
        onSaved={() => {
          setEditOpen(false);
          reloadAll();
        }}
      />

      <Modal
        open={addOpen}
        title={t("students.addToGroup")}
        onClose={() => setAddOpen(false)}
        footer={
          <>
            <button className="btn btn-ghost" onClick={() => setAddOpen(false)}>
              {t("common.cancel")}
            </button>
            <button className="btn btn-primary" form="add-group-form" disabled={!groupId}>
              {t("common.add")}
            </button>
          </>
        }
      >
        <form id="add-group-form" className="stack" onSubmit={addToGroup}>
          <ErrorBox text={addError} />
          <Field label={t("groups.title")}>
            <select value={groupId} onChange={(e) => setGroupId(e.target.value)} required>
              <option value="">{t("common.choose")}</option>
              {groups
                .filter((g) => g.status !== "Finished")
                .map((g) => (
                  <option key={g.id} value={g.id}>
                    {g.name} ({t(`enums.GroupStatus.${g.status}`)})
                  </option>
                ))}
            </select>
          </Field>
        </form>
      </Modal>

      <PaymentForm
        open={payOpen}
        initialStudentId={Number(id)}
        onClose={() => setPayOpen(false)}
        onSaved={() => {
          setPayOpen(false);
          reloadAll();
        }}
      />
    </>
  );
}
