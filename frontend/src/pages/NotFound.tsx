import { Link } from 'react-router-dom';

export function NotFound() {
  return (
      <div>
          <h2>404 - Page Not Found</h2>
          <p>The page you are looking for doesn't exist or has been moved.</p>
          <Link to="/">Return to Home</Link>
      </div>
  );
}