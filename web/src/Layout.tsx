import { NavLink, Outlet } from 'react-router-dom'

export function Layout() {
  return (
    <div className="shell">
      <aside className="sidebar">
        <p className="brand">Profesi Jemaat</p>
        <nav>
          <NavLink to="/" end>
            Publik
          </NavLink>
          <NavLink to="/daftar">Registrasi</NavLink>
          <NavLink to="/admin">Admin</NavLink>
        </nav>
      </aside>
      <main className="content">
        <Outlet />
      </main>
    </div>
  )
}
