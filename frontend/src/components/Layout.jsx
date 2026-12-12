import { useState } from "react";
import { NavLink, Outlet, useNavigate } from "react-router-dom";
import { ADMIN_OR_MANAGER, ROLES, STAFF, useAuth } from "../auth/AuthContext";
import { useI18n } from "../i18n/I18nContext";
import Icon from "./Icon";

export const MENU = [
  { section: "sectionMain", items: [{ to: "/", key: "dashboard", icon: "dashboard", roles: ADMIN_OR_MANAGER }] },
  {
    section: "sectionStudy",
    items: [
      { to: "/leads", key: "leads", icon: "leads", roles: ADMIN_OR_MANAGER },
      { to: "/students", key: "students", icon: "students", roles: ADMIN_OR_MANAGER },
      { to: "/courses", key: "courses", icon: "courses", roles: STAFF },
      { to: "/mentors", key: "mentors", icon: "mentors", roles: ADMIN_OR_MANAGER },
      { to: "/groups", key: "groups", icon: "groups", roles: STAFF },
      { to: "/schedule", key: "schedule", icon: "schedule", roles: STAFF },
      { to: "/attendance", key: "attendance", icon: "attendance", roles: STAFF },
    ],
  },
  {
    section: "sectionFinance",
    items: [
      { to: "/payments", key: "payments", icon: "payments", roles: ADMIN_OR_MANAGER },
      { to: "/debtors", key: "debtors", icon: "debtors", roles: ADMIN_OR_MANAGER },
    ],
  },
  { section: "sectionAdmin", items: [{ to: "/users", key: "users", icon: "users", roles: [ROLES.Admin] }] },
];

export function homePathFor(role) {
  if (role === ROLES.Admin || role === ROLES.Manager) return "/";
  if (role === ROLES.Mentor) return "/groups";
  return "/profile";
}

export function LanguageSwitch() {
  const { lang, setLang } = useI18n();
  return (
    <div className="lang-switch" role="group" aria-label="language">
      {["tg", "ru"].map((code) => (
        <button key={code} className={lang === code ? "active" : ""} onClick={() => setLang(code)}>
          {code === "tg" ? "ТҶ" : "РУ"}
        </button>
      ))}
    </div>
  );
}

export default function Layout() {
  const { user, logout, hasRole } = useAuth();
  const { t } = useI18n();
  const navigate = useNavigate();
  const [open, setOpen] = useState(false);

  const doLogout = () => {
    logout();
    navigate("/login", { replace: true });
  };

  const initials = (user?.fullName || user?.userName || "?")
    .split(" ")
    .map((p) => p[0])
    .slice(0, 2)
    .join("")
    .toUpperCase();

  return (
    <div className={`shell ${open ? "nav-open" : ""}`}>
      <aside className="sidebar">
        <div className="brand">
          <div className="brand-logo">
            <Icon name="students" size={20} />
          </div>
          <div>
            <div className="brand-name">{t("app.name")}</div>
            <div className="brand-tag">{t("app.tagline")}</div>
          </div>
        </div>
        <nav className="nav">
          {MENU.map((block) => {
            const items = block.items.filter((i) => hasRole(i.roles));
            if (!items.length) return null;
            return (
              <div key={block.section} className="nav-section">
                <div className="nav-section-title">{t(`nav.${block.section}`)}</div>
                {items.map((item) => (
                  <NavLink key={item.to} to={item.to} end={item.to === "/"} className="nav-link" onClick={() => setOpen(false)}>
                    <Icon name={item.icon} />
                    <span>{t(`nav.${item.key}`)}</span>
                  </NavLink>
                ))}
              </div>
            );
          })}
        </nav>
        <button className="nav-link nav-logout" onClick={doLogout}>
          <Icon name="logout" />
          <span>{t("nav.logout")}</span>
        </button>
      </aside>
      <div className="sidebar-backdrop" onClick={() => setOpen(false)} />

      <div className="main">
        <header className="topbar">
          <button className="icon-btn menu-btn" onClick={() => setOpen((v) => !v)} aria-label="menu">
            <Icon name="menu" />
          </button>
          <div className="topbar-spacer" />
          <LanguageSwitch />
          <NavLink to="/profile" className="user-chip">
            <span className="avatar">{initials}</span>
            <span className="user-chip-text">
              <strong>{user?.fullName}</strong>
              <small>{t(`roles.${user?.role}`)}</small>
            </span>
          </NavLink>
        </header>
        <main className="content">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
