import { apiClient } from './apiClient'

export type DevTokenResponse = {
  access_token: string
  token_type: string
  expires_in: number
  tenantId: string
  companyId: string
  userId: string
}

export async function issueDevToken(email: string) {
  const { data } = await apiClient.post<DevTokenResponse>('/api/auth/dev-token', { email })
  return data
}
