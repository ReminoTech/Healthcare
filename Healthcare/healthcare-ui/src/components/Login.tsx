import React, { useState } from "react";
import { AuthApi } from "../apiClient";
import type { LoginDto } from "../apiClient";
import { useAuth } from "../AuthContext";

export default function Login() {
  const { login } = useAuth();
  const [username, setUsername] = useState("clerk1");
  const [role, setRole] = useState<LoginDto["role"]>("Clerk");
  const [error, setError] = useState<string | null>(null);

  const submit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    try {
      const { access_token } = await AuthApi.token({ username, role });
      // optional: call /auth/me to show roles
      login(access_token, username, [role]);
    } catch (err: any) {
      setError(err?.response?.data?.error ?? "Login failed");
    }
  };

  return (
    <form onSubmit={submit} style={{ display: "flex", gap: 8, alignItems: "center" }}>
      <input value={username} onChange={e => setUsername(e.target.value)} placeholder="username" />
      <select value={role} onChange={e => setRole(e.target.value as any)}>
        <option>Admin</option>
        <option>Clerk</option>
        <option>Viewer</option>
      </select>
      <button type="submit">Get Token</button>
      {error && <span style={{ color: "crimson" }}>{error}</span>}
    </form>
  );
}
