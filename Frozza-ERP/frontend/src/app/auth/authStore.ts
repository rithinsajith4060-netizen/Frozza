import { create } from 'zustand'
import { persist } from 'zustand/middleware'

type AuthState = {
  token: string | null
  tenantId: string | null
  companyId: string | null
  email: string | null
  setSession: (payload: { token: string; tenantId: string; companyId: string; email: string }) => void
  clear: () => void
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set) => ({
      token: null,
      tenantId: null,
      companyId: null,
      email: null,
      setSession: (payload) => set(payload),
      clear: () => set({ token: null, tenantId: null, companyId: null, email: null }),
    }),
    { name: 'frozza-auth' },
  ),
)
