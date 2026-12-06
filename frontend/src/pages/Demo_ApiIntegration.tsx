import { useState, useEffect, useCallback, type SubmitEventHandler } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faMagnifyingGlass, faCircleInfo } from "@fortawesome/free-solid-svg-icons";
import type { ForecastSummaryDto } from '../../types/api_objects/WeatherModels';
import './WeatherPage.css'

export function Demo_ApiIntegration() {
    const { zipCode: routeZip } = useParams<{ zipCode?: string }>();
    const navigate = useNavigate();

    // Fall back to Washington DC if no zip code is in the URL
    const activeZip = routeZip && /^\d{5}$/.test(routeZip) ? routeZip : '20001';

    const [weatherData, setWeatherData] = useState<ForecastSummaryDto>();
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [useCelsius, setUseCelsius] = useState(false);
    //const [zipCode, setZipCode] = useState<string | null>(activeZip);
    const [zipInput, setZipInput] = useState(activeZip);

    const handleZipSubmit: SubmitEventHandler<HTMLFormElement> = (e) => {
        e.preventDefault();
        const cleaned = zipInput.trim().slice(0, 5);

        if (!/^\d{5}$/.test(cleaned)) {
            setError("Please enter a valid 5-digit US zip code.");
            return;
        }

        setError(null);
        navigate(`/demo/integration/${cleaned}`);
        //setZipCode(cleaned);
    };

    const fetchWeatherForecast = useCallback(async () => {
        setLoading(true);
        setError(null);

        try {
            const delay = new Promise((resolve) => setTimeout(resolve, 250));

            // Run the response, and take at least a little to return
            const [response] = await Promise.all([
                fetch(`/api/weather/${activeZip}/5?useCelsius=${useCelsius}`),
                delay
            ])

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            const data: ForecastSummaryDto = await response.json();
            setWeatherData(data);
        } catch (err) {
            setError(err instanceof Error ? err.message : 'Failed to fetch weather data');
            console.error('Error fetching weather forecast:', err);
        } finally {
            setLoading(false);
        }
        // BELOW: This dependency array tells the code to execute this method
        // whenever one of these values changes.
    }, [useCelsius, activeZip]);

    useEffect(() => {
        fetchWeatherForecast();
        // Memorize the result and only change when this changes
    }, [fetchWeatherForecast]);

    const formatDate = (dateString: string) => {
        return new Date(dateString).toLocaleTimeString(undefined, {
            weekday: 'short',
            month: 'short',
            day: 'numeric'
        });
    };

  return (
      <section className="weather-section" aria-labelledby="weather-heading">
          <div className="card">
              <div className="section-header">
                  <h2 id="weather-heading" className="section-title">Weather Forecast</h2>
                  
                  <div className="header-actions">
                    <fieldset className="zip-field">
                      <form className="zip-form" onSubmit={handleZipSubmit} role="search" aria-label="Search forecast by zip code">
                            <label htmlFor="zip-code-input" className="visually-hidden">
                                US Zip Code
                            </label>
                            <input
                                id="zip-code-input"
                                className="zip-input"
                                type="text"
                                inputMode="numeric"
                                pattern="[0-9]{5}"
                                maxLength={5}
                                placeholder="ZIP (e.g. 20001)"
                                value={zipInput}
                                onChange={(e) => setZipInput(e.target.value.replace(/\D/g, ""))}
                                disabled={loading}
                                aria-invalid={!!error}
                            />
                            <button
                                className="zip-submit-button"
                                type="submit"
                                disabled={loading || zipInput.length !== 5}
                                aria-label="Get weather forecast for entered zip code"
                            >
                                <FontAwesomeIcon icon={faMagnifyingGlass} />
                            </button>
                        </form>
                    </fieldset>

                      <fieldset className="toggle-switch" aria-label="Temperature unit selection">
                          <legend className="visually-hidden">Temperature unit</legend>
                          <button
                              className={`toggle-option ${!useCelsius ? 'active' : ''}`}
                              onClick={() => setUseCelsius(false)}
                              aria-pressed={!useCelsius}
                              type="button"
                          >
                              <span aria-hidden="true">°F</span>
                              <span className="visually-hidden">Fahrenheit</span>
                          </button>
                          <button
                              className={`toggle-option ${useCelsius ? 'active' : ''}`}
                              onClick={() => setUseCelsius(true)}
                              aria-pressed={useCelsius}
                              type="button"
                          >
                              <span aria-hidden="true">°C</span>
                              <span className="visually-hidden">Celsius</span>
                          </button>
                      </fieldset>
                      <button
                          className="refresh-button"
                          onClick={fetchWeatherForecast}
                          disabled={loading}
                          aria-label={loading ? 'Loading weather forecast' : 'Refresh weather forecast'}
                          type="button"
                      >
                          <svg
                              className={`refresh-icon ${loading ? 'spinning' : ''}`}
                              width="20"
                              height="20"
                              viewBox="0 0 24 24"
                              fill="none"
                              stroke="currentColor"
                              strokeWidth="2"
                              aria-hidden="true"
                              focusable="false"
                          >
                              <path d="M21.5 2v6h-6M2.5 22v-6h6M2 11.5a10 10 0 0 1 18.8-4.3M22 12.5a10 10 0 0 1-18.8 4.2" />
                          </svg>
                          <span>{loading ? 'Loading...' : 'Refresh'}</span>
                      </button>
                  </div>
              </div>

              {error && (
                  <div className="error-message" role="alert" aria-live="polite">
                      <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true">
                          <circle cx="12" cy="12" r="10" />
                          <line x1="12" y1="8" x2="12" y2="12" />
                          <line x1="12" y1="16" x2="12.01" y2="16" />
                      </svg>
                      <span>{error}</span>
                  </div>
              )}

              {loading && weatherData?.periods.length === 0 && (
                  <div className="loading-skeleton" role="status" aria-live="polite" aria-label="Loading weather data">
                      {[...Array(5)].map((_, i) => (
                          <div key={i} className="skeleton-row" aria-hidden="true" />
                      ))}
                      <span className="visually-hidden">Loading weather forecast data...</span>
                  </div>
              )}

              {weatherData && weatherData.periods && weatherData.periods.length > 0 && (
              <>    
              <h3>NWS 5-Day Weather Report {weatherData.locationName} ({weatherData.zipCode})</h3>
              <p>
                Source: {weatherData.source}<br/>
                as of {formatDate(weatherData.fetchedAt)}
              </p>
                  <div className="weather-grid">
                      {weatherData.periods.map((forecast, index) => (
                          <article key={index} className="weather-card" aria-label={`Weather for ${forecast.name}`}>
                              <h3 className="weather-date">
                                  {forecast.name}
                              </h3>
                              <p className="weather-summary">
                                {forecast.shortForecast}
                                <div className="info-tooltip-wrapper">
                                    <button
                                        type="button"
                                        className="info-button"
                                        aria-label={`Detailed forecast for ${forecast.name}`}
                                        aria-describedby={`tooltip-${index}`}
                                    >
                                        <FontAwesomeIcon icon={faCircleInfo} title={forecast.detailedForecast}/>
                                    </button>

                                    <div
                                        id={`tooltip-${index}`}
                                        role="tooltip"
                                        className="info-tooltip-content"
                                    >
                                        {forecast.detailedForecast}
                                    </div>
                                </div>
                              </p>
                              <div className="weather-temps" aria-label={`Temperature: ${forecast.temperature} degrees ${forecast.temperatureUnit}`}>
                                  <div className="temp-group">
                                      <span className="temp-value" aria-hidden="true">
                                          {forecast.temperature}°
                                      </span>
                                      <span className="temp-unit" aria-hidden="true">{forecast.temperatureUnit}</span>
                                  </div>
                              </div>
                              <div className="weather-image" aria-hidden="true">
                                <img
                                  src={forecast.iconUrl}
                                  alt={forecast.shortForecast}
                                  loading="lazy"
                                />
                              </div>
                          </article>
                      ))}
                  </div>
              </>
              )}
          </div>
      </section>
  );
}