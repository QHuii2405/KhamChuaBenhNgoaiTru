import Sidebar from './Sidebar';

const Layout = ({ children }) => {
  return (
    <div style={{ display: 'flex', minHeight: '100vh', width: '100%' }}>
      <Sidebar />
      <div style={{ flex: 1, marginLeft: '290px', padding: '20px' }}>
        {children}
      </div>
    </div>
  );
};

export default Layout;
