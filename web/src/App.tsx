import { Navigate, Route, Routes } from 'react-router-dom'
import { Layout } from './Layout'
import { AdminPage } from './pages/AdminPage'
import { DirectoryPage } from './pages/DirectoryPage'
import { GuidePage } from './pages/GuidePage'
import { RegisterPage } from './pages/RegisterPage'

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<DirectoryPage />} />
        <Route path="daftar" element={<RegisterPage />} />
        <Route path="admin" element={<AdminPage />} />
        <Route path="panduan" element={<GuidePage />} />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Route>
    </Routes>
  )
}
