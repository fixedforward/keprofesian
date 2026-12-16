import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { describe, expect, it } from 'vitest'
import { json, stubFetch } from '../test/fetchMock'
import { RegisterPage } from './RegisterPage'

const categories = ['Kuliner', 'Pendidikan']

function renderPage(registration: () => Response = () => json({ id: 1 }, 201)) {
  const fetchMock = stubFetch({
    'GET /api/categories': () => json(categories),
    'POST /api/registrations': registration,
  })
  render(
    <MemoryRouter>
      <RegisterPage />
    </MemoryRouter>,
  )
  return { fetchMock, user: userEvent.setup() }
}

async function fillRequiredFields(user: ReturnType<typeof userEvent.setup>) {
  await user.type(screen.getByLabelText(/^Nama/), 'Budi Santoso')
  await user.type(screen.getByLabelText(/^Telepon/), '081200000001')
  await user.type(screen.getByLabelText(/^Email/), 'budi@example.test')
  await user.selectOptions(await screen.findByLabelText(/^Bidang usaha/), 'Pendidikan')
}

const consentLabel = /Saya setuju data profil/

describe('RegisterPage', () => {
  it('keeps "Kirim" disabled until consent is ticked', async () => {
    const { user } = renderPage()
    const submit = screen.getByRole('button', { name: 'Kirim' })

    expect(submit).toBeDisabled()

    await user.click(screen.getByLabelText(consentLabel))

    expect(submit).toBeEnabled()
  })

  it('does not send the form without an email', async () => {
    const { fetchMock, user } = renderPage()
    await user.type(screen.getByLabelText(/^Nama/), 'Budi Santoso')
    await user.type(screen.getByLabelText(/^Telepon/), '081200000001')
    await user.selectOptions(await screen.findByLabelText(/^Bidang usaha/), 'Pendidikan')
    await user.click(screen.getByLabelText(consentLabel))

    await user.click(screen.getByRole('button', { name: 'Kirim' }))

    expect(screen.getByLabelText(/^Email/)).toBeInvalid()
    expect(fetchMock.mock.calls.some(([url]) => url === '/api/registrations')).toBe(false)
  })

  it('explains why phone and email are required', () => {
    renderPage()

    expect(screen.getByLabelText(/^Telepon/)).toHaveAccessibleDescription(/memastikan bahwa Anda anggota jemaat/)
    expect(screen.getByLabelText(/^Email/)).toHaveAccessibleDescription(/login nanti, agar Anda bisa mengubah profil/)
  })

  it('shows the success text and a link to the directory after a 201', async () => {
    const { fetchMock, user } = renderPage()
    await fillRequiredFields(user)
    await user.click(screen.getByLabelText(consentLabel))
    await user.click(screen.getByRole('button', { name: 'Tambah link' }))
    await user.type(screen.getByLabelText('Label link 1'), 'Instagram')
    await user.type(screen.getByLabelText('URL link 1'), 'https://instagram.com/budi.test')

    await user.click(screen.getByRole('button', { name: 'Kirim' }))

    expect(await screen.findByText('Pendaftaran berhasil.')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Lihat direktori' })).toHaveAttribute('href', '/')
    const registrationCall = fetchMock.mock.calls.find(([url]) => url === '/api/registrations')
    expect(JSON.parse(registrationCall![1]!.body as string)).toEqual({
      name: 'Budi Santoso',
      phone: '081200000001',
      email: 'budi@example.test',
      businessField: 'Pendidikan',
      links: [{ label: 'Instagram', url: 'https://instagram.com/budi.test' }],
      consent: true,
    })
  })

  it.each([
    [422, 'no_master_match', 'Nomor telepon dan nama tidak cocok dengan data jemaat. Hubungi sekretariat gereja.'],
    [409, 'already_registered', 'Nomor ini sudah terdaftar.'],
    [400, 'invalid_phone', 'Nomor telepon tidak valid.'],
  ])('shows the right text for a %i %s response', async (status, code, text) => {
    const { user } = renderPage(() => json({ status, code }, status))
    await fillRequiredFields(user)
    await user.click(screen.getByLabelText(consentLabel))

    await user.click(screen.getByRole('button', { name: 'Kirim' }))

    await waitFor(() => expect(screen.getByRole('alert')).toHaveTextContent(text))
    expect(screen.queryByText('Pendaftaran berhasil.')).not.toBeInTheDocument()
  })
})
