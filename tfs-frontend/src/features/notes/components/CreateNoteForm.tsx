import { useForm } from 'react-hook-form';
import { useCreateNote } from '../hooks/useCreateNote';
import { useSummarizeNote } from '../hooks/useSummarizeNote';
import type { CreateNoteFormData } from '../types';

type CreateNoteFormProps = {
  onClose: () => void;
};

export const CreateNoteForm = ({ onClose }: CreateNoteFormProps) => {
  const createNote = useCreateNote();
  const summarize = useSummarizeNote();

  const {
    register,
    handleSubmit,
    reset,
    setValue,
    getValues,
    formState: { errors },
  } = useForm<CreateNoteFormData>();

  const onSubmit = (data: CreateNoteFormData) => {
    const hashtags = data.hashtags
      ? data.hashtags
          .split(/[\s,]+/)
          .map((t) => t.trim())
          .filter((t) => t.length > 0)
          .map((t) => t.replace(/^#+/, ''))
      : undefined;

    createNote.mutate(
      { ...data, hashtags },
      {
        onSuccess: () => {
          reset();
          onClose();
        },
      }
    );
  };

  const handleAiSummary = () => {
    const title = getValues('title');
    const content = getValues('content');
    if (!title) return;

    summarize.mutate(
      { title, content },
      {
        onSuccess: (data) => {
          setValue('summary', data.summary);
          setValue('hashtags', data.hashtags.join(' '));
        },
      }
    );
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="create-note-form">
      <div className="form-group">
        <label htmlFor="title">Title</label>
        <input
          id="title"
          type="text"
          {...register('title', {
            required: 'Title is required',
            maxLength: {
              value: 200,
              message: 'Title must be 200 characters or less',
            },
          })}
        />
        {errors.title && <span className="error">{errors.title.message}</span>}
      </div>

      <div className="form-group">
        <label htmlFor="content">Content</label>
        <textarea
          id="content"
          rows={4}
          {...register('content', {
            maxLength: {
              value: 10000,
              message: 'Content must be 10,000 characters or less',
            },
          })}
        />
        {errors.content && <span className="error">{errors.content.message}</span>}
      </div>

      <div className="form-group">
        <div className="summary-label-row">
          <label htmlFor="summary">Summary</label>
          <button
            type="button"
            className="btn-icon btn-ai"
            onClick={handleAiSummary}
            disabled={summarize.isPending}
          >
            {summarize.isPending ? 'Generating...' : 'Generate with AI'}
          </button>
        </div>
        {summarize.isPending && (
          <div className="ai-progress">
            <div className="ai-progress-bar">
              <div className="ai-progress-bar-fill" />
            </div>
            <span>Analyzing with AI...</span>
          </div>
        )}
        <textarea
          id="summary"
          rows={2}
          placeholder="Write a summary or generate one with AI"
          {...register('summary', {
            maxLength: {
              value: 2000,
              message: 'Summary must be 2,000 characters or less',
            },
          })}
        />
        {errors.summary && <span className="error">{errors.summary.message}</span>}
        {summarize.isError && (
          <span className="error">AI summary unavailable. Make sure Ollama is running.</span>
        )}
      </div>

      <div className="form-group">
        <label htmlFor="hashtags">Hashtags</label>
        <input
          id="hashtags"
          type="text"
          placeholder="tag1 tag2 tag3"
          {...register('hashtags')}
        />
      </div>

      {createNote.isError && (
        <div className="error-banner">Failed to create note.</div>
      )}

      <div className="modal-actions">
        <button type="submit" disabled={createNote.isPending}>
          {createNote.isPending ? 'Creating...' : 'Create Note'}
        </button>
        <button type="button" className="btn-secondary" onClick={onClose}>
          Cancel
        </button>
      </div>
    </form>
  );
};
