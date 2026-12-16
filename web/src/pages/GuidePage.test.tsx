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
    expect(steps.at(-1)).toHaveTextContent('Klik Kirim.')
  })

  it('shows the names of buttons and menus in bold', () => {
    render(<GuidePage />)

    const firstStep = within(section('Mendaftarkan profil Anda')).getAllByRole('listitem')[0]

    expect(within(firstStep).getByText('Registrasi').tagName).toBe('STRONG')
  })

  it('links every part from the contents list', () => {
    render(<GuidePage />)

    const contents = screen.getByRole('navigation', { name: 'Isi panduan' })

    expect(within(contents).getByRole('link', { name: 'Mendaftarkan profil Anda' })).toHaveAttribute('href', '#daftar')
    expect(within(contents).getByRole('link', { name: 'Contoh file master list' })).toHaveAttribute('href', '#contoh-file')
    expect(document.getElementById('contoh-file')).toBe(section('Contoh file master list'))
  })

  it('shows an example master list with the required columns marked', () => {
    render(<GuidePage />)

    const example = section('Contoh file master list')
    const required = within(example).getAllByText('wajib').map((badge) => badge.closest('td')?.textContent)

    expect(required).toEqual(['Nama Lengkapwajib', 'No.Contactwajib'])
    expect(within(example).getByRole('cell', { name: 'Budi Santoso' })).toBeInTheDocument()
  })

  it('shows the guide in the chosen language', () => {
    localStorage.setItem(languageStorageKey, 'en')

    render(
      <LanguageProvider>
        <GuidePage />
      </LanguageProvider>,
    )

    expect(screen.getByRole('heading', { name: 'Register your profile' })).toBeInTheDocument()
    expect(screen.getByRole('heading', { name: 'Example master list file' })).toBeInTheDocument()
  })
})
