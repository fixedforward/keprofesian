import { useState } from 'react'
import type { FormEvent } from 'react'
import { errorText } from './errorText'
import { useTexts } from './i18n/useLanguage'
import { Field } from './ProfileFields'

interface CodeFormProps {
  sentText: string
  onSubmit: (code: string) => Promise<void>
  onResend: () => Promise<void>
}

export function CodeForm({ sentText, onSubmit, onResend }: CodeFormProps) {
  const texts = useTexts()
  const [code, setCode] = useState('')
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<unknown>(null)
  const [resent, setResent] = useState(false)

  async function run(action: () => Promise<void>, afterSuccess?: () => void) {
    setBusy(true)
    setError(null)
    setResent(false)
    try {
      await action()
      afterSuccess?.()
    } catch (caught) {
      setError(caught)
    } finally {
      setBusy(false)
    }
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    void run(() => onSubmit(code.trim()))
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <p role="status" className="alert alert-success">
        {resent ? texts.code.resent : sentText}
      </p>
      <Field label={texts.code.label} required>
        {(props) => (
          <input
            {...props}
            required
            inputMode="numeric"
            autoComplete="one-time-code"
            pattern="[0-9]*"
            value={code}
            onChange={(e) => setCode(e.target.value)}
          />
        )}
      </Field>
      {error !== null && (
        <p role="alert" className="alert alert-error">
          {errorText(texts, error)}
        </p>
      )}
      <div className="form-actions">
        <button type="submit" disabled={busy}>
          {texts.code.submit}
        </button>
        <button type="button" className="button-secondary" disabled={busy} onClick={() => void run(onResend, () => setResent(true))}>
          {texts.code.resend}
        </button>
      </div>
    </form>
  )
}
