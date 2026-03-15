import { useState, useEffect } from 'react';

type NotesSearchProps = {
  value: string;
  onChange: (value: string) => void;
};

export const NotesSearch = ({ value, onChange }: NotesSearchProps) => {
  const [input, setInput] = useState(value);

  useEffect(() => {
    const timeout = setTimeout(() => {
      onChange(input);
    }, 300);
    return () => clearTimeout(timeout);
  }, [input, onChange]);

  useEffect(() => {
    setInput(value);
  }, [value]);

  return (
    <div className="notes-search">
      <input
        type="text"
        placeholder="Search notes..."
        value={input}
        onChange={(e) => setInput(e.target.value)}
      />
    </div>
  );
};
