import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import LoginPage from './pages/LoginPage';
import ReceptionPage from './pages/ReceptionPage';
import './index.css';

function App() {
  const isAuthenticated = !!localStorage.getItem('jwt_token');

  return (
    <Router>
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route 
          path="/reception" 
          element={isAuthenticated ? <ReceptionPage /> : <Navigate to="/login" />} 
        />
        <Route 
          path="/" 
          element={<Navigate to={isAuthenticated ? "/reception" : "/login"} />} 
        />
      </Routes>
    </Router>
  );
}

export default App;
