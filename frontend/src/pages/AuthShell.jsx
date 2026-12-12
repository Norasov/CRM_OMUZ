import { LanguageSwitch } from "../components/Layout";
import { useI18n } from "../i18n/I18nContext";
import Icon from "../components/Icon";

export default function AuthShell({ children }) {
  const { lang } = useI18n();
  const points =
    lang === "ru"
      ? ["Лиды и студенты", "Группы и расписание", "Оплаты и должники", "Посещаемость"]
      : ["Лидҳо ва донишҷӯён", "Гурӯҳҳо ва ҷадвал", "Пардохтҳо ва қарздорҳо", "Давомот"];
  return (
    <div className="auth-page">
      <section className="auth-hero">
        <div className="brand">
          <div className="brand-logo">
            <Icon name="students" size={20} />
          </div>
          <div className="brand-name">Education CRM</div>
        </div>
        <div>
          <h2>{lang === "ru" ? "Всё о вашем учебном центре в одном месте" : "Ҳама чиз дар бораи маркази таълимии шумо дар як ҷо"}</h2>
          <ul>
            {points.map((p) => (
              <li key={p}>{p}</li>
            ))}
          </ul>
        </div>
        <p>© {new Date().getFullYear()} Education CRM</p>
      </section>
      <section className="auth-side">
        <LanguageSwitch />
        <div className="auth-card">{children}</div>
      </section>
    </div>
  );
}
