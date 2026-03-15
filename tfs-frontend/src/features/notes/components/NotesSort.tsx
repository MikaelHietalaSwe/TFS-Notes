type NotesSortProps = {
  sortBy: string;
  sortDescending: boolean;
  onSortChange: (sortBy: string, sortDescending: boolean) => void;
};

export const NotesSort = ({ sortBy, sortDescending, onSortChange }: NotesSortProps) => {
  return (
    <div className="notes-sort">
      <select
        value={sortBy}
        onChange={(e) => onSortChange(e.target.value, sortDescending)}
      >
        <option value="createdAt">Date Created</option>
        <option value="updatedAt">Date Updated</option>
        <option value="title">Title</option>
      </select>
      <button
        type="button"
        onClick={() => onSortChange(sortBy, !sortDescending)}
        title={sortDescending ? 'Sorted descending' : 'Sorted ascending'}
      >
        {sortDescending ? '↓' : '↑'}
      </button>
    </div>
  );
};
