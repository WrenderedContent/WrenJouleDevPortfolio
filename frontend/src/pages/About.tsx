import aspireLogo from '/Aspire.png';
import gitHubLogo from '/github.svg';

export function About() {
    return (
        <div>
            <p>This project is based on the Aspire ASP.NET Core + React/TSX Front End template in Visual Studio.</p>
            <a
                href="https://aspire.dev"
                target="_blank"
                rel="noopener noreferrer"
                aria-label="Visit Aspire website (opens in new tab)"
                className="logo-link"
            >
            </a>
            <h1>
                <img className="header-logo-img" src={aspireLogo} alt="Aspire logo" />
                Aspire Starter
            </h1>
            <p className="app-subtitle">Modern distributed application development</p>

            <a href="https://aspire.dev" target="_blank" rel="noopener noreferrer">
                Learn more about Aspire<span className="visually-hidden"> (opens in new tab)</span>
            </a>
            &ensp;
            <a
                href="https://github.com/microsoft/aspire"
                target="_blank"
                rel="noopener noreferrer"
                className="github-link"
                aria-label="View Aspire on GitHub (opens in new tab)"
            >
                <img src={gitHubLogo} alt="GitHub" />
            </a>
        </div>

    );
}