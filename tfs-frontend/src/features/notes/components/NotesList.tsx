import { useState } from 'react';
import { useNotes } from '../hooks/useNotes';
import { useUpdateNote } from '../hooks/useUpdateNote';
import { useDeleteNote } from '../hooks/useDeleteNote';
import { useSummarizeNote } from '../hooks/useSummarizeNote';
import { Pagination } from './Pagination';
import type { Note, NotesQuery } from '../types';

type NotesListProps = {
  query: NotesQuery;
  onPageChange: (page: number) => void;
};

export const NotesList = ({ query, onPageChange }: NotesListProps) => {
  const { data, isLoading, isError } = useNotes(query);
  const [editingNote, setEditingNote] = useState<Note | null>(null);

  if (isLoading) return <div className="loading">Loading notes...</div>;
  if (isError) return <div className="error-banner">Failed to load notes.</div>;

  if (!data?.items.length) {
    return <p className="empty-state">No notes yet. Create your first note!</p>;
  }

  return (
    <>
      <div className="notes-list">
        {data.items.map((note) =>
          editingNote?.id === note.id ? (
            <EditNoteCard
              key={note.id}
              note={note}
              onCancel={() => setEditingNote(null)}
              onSaved={() => setEditingNote(null)}
            />
          ) : (
            <NoteCard
              key={note.id}
              note={note}
              onEdit={() => setEditingNote(note)}
            />
          )
        )}
      </div>
      <Pagination
        page={data.page}
        totalPages={data.totalPages}
        hasPreviousPage={data.hasPreviousPage}
        hasNextPage={data.hasNextPage}
        onPageChange={onPageChange}
      />
    </>
  );
};

type NoteCardProps = {
  note: Note;
  onEdit: () => void;
};

const NoteCard = ({ note, onEdit }: NoteCardProps) => {
  const deleteNote = useDeleteNote();

  const handleDelete = () => {
    if (window.confirm('Are you sure you want to delete this note?')) {
      deleteNote.mutate(note.id);
    }
  };

  return (
    <div className="note-card">
      <div className="note-card-header">
        <h3>{note.title}</h3>
        <div className="note-actions">
          <button className="btn-icon" onClick={onEdit} title="Edit">
            Edit
          </button>
          <button
            className="btn-icon btn-danger"
            onClick={handleDelete}
            disabled={deleteNote.isPending}
            title="Delete"
          >
            {deleteNote.isPending ? '...' : 'Delete'}
          </button>
        </div>
      </div>
      {note.content && <p>{note.content}</p>}
      {note.summary && (
        <div className="note-summary">
          <p className="summary-text">{note.summary}</p>
        </div>
      )}
      {note.hashtags.length > 0 && (
        <div className="summary-hashtags">
          {note.hashtags.map((tag) => (
            <span key={tag} className="hashtag">#{tag}</span>
          ))}
        </div>
      )}
      <span className="note-date">
        {new Date(note.createdAt).toLocaleDateString()}
      </span>
    </div>
  );
};

type EditNoteCardProps = {
  note: Note;
  onCancel: () => void;
  onSaved: () => void;
};

const EditNoteCard = ({ note, onCancel, onSaved }: EditNoteCardProps) => {
  const [title, setTitle] = useState(note.title);
  const [content, setContent] = useState(note.content ?? '');
  const [summary, setSummary] = useState(note.summary ?? '');
  const [hashtags, setHashtags] = useState(note.hashtags.join(' '));
  const updateNote = useUpdateNote();
  const summarize = useSummarizeNote();

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    const parsedHashtags = hashtags
      .split(/[\s,]+/)
      .map((t) => t.trim())
      .filter((t) => t.length > 0)
      .map((t) => t.replace(/^#+/, ''));

    updateNote.mutate(
      {
        id: note.id,
        title,
        content: content || undefined,
        summary: summary || undefined,
        hashtags: parsedHashtags,
      },
      { onSuccess: onSaved }
    );
  };

  const handleAiSummary = () => {
    summarize.mutate(
      { title, content },
      {
        onSuccess: (data) => {
          setSummary(data.summary);
          setHashtags(data.hashtags.join(' '));
        },
      }
    );
  };

  return (
    <div className="note-card editing">
      <form onSubmit={handleSubmit}>
        <div className="form-group">
          <label>Title</label>
          <input
            type="text"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            required
            maxLength={200}
          />
        </div>
        <div className="form-group">
          <label>Content</label>
          <textarea
            value={content}
            onChange={(e) => setContent(e.target.value)}
            rows={3}
            maxLength={10000}
          />
        </div>
        <div className="form-group">
          <div className="summary-label-row">
            <label>Summary</label>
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
            value={summary}
            onChange={(e) => setSummary(e.target.value)}
            rows={2}
            maxLength={2000}
            placeholder="Write a summary or generate one with AI"
          />
          {summarize.isError && (
            <span className="error">AI summary unavailable. Make sure Ollama is running.</span>
          )}
        </div>
        <div className="form-group">
          <label>Hashtags</label>
          <input
            type="text"
            value={hashtags}
            onChange={(e) => setHashtags(e.target.value)}
            placeholder="tag1 tag2 tag3"
          />
        </div>
        <div className="edit-actions">
          <button type="submit" disabled={updateNote.isPending}>
            {updateNote.isPending ? 'Saving...' : 'Save'}
          </button>
          <button type="button" className="btn-secondary" onClick={onCancel}>
            Cancel
          </button>
        </div>
        {updateNote.isError && (
          <span className="error">Failed to update note.</span>
        )}
      </form>
    </div>
  );
};
