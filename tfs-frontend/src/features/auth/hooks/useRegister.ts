import { useMutation } from '@tanstack/react-query';
import { register } from '../api/register';
import { useAuth } from '../../../hooks/useAuth';

export const useRegister = () => {
  const { setToken } = useAuth();

  return useMutation({
    mutationFn: register,
    onSuccess: (data) => {
      setToken(data.token);
    },
  });
};
