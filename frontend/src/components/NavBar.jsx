import { useEffect, useState } from 'react';
import { NavLink, Link, useLocation } from 'react-router-dom';
import useAuth from '../context/useAuth';

const linkClass = ({ isActive }) => (isActive ? 'nav-link active' : 'nav-link');

export default function NavBar() {
  const { user, logout } = useAuth();
  const roles = user?.roles ?? [];
  const primaryRole = roles[0] ?? null;
  const [menuOpen, setMenuOpen] = useState(false);
  const location = useLocation();

  useEffect(() => {
    setMenuOpen(false);
  }, [location.pathname]);

  const closeMenu = () => setMenuOpen(false);

  return (
    <header className="topbar">
      <div className="brand-block">
        <Link to="/" className="brand">RMS</Link>
        <span className="brand-subtitle">Restaurant Management System</span>
      </div>
      <button
        type="button"
        className="menu-toggle"
        aria-expanded={menuOpen}
        aria-label={menuOpen ? 'Close navigation menu' : 'Open navigation menu'}
        onClick={() => setMenuOpen((current) => !current)}
      >
        <span />
        <span />
        <span />
      </button>
      <div className={`nav-menu${menuOpen ? ' open' : ''}`}>
        <nav className="nav-links">
          <NavLink to="/" className={linkClass} onClick={closeMenu}>Home</NavLink>
          <NavLink to="/dashboard" className={linkClass} onClick={closeMenu}>Dashboard</NavLink>
          <NavLink to="/restaurants" className={linkClass} onClick={closeMenu}>Restaurants</NavLink>
          <NavLink to="/categories" className={linkClass} onClick={closeMenu}>Categories</NavLink>
          <NavLink to="/menu-items" className={linkClass} onClick={closeMenu}>Menu Items</NavLink>
          <NavLink to="/orders" className={linkClass} onClick={closeMenu}>Orders</NavLink>
          <NavLink to="/employees" className={linkClass} onClick={closeMenu}>Employees</NavLink>
          <NavLink to="/reviews" className={linkClass} onClick={closeMenu}>Reviews</NavLink>
        </nav>
        <div className="nav-actions">
          {user ? (
            <div className="user-menu">
              <span className="user-chip">
                {user.firstName} {user.lastName}
                {primaryRole && <span className="role-badge">{primaryRole}</span>}
              </span>
              <Link className="button secondary" to="/profile" onClick={closeMenu}>Profile</Link>
              <button className="button secondary" onClick={() => { closeMenu(); logout(); }}>Logout</button>
            </div>
          ) : (
            <div className="user-menu">
              <Link className="button secondary" to="/login" onClick={closeMenu}>Login</Link>
              <Link className="button" to="/register" onClick={closeMenu}>Register</Link>
            </div>
          )}
        </div>
      </div>
    </header>
  );
}
