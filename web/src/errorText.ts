import { ApiError } from './api'
import type { Texts } from './i18n/id'

export function errorText(texts: Texts, error: unknown) {
  return (error instanceof ApiError && error.code && texts.errors[error.code]) || texts.genericError
}

export function errorCode(error: unknown) {
  return error instanceof ApiError ? error.code : undefined
}
