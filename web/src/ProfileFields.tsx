import { useId } from 'react'
import type { ProfileLink } from './api'
import { categoryText, useTexts } from './i18n/useLanguage'
import type { ProfileFieldsState } from './profileDetails'
import { useCategories } from './useCategories'

interface FieldProps {
  label: string
  required?: boolean
  hint?: string
  children: (props: { id: string; 'aria-describedby': string | undefined }) => React.ReactNode
}

export function Field({ label, required, hint, children }: FieldProps) {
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

type TextField = Exclude<keyof ProfileFieldsState, 'links'>

interface ProfileFieldsProps {
  value: ProfileFieldsState
  onChange: (change: (current: ProfileFieldsState) => ProfileFieldsState) => void
}

export function ProfileFields({ value, onChange }: ProfileFieldsProps) {
  const texts = useTexts()
  const categories = useCategories()

  function setText(field: TextField, text: string) {
    onChange((current) => ({ ...current, [field]: text }))
  }

  function setLink(index: number, change: Partial<ProfileLink>) {
    onChange((current) => ({
      ...current,
      links: current.links.map((link, i) => (i === index ? { ...link, ...change } : link)),
    }))
  }

  function addLink() {
    onChange((current) => ({ ...current, links: [...current.links, { label: '', url: '' }] }))
  }

  function removeLink(index: number) {
    onChange((current) => ({ ...current, links: current.links.filter((_, i) => i !== index) }))
  }

  return (
    <>
      <Field label={texts.register.company}>
        {(props) => <input {...props} value={value.company} onChange={(e) => setText('company', e.target.value)} />}
      </Field>
      <Field label={texts.register.businessField} required>
        {(props) => (
          <select {...props} required value={value.businessField} onChange={(e) => setText('businessField', e.target.value)}>
            <option value="">{texts.register.chooseBusinessField}</option>
            {categories.map((name) => (
              <option key={name} value={name}>
                {categoryText(texts, name)}
              </option>
            ))}
          </select>
        )}
      </Field>
      <Field label={texts.register.jobTitle}>
        {(props) => <input {...props} value={value.jobTitle} onChange={(e) => setText('jobTitle', e.target.value)} />}
      </Field>
      <Field label={texts.register.address}>
        {(props) => <textarea {...props} rows={3} value={value.address} onChange={(e) => setText('address', e.target.value)} />}
      </Field>
      <Field label={texts.register.certification}>
        {(props) => (
          <input {...props} value={value.certification} onChange={(e) => setText('certification', e.target.value)} />
        )}
      </Field>
      <Field label={texts.register.hobby}>
        {(props) => <input {...props} value={value.hobby} onChange={(e) => setText('hobby', e.target.value)} />}
      </Field>

      <fieldset className="links-fieldset">
        <legend>{texts.register.links}</legend>
        {value.links.map((link, index) => (
          <div className="link-row" key={index}>
            <input
              aria-label={texts.register.linkLabel(index + 1)}
              placeholder={texts.register.linkLabelPlaceholder}
              value={link.label}
              onChange={(e) => setLink(index, { label: e.target.value })}
            />
            <input
              aria-label={texts.register.linkUrl(index + 1)}
              type="url"
              placeholder="https://..."
              value={link.url}
              onChange={(e) => setLink(index, { url: e.target.value })}
            />
            <button type="button" className="button-secondary" onClick={() => removeLink(index)}>
              {texts.register.removeLink}
            </button>
          </div>
        ))}
        <button type="button" className="button-secondary" onClick={addLink}>
          {texts.register.addLink}
        </button>
      </fieldset>
    </>
  )
}
