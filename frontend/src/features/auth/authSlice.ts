import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import type { AuthResponse, CurrentUser } from "../../types";
import { tokenStorage } from "../../api/client";

interface AuthState {
  userId: string | null;
  email: string | null;
  fullName: string | null;
  organizationId: string | null;
  organizationName: string | null;
  roles: string[];
  isAuthenticated: boolean;
}

const initialState: AuthState = {
  userId: null,
  email: null,
  fullName: null,
  organizationId: null,
  organizationName: null,
  roles: [],
  isAuthenticated: Boolean(tokenStorage.getAccessToken()),
};

const authSlice = createSlice({
  name: "auth",
  initialState,
  reducers: {
    setAuthFromLogin: (state, action: PayloadAction<AuthResponse>) => {
      const payload = action.payload;
      tokenStorage.setTokens(payload.accessToken, payload.refreshToken);
      state.userId = payload.userId;
      state.email = payload.email;
      state.fullName = payload.fullName;
      state.organizationId = payload.organizationId;
      state.roles = payload.roles;
      state.isAuthenticated = true;
    },
    setCurrentUser: (state, action: PayloadAction<CurrentUser>) => {
      const user = action.payload;
      state.userId = user.userId;
      state.email = user.email;
      state.fullName = user.fullName;
      state.organizationId = user.organizationId;
      state.organizationName = user.organizationName;
      state.roles = user.roles;
      state.isAuthenticated = true;
    },
    logout: (state) => {
      tokenStorage.clear();
      state.userId = null;
      state.email = null;
      state.fullName = null;
      state.organizationId = null;
      state.organizationName = null;
      state.roles = [];
      state.isAuthenticated = false;
    },
  },
});

export const { setAuthFromLogin, setCurrentUser, logout } = authSlice.actions;
export default authSlice.reducer;
