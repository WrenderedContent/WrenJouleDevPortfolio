import { BrowserRouter, Routes, Route } from 'react-router-dom';
import './App.css';
import { MainLayout } from './layouts/MainLayout';
import { HomePage } from './pages/HomePage';
import { About } from './pages/About';
import { NotFound } from './pages/NotFound';
import { Demo_FormModernization } from './pages/Demo_FormModernization';
import { Demo_DataDashboard } from './pages/Demo_DataDashboard';
import { Demo_ApiIntegration } from './pages/Demo_ApiIntegration';


function App() {
    return (
        <BrowserRouter>
            <Routes>
                {/* Layout Route contains all routes that use the Layout */}
                <Route element={<MainLayout />}>
                    { /* Default route == index */}
                    <Route index element={<HomePage />} />

                    { /* Other routes that users can navigate to */ }
                    <Route path="demo/modernize" element={<Demo_FormModernization />} />
                    <Route path="demo/dashboard" element={<Demo_DataDashboard />} />
                    <Route path="demo/integration/:zipCode?" element={<Demo_ApiIntegration />} />
                    <Route path="about" element={<About />} />

                    {/* Catch-all route for any unmatched URL */}
                    <Route path="*" element={<NotFound />} />
                </Route>
            </Routes>
        </BrowserRouter>

    
  );
}

export default App;
