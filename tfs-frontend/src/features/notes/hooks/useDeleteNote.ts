import { useMutation, useQueryClient } from '@tanstack/react-query';
import { notesApi } from '../api/notes-api';

export const useDeleteNote = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: notesApi.delete,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['notes'] });
    },
  });
};
