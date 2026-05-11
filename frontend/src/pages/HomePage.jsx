import { Link } from 'react-router-dom';

export default function HomePage() {
  return (
    <div className="page-shell hero-home">
      <section className="hero-banner card">
        <p className="eyebrow">Frontend Integration with Backend</p>
        <h1>Restaurant Management System</h1>
        <p>
          Register, log in, and manage restaurants, categories, menu items, orders,
          employees, and reviews through a React frontend connected to your ASP.NET Core API.
        </p>
        <div className="button-row">
          <Link to="/register" className="button">Get Started</Link>
          <Link to="/login" className="button secondary">Login</Link>
        </div>
      </section>
    </div>
  );
}
