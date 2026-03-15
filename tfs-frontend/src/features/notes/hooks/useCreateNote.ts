import { useMutation, useQueryClient } from '@tanstack/react-query';
import { notesApi } from '../api/notes-api';

export const useCreateNote = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: notesApi.create,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['notes'] });
    },
  });
};
