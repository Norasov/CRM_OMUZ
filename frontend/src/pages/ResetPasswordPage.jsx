import { useState } from "react";
import { Link, useNavigate, useSearchParams } from "react-router-dom";
import { ErrorBox, Field } from "../components/ui";
import { authApi } from "../api/endpoints";
import { useToast } from "../components/Toast";
import { useI18n } from "../i18n/I18nContext";
import { errorText } from "../utils/format";
import AuthShell from "./AuthShell";

export default function ResetPasswordPage() {
  const { t } = useI18n();
  const toast = useToast();
  const navigate = useNavigate();
  const [params] = useSearchParams();
  const email = params.get("email") ?? "";
  const token = params.get("token") ?? "";
  const [password, setPassword] = useState("");
  const [repeat, setRepeat] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  const submit = async (e) => {
    e.preventDefault();
    if (password !== repeat) return setError(t("auth.passwordsMismatch"));
    setBusy(true);
    setError("");
    try {
      const res = await authApi.resetPassword({ email, token, newPassword: password });
      toast.success(res.message);
      navigate("/login", { replace: true });
    } catch (err) {
      setError(errorText(err, t));
    } finally {
      setBusy(false);
    }
  };

  return (
    <AuthShell>
      <h1>{t("auth.resetTitle")}</h1>
      <p className="muted">{email}</p>
      {!email || !token ? (
        <div className="stack" style={{ marginTop: 20 }}>
          <ErrorBox text={t("auth.invalidLink")} />
          <Link to="/forgot-password">{t("auth.forgot")}</Link>
        </div>
      ) : (
        <form onSubmit={submit}>
          <ErrorBox text={error} />
          <Field label={t("auth.newPassword")} hint={t("auth.passwordRule")}>
            <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required minLength={6} autoFocus />
          </Field>
          <Field label={t("auth.repeatPassword")}>
            <input type="password" value={repeat} onChange={(e) => setRepeat(e.target.value)} required />
          </Field>
          <button className="btn btn-primary btn-block" disabled={busy}>
            {t("auth.change")}
          </button>
          <div className="auth-links">
            <Link to="/login">{t("auth.backToLogin")}</Link>
          </div>
        </form>
      )}
    </AuthShell>
  );
}
