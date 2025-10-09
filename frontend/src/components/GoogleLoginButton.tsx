import { GoogleLogin } from '@react-oauth/google';
import { useAuth } from '../context/AuthContext';

interface GoogleLoginButtonProps {
  onSuccess?: (response: any) => void;
  onError?: () => void;
}

export default function GoogleLoginButton({ onSuccess, onError }: GoogleLoginButtonProps) {
  const { googleLogin } = useAuth();

  const handleSuccess = async (credentialResponse: any) => {
    try {
      if (credentialResponse.credential) {
        await googleLogin(credentialResponse.credential);
        console.log('Google login successful');
        onSuccess?.(credentialResponse);
      }
    } catch (error) {
      console.error('Google login error:', error);
      onError?.();
    }
  };

  const handleError = () => {
    console.error('Google login failed');
    onError?.();
  };

  return (
    <div className="w-full">
      <GoogleLogin
        onSuccess={handleSuccess}
        onError={handleError}
        theme="outline"
        size="large"
        text="continue_with"
        width="100%"
      />
    </div>
  );
}
