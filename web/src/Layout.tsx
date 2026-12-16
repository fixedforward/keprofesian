import { NavLink, Outlet } from 'react-router-dom'
import { isLanguage, languages, useLanguage, useTexts } from './i18n/useLanguage'

export function Layout() {
  const { language, setLanguage } = useLanguage()
  const texts = useTexts()

  return (
    <div className="shell">
      <aside className="sidebar">
        <p className="brand">Profesi Jemaat</p>
        <nav>
          <NavLink to="/" end>
            {texts.nav.directory}
          </NavLink>
          <NavLink to="/daftar">{texts.nav.register}</NavLink>
          <NavLink to="/admin">{texts.nav.admin}</NavLink>
        </nav>
        <NavLink to="/panduan" className="guide-button">
          {texts.nav.guide}
        </NavLink>
        <select
          className="language-select"
          aria-label={texts.nav.language}
          value={language}
          onChange={(event) => {
            if (isLanguage(event.target.value)) setLanguage(event.target.value)
          }}
        >
          {Object.entries(languages).map(([code, dictionary]) => (
            <option key={code} value={code}>
              {dictionary.languageName}
            </option>
          ))}
        </select>
      </aside>
      <main className="content">
        <Outlet />
      </main>
    </div>
  )
}
