import LinkedInLogo from '/logos/InBug-White.png';
import GithubLogo from '/logos/GitHub_Invertocat_White.svg';
import { Outlet } from 'react-router-dom'
import { Navigation } from '../layouts/Navigation'

export function MainLayout() {

    
    return (
        <div className="app-container">
            <title>Wren Joule - Dev</title>
            <Navigation/>
            <header className="app-header">
                <h1 className="app-title">Wren Joule Olson-Taylor</h1>
                <p className="app-subtitle center-mix">
                    <span>Dev Portfolio</span>
                    <a
                        href="https://www.linkedin.com/in/wrenjoule/"
                        title="https://www.linkedin.com/in/wrenjoule/"
                        target="_blank"
                        rel="noopener noreferrer"
                        aria-label="Visit my LinkedIn page (opens in new tab)"
                        className="logo-link">
                        <img src={LinkedInLogo} className="logo small" aria-hidden="true" />
                    </a>
                    <a
                        href="https://github.com/WrenderedContent/WrenJouleDevPortfolio"
                        title="https://github.com/WrenderedContent/WrenJouleDevPortfolio"
                        target="_blank"
                        rel="noopener noreferrer"
                        aria-label="Go to GitHub repo for this project (opens in new tab)"
                        className="logo-link">
                        <img src={GithubLogo} className="logo small" aria-hidden="true" />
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