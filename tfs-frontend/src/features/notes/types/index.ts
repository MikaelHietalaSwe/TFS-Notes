export type Note = {
  id: number;
  title: string;
  content: string | null;
  createdAt: string;
  updatedAt: string | null;
  summary: string | null;
  hashtags: string[];
};

export type CreateNoteRequest = {
  title: string;
  content?: string;
  summary?: string;
  hashtags?: string[];
};

export type UpdateNoteRequest = {
  id: number;
  title: string;
  content?: string;
  summary?: string;
  hashtags?: string[];
};

export type NotesQuery = {
  search?: string;
  sortBy?: 'title' | 'createdAt' | 'updatedAt';
  sortDescending?: boolean;
  page?: number;
  pageSize?: number;
};

export type PaginatedResponse<T> = {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
};

export type CreateNoteFormData = {
  title: string;
  content?: string;
  summary?: string;
  hashtags?: string;
};

export type AiSummaryResult = {
  summary: string;
  hashtags: string[];
};
