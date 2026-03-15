import { apiClient } from '../../../lib/api-client';
import type { AuthResponse, RegisterRequest } from '../types';

export const register = async (data: RegisterRequest): Promise<AuthResponse> => {
  const response = await apiClient.post<AuthResponse>('/auth/register', data);
  return response.data;
};
