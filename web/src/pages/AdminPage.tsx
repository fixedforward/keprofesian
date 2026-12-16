import { useCallback, useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import {
  adminDevLogin,
  adminLogin,
  adminLogout,
  adminMe,
  ApiError,
  getAdminProfiles,
  removeProfile,
  uploadMasterList,
} from '../api'
import type { AdminProfile, MasterListImportResult } from '../api'
import { useAuth } from '../auth/useAuth'
import type { Texts } from '../i18n/id'
import { categoryText, useTexts } from '../i18n/useLanguage'

const showDevLogin = import.meta.env.DEV || import.meta.env.VITE_DEV_LOGIN === 'true'

type AdminError = 'generic' | 'wrongLogin' | 'invalidMasterList'

function adminErrorText(texts: Texts, error: AdminError) {
  return error === 'generic' ? texts.genericError : texts.admin[error]
}

function ErrorAlert({ error }: { error: AdminError | null }) {
  const texts = useTexts()
  if (error === null) return null
  return (
    <p role="alert" className="alert alert-error">
      {adminErrorText(texts, error)}
    </p>
  )
}

type Session =
  | { kind: 'loading' }
  | { kind: 'failed' }
  | { kind: 'loggedOut' }
  | { kind: 'loggedIn'; email: string }

function isUnauthorized(error: unknown) {
  return error instanceof ApiError && (error.status === 401 || error.status === 403)
}

function LoginForm({ onLoggedIn }: { onLoggedIn: (email: string) => void }) {
  const texts = useTexts()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<AdminError | null>(null)
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSubmitting(true)
    setError(null)
    try {
      await adminLogin(email, password)
      onLoggedIn(email)
    } catch (caught) {
      setError(isUnauthorized(caught) ? 'wrongLogin' : 'generic')
      setSubmitting(false)
    }
  }

  async function handleDevLogin() {
    setSubmitting(true)
    setError(null)
    try {
      await adminDevLogin()
      onLoggedIn((await adminMe()).email)
    } catch {
      setError('generic')
      setSubmitting(false)
    }
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <div className="field">
        <label htmlFor="admin-email">{texts.admin.email}</label>
        <input id="admin-email" type="email" required value={email} onChange={(e) => setEmail(e.target.value)} />
      </div>
      <div className="field">
        <label htmlFor="admin-password">{texts.admin.password}</label>
        <input
          id="admin-password"
          type="password"
          required
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />
      </div>
      <ErrorAlert error={error} />
      <button type="submit" disabled={submitting}>
        {texts.admin.login}
      </button>
      {showDevLogin && (
        <button type="button" className="button-secondary" disabled={submitting} onClick={handleDevLogin}>
          {texts.admin.devLogin}
        </button>
      )}
    </form>
  )
}

function MasterListUpload({ onUnauthorized }: { onUnauthorized: () => void }) {
  const texts = useTexts()
  const [file, setFile] = useState<File | null>(null)
  const [result, setResult] = useState<MasterListImportResult | null>(null)
  const [error, setError] = useState<AdminError | null>(null)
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
          caught instanceof ApiError && caught.code === 'invalid_master_list' ? 'invalidMasterList' : 'generic',
        )
      }
    } finally {
      setUploading(false)
    }
  }

  return (
    <section>
      <h3>{texts.admin.uploadTitle}</h3>
      <form className="form" onSubmit={handleSubmit}>
        <div className="field">
          <label htmlFor="master-list-file">{texts.admin.file}</label>
          <input
            id="master-list-file"
            type="file"
            accept=".xlsx"
            onChange={(e) => setFile(e.target.files?.[0] ?? null)}
          />
        </div>
        <button type="submit" disabled={file === null || uploading}>
          {texts.admin.upload}
        </button>
      </form>
      <ErrorAlert error={error} />
      {result && (
        <div role="status" className="alert alert-success">
          <p>{texts.admin.importSummary(result)}</p>
          {result.errors.length > 0 && (
            <ul>
              {result.errors.map((rowError) => (
                <li key={`${rowError.row}-${rowError.reason}`}>
                  {texts.admin.rowError(rowError.row, texts.admin.rowErrors[rowError.reason] ?? rowError.reason)}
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
  const texts = useTexts()
  const [profiles, setProfiles] = useState<AdminProfile[] | null>(null)
  const [error, setError] = useState<AdminError | null>(null)
  const [reloadCount, setReloadCount] = useState(0)

  const fail = useCallback(
    (caught: unknown) => {
      if (isUnauthorized(caught)) {
        onUnauthorized()
      } else {
        setError('generic')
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
    if (!window.confirm(texts.admin.confirmRemove(profile.name))) return
    try {
      await removeProfile(profile.id)
      setReloadCount((count) => count + 1)
    } catch (caught) {
      fail(caught)
    }
  }

  return (
    <section>
      <h3>{texts.admin.profiles}</h3>
      <ErrorAlert error={error} />
      {profiles !== null && profiles.length === 0 && <p className="muted">{texts.noProfiles}</p>}
      {profiles !== null && profiles.length > 0 && (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>{texts.admin.name}</th>
                <th>{texts.admin.phone}</th>
                <th>{texts.admin.category}</th>
                <th>{texts.admin.status}</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {profiles.map((profile) => (
                <tr key={profile.id}>
                  <td>{profile.name}</td>
                  <td>{profile.phone}</td>
                  <td>{categoryText(texts, profile.businessField)}</td>
                  <td>{texts.admin.statuses[profile.status] ?? profile.status}</td>
                  <td>
                    {profile.status === 'Active' && (
                      <button type="button" className="button-danger" onClick={() => handleRemove(profile)}>
                        {texts.admin.remove}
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
  const texts = useTexts()
  const [error, setError] = useState<AdminError | null>(null)

  async function handleLogout() {
    try {
      await adminLogout()
      onLoggedOut()
    } catch (caught) {
      if (isUnauthorized(caught)) {
        onLoggedOut()
      } else {
        setError('generic')
      }
    }
  }

  return (
    <div className="admin-panel">
      <div className="admin-bar">
        <span className="muted">{texts.admin.loggedInAs(email)}</span>
        <button type="button" className="button-secondary" onClick={handleLogout}>
          {texts.admin.logout}
        </button>
      </div>
      <ErrorAlert error={error} />
      <MasterListUpload onUnauthorized={onLoggedOut} />
      <section>
        <h3>{texts.admin.sampleTitle}</h3>
        <p className="muted">{texts.admin.sampleText}</p>
        <a className="button-link button-secondary" href="/api/admin/master-list/sample" download>
          {texts.admin.downloadSample}
        </a>
      </section>
      <ProfileList onUnauthorized={onLoggedOut} />
    </div>
  )
}

export function AdminPage() {
  const texts = useTexts()
  const { refresh } = useAuth()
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

  const handleLoggedOut = useCallback(() => {
    setSession({ kind: 'loggedOut' })
    void refresh()
  }, [refresh])

  function handleLoggedIn(email: string) {
    setSession({ kind: 'loggedIn', email })
    void refresh()
  }

  return (
    <section>
      <h2>{texts.admin.title}</h2>
      {session.kind === 'loading' && <p className="muted">{texts.admin.loading}</p>}
      {session.kind === 'failed' && <ErrorAlert error="generic" />}
      {session.kind === 'loggedOut' && (
        <LoginForm onLoggedIn={handleLoggedIn} />
      )}
      {session.kind === 'loggedIn' && <AdminPanel email={session.email} onLoggedOut={handleLoggedOut} />}
    </section>
  )
}
