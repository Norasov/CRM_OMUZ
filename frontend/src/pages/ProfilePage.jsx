import { useState } from "react";
import { ROLES, useAuth } from "../auth/AuthContext";
import { authApi } from "../api/endpoints";
import { Badge, ErrorBox, Field, PageHeader } from "../components/ui";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { errorText, formatDate } from "../utils/format";

export default function ProfilePage() {
  const { t } = useI18n();
  const { user } = useAuth();
  const toast = useToast();
  const [form, setForm] = useState({ currentPassword: "", newPassword: "", repeat: "" });
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  const set = (name) => (e) => setForm((f) => ({ ...f, [name]: e.target.value }));

  const submit = async (e) => {
    e.preventDefault();
    if (form.newPassword !== form.repeat) return setError(t("auth.passwordsMismatch"));
    setBusy(true);
    setError("");
    try {
      const res = await authApi.changePassword({ currentPassword: form.currentPassword, newPassword: form.newPassword });
      toast.success(res.message || t("common.saved"));
      setForm({ currentPassword: "", newPassword: "", repeat: "" });
    } catch (err) {
      setError(errorText(err, t));
    } finally {
      setBusy(false);
    }
  };

  return (
    <>
      <PageHeader title={t("auth.myProfile")} />
      {user?.role === ROLES.Student && <div className="alert alert-info" style={{ marginBottom: 16 }}>{t("auth.studentWelcome")}</div>}
      <div className="grid grid-2">
        <div className="card">
          <div className="card-header">
            <h2>{user?.fullName}</h2>
            <Badge value={user?.role} label={t(`roles.${user?.role}`)} />
          </div>
          <div className="card-body">
            <dl className="kv">
              <dt>{t("users.userName")}</dt>
              <dd>{user?.userName}</dd>
              <dt>{t("common.email")}</dt>
              <dd>{user?.email}</dd>
              <dt>{t("common.phone")}</dt>
              <dd>{user?.phoneNumber || "—"}</dd>
              <dt>{t("common.createdAt")}</dt>
              <dd>{formatDate(user?.createdAt)}</dd>
            </dl>
          </div>
        </div>
        <div className="card">
          <div className="card-header">
            <h2>{t("auth.changePassword")}</h2>
          </div>
          <form className="card-body stack" onSubmit={submit}>
            <ErrorBox text={error} />
            <Field label={t("auth.currentPassword")}>
              <input type="password" value={form.currentPassword} onChange={set("currentPassword")} required />
            </Field>
            <Field label={t("auth.newPassword")} hint={t("auth.passwordRule")}>
              <input type="password" value={form.newPassword} onChange={set("newPassword")} required minLength={6} />
            </Field>
            <Field label={t("auth.repeatPassword")}>
              <input type="password" value={form.repeat} onChange={set("repeat")} required />
            </Field>
            <div>
              <button className="btn btn-primary" disabled={busy}>
                {t("auth.change")}
              </button>
            </div>
          </form>
        </div>
      </div>
    </>
  );
}
