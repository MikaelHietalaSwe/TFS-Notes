import { useQuery } from '@tanstack/react-query';
import axios from 'axios';

type OllamaStatusResult = {
  ready: boolean;
  model?: string;
  message: string;
};

const checkOllamaStatus = async (): Promise<OllamaStatusResult> => {
  const response = await axios.get<OllamaStatusResult>('/api/ollama/status');
  return response.data;
};

export const OllamaStatus = () => {
  const { data, isLoading } = useQuery({
    queryKey: ['ollama-status'],
    queryFn: checkOllamaStatus,
    refetchInterval: (query) => (query.state.data?.ready ? false : 10000),
    staleTime: 30000,
  });

  if (isLoading) return null;

  if (!data) return null;

  return (
    <div className={`ollama-status ${data.ready ? 'ready' : 'pending'}`}>
      <span className="ollama-dot" />
      {data.ready
        ? `AI ready (${data.model})`
        : 'AI model loading...'}
    </div>
  );
};
