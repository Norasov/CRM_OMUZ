import { Link } from "react-router-dom";
import { useI18n } from "../i18n/I18nContext";

export default function NotFoundPage() {
  const { t } = useI18n();
  return (
    <div className="state" style={{ flexDirection: "column" }}>
      <h1>404</h1>
      <Link to="/">{t("common.back")}</Link>
    </div>
  );
}
