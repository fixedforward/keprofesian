import { render, screen, within } from '@testing-library/react'
import { afterEach, describe, expect, it } from 'vitest'
import { LanguageProvider, languageStorageKey } from '../i18n/LanguageProvider'
import { GuidePage } from './GuidePage'

function section(title: string) {
  return screen.getByRole('heading', { name: title }).closest('article')!
}

describe('GuidePage', () => {
  afterEach(() => localStorage.clear())

  it('shows each section as numbered steps', () => {
    render(<GuidePage />)

    const register = section('Mendaftarkan profil Anda')
    const steps = within(register).getAllByRole('listitem')

    expect(register.querySelector('ol')).not.toBeNull()
    expect(steps[0]).toHaveTextContent('Klik Registrasi di menu.')
    expect(steps.at(-1)).toHaveTextContent('Ketik kode itu dan klik Konfirmasi.')
  })

  it('shows the names of buttons and menus in bold', () => {
    render(<GuidePage />)

    const firstStep = within(section('Mendaftarkan profil Anda')).getAllByRole('listitem')[0]

    expect(within(firstStep).getByText('Registrasi').tagName).toBe('STRONG')
  })

  it('links every part from the contents list', () => {
    render(<GuidePage variant="admin" />)

    const contents = screen.getByRole('navigation', { name: 'Isi panduan' })

    expect(within(contents).getByRole('link', { name: 'Upload master list' })).toHaveAttribute('href', '#admin')
    expect(within(contents).getByRole('link', { name: 'Contoh file master list' })).toHaveAttribute('href', '#contoh-file')
    expect(document.getElementById('contoh-file')).toBe(section('Contoh file master list'))
  })

  it('shows the sign-up flow with each "no" outcome in the admin guide', () => {
    render(<GuidePage variant="admin" />)

    const flow = within(section('Cara kerja aplikasi')).getByRole('list', { name: 'Alur pendaftaran' })
    const steps = within(flow).getAllByRole('listitem')
    const masterCheck = steps.find((step) => step.textContent?.includes('cocok dengan jemaat aktif'))!

    expect(steps[0]).toHaveTextContent('Jemaat mengisi Registrasi')
    expect(steps.at(-1)).toHaveTextContent('Status Aktif: profil tampil di Publik')
    expect(masterCheck).toHaveTextContent('Ya ↓')
    expect(masterCheck).toHaveTextContent('Tidak → "Tidak cocok dengan data jemaat". Tidak ada yang disimpan.')
  })

  it('keeps the sign-up flow out of the member guide', () => {
    render(<GuidePage />)

    expect(screen.queryByRole('list', { name: 'Alur pendaftaran' })).not.toBeInTheDocument()
  })

  it('keeps the admin parts out of the member guide', () => {
    render(<GuidePage />)

    expect(screen.queryByRole('heading', { name: 'Upload master list' })).not.toBeInTheDocument()
    expect(screen.queryByRole('heading', { name: 'Contoh file master list' })).not.toBeInTheDocument()
  })

  it('starts the admin guide with master list and profile as two actor cards', () => {
    render(<GuidePage variant="admin" />)

    const contents = within(screen.getByRole('navigation', { name: 'Isi panduan' })).getAllByRole('link')
    const actors = within(section('Master list dan profil: apa bedanya?')).getAllByRole('heading', { level: 4 })

    expect(contents.map((link) => link.textContent).slice(0, 3)).toEqual([
      'Master list dan profil: apa bedanya?',
      'Cara kerja aplikasi',
      'Siapa bisa apa',
    ])
    expect(actors.map((heading) => heading.textContent)).toEqual(['Master list', 'Profil'])
    expect(screen.getAllByText('Siapa melihat')).toHaveLength(2)
  })

  it('shows the upload steps in the admin guide', () => {
    render(<GuidePage variant="admin" />)

    expect(screen.getByRole('heading', { name: 'Panduan admin' })).toBeInTheDocument()
    expect(within(section('Upload master list')).getAllByRole('listitem')[0]).toHaveTextContent('Klik Admin di menu')
  })

  it('shows an example master list with the required columns marked', () => {
    render(<GuidePage variant="admin" />)

    const example = section('Contoh file master list')
    const required = within(example).getAllByText('wajib').map((badge) => badge.closest('td')?.textContent)

    expect(required).toEqual(['Nama Lengkapwajib', 'No.Contactwajib'])
    expect(within(example).getByRole('cell', { name: 'Budi Santoso' })).toBeInTheDocument()
  })

  it('shows the guide in the chosen language', () => {
    localStorage.setItem(languageStorageKey, 'en')

    render(
      <LanguageProvider>
        <GuidePage variant="admin" />
      </LanguageProvider>,
    )

    expect(screen.getByRole('heading', { name: 'Admin guide' })).toBeInTheDocument()
    expect(screen.getByRole('heading', { name: 'Example master list file' })).toBeInTheDocument()
  })
})
