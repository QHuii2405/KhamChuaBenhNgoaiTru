import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import LoginPage from './pages/LoginPage';
import ReceptionPage from './pages/ReceptionPage';
import DoctorPage from './pages/DoctorPage';
import CashierPage from './pages/CashierPage';
import PharmacyPage from './pages/PharmacyPage';
import BenhNhanPage from './pages/admin/BenhNhanPage';
import NhanVienPage from './pages/admin/NhanVienPage';
import KhoaPhongPage from './pages/admin/KhoaPhongPage';
import ThuocPage from './pages/admin/ThuocPage';
import DichVuPage from './pages/admin/DichVuPage';
import DashboardPage from './pages/admin/DashboardPage';
import KhoPage from './pages/admin/KhoPage';
import HoaDonPage from './pages/admin/HoaDonPage';
import BackupPage from './pages/admin/BackupPage';
import AiManagementPage from './pages/admin/AiManagementPage';
import Layout from './components/Layout';
import AdminLayout from './components/AdminLayout';
import './index.css';

function App() {
  const isAuthenticated = !!localStorage.getItem('jwt_token');
  const role = localStorage.getItem('role');

  const AdminRoute = ({ children }) => {
    if (!isAuthenticated) return <Navigate to="/login" />;
    if (role !== 'Admin') return <Navigate to="/reception" />;
    return <AdminLayout>{children}</AdminLayout>;
  };

  const StaffRoute = ({ children }) => {
    if (!isAuthenticated) return <Navigate to="/login" />;
    if (role === 'Admin') return <Navigate to="/admin/dashboard" />;
    return <Layout>{children}</Layout>;
  };

  return (
    <Router>
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        
        {/* Admin Routes */}
        <Route path="/admin/dashboard" element={<AdminRoute><DashboardPage /></AdminRoute>} />
        <Route path="/admin/benh-nhan" element={<AdminRoute><BenhNhanPage /></AdminRoute>} />
        <Route path="/admin/nhan-vien" element={<AdminRoute><NhanVienPage /></AdminRoute>} />
        <Route path="/admin/khoa-phong" element={<AdminRoute><KhoaPhongPage /></AdminRoute>} />
        <Route path="/admin/thuoc" element={<AdminRoute><ThuocPage /></AdminRoute>} />
        <Route path="/admin/dich-vu" element={<AdminRoute><DichVuPage /></AdminRoute>} />
        <Route path="/admin/kho" element={<AdminRoute><KhoPage /></AdminRoute>} />
        <Route path="/admin/hoa-don" element={<AdminRoute><HoaDonPage /></AdminRoute>} />
        <Route path="/admin/backup" element={<AdminRoute><BackupPage /></AdminRoute>} />
        <Route path="/admin/ai-config" element={<AdminRoute><AiManagementPage /></AdminRoute>} />
        
        {/* Staff Routes */}
        <Route path="/reception" element={<StaffRoute><ReceptionPage /></StaffRoute>} />
        <Route path="/doctor" element={<StaffRoute><DoctorPage /></StaffRoute>} />
        <Route path="/cashier" element={<StaffRoute><CashierPage /></StaffRoute>} />
        <Route path="/pharmacy" element={<StaffRoute><PharmacyPage /></StaffRoute>} />
        
        {/* Fallback */}
        <Route 
          path="/" 
          element={<Navigate to={isAuthenticated ? (role === 'Admin' ? "/admin/dashboard" : "/reception") : "/login"} />} 
        />
      </Routes>
    </Router>
  );
}

export default App;
