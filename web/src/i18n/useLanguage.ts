import { createContext, useContext } from 'react'
import { en } from './en'
import { id } from './id'
import type { Texts } from './id'

export const languages = { id, en } satisfies Record<string, Texts>

export type Language = keyof typeof languages

export const defaultLanguage: Language = 'id'

export function isLanguage(value: unknown): value is Language {
  return typeof value === 'string' && Object.hasOwn(languages, value)
}

interface LanguageContextValue {
  language: Language
  setLanguage: (language: Language) => void
}

export const LanguageContext = createContext<LanguageContextValue>({
  language: defaultLanguage,
  setLanguage: () => {},
})

export function useLanguage() {
  return useContext(LanguageContext)
}

export function useTexts(): Texts {
  return languages[useLanguage().language]
}

export function categoryText(texts: Texts, category: string) {
  return texts.categories[category] ?? category
}
