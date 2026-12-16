import { render, screen, waitFor, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import type { AdminProfile } from '../api'
import { json, noContent, stubFetch } from '../test/fetchMock'
import { AdminPage } from './AdminPage'

const profiles: AdminProfile[] = [
  { id: 7, name: 'Budi Santoso', phone: '+6281200000001', businessField: 'Pendidikan', status: 'Active' },
  { id: 8, name: 'Sari Wulandari', phone: '+6281200000002', businessField: 'Kuliner', status: 'Removed' },
]

describe('AdminPage', () => {
  it('shows the login form when /api/admin/me returns 401', async () => {
    stubFetch({
      'GET /api/admin/me': () => json({ status: 401 }, 401),
    })

    render(<AdminPage />)

    expect(await screen.findByLabelText('Email')).toBeInTheDocument()
    expect(screen.getByLabelText('Password')).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Login' })).toBeInTheDocument()
  })

  it('shows the import summary and the row errors after an upload', async () => {
    const fetchMock = stubFetch({
      'GET /api/admin/me': () => json({ email: 'admin@test.local' }),
      'GET /api/admin/profiles': () => json(profiles),
      'POST /api/admin/master-list': () =>
        json({ added: 2, updated: 1, deactivated: 1, errors: [{ row: 5, reason: 'invalid_phone' }] }),
    })
    const user = userEvent.setup()
    render(<AdminPage />)
    const file = new File(['fake'], 'master.xlsx')

    await user.upload(await screen.findByLabelText(/File master list/), file)
    await user.click(screen.getByRole('button', { name: 'Upload' }))

    expect(await screen.findByText('2 ditambah, 1 diubah, 1 tidak ada lagi di file')).toBeInTheDocument()
    expect(screen.getByText('Baris 5: nomor telepon tidak valid')).toBeInTheDocument()
    const uploadCall = fetchMock.mock.calls.find(([url]) => url === '/api/admin/master-list')
    expect((uploadCall![1]!.body as FormData).get('file')).toBe(file)
  })

  it('logs in as the dev admin with one click', async () => {
    let loggedIn = false
    stubFetch({
      'GET /api/admin/me': () => (loggedIn ? json({ email: 'admin@local.test' }) : json({ status: 401 }, 401)),
      'POST /api/admin/dev-login': () => {
        loggedIn = true
        return noContent()
      },
      'GET /api/admin/profiles': () => json(profiles),
    })
    const user = userEvent.setup()
    render(<AdminPage />)

    await user.click(await screen.findByRole('button', { name: 'Login sebagai admin dev' }))

    expect(await screen.findByText('Masuk sebagai admin@local.test')).toBeInTheDocument()
  })

  it('links to the sample master list download', async () => {
    stubFetch({
      'GET /api/admin/me': () => json({ email: 'admin@test.local' }),
      'GET /api/admin/profiles': () => json(profiles),
    })

    render(<AdminPage />)

    const link = await screen.findByRole('link', { name: 'Download contoh (.xlsx)' })
    expect(link).toHaveAttribute('href', '/api/admin/master-list/sample')
    expect(link).toHaveAttribute('download')
  })

  it('removes a profile after the admin confirms', async () => {
    let current = profiles
    const fetchMock = stubFetch({
      'GET /api/admin/me': () => json({ email: 'admin@test.local' }),
      'GET /api/admin/profiles': () => json(current),
      'DELETE /api/admin/profiles/7': () => {
        current = [{ ...profiles[0], status: 'Removed' }, profiles[1]]
        return noContent()
      },
    })
    vi.spyOn(window, 'confirm').mockReturnValue(true)
    const user = userEvent.setup()
    render(<AdminPage />)
    const row = (await screen.findByText('Budi Santoso')).closest('tr')!

    await user.click(within(row).getByRole('button', { name: 'Hapus' }))

    await waitFor(() =>
      expect(fetchMock).toHaveBeenCalledWith('/api/admin/profiles/7', expect.objectContaining({ method: 'DELETE' })),
    )
    await waitFor(() => expect(screen.getAllByText('Dihapus')).toHaveLength(2))
    expect(screen.queryByRole('button', { name: 'Hapus' })).not.toBeInTheDocument()
  })
})
