import { useId, useState } from 'react'
import type { FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { ApiError, register } from '../api'
import type { ProfileLink, RegistrationRequest } from '../api'
import { useCategories } from '../useCategories'

const genericError = 'Terjadi kesalahan. Coba lagi.'

const errorTexts: Record<string, string> = {
  no_master_match: 'Nomor telepon dan nama tidak cocok dengan data jemaat. Hubungi sekretariat gereja.',
  already_registered: 'Nomor ini sudah terdaftar.',
  invalid_phone: 'Nomor telepon tidak valid.',
}

interface FormState {
  name: string
  phone: string
  email: string
  company: string
  businessField: string
  jobTitle: string
  address: string
  certification: string
  hobby: string
  links: ProfileLink[]
  consent: boolean
}

type TextField = Exclude<keyof FormState, 'links' | 'consent'>

const emptyForm: FormState = {
  name: '',
  phone: '',
  email: '',
  company: '',
  businessField: '',
  jobTitle: '',
  address: '',
  certification: '',
  hobby: '',
  links: [],
  consent: false,
}

function optional(value: string) {
  const trimmed = value.trim()
  return trimmed === '' ? undefined : trimmed
}

function toRequest(form: FormState): RegistrationRequest {
  return {
    name: form.name.trim(),
    phone: form.phone.trim(),
    email: optional(form.email),
    company: optional(form.company),
    businessField: form.businessField,
    jobTitle: optional(form.jobTitle),
    address: optional(form.address),
    certification: optional(form.certification),
    hobby: optional(form.hobby),
    links: form.links
      .map((link) => ({ label: link.label.trim(), url: link.url.trim() }))
      .filter((link) => link.url !== ''),
    consent: form.consent,
  }
}

function errorText(error: unknown) {
  return (error instanceof ApiError && error.code && errorTexts[error.code]) || genericError
}

interface FieldProps {
  label: string
  required?: boolean
  hint?: string
  children: (props: { id: string; 'aria-describedby': string | undefined }) => React.ReactNode
}

function Field({ label, required, hint, children }: FieldProps) {
  const id = useId()
  const hintId = `${id}-hint`

  return (
    <div className="field">
      <label htmlFor={id}>
        {label}
        {required && <span className="required"> *</span>}
      </label>
      {children({ id, 'aria-describedby': hint ? hintId : undefined })}
      {hint && (
        <small id={hintId} className="muted">
          {hint}
        </small>
      )}
    </div>
  )
}

export function RegisterPage() {
  const categories = useCategories()
  const [form, setForm] = useState<FormState>(emptyForm)
  const [submitting, setSubmitting] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [registered, setRegistered] = useState(false)

  function setText(field: TextField, value: string) {
    setForm((current) => ({ ...current, [field]: value }))
  }

  function setLink(index: number, change: Partial<ProfileLink>) {
    setForm((current) => ({
      ...current,
      links: current.links.map((link, i) => (i === index ? { ...link, ...change } : link)),
    }))
  }

  function addLink() {
    setForm((current) => ({ ...current, links: [...current.links, { label: '', url: '' }] }))
  }

  function removeLink(index: number) {
    setForm((current) => ({ ...current, links: current.links.filter((_, i) => i !== index) }))
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSubmitting(true)
    setError(null)
    try {
      await register(toRequest(form))
      setRegistered(true)
    } catch (caught) {
      setError(errorText(caught))
    } finally {
      setSubmitting(false)
    }
  }

  if (registered) {
    return (
      <section>
        <h2>Daftarkan profil profesi</h2>
        <p role="status" className="alert alert-success">
          Pendaftaran berhasil.
        </p>
        <p>
          <Link to="/">Lihat direktori</Link>
        </p>
      </section>
    )
  }

  return (
    <section>
      <h2>Daftarkan profil profesi</h2>
      <form className="form" onSubmit={handleSubmit}>
        <Field label="Nama" required>
          {(props) => <input {...props} required value={form.name} onChange={(e) => setText('name', e.target.value)} />}
        </Field>
        <Field label="Telepon" required hint="Gunakan nomor yang terdaftar di data jemaat.">
          {(props) => (
            <input {...props} type="tel" required value={form.phone} onChange={(e) => setText('phone', e.target.value)} />
          )}
        </Field>
        <Field label="Email">
          {(props) => (
            <input {...props} type="email" value={form.email} onChange={(e) => setText('email', e.target.value)} />
          )}
        </Field>
        <Field label="Perusahaan/Toko">
          {(props) => <input {...props} value={form.company} onChange={(e) => setText('company', e.target.value)} />}
        </Field>
        <Field label="Bidang usaha" required>
          {(props) => (
            <select {...props} required value={form.businessField} onChange={(e) => setText('businessField', e.target.value)}>
              <option value="">Pilih bidang usaha</option>
              {categories.map((name) => (
                <option key={name} value={name}>
                  {name}
                </option>
              ))}
            </select>
          )}
        </Field>
        <Field label="Jabatan">
          {(props) => <input {...props} value={form.jobTitle} onChange={(e) => setText('jobTitle', e.target.value)} />}
        </Field>
        <Field label="Alamat lengkap">
          {(props) => <textarea {...props} rows={3} value={form.address} onChange={(e) => setText('address', e.target.value)} />}
        </Field>
        <Field label="Sertifikasi profesi">
          {(props) => (
            <input {...props} value={form.certification} onChange={(e) => setText('certification', e.target.value)} />
          )}
        </Field>
        <Field label="Hobby">
          {(props) => <input {...props} value={form.hobby} onChange={(e) => setText('hobby', e.target.value)} />}
        </Field>

        <fieldset className="links-fieldset">
          <legend>Web / IG / FB</legend>
          {form.links.map((link, index) => (
            <div className="link-row" key={index}>
              <input
                aria-label={`Label link ${index + 1}`}
                placeholder="Web / Instagram / Facebook"
                value={link.label}
                onChange={(e) => setLink(index, { label: e.target.value })}
              />
              <input
                aria-label={`URL link ${index + 1}`}
                type="url"
                placeholder="https://..."
                value={link.url}
                onChange={(e) => setLink(index, { url: e.target.value })}
              />
              <button type="button" className="button-secondary" onClick={() => removeLink(index)}>
                Hapus link
              </button>
            </div>
          ))}
          <button type="button" className="button-secondary" onClick={addLink}>
            Tambah link
          </button>
        </fieldset>

        <label className="consent">
          <input
            type="checkbox"
            checked={form.consent}
            onChange={(e) => setForm((current) => ({ ...current, consent: e.target.checked }))}
          />
          <span>Saya setuju data profil, termasuk alamat lengkap, telepon, dan email, tampil di direktori publik.</span>
        </label>

        {error && (
          <p role="alert" className="alert alert-error">
            {error}
          </p>
        )}
        <button type="submit" disabled={!form.consent || submitting}>
          Kirim
        </button>
      </form>
    </section>
  )
}
