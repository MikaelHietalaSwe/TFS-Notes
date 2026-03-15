import { useMutation, useQueryClient } from '@tanstack/react-query';
import { notesApi } from '../api/notes-api';

export const useSeedNotes = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: notesApi.seed,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['notes'] });
    },
  });
};
