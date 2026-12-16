import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { register, verifyRegistration } from '../api'
import type { RegistrationRequest } from '../api'
import { useAuth } from '../auth/useAuth'
import { CodeForm } from '../CodeForm'
import { errorText } from '../errorText'
import { useLanguage, useTexts } from '../i18n/useLanguage'
import type { Language } from '../i18n/useLanguage'
import { RichText } from '../RichText'
import { emptyProfileFields, toProfileDetails } from '../profileDetails'
import type { ProfileFieldsState } from '../profileDetails'
import { Field, ProfileFields } from '../ProfileFields'

interface FormState {
  name: string
  phone: string
  email: string
  details: ProfileFieldsState
  consent: boolean
}

type Step = { kind: 'form' } | { kind: 'code'; id: number; request: RegistrationRequest } | { kind: 'done' }

const emptyForm: FormState = {
  name: '',
  phone: '',
  email: '',
  details: emptyProfileFields,
  consent: false,
}

function toRequest(form: FormState, language: Language): RegistrationRequest {
  return {
    name: form.name.trim(),
    phone: form.phone.trim(),
    email: form.email.trim(),
    ...toProfileDetails(form.details),
    consent: form.consent,
    language,
  }
}

export function RegisterPage() {
  const texts = useTexts()
  const { language } = useLanguage()
  const { refresh } = useAuth()
  const [form, setForm] = useState<FormState>(emptyForm)
  const [submitting, setSubmitting] = useState(false)
  const [error, setError] = useState<unknown>(null)
  const [step, setStep] = useState<Step>({ kind: 'form' })

  function setText(field: 'name' | 'phone' | 'email', value: string) {
    setForm((current) => ({ ...current, [field]: value }))
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSubmitting(true)
    setError(null)
    try {
      const request = toRequest(form, language)
      const { id } = await register(request)
      setStep({ kind: 'code', id, request })
    } catch (caught) {
      setError(caught)
    } finally {
      setSubmitting(false)
    }
  }

  if (step.kind === 'done') {
    return (
      <section>
        <h2>{texts.register.title}</h2>
        <p role="status" className="alert alert-success">
          {texts.register.success}
        </p>
        <p>
          <Link to="/profil-saya">{texts.register.viewMyProfile}</Link>
          {' · '}
          <Link to="/">{texts.register.viewDirectory}</Link>
        </p>
      </section>
    )
  }

  if (step.kind === 'code') {
    return (
      <section>
        <h2>{texts.register.checkEmail}</h2>
        <CodeForm
          sentText={texts.code.sentTo(step.request.email)}
          onSubmit={async (code) => {
            await verifyRegistration(step.id, code)
            await refresh()
            setStep({ kind: 'done' })
          }}
          onResend={async () => {
            const { id } = await register(step.request)
            setStep({ ...step, id })
          }}
        />
      </section>
    )
  }

  return (
    <section>
      <h2>{texts.register.title}</h2>
      <aside className="notice" aria-labelledby="register-notice-title">
        <p id="register-notice-title" className="notice-title">
          {texts.register.noticeTitle}
        </p>
        <ul>
          {texts.register.notice.map((line) => (
            <li key={line}>
              <RichText text={line} />
            </li>
          ))}
        </ul>
      </aside>
      <form className="form" onSubmit={handleSubmit}>
        <Field label={texts.register.name} required>
          {(props) => <input {...props} required value={form.name} onChange={(e) => setText('name', e.target.value)} />}
        </Field>
        <Field label={texts.register.phone} required hint={texts.register.phoneHint}>
          {(props) => (
            <input {...props} type="tel" required value={form.phone} onChange={(e) => setText('phone', e.target.value)} />
          )}
        </Field>
        <Field label={texts.register.email} required hint={texts.register.emailHint}>
          {(props) => (
            <input {...props} type="email" required value={form.email} onChange={(e) => setText('email', e.target.value)} />
          )}
        </Field>
        <ProfileFields
          value={form.details}
          onChange={(change) => setForm((current) => ({ ...current, details: change(current.details) }))}
        />

        <label className="consent">
          <input
            type="checkbox"
            checked={form.consent}
            onChange={(e) => setForm((current) => ({ ...current, consent: e.target.checked }))}
          />
          <span>{texts.register.consent}</span>
        </label>

        {error !== null && (
          <p role="alert" className="alert alert-error">
            {errorText(texts, error)}
          </p>
        )}
        <button type="submit" disabled={!form.consent || submitting}>
          {texts.register.submit}
        </button>
      </form>
    </section>
  )
}
