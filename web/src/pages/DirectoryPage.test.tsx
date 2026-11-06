import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it } from 'vitest'
import type { ProfileCard } from '../api'
import { json, stubFetch } from '../test/fetchMock'
import { DirectoryPage } from './DirectoryPage'

const budi: ProfileCard = {
  id: 1,
  name: 'Budi Santoso',
  company: 'Sekolah Harapan',
  businessField: 'Pendidikan',
  jobTitle: 'Guru',
  address: 'Jl. Contoh 1, Jakarta',
  phone: '+6281200000001',
  email: 'budi@example.test',
  hobby: 'Membaca',
  certification: null,
  links: [{ label: 'Instagram', url: 'https://instagram.com/budi.test' }],
}

const sari: ProfileCard = {
  id: 2,
  name: 'Sari Wulandari',
  company: null,
  businessField: 'Kuliner',
  jobTitle: 'Pemilik katering',
  address: null,
  phone: '+6281200000002',
  email: null,
  hobby: null,
  certification: null,
  links: [],
}

const categories = ['Kuliner', 'Pendidikan']

describe('DirectoryPage', () => {
  it('shows one card per profile', async () => {
    stubFetch({
      'GET /api/categories': () => json(categories),
      'GET /api/profiles': () => json([budi, sari]),
    })

    render(<DirectoryPage />)

    expect(await screen.findAllByRole('article')).toHaveLength(2)
    expect(screen.getByText('Budi Santoso')).toBeInTheDocument()
    expect(screen.getByText('BS')).toBeInTheDocument()
    expect(screen.getByText('Hobby: Membaca')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Instagram' })).toHaveAttribute('href', 'https://instagram.com/budi.test')
    expect(screen.getByText('Sari Wulandari')).toBeInTheDocument()
  })

  it('searches by the typed text', async () => {
    const fetchMock = stubFetch({
      'GET /api/categories': () => json(categories),
      'GET /api/profiles': () => json([budi, sari]),
      'GET /api/profiles?q=guru': () => json([budi]),
    })
    const user = userEvent.setup()
    render(<DirectoryPage />)
    await screen.findAllByRole('article')

    await user.type(screen.getByPlaceholderText('Cari nama, pekerjaan, alamat...'), 'guru')

    await waitFor(() => expect(fetchMock).toHaveBeenCalledWith('/api/profiles?q=guru', expect.anything()))
    await waitFor(() => expect(screen.getAllByRole('article')).toHaveLength(1))
  })

  it('filters by the chosen category', async () => {
    const fetchMock = stubFetch({
      'GET /api/categories': () => json(categories),
      'GET /api/profiles': () => json([budi, sari]),
      'GET /api/profiles?category=Pendidikan': () => json([budi]),
    })
    const user = userEvent.setup()
    render(<DirectoryPage />)
    await screen.findByRole('option', { name: 'Pendidikan' })

    await user.selectOptions(screen.getByRole('combobox', { name: 'Kategori' }), 'Pendidikan')

    await waitFor(() => expect(fetchMock).toHaveBeenCalledWith('/api/profiles?category=Pendidikan', expect.anything()))
    await waitFor(() => expect(screen.getAllByRole('article')).toHaveLength(1))
  })

  it('shows a message when there are no profiles', async () => {
    stubFetch({
      'GET /api/categories': () => json(categories),
      'GET /api/profiles': () => json([]),
    })

    render(<DirectoryPage />)

    expect(await screen.findByText('Belum ada profil.')).toBeInTheDocument()
  })
})
