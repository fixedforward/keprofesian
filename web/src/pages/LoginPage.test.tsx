import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { describe, expect, it, vi } from 'vitest'
import { AuthContext } from '../auth/useAuth'
import type { Auth } from '../auth/useAuth'
import { json, noContent, stubFetch } from '../test/fetchMock'
import { LoginPage } from './LoginPage'

function renderPage(
  requestCode: () => Response = () => noContent(),
  login: () => Response = () => noContent(),
  auth: Auth = { kind: 'anonymous' },
) {
  const fetchMock = stubFetch({
    'POST /api/members/login/code': requestCode,
    'POST /api/members/login': login,
  })
  const refresh = vi.fn(async () => {})
  render(
    <AuthContext.Provider value={{ auth, refresh }}>
      <MemoryRouter initialEntries={['/masuk']}>
        <Routes>
          <Route path="/masuk" element={<LoginPage />} />
          <Route path="/profil-saya" element={<p>Profile page</p>} />
        </Routes>
      </MemoryRouter>
    </AuthContext.Provider>,
  )
  return { fetchMock, refresh, user: userEvent.setup() }
}

function bodyOf(fetchMock: ReturnType<typeof stubFetch>, url: string) {
  const call = fetchMock.mock.calls.find(([calledUrl]) => calledUrl === url)
  return JSON.parse(call![1]!.body as string)
}

describe('LoginPage', () => {
  it('sends a code for the email or phone and then logs in with it', async () => {
    const { fetchMock, refresh, user } = renderPage()

    await user.type(screen.getByLabelText(/^Email atau telepon/), ' 0812 1111 2222 ')
    await user.click(screen.getByRole('button', { name: 'Kirim kode' }))
    await user.type(await screen.findByLabelText(/^Kode dari email/), '123456')
    await user.click(screen.getByRole('button', { name: 'Konfirmasi' }))

    expect(await screen.findByText('Profile page')).toBeInTheDocument()
    expect(refresh).toHaveBeenCalled()
    expect(bodyOf(fetchMock, '/api/members/login/code')).toEqual({ identifier: '0812 1111 2222', language: 'id' })
    expect(bodyOf(fetchMock, '/api/members/login')).toEqual({ identifier: '0812 1111 2222', code: '123456' })
  })

  it('links to sign-up when no profile is found', async () => {
    const { user } = renderPage(() => json({ status: 404, code: 'member_not_found' }, 404))

    await user.type(screen.getByLabelText(/^Email atau telepon/), 'nobody@example.test')
    await user.click(screen.getByRole('button', { name: 'Kirim kode' }))

    await waitFor(() => expect(screen.getByRole('alert')).toHaveTextContent('Belum ada profil dengan email atau nomor ini.'))
    expect(screen.getByRole('link', { name: 'Daftar dulu' })).toHaveAttribute('href', '/daftar')
  })

  it('asks for the phone number when the email is shared', async () => {
    const { user } = renderPage(() => json({ status: 422, code: 'email_shared' }, 422))

    await user.type(screen.getByLabelText(/^Email atau telepon/), 'family@example.test')
    await user.click(screen.getByRole('button', { name: 'Kirim kode' }))

    await waitFor(() => expect(screen.getByRole('alert')).toHaveTextContent('Masuk dengan nomor telepon Anda.'))
  })

  it('shows an error after a wrong code', async () => {
    const { user } = renderPage(undefined, () => json({ status: 400, code: 'invalid_code' }, 400))
    await user.type(screen.getByLabelText(/^Email atau telepon/), 'budi@example.test')
    await user.click(screen.getByRole('button', { name: 'Kirim kode' }))

    await user.type(await screen.findByLabelText(/^Kode dari email/), '000000')
    await user.click(screen.getByRole('button', { name: 'Konfirmasi' }))

    await waitFor(() => expect(screen.getByRole('alert')).toHaveTextContent('Kode salah.'))
  })

  it('sends a logged-in member straight to their profile', async () => {
    renderPage(undefined, undefined, { kind: 'member', email: 'budi@example.test', name: 'Budi' })

    expect(await screen.findByText('Profile page')).toBeInTheDocument()
  })
})
