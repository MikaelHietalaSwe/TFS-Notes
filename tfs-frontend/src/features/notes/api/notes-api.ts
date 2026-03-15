import { apiClient } from '../../../lib/api-client';
import type {
  AiSummaryResult,
  CreateNoteRequest,
  Note,
  NotesQuery,
  PaginatedResponse,
  UpdateNoteRequest,
} from '../types';

export const notesApi = {
  getAll: async (query: NotesQuery): Promise<PaginatedResponse<Note>> => {
    const response = await apiClient.get<PaginatedResponse<Note>>('/notes', { params: query });
    return response.data;
  },

  create: async (data: CreateNoteRequest): Promise<Note> => {
    const response = await apiClient.post<Note>('/notes', data);
    return response.data;
  },

  update: async ({ id, ...data }: UpdateNoteRequest): Promise<Note> => {
    const response = await apiClient.put<Note>(`/notes/${id}`, data);
    return response.data;
  },

  delete: async (id: number): Promise<void> => {
    await apiClient.delete(`/notes/${id}`);
  },

  summarize: async (title: string, content?: string): Promise<AiSummaryResult> => {
    const response = await apiClient.post<AiSummaryResult>('/notes/summarize', { title, content });
    return response.data;
  },

  seed: async (): Promise<void> => {
    await apiClient.post('/notes/seed');
  },
};
