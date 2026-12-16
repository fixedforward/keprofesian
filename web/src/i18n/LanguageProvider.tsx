import { useEffect, useState } from 'react'
import type { ReactNode } from 'react'
import { defaultLanguage, isLanguage, LanguageContext } from './useLanguage'
import type { Language } from './useLanguage'

export const languageStorageKey = 'language'

function savedLanguage(): Language {
  try {
    const saved = localStorage.getItem(languageStorageKey)
    return isLanguage(saved) ? saved : defaultLanguage
  } catch {
    return defaultLanguage
  }
}

export function LanguageProvider({ children }: { children: ReactNode }) {
  const [language, setLanguage] = useState<Language>(savedLanguage)

  useEffect(() => {
    document.documentElement.lang = language
    try {
      localStorage.setItem(languageStorageKey, language)
    } catch {
      // Storage can be blocked, e.g. in a private window; the choice then lasts only this visit.
    }
  }, [language])

  return <LanguageContext.Provider value={{ language, setLanguage }}>{children}</LanguageContext.Provider>
}
