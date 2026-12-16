import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { logout } from './api'
import { useAuth } from './auth/useAuth'
import { isLanguage, languages, useLanguage, useTexts } from './i18n/useLanguage'

export function Layout() {
  const { language, setLanguage } = useLanguage()
  const texts = useTexts()
  const { auth, refresh } = useAuth()
  const navigate = useNavigate()

  async function handleLogout() {
    try {
      await logout()
    } finally {
      await refresh()
      navigate('/')
    }
  }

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
          {auth.kind === 'anonymous' && <NavLink to="/masuk">{texts.nav.login}</NavLink>}
          {auth.kind === 'member' && <NavLink to="/profil-saya">{texts.nav.myProfile}</NavLink>}
        </nav>
        {auth.kind === 'member' && (
          <button type="button" className="logout-button" onClick={() => void handleLogout()}>
            {texts.nav.logout}
          </button>
        )}
        <NavLink to="/panduan" className="guide-button">
          {texts.nav.guide}
        </NavLink>
        {auth.kind === 'admin' && (
          <NavLink to="/panduan-admin" className="guide-button guide-button-admin">
            {texts.nav.adminGuide}
          </NavLink>
        )}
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
