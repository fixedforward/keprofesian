import { render, screen } from '@testing-library/react'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { describe, expect, it, vi } from 'vitest'
import { RequireRole } from './RequireRole'
import { AuthContext } from './useAuth'
import type { Auth } from './useAuth'

const member: Auth = { kind: 'member', email: 'budi@example.test', name: 'Budi' }
const admin: Auth = { kind: 'admin', email: 'admin@example.test' }

function renderRoute(auth: Auth, role: 'member' | 'admin') {
  render(
    <AuthContext.Provider value={{ auth, refresh: vi.fn(async () => {}) }}>
      <MemoryRouter initialEntries={['/secret']}>
        <Routes>
          <Route
            path="/secret"
            element={
              <RequireRole role={role}>
                <p>Secret page</p>
              </RequireRole>
            }
          />
          <Route path="/masuk" element={<p>Member login</p>} />
          <Route path="/admin" element={<p>Admin login</p>} />
        </Routes>
      </MemoryRouter>
    </AuthContext.Provider>,
  )
}

describe('RequireRole', () => {
  it('waits while the session is loading', () => {
    renderRoute({ kind: 'loading' }, 'member')

    expect(screen.getByText('Memuat...')).toBeInTheDocument()
    expect(screen.queryByText('Member login')).not.toBeInTheDocument()
  })

  it.each([
    [member, 'member'],
    [admin, 'admin'],
  ] as const)('shows the page to the right role (%o)', (auth, role) => {
    renderRoute(auth, role)

    expect(screen.getByText('Secret page')).toBeInTheDocument()
  })

  it.each<Auth>([{ kind: 'anonymous' }, admin])('sends $kind to the member login page', (auth) => {
    renderRoute(auth, 'member')

    expect(screen.getByText('Member login')).toBeInTheDocument()
  })

  it.each<Auth>([{ kind: 'anonymous' }, member])('sends $kind to the admin login page', (auth) => {
    renderRoute(auth, 'admin')

    expect(screen.getByText('Admin login')).toBeInTheDocument()
  })
})
