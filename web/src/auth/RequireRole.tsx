import type { ReactNode } from 'react'
import { Navigate } from 'react-router-dom'
import { useTexts } from '../i18n/useLanguage'
import { useAuth } from './useAuth'

const loginPath = { member: '/masuk', admin: '/admin' } as const

export function RequireRole({ role, children }: { role: 'member' | 'admin'; children: ReactNode }) {
  const { auth } = useAuth()
  const texts = useTexts()

  if (auth.kind === 'loading') return <p className="muted">{texts.admin.loading}</p>
  if (auth.kind !== role) return <Navigate to={loginPath[role]} replace />
  return children
}
