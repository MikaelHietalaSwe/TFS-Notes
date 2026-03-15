import { useMutation } from '@tanstack/react-query';
import { login } from '../api/login';
import { useAuth } from '../../../hooks/useAuth';

export const useLogin = () => {
  const { setToken } = useAuth();

  return useMutation({
    mutationFn: login,
    onSuccess: (data) => {
      setToken(data.token);
    },
  });
};
