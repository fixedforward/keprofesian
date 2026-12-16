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
}

export interface AdminProfile {
  id: number
  name: string
  phone: string
  businessField: string
  status: 'Active' | 'Removed'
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
