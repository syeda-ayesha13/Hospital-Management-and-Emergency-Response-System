
import { useState } from 'react';
import Sidebar from './components/Sidebar';
import Topbar from './components/Topbar';
import Overview from './pages/Overview';
import WardsBeds from './pages/WardsBeds';
import Room from './pages/Rooms';
import Ambulance from './pages/Ambulances';
import LocationsRoads from './pages/LocationsRoads';
import './styles/AdminDashboard.css';

function AdminDashboard() {
  const [activePage, setActivePage] = useState('Overview');
  const [sidebarCollapsed, setSidebarCollapsed] = useState(false);

 const renderPage = () => {
  switch (activePage) {
    case 'Wards & Beds':
      return <WardsBeds />;

    case 'Rooms':
      return <Room />;

    case 'Overview':
    default:
      return <Overview onNavigate={setActivePage} />;
    case 'Ambulances':
      return <Ambulance />;
      case 'Locations & Roads':
  return <LocationsRoads />;
  }
};

  return (
    <div className={`admin-dashboard ${sidebarCollapsed ? 'sidebar-collapsed' : ''}`}>
      <Sidebar
        activePage={activePage}
        onNavigate={setActivePage}
        collapsed={sidebarCollapsed}
        onToggle={() => setSidebarCollapsed((prev) => !prev)}
      />

      <main className="admin-main">
        <Topbar activePage={activePage} />

        <div className="admin-content">
          {renderPage()}
        </div>
      </main>
    </div>
  );
}

export default AdminDashboard;
