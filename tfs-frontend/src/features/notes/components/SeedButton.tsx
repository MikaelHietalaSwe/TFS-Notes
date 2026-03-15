import { useSeedNotes } from '../hooks/useSeedNotes';

export const SeedButton = () => {
  const seed = useSeedNotes();

  if (seed.isSuccess) return null;

  return (
    <div className="seed-section-inline">
      <button
        type="button"
        className="btn-secondary"
        onClick={() => seed.mutate()}
        disabled={seed.isPending}
      >
        {seed.isPending ? 'Loading...' : 'Load Demo Data'}
      </button>
      {seed.isError && <span className="error">Failed to seed demo data.</span>}
    </div>
  );
};
