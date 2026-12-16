import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { AuthContext } from './auth/useAuth'
import type { Auth } from './auth/useAuth'
import { LanguageProvider, languageStorageKey } from './i18n/LanguageProvider'
import { Layout } from './Layout'
import { noContent, stubFetch } from './test/fetchMock'

function renderLayout(auth: Auth = { kind: 'anonymous' }, refresh = vi.fn(async () => {})) {
  render(
    <LanguageProvider>
      <AuthContext.Provider value={{ auth, refresh }}>
        <MemoryRouter>
          <Layout />
        </MemoryRouter>
      </AuthContext.Provider>
    </LanguageProvider>,
  )
  return userEvent.setup()
}

const member: Auth = { kind: 'member', email: 'budi@example.test', name: 'Budi Santoso' }

describe('Layout', () => {
  afterEach(() => localStorage.clear())

  it('shows Indonesian by default', () => {
    renderLayout()

    expect(screen.getByRole('link', { name: 'Registrasi' })).toBeInTheDocument()
    expect(document.documentElement.lang).toBe('id')
  })

  it('has a guide button that opens the guide page', () => {
    renderLayout()

    expect(screen.getByRole('link', { name: 'Panduan' })).toHaveAttribute('href', '/panduan')
  })

  it('switches to the chosen language and remembers it', async () => {
    const user = renderLayout()

    await user.selectOptions(screen.getByLabelText('Bahasa'), 'en')

    expect(screen.getByRole('link', { name: 'Sign up' })).toBeInTheDocument()
    expect(document.documentElement.lang).toBe('en')
    expect(localStorage.getItem(languageStorageKey)).toBe('en')
  })

  it('starts in the saved language', () => {
    localStorage.setItem(languageStorageKey, 'en')

    renderLayout()

    expect(screen.getByRole('link', { name: 'Sign up' })).toBeInTheDocument()
  })

  it('shows Masuk to a visitor who is not logged in', () => {
    renderLayout()

    expect(screen.getByRole('link', { name: 'Masuk' })).toHaveAttribute('href', '/masuk')
    expect(screen.queryByRole('link', { name: 'Profil saya' })).not.toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Keluar' })).not.toBeInTheDocument()
  })

  it('shows Profil saya and Keluar to a logged-in member', () => {
    renderLayout(member)

    expect(screen.getByRole('link', { name: 'Profil saya' })).toHaveAttribute('href', '/profil-saya')
    expect(screen.getByRole('button', { name: 'Keluar' })).toBeInTheDocument()
    expect(screen.queryByRole('link', { name: 'Masuk' })).not.toBeInTheDocument()
  })

  it('shows the admin guide button only to an admin', () => {
    renderLayout({ kind: 'admin', email: 'admin@example.test' })

    expect(screen.getByRole('link', { name: 'Panduan admin' })).toHaveAttribute('href', '/panduan-admin')
  })

  it.each<Auth>([{ kind: 'anonymous' }, member])('hides the admin guide button from $kind', (auth) => {
    renderLayout(auth)

    expect(screen.queryByRole('link', { name: 'Panduan admin' })).not.toBeInTheDocument()
  })

  it('shows no login links while the session is still loading', () => {
    renderLayout({ kind: 'loading' })

    expect(screen.queryByRole('link', { name: 'Masuk' })).not.toBeInTheDocument()
    expect(screen.queryByRole('link', { name: 'Profil saya' })).not.toBeInTheDocument()
  })

  it('logs out and refreshes the session when Keluar is clicked', async () => {
    const fetchMock = stubFetch({ 'POST /api/me/logout': () => noContent() })
    const refresh = vi.fn(async () => {})
    const user = renderLayout(member, refresh)

    await user.click(screen.getByRole('button', { name: 'Keluar' }))

    expect(fetchMock).toHaveBeenCalledWith('/api/me/logout', expect.objectContaining({ method: 'POST' }))
    expect(refresh).toHaveBeenCalled()
  })

  it('falls back to Indonesian when the saved language is unknown', () => {
    localStorage.setItem(languageStorageKey, 'fr')

    renderLayout()

    expect(screen.getByRole('link', { name: 'Registrasi' })).toBeInTheDocument()
  })
})
