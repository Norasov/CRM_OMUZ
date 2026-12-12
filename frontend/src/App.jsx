import { Navigate, Route, Routes, useLocation } from "react-router-dom";
import { ADMIN_OR_MANAGER, ROLES, STAFF, useAuth } from "./auth/AuthContext";
import Layout, { homePathFor } from "./components/Layout";
import { Spinner } from "./components/ui";
import LoginPage from "./pages/LoginPage";
import ForgotPasswordPage from "./pages/ForgotPasswordPage";
import ResetPasswordPage from "./pages/ResetPasswordPage";
import ProfilePage from "./pages/ProfilePage";
import DashboardPage from "./pages/DashboardPage";
import LeadsPage from "./pages/LeadsPage";
import StudentsPage from "./pages/StudentsPage";
import StudentProfilePage from "./pages/StudentProfilePage";
import CoursesPage from "./pages/CoursesPage";
import MentorsPage from "./pages/MentorsPage";
import GroupsPage from "./pages/GroupsPage";
import GroupDetailsPage from "./pages/GroupDetailsPage";
import SchedulePage from "./pages/SchedulePage";
import AttendancePage from "./pages/AttendancePage";
import PaymentsPage from "./pages/PaymentsPage";
import DebtorsPage from "./pages/DebtorsPage";
import UsersPage from "./pages/UsersPage";
import NotFoundPage from "./pages/NotFoundPage";

function RequireAuth({ children }) {
  const { user, loading } = useAuth();
  const location = useLocation();
  if (loading) return <Spinner />;
  if (!user) return <Navigate to="/login" replace state={{ from: location }} />;
  return children;
}

function RequireRole({ roles, children }) {
  const { user, hasRole } = useAuth();
  if (!hasRole(roles)) return <Navigate to={homePathFor(user?.role)} replace />;
  return children;
}

function PublicOnly({ children }) {
  const { user, loading } = useAuth();
  if (loading) return <Spinner />;
  if (user) return <Navigate to={homePathFor(user.role)} replace />;
  return children;
}

const guard = (roles, element) => <RequireRole roles={roles}>{element}</RequireRole>;

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<PublicOnly><LoginPage /></PublicOnly>} />
      <Route path="/forgot-password" element={<PublicOnly><ForgotPasswordPage /></PublicOnly>} />
      <Route path="/reset-password" element={<ResetPasswordPage />} />

      <Route element={<RequireAuth><Layout /></RequireAuth>}>
        <Route index element={guard(ADMIN_OR_MANAGER, <DashboardPage />)} />
        <Route path="profile" element={<ProfilePage />} />
        <Route path="leads" element={guard(ADMIN_OR_MANAGER, <LeadsPage />)} />
        <Route path="students" element={guard(ADMIN_OR_MANAGER, <StudentsPage />)} />
        <Route path="students/:id" element={guard(ADMIN_OR_MANAGER, <StudentProfilePage />)} />
        <Route path="courses" element={guard(STAFF, <CoursesPage />)} />
        <Route path="mentors" element={guard(ADMIN_OR_MANAGER, <MentorsPage />)} />
        <Route path="groups" element={guard(STAFF, <GroupsPage />)} />
        <Route path="groups/:id" element={guard(STAFF, <GroupDetailsPage />)} />
        <Route path="schedule" element={guard(STAFF, <SchedulePage />)} />
        <Route path="attendance" element={guard(STAFF, <AttendancePage />)} />
        <Route path="payments" element={guard(ADMIN_OR_MANAGER, <PaymentsPage />)} />
        <Route path="debtors" element={guard(ADMIN_OR_MANAGER, <DebtorsPage />)} />
        <Route path="users" element={guard([ROLES.Admin], <UsersPage />)} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  );
}
