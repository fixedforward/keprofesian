import type { Language } from './i18n/useLanguage'

export interface ProfileLink {
  label: string
  url: string
}

export interface ProfileCard {
  id: number
  name: string
  company: string | null
  businessField: string
  jobTitle: string | null
  address: string | null
  phone: string
  email: string
  hobby: string | null
  certification: string | null
  links: ProfileLink[]
}

export interface RegistrationRequest {
  name: string
  phone: string
  email: string
  company?: string
  businessField: string
  jobTitle?: string
  address?: string
  certification?: string
  hobby?: string
  links: ProfileLink[]
  consent: boolean
  language: Language
}

export interface ProfileDetails {
  company?: string
  businessField: string
  jobTitle?: string
  address?: string
  certification?: string
  hobby?: string
  links: ProfileLink[]
}

export interface MyProfile {
  name: string
  phone: string
  email: string
  company: string | null
  businessField: string
  jobTitle: string | null
  address: string | null
  certification: string | null
  hobby: string | null
  links: ProfileLink[]
}

export type Me = { role: 'Admin'; email: string } | { role: 'Member'; email: string; name: string }

export interface AdminProfile {
  id: number
  name: string
  phone: string
  businessField: string
  status: 'Active' | 'Removed' | 'Pending'
}

export interface MasterListRowError {
  row: number
  reason: string
}

export interface MasterListImportResult {
  added: number
  updated: number
  deactivated: number
  errors: MasterListRowError[]
}

export class ApiError extends Error {
  status: number
  code: string | undefined

  constructor(status: number, code?: string) {
    super(code ?? `HTTP ${status}`)
    this.name = 'ApiError'
    this.status = status
    this.code = code
  }
}

async function request(path: string, init: RequestInit = {}) {
  const response = await fetch(path, { credentials: 'same-origin', ...init })
  if (!response.ok) {
    const problem = await response.json().catch(() => null)
    throw new ApiError(response.status, typeof problem?.code === 'string' ? problem.code : undefined)
  }
  return response
}

function sendJson(method: string, body: unknown): RequestInit {
  return {
    method,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  }
}

export async function searchProfiles(q: string, category: string): Promise<ProfileCard[]> {
  const params = new URLSearchParams()
  if (q) params.set('q', q)
  if (category) params.set('category', category)
  const query = params.toString()
  const response = await request(query ? `/api/profiles?${query}` : '/api/profiles')
  return response.json()
}

export async function getCategories(): Promise<string[]> {
  const response = await request('/api/categories')
  return response.json()
}

export async function register(registration: RegistrationRequest): Promise<{ id: number }> {
  const response = await request('/api/registrations', sendJson('POST', registration))
  return response.json()
}

export async function verifyRegistration(id: number, code: string): Promise<void> {
  await request(`/api/registrations/${id}/verify`, sendJson('POST', { code }))
}

export async function me(): Promise<Me | null> {
  try {
    const response = await request('/api/me')
    return await response.json()
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) return null
    throw error
  }
}

export async function logout(): Promise<void> {
  await request('/api/me/logout', { method: 'POST' })
}

export async function requestLoginCode(identifier: string, language: Language): Promise<void> {
  await request('/api/members/login/code', sendJson('POST', { identifier, language }))
}

export async function memberLogin(identifier: string, code: string): Promise<void> {
  await request('/api/members/login', sendJson('POST', { identifier, code }))
}

export async function getMyProfile(): Promise<MyProfile> {
  const response = await request('/api/me/profile')
  return response.json()
}

export async function updateMyProfile(details: ProfileDetails): Promise<MyProfile> {
  const response = await request('/api/me/profile', sendJson('PUT', details))
  return response.json()
}

export async function deleteMyProfile(): Promise<void> {
  await request('/api/me/profile', { method: 'DELETE' })
}

export async function requestEmailChangeCode(newEmail: string, language: Language): Promise<void> {
  await request('/api/me/email/code', sendJson('POST', { newEmail, language }))
}

export async function confirmEmailChange(code: string): Promise<void> {
  await request('/api/me/email', sendJson('POST', { code }))
}

export async function adminLogin(email: string, password: string): Promise<void> {
  await request('/api/admin/login', sendJson('POST', { email, password }))
}

export async function adminDevLogin(): Promise<void> {
  await request('/api/admin/dev-login', { method: 'POST' })
}

export async function adminLogout(): Promise<void> {
  await request('/api/admin/logout', { method: 'POST' })
}

export async function adminMe(): Promise<{ email: string }> {
  const response = await request('/api/admin/me')
  return response.json()
}

export async function uploadMasterList(file: File): Promise<MasterListImportResult> {
  const body = new FormData()
  body.append('file', file)
  const response = await request('/api/admin/master-list', { method: 'POST', body })
  return response.json()
}

export async function getAdminProfiles(): Promise<AdminProfile[]> {
  const response = await request('/api/admin/profiles')
  return response.json()
}

export async function removeProfile(id: number): Promise<void> {
  await request(`/api/admin/profiles/${id}`, { method: 'DELETE' })
}
