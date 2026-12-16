import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { confirmEmailChange, deleteMyProfile, getMyProfile, requestEmailChangeCode, updateMyProfile } from '../api'
import type { MyProfile } from '../api'
import { useAuth } from '../auth/useAuth'
import { CodeForm } from '../CodeForm'
import { errorText } from '../errorText'
import { useLanguage, useTexts } from '../i18n/useLanguage'
import { toProfileDetails } from '../profileDetails'
import type { ProfileFieldsState } from '../profileDetails'
import { Field, ProfileFields } from '../ProfileFields'

type EmailStep = { kind: 'idle' } | { kind: 'form' } | { kind: 'code'; newEmail: string } | { kind: 'changed' }

function toFields(profile: MyProfile): ProfileFieldsState {
  return {
    company: profile.company ?? '',
    businessField: profile.businessField,
    jobTitle: profile.jobTitle ?? '',
    address: profile.address ?? '',
    certification: profile.certification ?? '',
    hobby: profile.hobby ?? '',
    links: profile.links,
  }
}

function EmailSection({ email, onChanged }: { email: string; onChanged: () => Promise<void> }) {
  const texts = useTexts()
  const { language } = useLanguage()
  const [step, setStep] = useState<EmailStep>({ kind: 'idle' })
  const [newEmail, setNewEmail] = useState('')
  const [error, setError] = useState<unknown>(null)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    try {
      await requestEmailChangeCode(newEmail.trim(), language)
      setStep({ kind: 'code', newEmail: newEmail.trim() })
    } catch (caught) {
      setError(caught)
    }
  }

  if (step.kind === 'code') {
    return (
      <CodeForm
        sentText={texts.code.sentTo(step.newEmail)}
        onSubmit={async (code) => {
          await confirmEmailChange(code)
          await onChanged()
          setStep({ kind: 'changed' })
        }}
        onResend={() => requestEmailChangeCode(step.newEmail, language)}
      />
    )
  }

  if (step.kind === 'form') {
    return (
      <form className="form" onSubmit={handleSubmit}>
        <Field label={texts.myProfile.newEmail} required>
          {(props) => (
            <input {...props} type="email" required value={newEmail} onChange={(e) => setNewEmail(e.target.value)} />
          )}
        </Field>
        {error !== null && (
          <p role="alert" className="alert alert-error">
            {errorText(texts, error)}
          </p>
        )}
        <div className="form-actions">
          <button type="submit">{texts.myProfile.sendCode}</button>
          <button type="button" className="button-secondary" onClick={() => setStep({ kind: 'idle' })}>
            {texts.myProfile.cancel}
          </button>
        </div>
      </form>
    )
  }

  return (
    <div className="field">
      <span>{texts.register.email}</span>
      <p>
        <strong>{email}</strong>{' '}
        <button type="button" className="button-secondary" onClick={() => setStep({ kind: 'form' })}>
          {texts.myProfile.changeEmail}
        </button>
      </p>
      {step.kind === 'changed' && (
        <p role="status" className="alert alert-success">
          {texts.myProfile.emailChanged}
        </p>
      )}
    </div>
  )
}

export function MyProfilePage() {
  const texts = useTexts()
  const { refresh } = useAuth()
  const navigate = useNavigate()
  const [profile, setProfile] = useState<MyProfile | null>(null)
  const [fields, setFields] = useState<ProfileFieldsState | null>(null)
  const [error, setError] = useState<unknown>(null)
  const [saving, setSaving] = useState(false)
  const [saved, setSaved] = useState(false)

  useEffect(() => {
    let active = true
    getMyProfile().then(
      (loaded) => {
        if (!active) return
        setProfile(loaded)
        setFields(toFields(loaded))
      },
      (caught: unknown) => {
        if (active) setError(caught)
      },
    )
    return () => {
      active = false
    }
  }, [])

  async function reloadEmail() {
    const loaded = await getMyProfile()
    setProfile(loaded)
    await refresh()
  }

  async function handleSave(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (fields === null) return
    setSaving(true)
    setSaved(false)
    setError(null)
    try {
      const updated = await updateMyProfile(toProfileDetails(fields))
      setProfile(updated)
      setFields(toFields(updated))
      setSaved(true)
    } catch (caught) {
      setError(caught)
    } finally {
      setSaving(false)
    }
  }

  async function handleDelete() {
    if (!window.confirm(texts.myProfile.confirmDelete)) return
    setError(null)
    try {
      await deleteMyProfile()
      await refresh()
      navigate('/')
    } catch (caught) {
      setError(caught)
    }
  }

  if (profile === null || fields === null) {
    return error === null ? (
      <p className="muted">{texts.admin.loading}</p>
    ) : (
      <p role="alert" className="alert alert-error">
        {errorText(texts, error)}
      </p>
    )
  }

  return (
    <section>
      <h2>{texts.myProfile.title}</h2>
      <div className="field">
        <span>{texts.register.name}</span>
        <p>
          <strong>{profile.name}</strong>
        </p>
      </div>
      <div className="field">
        <span>{texts.register.phone}</span>
        <p>
          <strong>{profile.phone}</strong>
        </p>
        <small className="muted">{texts.myProfile.fixedHint}</small>
      </div>
      <EmailSection email={profile.email} onChanged={reloadEmail} />

      <form className="form" onSubmit={handleSave}>
        <ProfileFields value={fields} onChange={(change) => setFields((current) => (current === null ? current : change(current)))} />
        {error !== null && (
          <p role="alert" className="alert alert-error">
            {errorText(texts, error)}
          </p>
        )}
        {saved && (
          <p role="status" className="alert alert-success">
            {texts.myProfile.saved}
          </p>
        )}
        <button type="submit" disabled={saving}>
          {texts.myProfile.save}
        </button>
      </form>

      <h3>{texts.myProfile.deleteTitle}</h3>
      <p className="muted">{texts.myProfile.deleteText}</p>
      <button type="button" className="button-danger" onClick={() => void handleDelete()}>
        {texts.myProfile.delete}
      </button>
    </section>
  )
}
