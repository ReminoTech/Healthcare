import React from "react";
import Login from "./components/Login";
import DaySchedule from "./components/DaySchedule";
import CreateAppointment from "./components/CreateAppointment";
import { useAuth } from "./AuthContext";

export default function App() {
  const { token, roles, name, logout } = useAuth();
  const canWrite = roles.includes("Admin") || roles.includes("Clerk");

  return (
    <div style={{ fontFamily: "system-ui", padding: 16, display: "grid", gap: 16 }}>
      <h2>Healthcare Appointments — Frontend</h2>

      <div style={{ display: "flex", gap: 12, alignItems: "center" }}>
        <Login />
        {token && (
          <>
            <span>Signed in as <b>{name}</b> [{roles.join(", ") || "no roles"}]</span>
            <button onClick={logout}>Logout</button>
          </>
        )}
      </div>

      <div style={{ display: "grid", gap: 16, gridTemplateColumns: "1fr 1fr" }}>
        <div>
          <DaySchedule doctorId={1} />
        </div>
        <div>
          {canWrite ? (
            <CreateAppointment doctorId={1} />
          ) : (
            <div style={{ padding: 12, border: "1px solid #ddd" }}>
              <h3>Create Appointment</h3>
              <p>Sign in as <b>Clerk</b> or <b>Admin</b> to create.</p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
