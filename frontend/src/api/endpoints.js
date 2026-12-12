import api from "./client";

const clean = (params) =>
  Object.fromEntries(
    Object.entries(params ?? {}).filter(([, v]) => v !== "" && v !== null && v !== undefined)
  );

export const authApi = {
  login: (userName, password) => api.post("/auth/login", { userName, password }),
  me: () => api.get("/auth/me"),
  register: (dto) => api.post("/auth/register", dto),
  changePassword: (dto) => api.post("/auth/change-password", dto),
  forgotPassword: (email) => api.post("/auth/forgot-password", { email }),
  resetPassword: (dto) => api.post("/auth/reset-password", dto),
};

export const usersApi = {
  list: (params) => api.get("/users", { params: clean(params) }),
  get: (id) => api.get(`/users/${id}`),
  setActive: (id, isActive) => api.patch(`/users/${id}/active`, { isActive }),
  roles: () => api.get("/users/roles"),
};

export const leadsApi = {
  list: (params) => api.get("/leads", { params: clean(params) }),
  get: (id) => api.get(`/leads/${id}`),
  create: (dto) => api.post("/leads", dto),
  update: (id, dto) => api.put(`/leads/${id}`, dto),
  setStatus: (id, status) => api.patch(`/leads/${id}/status`, { status }),
  convert: (id) => api.post(`/leads/${id}/convert`),
  remove: (id) => api.delete(`/leads/${id}`),
};

export const studentsApi = {
  list: (params) => api.get("/students", { params: clean(params) }),
  get: (id) => api.get(`/students/${id}`),
  profile: (id) => api.get(`/students/${id}/profile`),
  create: (dto) => api.post("/students", dto),
  update: (id, dto) => api.put(`/students/${id}`, dto),
  remove: (id) => api.delete(`/students/${id}`),
  activate: (id) => api.patch(`/students/${id}/activate`),
};

export const coursesApi = {
  list: (params) => api.get("/courses", { params: clean(params) }),
  get: (id) => api.get(`/courses/${id}`),
  create: (dto) => api.post("/courses", dto),
  update: (id, dto) => api.put(`/courses/${id}`, dto),
  setActive: (id, isActive) => api.patch(`/courses/${id}/active`, { isActive }),
  remove: (id) => api.delete(`/courses/${id}`),
};

export const mentorsApi = {
  list: (params) => api.get("/mentors", { params: clean(params) }),
  get: (id) => api.get(`/mentors/${id}`),
  byCourse: (courseId) => api.get(`/mentors/course/${courseId}`),
  statistics: (id) => api.get(`/mentors/${id}/statistics`),
  create: (dto) => api.post("/mentors", dto),
  update: (id, dto) => api.put(`/mentors/${id}`, dto),
  remove: (id) => api.delete(`/mentors/${id}`),
};

export const groupsApi = {
  list: (status) => api.get("/groups", { params: clean({ status }) }),
  get: (id) => api.get(`/groups/${id}`),
  byCourse: (courseId) => api.get(`/groups/course/${courseId}`),
  byMentor: (mentorId) => api.get(`/groups/mentor/${mentorId}`),
  schedule: () => api.get("/groups/schedule"),
  create: (dto) => api.post("/groups", dto),
  update: (id, dto) => api.put(`/groups/${id}`, dto),
  setStatus: (id, status) => api.patch(`/groups/${id}/status`, { status }),
  remove: (id) => api.delete(`/groups/${id}`),
};

export const studentGroupsApi = {
  byGroup: (groupId) => api.get(`/studentgroups/group/${groupId}`),
  byStudent: (studentId) => api.get(`/studentgroups/student/${studentId}`),
  add: (studentId, groupId) => api.post("/studentgroups", { studentId, groupId }),
  remove: (id) => api.delete(`/studentgroups/${id}`),
};

export const paymentsApi = {
  list: (params) => api.get("/payments", { params: clean(params) }),
  get: (id) => api.get(`/payments/${id}`),
  create: (dto) => api.post("/payments", dto),
  remove: (id) => api.delete(`/payments/${id}`),
  byStudent: (studentId, params) => api.get(`/payments/student/${studentId}`, { params: clean(params) }),
  debtors: (month) => api.get("/payments/debtors", { params: { month } }),
  income: (year) => api.get("/payments/income", { params: { year } }),
};

export const attendanceApi = {
  mark: (dto) => api.post("/attendance", dto),
  byGroup: (groupId, date) => api.get(`/attendance/group/${groupId}`, { params: clean({ date }) }),
  byStudent: (studentId) => api.get(`/attendance/student/${studentId}`),
  percent: (studentId) => api.get(`/attendance/student/${studentId}/percent`),
  update: (id, status) => api.put(`/attendance/${id}`, { status }),
};

export const dashboardApi = {
  summary: () => api.get("/dashboard"),
};
