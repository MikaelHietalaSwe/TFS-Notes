import { useQuery, keepPreviousData } from '@tanstack/react-query';
import { notesApi } from '../api/notes-api';
import type { NotesQuery } from '../types';

export const useNotes = (query: NotesQuery) => {
  return useQuery({
    queryKey: ['notes', query],
    queryFn: () => notesApi.getAll(query),
    placeholderData: keepPreviousData,
  });
};
