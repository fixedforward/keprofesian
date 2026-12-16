import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, describe, expect, it } from 'vitest'
import { LanguageProvider, languageStorageKey } from './i18n/LanguageProvider'
import { Layout } from './Layout'

function renderLayout() {
  render(
    <LanguageProvider>
      <MemoryRouter>
        <Layout />
      </MemoryRouter>
    </LanguageProvider>,
  )
  return userEvent.setup()
}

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

  it('falls back to Indonesian when the saved language is unknown', () => {
    localStorage.setItem(languageStorageKey, 'fr')

    renderLayout()

    expect(screen.getByRole('link', { name: 'Registrasi' })).toBeInTheDocument()
  })
})
