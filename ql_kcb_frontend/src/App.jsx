import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import LoginPage from './pages/LoginPage';
import HomePage from './pages/HomePage';
import KioskPage from './pages/KioskPage';
import ReceptionPage from './pages/ReceptionPage';
import DoctorPage from './pages/DoctorPage';
import CashierPage from './pages/CashierPage';
import PharmacyPage from './pages/PharmacyPage';
import CLSPage from './pages/CLSPage';
import PatientPage from './pages/PatientPage';
import BenhNhanPage from './pages/admin/BenhNhanPage';
import NhanVienPage from './pages/admin/NhanVienPage';
import KhoaPhongPage from './pages/admin/KhoaPhongPage';
import ThuocPage from './pages/admin/ThuocPage';
import DanhMucThuocPage from './pages/admin/DanhMucThuocPage';
import DichVuPage from './pages/admin/DichVuPage';
import DashboardPage from './pages/admin/DashboardPage';
import KhoPage from './pages/admin/KhoPage';
import HoaDonPage from './pages/admin/HoaDonPage';
import BackupPage from './pages/admin/BackupPage';
import AiManagementPage from './pages/admin/AiManagementPage';
import Layout from './components/Layout';
import AdminLayout from './components/AdminLayout';
import ClientLayout from './components/ClientLayout';
import { ToastContainer } from 'react-toastify';
import './index.css';
import './landing.css';

const roleHome = {
  Admin: '/admin/dashboard',
  Warehouse: '/admin/kho',
  Reception: '/reception',
  Doctor: '/doctor',
  Cashier: '/cashier',
  CLS: '/cls',
  Pharmacy: '/pharmacy',
  Staff: '/reception',
  Patient: '/patient'
};

function App() {
  const getAuthState = () => {
    const role = localStorage.getItem('role');
    return {
      isAuthenticated: !!localStorage.getItem('jwt_token'),
      role,
      homePath: roleHome[role] || '/reception',
      isAdminAreaRole: role === 'Admin' || role === 'Warehouse'
    };
  };

  const AdminRoute = ({ children, allowedRoles = ['Admin'] }) => {
    const { isAuthenticated, role, homePath } = getAuthState();
    if (!isAuthenticated) return <Navigate to="/login" />;
    if (!allowedRoles.includes(role)) return <Navigate to={homePath} />;
    return <AdminLayout>{children}</AdminLayout>;
  };

  const StaffRoute = ({ children, allowedRoles }) => {
    const { isAuthenticated, role, homePath, isAdminAreaRole } = getAuthState();
    if (!isAuthenticated) return <Navigate to="/login" />;
    if (isAdminAreaRole) return <Navigate to={homePath} />;
    if (role === 'Patient') return <Navigate to={homePath} />;
    if (allowedRoles && !allowedRoles.includes(role) && role !== 'Staff') return <Navigate to={homePath} />;
    return <Layout>{children}</Layout>;
  };

  const PatientRoute = ({ children }) => {
    const { isAuthenticated, role, homePath } = getAuthState();
    if (!isAuthenticated) return <Navigate to="/login" />;
    if (role !== 'Patient') return <Navigate to={homePath} />;
    return <ClientLayout>{children}</ClientLayout>;
  };

  return (
    <Router>
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/kiosk" element={<KioskPage />} />

        <Route path="/admin/dashboard" element={<AdminRoute><DashboardPage /></AdminRoute>} />
        <Route path="/admin/benh-nhan" element={<AdminRoute><BenhNhanPage /></AdminRoute>} />
        <Route path="/admin/nhan-vien" element={<AdminRoute><NhanVienPage /></AdminRoute>} />
        <Route path="/admin/khoa-phong" element={<AdminRoute><KhoaPhongPage /></AdminRoute>} />
        <Route path="/admin/danh-muc-thuoc" element={<AdminRoute allowedRoles={['Admin', 'Warehouse']}><DanhMucThuocPage /></AdminRoute>} />
        <Route path="/admin/thuoc" element={<AdminRoute allowedRoles={['Admin', 'Warehouse']}><ThuocPage /></AdminRoute>} />
        <Route path="/admin/dich-vu" element={<AdminRoute><DichVuPage /></AdminRoute>} />
        <Route path="/admin/kho" element={<AdminRoute allowedRoles={['Admin', 'Warehouse']}><KhoPage /></AdminRoute>} />
        <Route path="/admin/hoa-don" element={<AdminRoute><HoaDonPage /></AdminRoute>} />
        <Route path="/admin/backup" element={<AdminRoute><BackupPage /></AdminRoute>} />
        <Route path="/admin/ai-config" element={<AdminRoute><AiManagementPage /></AdminRoute>} />

        <Route path="/reception" element={<StaffRoute allowedRoles={['Reception']}><ReceptionPage /></StaffRoute>} />
        <Route path="/doctor" element={<StaffRoute allowedRoles={['Doctor']}><DoctorPage /></StaffRoute>} />
        <Route path="/cashier" element={<StaffRoute allowedRoles={['Cashier']}><CashierPage /></StaffRoute>} />
        <Route path="/pharmacy" element={<StaffRoute allowedRoles={['Pharmacy']}><PharmacyPage /></StaffRoute>} />
        <Route path="/cls" element={<StaffRoute allowedRoles={['CLS']}><CLSPage /></StaffRoute>} />
        
        {/* Patient Portal */}
        <Route path="/patient" element={<PatientRoute><PatientPage /></PatientRoute>} />

        {/* Public Landing Page */}
        <Route path="/" element={<ClientLayout><HomePage /></ClientLayout>} />
      </Routes>
      <ToastContainer position="top-right" autoClose={3000} />
    </Router>
  );
}

export default App;
