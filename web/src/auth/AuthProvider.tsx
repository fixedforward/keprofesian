import { useCallback, useEffect, useState } from 'react'
import type { ReactNode } from 'react'
import { me } from '../api'
import type { Me } from '../api'
import { AuthContext } from './useAuth'
import type { Auth } from './useAuth'

function toAuth(current: Me | null): Auth {
  if (current === null) return { kind: 'anonymous' }
  if (current.role === 'Admin') return { kind: 'admin', email: current.email }
  return { kind: 'member', email: current.email, name: current.name }
}

function loadAuth(): Promise<Auth> {
  return me().then(toAuth, () => ({ kind: 'anonymous' }))
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [auth, setAuth] = useState<Auth>({ kind: 'loading' })

  const refresh = useCallback(async () => setAuth(await loadAuth()), [])

  useEffect(() => {
    let active = true
    loadAuth().then((loaded) => {
      if (active) setAuth(loaded)
    })
    return () => {
      active = false
    }
  }, [])

  return <AuthContext.Provider value={{ auth, refresh }}>{children}</AuthContext.Provider>
}
