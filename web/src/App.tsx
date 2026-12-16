import { Navigate, Route, Routes } from 'react-router-dom'
import { RequireRole } from './auth/RequireRole'
import { Layout } from './Layout'
import { AdminPage } from './pages/AdminPage'
import { DirectoryPage } from './pages/DirectoryPage'
import { GuidePage } from './pages/GuidePage'
import { LoginPage } from './pages/LoginPage'
import { MyProfilePage } from './pages/MyProfilePage'
import { RegisterPage } from './pages/RegisterPage'

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<DirectoryPage />} />
        <Route path="daftar" element={<RegisterPage />} />
        <Route path="masuk" element={<LoginPage />} />
        <Route
          path="profil-saya"
          element={
            <RequireRole role="member">
              <MyProfilePage />
            </RequireRole>
          }
        />
        <Route path="admin" element={<AdminPage />} />
        <Route path="panduan" element={<GuidePage />} />
        <Route
          path="panduan-admin"
          element={
            <RequireRole role="admin">
              <GuidePage variant="admin" />
            </RequireRole>
          }
        />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Route>
    </Routes>
  )
}
