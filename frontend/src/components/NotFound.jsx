import { Link } from 'react-router-dom';

export default function NotFound() {
  return (
    <div className="page-shell center-shell">
      <div className="card narrow-card">
        <h1>404</h1>
        <p>The page you requested does not exist.</p>
        <Link className="button" to="/dashboard">Go to dashboard</Link>
      </div>
    </div>
  );
}
