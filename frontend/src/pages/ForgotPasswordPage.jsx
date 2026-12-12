import { useState } from "react";
import { Link } from "react-router-dom";
import { ErrorBox, Field } from "../components/ui";
import { authApi } from "../api/endpoints";
import { useI18n } from "../i18n/I18nContext";
import { errorText } from "../utils/format";
import AuthShell from "./AuthShell";

export default function ForgotPasswordPage() {
  const { t } = useI18n();
  const [email, setEmail] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [done, setDone] = useState("");

  const submit = async (e) => {
    e.preventDefault();
    setBusy(true);
    setError("");
    try {
      const res = await authApi.forgotPassword(email.trim());
      setDone(res.message);
    } catch (err) {
      setError(errorText(err, t));
    } finally {
      setBusy(false);
    }
  };

  return (
    <AuthShell>
      <h1>{t("auth.forgotTitle")}</h1>
      <p className="muted">{t("auth.forgotText")}</p>
      <form onSubmit={submit}>
        <ErrorBox text={error} />
        {done && <div className="alert alert-success">{done}</div>}
        <Field label={t("common.email")}>
          <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required autoFocus />
        </Field>
        <button className="btn btn-primary btn-block" disabled={busy}>
          {t("auth.send")}
        </button>
        <div className="auth-links">
          <Link to="/login">{t("auth.backToLogin")}</Link>
        </div>
      </form>
    </AuthShell>
  );
}
