import { createContext, useContext } from 'react'

export type Auth =
  | { kind: 'loading' }
  | { kind: 'anonymous' }
  | { kind: 'member'; email: string; name: string }
  | { kind: 'admin'; email: string }

interface AuthContextValue {
  auth: Auth
  refresh: () => Promise<void>
}

export const AuthContext = createContext<AuthContextValue>({
  auth: { kind: 'anonymous' },
  refresh: async () => {},
})

export function useAuth() {
  return useContext(AuthContext)
}
