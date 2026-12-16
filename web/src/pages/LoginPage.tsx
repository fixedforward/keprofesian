import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, Navigate, useNavigate } from 'react-router-dom'
import { memberLogin, requestLoginCode } from '../api'
import { useAuth } from '../auth/useAuth'
import { CodeForm } from '../CodeForm'
import { errorCode, errorText } from '../errorText'
import { useLanguage, useTexts } from '../i18n/useLanguage'
import { Field } from '../ProfileFields'

export function LoginPage() {
  const texts = useTexts()
  const { language } = useLanguage()
  const { auth, refresh } = useAuth()
  const navigate = useNavigate()
  const [identifier, setIdentifier] = useState('')
  const [codeSent, setCodeSent] = useState(false)
  const [submitting, setSubmitting] = useState(false)
  const [error, setError] = useState<unknown>(null)

  if (auth.kind === 'member') return <Navigate to="/profil-saya" replace />

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSubmitting(true)
    setError(null)
    try {
      await requestLoginCode(identifier.trim(), language)
      setCodeSent(true)
    } catch (caught) {
      setError(caught)
    } finally {
      setSubmitting(false)
    }
  }

  if (codeSent) {
    return (
      <section>
        <h2>{texts.login.title}</h2>
        <CodeForm
          sentText={texts.code.sentToYourEmail}
          onSubmit={async (code) => {
            await memberLogin(identifier.trim(), code)
            await refresh()
            navigate('/profil-saya')
          }}
          onResend={() => requestLoginCode(identifier.trim(), language)}
        />
        <p>
          <button type="button" className="button-secondary" onClick={() => setCodeSent(false)}>
            {texts.login.otherIdentifier}
          </button>
        </p>
      </section>
    )
  }

  return (
    <section>
      <h2>{texts.login.title}</h2>
      <p className="muted">{texts.login.intro}</p>
      <form className="form" onSubmit={handleSubmit}>
        <Field label={texts.login.identifier} required>
          {(props) => (
            <input
              {...props}
              required
              autoComplete="username"
              value={identifier}
              onChange={(e) => setIdentifier(e.target.value)}
            />
          )}
        </Field>
        {error !== null && (
          <p role="alert" className="alert alert-error">
            {errorText(texts, error)}{' '}
            {errorCode(error) === 'member_not_found' && <Link to="/daftar">{texts.login.signUp}</Link>}
          </p>
        )}
        <button type="submit" disabled={submitting}>
          {texts.login.sendCode}
        </button>
      </form>
    </section>
  )
}
