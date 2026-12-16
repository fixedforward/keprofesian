import type { ProfileDetails, ProfileLink } from './api'

export interface ProfileFieldsState {
  company: string
  businessField: string
  jobTitle: string
  address: string
  certification: string
  hobby: string
  links: ProfileLink[]
}

export const emptyProfileFields: ProfileFieldsState = {
  company: '',
  businessField: '',
  jobTitle: '',
  address: '',
  certification: '',
  hobby: '',
  links: [],
}

export function optional(value: string) {
  const trimmed = value.trim()
  return trimmed === '' ? undefined : trimmed
}

export function toProfileDetails(fields: ProfileFieldsState): ProfileDetails {
  return {
    company: optional(fields.company),
    businessField: fields.businessField,
    jobTitle: optional(fields.jobTitle),
    address: optional(fields.address),
    certification: optional(fields.certification),
    hobby: optional(fields.hobby),
    links: fields.links
      .map((link) => ({ label: link.label.trim(), url: link.url.trim() }))
      .filter((link) => link.url !== ''),
  }
}
