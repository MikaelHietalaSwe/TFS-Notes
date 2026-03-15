import { useState, useCallback } from "react";
import { Modal } from "../../components/Modal";
import { CreateNoteForm } from "./components/CreateNoteForm";
import { NotesList } from "./components/NotesList";
import { NotesSearch } from "./components/NotesSearch";
import { NotesSort } from "./components/NotesSort";
import { OllamaStatus } from "./components/OllamaStatus";
import { SeedButton } from "./components/SeedButton";
import type { NotesQuery } from "./types";

export const NotesPage = () => {
  const [showModal, setShowModal] = useState(false);
  const [query, setQuery] = useState<NotesQuery>({
    search: "",
    sortBy: "createdAt",
    sortDescending: true,
    page: 1,
    pageSize: 10,
  });

  const handleSearchChange = useCallback((search: string) => {
    setQuery((prev) => ({ ...prev, search, page: 1 }));
  }, []);

  const handleSortChange = useCallback(
    (sortBy: string, sortDescending: boolean) => {
      setQuery((prev) => ({
        ...prev,
        sortBy: sortBy as NotesQuery["sortBy"],
        sortDescending,
        page: 1,
      }));
    },
    [],
  );

  const handlePageChange = useCallback((page: number) => {
    setQuery((prev) => ({ ...prev, page }));
  }, []);

  return (
    <div className="notes-page">
      <div className="notes-header">
        <h1>My Notes</h1>
        <div className="notes-header-actions">
          <OllamaStatus />
          <SeedButton />
          <button onClick={() => setShowModal(true)}>+ New Note</button>
        </div>
      </div>
      {showModal && (
        <Modal title="Create Note" onClose={() => setShowModal(false)}>
          <CreateNoteForm onClose={() => setShowModal(false)} />
        </Modal>
      )}
      <div className="notes-toolbar">
        <NotesSearch value={query.search ?? ""} onChange={handleSearchChange} />
        <NotesSort
          sortBy={query.sortBy ?? "createdAt"}
          sortDescending={query.sortDescending ?? true}
          onSortChange={handleSortChange}
        />
      </div>
      <NotesList query={query} onPageChange={handlePageChange} />
    </div>
  );
};
