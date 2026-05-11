import { Link } from 'react-router-dom';
import useAuth from '../context/useAuth';

const cards = [
  { title: 'Restaurants', to: '/restaurants', description: 'Manage restaurant records.' },
  { title: 'Categories', to: '/categories', description: 'Organize menu categories.' },
  { title: 'Menu Items', to: '/menu-items', description: 'Add and update menu items.' },
  { title: 'Orders', to: '/orders', description: 'Track customer orders.' },
  { title: 'Employees', to: '/employees', description: 'Manage staff records.' },
  { title: 'Reviews', to: '/reviews', description: 'View restaurant feedback.' }
];

export default function DashboardPage() {
  const { user } = useAuth();

  return (
    <div className="page-shell">
      <section className="hero-strip">
        <div>
          <p className="eyebrow">Welcome back</p>
          <h1>{user ? `${user.firstName} ${user.lastName}` : 'Dashboard'}</h1>
          <p>Use the links below to manage every backend model from the React frontend.</p>
        </div>
      </section>
      <section className="grid dashboard-grid">
        {cards.map((card) => (
          <Link key={card.to} to={card.to} className="card dashboard-card">
            <h2>{card.title}</h2>
            <p>{card.description}</p>
          </Link>
        ))}
      </section>
    </div>
  );
}
