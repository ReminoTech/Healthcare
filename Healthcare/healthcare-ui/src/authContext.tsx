import React, { createContext, useContext, useState } from "react";
import { setAuthToken } from "./apiClient";

type AuthState = { token?: string; roles: string[]; name?: string };
type AuthCtx = AuthState & {
  login: (token: string, name?: string, roles?: string[]) => void;
  logout: () => void;
};

const Ctx = createContext<AuthCtx | null>(null);

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [state, setState] = useState<AuthState>({ token: undefined, roles: [] });

  const login = (token: string, name?: string, roles?: string[]) => {
    setAuthToken(token);
    setState({ token, name, roles: roles ?? [] });
  };
  const logout = () => {
    setAuthToken(undefined);
    setState({ token: undefined, roles: [], name: undefined });
  };

  return <Ctx.Provider value={{ ...state, login, logout }}>{children}</Ctx.Provider>;
};

// eslint-disable-next-line react-refresh/only-export-components
export const useAuth = () => {
  const ctx = useContext(Ctx);
  if (!ctx) throw new Error("AuthProvider missing");
  return ctx;
};
