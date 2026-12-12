import { useState } from "react";
import { Link, useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../auth/AuthContext";
import { homePathFor } from "../components/Layout";
import { ErrorBox, Field } from "../components/ui";
import { useI18n } from "../i18n/I18nContext";
import { errorText } from "../utils/format";
import AuthShell from "./AuthShell";

export default function LoginPage() {
  const { t } = useI18n();
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const [userName, setUserName] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  const submit = async (e) => {
    e.preventDefault();
    setBusy(true);
    setError("");
    try {
      const user = await login(userName.trim(), password);
      const from = location.state?.from?.pathname;
      navigate(from && from !== "/login" ? from : homePathFor(user.role), { replace: true });
    } catch (err) {
      setError(errorText(err, t));
    } finally {
      setBusy(false);
    }
  };

  return (
    <AuthShell>
      <h1>{t("auth.title")}</h1>
      <p className="muted">{t("auth.subtitle")}</p>
      <form onSubmit={submit}>
        <ErrorBox text={error} />
        <Field label={t("auth.userName")}>
          <input value={userName} onChange={(e) => setUserName(e.target.value)} autoComplete="username" required autoFocus />
        </Field>
        <Field label={t("auth.password")}>
          <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} autoComplete="current-password" required />
        </Field>
        <button className="btn btn-primary btn-block" disabled={busy}>
          {busy ? t("common.loading") : t("auth.login")}
        </button>
        <div className="auth-links">
          <Link to="/forgot-password">{t("auth.forgot")}</Link>
        </div>
      </form>
    </AuthShell>
  );
}
