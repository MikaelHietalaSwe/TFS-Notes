import { useMutation, useQueryClient } from '@tanstack/react-query';
import { notesApi } from '../api/notes-api';

export const useUpdateNote = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: notesApi.update,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['notes'] });
    },
  });
};
