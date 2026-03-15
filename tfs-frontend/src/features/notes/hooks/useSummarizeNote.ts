import { useMutation } from '@tanstack/react-query';
import { notesApi } from '../api/notes-api';

export const useSummarizeNote = () => {
  return useMutation({
    mutationFn: ({ title, content }: { title: string; content?: string }) =>
      notesApi.summarize(title, content),
  });
};
