import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import type { MyProfile } from '../api'
import { AuthContext } from '../auth/useAuth'
import { json, noContent, stubFetch } from '../test/fetchMock'
import { MyProfilePage } from './MyProfilePage'

const profile: MyProfile = {
  name: 'Budi Santoso',
  phone: '+6281200000001',
  email: 'budi@example.test',
  company: 'PT Fake',
  businessField: 'Pendidikan',
  jobTitle: null,
  address: null,
  certification: null,
  hobby: null,
  links: [],
}

function renderPage(routes: Record<string, () => Response> = {}) {
  const fetchMock = stubFetch({
    'GET /api/categories': () => json(['Kuliner', 'Pendidikan']),
    'GET /api/me/profile': () => json(profile),
    ...routes,
  })
  const refresh = vi.fn(async () => {})
  render(
    <AuthContext.Provider value={{ auth: { kind: 'member', email: profile.email, name: profile.name }, refresh }}>
      <MemoryRouter initialEntries={['/profil-saya']}>
        <Routes>
          <Route path="/profil-saya" element={<MyProfilePage />} />
          <Route path="/" element={<p>Directory page</p>} />
        </Routes>
      </MemoryRouter>
    </AuthContext.Provider>,
  )
  return { fetchMock, refresh, user: userEvent.setup() }
}

describe('MyProfilePage', () => {
  afterEach(() => vi.restoreAllMocks())

  it('shows name and phone as fixed text and the other fields as inputs', async () => {
    renderPage()

    expect(await screen.findByText('Budi Santoso')).toBeInTheDocument()
    expect(screen.getByText('+6281200000001')).toBeInTheDocument()
    expect(screen.queryByLabelText(/^Nama/)).not.toBeInTheDocument()
    expect(screen.getByLabelText(/^Perusahaan/)).toHaveValue('PT Fake')
  })

  it('saves the changed fields', async () => {
    const { fetchMock, user } = renderPage({
      'PUT /api/me/profile': () => json({ ...profile, company: 'PT Baru' }),
    })
    const company = await screen.findByLabelText(/^Perusahaan/)

    await user.clear(company)
    await user.type(company, 'PT Baru')
    await user.click(screen.getByRole('button', { name: 'Simpan' }))

    expect(await screen.findByText('Perubahan disimpan.')).toBeInTheDocument()
    const putCall = fetchMock.mock.calls.find(([, init]) => init?.method === 'PUT')
    expect(JSON.parse(putCall![1]!.body as string)).toEqual({ company: 'PT Baru', businessField: 'Pendidikan', links: [] })
  })

  it('changes the email after the code sent to the new address', async () => {
    const { fetchMock, refresh, user } = renderPage({
      'POST /api/me/email/code': () => noContent(),
      'POST /api/me/email': () => noContent(),
    })

    await user.click(await screen.findByRole('button', { name: 'Ubah email' }))
    await user.type(screen.getByLabelText(/^Email baru/), 'new@example.test')
    await user.click(screen.getByRole('button', { name: 'Kirim kode' }))
    expect(await screen.findByText(/Kami mengirim kode ke new@example.test/)).toBeInTheDocument()
    await user.type(screen.getByLabelText(/^Kode dari email/), '123456')
    await user.click(screen.getByRole('button', { name: 'Konfirmasi' }))

    expect(await screen.findByText('Email sudah diubah.')).toBeInTheDocument()
    expect(refresh).toHaveBeenCalled()
    const codeCall = fetchMock.mock.calls.find(([url]) => url === '/api/me/email/code')
    expect(JSON.parse(codeCall![1]!.body as string)).toEqual({ newEmail: 'new@example.test', language: 'id' })
  })

  it('deletes the profile after confirming and goes to the directory', async () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true)
    const { fetchMock, refresh, user } = renderPage({ 'DELETE /api/me/profile': () => noContent() })

    await user.click(await screen.findByRole('button', { name: 'Hapus profil saya' }))

    expect(await screen.findByText('Directory page')).toBeInTheDocument()
    expect(refresh).toHaveBeenCalled()
    expect(fetchMock.mock.calls.some(([, init]) => init?.method === 'DELETE')).toBe(true)
  })

  it('does not delete when the member cancels', async () => {
    vi.spyOn(window, 'confirm').mockReturnValue(false)
    const { fetchMock, user } = renderPage()

    await user.click(await screen.findByRole('button', { name: 'Hapus profil saya' }))

    expect(fetchMock.mock.calls.some(([, init]) => init?.method === 'DELETE')).toBe(false)
  })
})
