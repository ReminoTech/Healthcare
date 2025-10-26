import axios from "axios";

const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE,
});

// Inject token if we have one
export function setAuthToken(token?: string) {
  if (token) {
    api.defaults.headers.common["Authorization"] = `Bearer ${token}`;
  } else {
    delete api.defaults.headers.common["Authorization"];
  }
}

// DTOs
// src/apiClient.ts
export type LoginDto = {
  username: string;
  role: "Admin" | "Clerk" | "Viewer";
};

export type AppointmentDto = {
  id?: number;
  doctorId: number;
  start: string;            // ISO string
  durationMinutes: number;
  patientName: string;
};

export const AuthApi = {
  async token(body: LoginDto) {
    const r = await api.post<{ access_token: string }>("/auth/token", body);
    return r.data;
  },
  async me() {
    const r = await api.get<{ name: string; roles: string[] }>("/auth/me");
    return r.data;
  }
};

export const DoctorApi = {
  async daySchedule(doctorId: number, dateISO: string) {
    const r = await api.get(`/api/doctors/${doctorId}/schedule`, {
      params: { date: dateISO.substring(0, 10) },
    });
    return r.data as {
      doctor: string;
      date: string;
      appointments: { id: number; start: string; end: string; patientName: string }[];
    };
  }
};

export const AppointmentApi = {
  async create(dto: AppointmentDto) {
    const r = await api.post("/api/appointments", dto);
    return r.data;
  }
};
