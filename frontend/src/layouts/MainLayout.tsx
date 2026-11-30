import { NavLink, Outlet } from 'react-router-dom'
import LinkedInLogo from '/logos/InBug-White.png';

export function MainLayout() {
    return (
        <div className="app-container">
            <title>Wren Joule - Dev</title>
            <nav className="main-navigation">
                <NavLink to="/">Home</NavLink>
                <NavLink to="/weather">Weather Demo</NavLink>
                <NavLink className="right-link" to="/about">About</NavLink>
            </nav>
            <header className="app-header">
                <h1 className="app-title">Wren Joule Olson-Taylor</h1>
                <p className="app-subtitle center-mix">
                    Dev Portfolio
                    &emsp;
                    <a
                        href="https://www.linkedin.com/in/wrenjoule/"
                        title="https://www.linkedin.com/in/wrenjoule/"
                        target="_blank"
                        rel="noopener noreferrer"
                        aria-label="Visit my LinkedIn page (opens in new tab)"
                        className="logo-link">
                        <img src={LinkedInLogo} className="logo small" aria-hidden="true" />
                    </a>
                </p>
            </header>

            <main className="main-content">
                <Outlet />
            </main>

            <footer className="app-footer">
                &copy;2026
            </footer>
        </div>
    );
}