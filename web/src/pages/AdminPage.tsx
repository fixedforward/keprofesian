import { useCallback, useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import {
  adminLogin,
  adminLogout,
  adminMe,
  ApiError,
  getAdminProfiles,
  removeProfile,
  uploadMasterList,
} from '../api'
import type { AdminProfile, MasterListImportResult } from '../api'

const genericError = 'Terjadi kesalahan. Coba lagi.'

const rowErrorTexts: Record<string, string> = {
  invalid_phone: 'nomor telepon tidak valid',
  missing_name: 'nama kosong',
  duplicate_phone: 'nomor telepon dobel',
}

const statusTexts: Record<AdminProfile['status'], string> = {
  Active: 'Aktif',
  Removed: 'Dihapus',
}

type Session =
  | { kind: 'loading' }
  | { kind: 'failed' }
  | { kind: 'loggedOut' }
  | { kind: 'loggedIn'; email: string }

function isUnauthorized(error: unknown) {
  return error instanceof ApiError && error.status === 401
}

function LoginForm({ onLoggedIn }: { onLoggedIn: (email: string) => void }) {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSubmitting(true)
    setError(null)
    try {
      await adminLogin(email, password)
      onLoggedIn(email)
    } catch (caught) {
      setError(isUnauthorized(caught) ? 'Email atau password salah.' : genericError)
      setSubmitting(false)
    }
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <div className="field">
        <label htmlFor="admin-email">Email</label>
        <input id="admin-email" type="email" required value={email} onChange={(e) => setEmail(e.target.value)} />
      </div>
      <div className="field">
        <label htmlFor="admin-password">Password</label>
        <input
          id="admin-password"
          type="password"
          required
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />
      </div>
      {error && (
        <p role="alert" className="alert alert-error">
          {error}
        </p>
      )}
      <button type="submit" disabled={submitting}>
        Login
      </button>
    </form>
  )
}

function MasterListUpload({ onUnauthorized }: { onUnauthorized: () => void }) {
  const [file, setFile] = useState<File | null>(null)
  const [result, setResult] = useState<MasterListImportResult | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [uploading, setUploading] = useState(false)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (file === null) return
    setUploading(true)
    setError(null)
    setResult(null)
    try {
      setResult(await uploadMasterList(file))
    } catch (caught) {
      if (isUnauthorized(caught)) {
        onUnauthorized()
      } else {
        setError(
          caught instanceof ApiError && caught.code === 'invalid_master_list'
            ? 'File bukan master list yang valid.'
            : genericError,
        )
      }
    } finally {
      setUploading(false)
    }
  }

  return (
    <section>
      <h3>Upload master list</h3>
      <form className="form" onSubmit={handleSubmit}>
        <div className="field">
          <label htmlFor="master-list-file">File master list (.xlsx)</label>
          <input
            id="master-list-file"
            type="file"
            accept=".xlsx"
            onChange={(e) => setFile(e.target.files?.[0] ?? null)}
          />
        </div>
        <button type="submit" disabled={file === null || uploading}>
          Upload
        </button>
      </form>
      {error && (
        <p role="alert" className="alert alert-error">
          {error}
        </p>
      )}
      {result && (
        <div role="status" className="alert alert-success">
          <p>
            {result.added} ditambah, {result.updated} diubah, {result.deactivated} dinonaktifkan
          </p>
          {result.errors.length > 0 && (
            <ul>
              {result.errors.map((rowError) => (
                <li key={`${rowError.row}-${rowError.reason}`}>
                  Baris {rowError.row}: {rowErrorTexts[rowError.reason] ?? rowError.reason}
                </li>
              ))}
            </ul>
          )}
        </div>
      )}
    </section>
  )
}

function ProfileList({ onUnauthorized }: { onUnauthorized: () => void }) {
  const [profiles, setProfiles] = useState<AdminProfile[] | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [reloadCount, setReloadCount] = useState(0)

  const fail = useCallback(
    (caught: unknown) => {
      if (isUnauthorized(caught)) {
        onUnauthorized()
      } else {
        setError(genericError)
      }
    },
    [onUnauthorized],
  )

  useEffect(() => {
    let active = true
    getAdminProfiles()
      .then((result) => {
        if (!active) return
        setProfiles(result)
        setError(null)
      })
      .catch((caught) => {
        if (active) fail(caught)
      })
    return () => {
      active = false
    }
  }, [reloadCount, fail])

  async function handleRemove(profile: AdminProfile) {
    if (!window.confirm(`Hapus profil ${profile.name}?`)) return
    try {
      await removeProfile(profile.id)
      setReloadCount((count) => count + 1)
    } catch (caught) {
      fail(caught)
    }
  }

  return (
    <section>
      <h3>Profil</h3>
      {error && (
        <p role="alert" className="alert alert-error">
          {error}
        </p>
      )}
      {profiles !== null && profiles.length === 0 && <p className="muted">Belum ada profil.</p>}
      {profiles !== null && profiles.length > 0 && (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Nama</th>
                <th>Telepon</th>
                <th>Kategori</th>
                <th>Status</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {profiles.map((profile) => (
                <tr key={profile.id}>
                  <td>{profile.name}</td>
                  <td>{profile.phone}</td>
                  <td>{profile.businessField}</td>
                  <td>{statusTexts[profile.status] ?? profile.status}</td>
                  <td>
                    {profile.status === 'Active' && (
                      <button type="button" className="button-danger" onClick={() => handleRemove(profile)}>
                        Hapus
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}

function AdminPanel({ email, onLoggedOut }: { email: string; onLoggedOut: () => void }) {
  const [error, setError] = useState<string | null>(null)

  async function handleLogout() {
    try {
      await adminLogout()
      onLoggedOut()
    } catch (caught) {
      if (isUnauthorized(caught)) {
        onLoggedOut()
      } else {
        setError(genericError)
      }
    }
  }

  return (
    <div className="admin-panel">
      <div className="admin-bar">
        <span className="muted">Masuk sebagai {email}</span>
        <button type="button" className="button-secondary" onClick={handleLogout}>
          Logout
        </button>
      </div>
      {error && (
        <p role="alert" className="alert alert-error">
          {error}
        </p>
      )}
      <MasterListUpload onUnauthorized={onLoggedOut} />
      <ProfileList onUnauthorized={onLoggedOut} />
    </div>
  )
}

export function AdminPage() {
  const [session, setSession] = useState<Session>({ kind: 'loading' })

  useEffect(() => {
    let active = true
    adminMe()
      .then((me) => {
        if (active) setSession({ kind: 'loggedIn', email: me.email })
      })
      .catch((caught) => {
        if (active) setSession({ kind: isUnauthorized(caught) ? 'loggedOut' : 'failed' })
      })
    return () => {
      active = false
    }
  }, [])

  const handleLoggedOut = useCallback(() => setSession({ kind: 'loggedOut' }), [])

  return (
    <section>
      <h2>Admin</h2>
      {session.kind === 'loading' && <p className="muted">Memuat...</p>}
      {session.kind === 'failed' && (
        <p role="alert" className="alert alert-error">
          {genericError}
        </p>
      )}
      {session.kind === 'loggedOut' && (
        <LoginForm onLoggedIn={(email) => setSession({ kind: 'loggedIn', email })} />
      )}
      {session.kind === 'loggedIn' && <AdminPanel email={session.email} onLoggedOut={handleLoggedOut} />}
    </section>
  )
}
