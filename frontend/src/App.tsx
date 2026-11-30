import { BrowserRouter, Routes, Route } from 'react-router-dom';
import './App.css';
import { MainLayout } from './layouts/MainLayout';
import { HomePage } from './pages/HomePage';
import { WeatherPage } from './pages/WeatherPage';
import { About } from './pages/About';
import { NotFound } from './pages/NotFound';


function App() {
    return (
        <BrowserRouter>
            <Routes>
                {/* Layout Route contains all routes that use the Layout */}
                <Route element={<MainLayout />}>
                    { /* Default route == index */}
                    <Route index element={<HomePage />} />

                    { /* Other routes that users can navigate to */ }
                    <Route path="weather" element={<WeatherPage />} />
                    <Route path="about" element={<About />} />

                    {/* Catch-all route for any unmatched URL */}
                    <Route path="*" element={<NotFound />} />
                </Route>
            </Routes>
        </BrowserRouter>

    
  );
}

export default App;
