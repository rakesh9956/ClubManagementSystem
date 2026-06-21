import { NavLink, Outlet } from 'react-router-dom';
import './Layout.css';

export function Layout() {
  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <span className="brand-mark">CM</span>
          <div>
            <strong>Club Management</strong>
            <small>Private Club Platform</small>
          </div>
        </div>

        <nav className="nav">
          <span className="nav-section">Modules</span>
          <NavLink to="/members" className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')}>
            Membership
          </NavLink>
          <span className="nav-link disabled">Statements</span>
          <span className="nav-link disabled">Analytics</span>
          <span className="nav-link disabled">Finance</span>
        </nav>
      </aside>

      <main className="main-content">
        <Outlet />
      </main>
    </div>
  );
}
