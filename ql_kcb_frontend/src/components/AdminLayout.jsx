import AdminSidebar from './AdminSidebar';

const AdminLayout = ({ children }) => {
  return (
    <div style={{ display: 'flex', minHeight: '100vh', width: '100%' }}>
      <AdminSidebar />
      <div style={{ flex: 1, marginLeft: '290px', padding: '20px' }}>
        {children}
      </div>
    </div>
  );
};

export default AdminLayout;
