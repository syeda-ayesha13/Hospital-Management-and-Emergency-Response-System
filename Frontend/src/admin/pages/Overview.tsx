import { useEffect, useState } from 'react';
import StatCard from '../components/StatCard';

type BedSummary = {
  totalBeds?: number;
  occupiedBeds?: number;
  availableBeds?: number;
  occupancyRate?: number;
};

type AmbulanceSummary = {
  total?: number;
  totalAmbulances?: number;
  available?: number;
  availableAmbulances?: number;
};
type OverviewProps = {
  onNavigate: (page: string) => void;
};
function Overview({ onNavigate }: OverviewProps) {
  const [bedSummary, setBedSummary] = useState<BedSummary | null>(null);
  const [ambulanceSummary, setAmbulanceSummary] =
    useState<AmbulanceSummary | null>(null);
  const [loading, setLoading] = useState(true);
  const [connectionError, setConnectionError] = useState(false);

  useEffect(() => {
    const loadDashboardData = async () => {
      try {
        const [bedsResponse, ambulanceResponse] = await Promise.all([
          fetch('http://localhost:5266/api/beds/summary'),
          fetch('http://localhost:5266/api/ambulances/summary'),
        ]);

        if (bedsResponse.ok) {
          const data = await bedsResponse.json();
          setBedSummary(data);
        }

        if (ambulanceResponse.ok) {
          const data = await ambulanceResponse.json();
          setAmbulanceSummary(data);
        }

        if (!bedsResponse.ok || !ambulanceResponse.ok) {
          setConnectionError(true);
        }
      } catch (error) {
        console.error('Dashboard data loading error:', error);
        setConnectionError(true);
      } finally {
        setLoading(false);
      }
    };

    loadDashboardData();
  }, []);

  const totalAmbulances =
    ambulanceSummary?.totalAmbulances ?? ambulanceSummary?.total;

  const availableAmbulances =
    ambulanceSummary?.availableAmbulances ?? ambulanceSummary?.available;

  return (
    <div className="overview-page">
      <section className="welcome-section">
        <div>
          <span className="eyebrow">HOSPITAL CONTROL CENTER</span>
          <h1>Good evening, Administrator <span>✦</span></h1>
          <p>
            Here's an overview of your hospital operations and system activity.
          </p>
        </div>

        <div className="overview-date">
          <span>◷</span> Live overview
        </div>
      </section>

      <section className="section-heading">
        <div>
          <h2>Hospital Overview</h2>
          <p>Key operational indicators</p>
        </div>
        <span className="data-label">
          {loading ? 'Loading data...' : connectionError ? 'Some data unavailable' : 'Live data'}
        </span>
      </section>

      <section className="stats-grid">
        <StatCard
          title="Total Beds"
          value={loading ? '...' : String(bedSummary?.totalBeds ?? '—')}
          subtitle="Registered hospital beds"
          icon="▦"
          accent="cyan"
        />

        <StatCard
          title="Occupied Beds"
          value={loading ? '...' : String(bedSummary?.occupiedBeds ?? '—')}
          subtitle="Currently occupied"
          icon="▣"
          accent="purple"
        />

        <StatCard
          title="Available Ambulances"
          value={
            loading
              ? '...'
              : availableAmbulances !== undefined
                ? String(availableAmbulances)
                : '—'
          }
          subtitle={
            totalAmbulances !== undefined
              ? `Out of ${totalAmbulances} registered ambulances`
              : 'Ready for assignment'
          }
          icon="✚"
          accent="blue"
        />

        <StatCard
          title="Active IDS Alerts"
          value="—"
          subtitle="Security events requiring attention"
          icon="⬡"
          accent="pink"
        />
      </section>

      <section className="overview-bottom">
        <div className="panel resource-panel">
          <div className="panel-heading">
            <div>
              <h3>Resource Management</h3>
              <p>Hospital resource modules</p>
            </div>
            <span className="panel-icon">⌘</span>
          </div>

          <div className="resource-list">
<button
  type="button"
  className="resource-row resource-row-button"
  onClick={() => onNavigate('Wards & Beds')}
>
  <span className="resource-symbol cyan-text">▦</span>
  <div>
    <strong>Wards & Beds</strong>
    <small>Bed occupancy and availability</small>
  </div>
  <span className="resource-arrow">→</span>
</button>

<button
  type="button"
  className="resource-row resource-row-button"
  onClick={() => onNavigate('Rooms')}
>
  <span className="resource-symbol purple-text">▣</span>
  <div>
    <strong>Room Management</strong>
    <small>Room allocation and status</small>
  </div>
  <span className="resource-arrow">→</span>
</button>

<button
  type="button"
  className="resource-row resource-row-button"
  onClick={() => onNavigate('Ambulances')}
>
  <span className="resource-symbol blue-text">✚</span>
  <div>
    <strong>Ambulance Fleet</strong>
    <small>Fleet status and base locations</small>
  </div>
  <span className="resource-arrow">→</span>
</button>

<button
  type="button"
  className="resource-row resource-row-button"
  onClick={() => onNavigate('Locations & Roads')}
>
  <span className="resource-symbol pink-text">⌖</span>
  <div>
    <strong>Locations & Roads</strong>
    <small>Hospital location network</small>
  </div>
  <span className="resource-arrow">→</span>
</button>
          </div>
        </div>

        <div className="panel security-panel">
          <div className="panel-heading">
            <div>
              <h3>Security Monitoring</h3>
              <p>Application-level intrusion detection</p>
            </div>
            <span className="security-icon">⬡</span>
          </div>

          <div className="security-visual">
            <div className="security-ring">
              <span>IDS</span>
            </div>
          </div>

          <div className="security-message">
            <span className="status-dot muted-dot" />
            <div>
              <strong>Waiting for security data</strong>
              <small>IDS events will appear here once connected.</small>
            </div>
          </div>
        </div>
      </section>

      <footer className="dashboard-footer">
        <span>HMERS · Hospital Management & Emergency Response System</span>
        <span>Operations & Analytics Module</span>
      </footer>
    </div>
  );
}

export default Overview;