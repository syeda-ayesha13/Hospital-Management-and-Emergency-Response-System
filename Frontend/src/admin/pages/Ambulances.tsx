
import { useEffect, useMemo, useState } from 'react';
import {
  ResponsiveContainer,
  PieChart,
  Pie,
  Cell,
  Tooltip,
  Legend,
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
} from 'recharts';

const API_URL = 'http://localhost:5266/api/ambulances';

type Ambulance = {
  unitId: number | string;
  unitCode: string;
  unitType: string;
  deptId: number | string;
  baseLocationId: number | string;
  status: string;
};

type RawAmbulance = Record<string, unknown>;

const readField = (obj: RawAmbulance, ...names: string[]) => {
  const key = Object.keys(obj).find((k) =>
    names.some((name) => k.toLowerCase() === name.toLowerCase())
  );
  return key ? obj[key] : undefined;
};

const normalizeAmbulance = (raw: RawAmbulance): Ambulance => ({
  unitId: (readField(raw, 'unit_Id', 'unitId') as number | string) ?? '—',
  unitCode: String(readField(raw, 'unit_Code', 'unitCode') ?? '—'),
  unitType: String(readField(raw, 'unit_Type', 'unitType') ?? 'Unspecified'),
  deptId: (readField(raw, 'dept_Id', 'deptId') as number | string) ?? '—',
  baseLocationId: (readField(
    raw,
    'base_Location_Id',
    'baseLocationId'
  ) as number | string) ?? '—',
  status: String(readField(raw, 'status') ?? 'Unknown'),
});

const COLORS = ['#28b995', '#e8798e', '#b99aff', '#72b7ff'];

function Ambulance() {
  const [ambulances, setAmbulances] = useState<Ambulance[]>([]);
  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('All');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const fetchAmbulances = async () => {
    try {
      setLoading(true);
      setError('');

      const response = await fetch(API_URL);

      if (!response.ok) {
        throw new Error(`Server returned ${response.status}`);
      }

      const result = await response.json();

      const list = Array.isArray(result)
        ? result
        : result.ambulances ?? result.data ?? result.$values ?? [];

      if (!Array.isArray(list)) {
        throw new Error('Invalid ambulance data received from API.');
      }

      setAmbulances(
        list.map((item: RawAmbulance) => normalizeAmbulance(item))
      );
    } catch (err) {
      setError(
        err instanceof Error ? err.message : 'Unable to load ambulance data.'
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchAmbulances();
  }, []);

  const getStatus = (status: string) => status.trim().toLowerCase();

  const available = ambulances.filter(
    (a) => getStatus(a.status) === 'available'
  ).length;

  const busy = ambulances.filter((a) =>
    ['busy', 'dispatched'].includes(getStatus(a.status))
  ).length;

  const maintenance = ambulances.filter(
    (a) => getStatus(a.status) === 'maintenance'
  ).length;

  const dispatchTime = 'N/A';

  const statusData = [
    { name: 'Available', value: available },
    { name: 'Busy / Dispatched', value: busy },
    { name: 'Maintenance', value: maintenance },
    {
      name: 'Other',
      value: ambulances.length - available - busy - maintenance,
    },
  ].filter((item) => item.value > 0);

  const typeData = useMemo(() => {
    const counts: Record<string, number> = {};

    ambulances.forEach((a) => {
      counts[a.unitType] = (counts[a.unitType] || 0) + 1;
    });

    return Object.entries(counts)
      .map(([type, count]) => ({ type, count }))
      .sort((a, b) => b.count - a.count);
  }, [ambulances]);

  const filteredAmbulances = useMemo(() => {
    const term = search.trim().toLowerCase();

    return ambulances.filter((a) => {
      const matchesSearch =
        a.unitCode.toLowerCase().includes(term) ||
        a.unitType.toLowerCase().includes(term) ||
        String(a.unitId).toLowerCase().includes(term) ||
        String(a.deptId).toLowerCase().includes(term);

      const matchesStatus =
        statusFilter === 'All' ||
        getStatus(a.status) === statusFilter.toLowerCase();

      return matchesSearch && matchesStatus;
    });
  }, [ambulances, search, statusFilter]);

  return (
    <div className="ambulance-page">

      {/* HEADER */}
      <div className="ambulance-page-header">
        <div>
          <span className="ambulance-eyebrow">HOSPITAL OPERATIONS</span>
          <h1>Ambulance Fleet</h1>
          <p>Monitor ambulance availability, fleet distribution and deployment status.</p>
        </div>

        <button className="ambulance-refresh-btn" onClick={fetchAmbulances}>
          <span>↻</span> Refresh
        </button>
      </div>

      {error && (
        <div className="ambulance-error">
          <strong>Could not load ambulance data.</strong>
          <span>{error}</span>
          <span>Check that the backend is running and the API is accessible.</span>
        </div>
      )}

      {/* SUMMARY CARDS */}
      <section className="ambulance-stat-grid">

        <div className="ambulance-stat-card">
          <div className="ambulance-stat-top">
            <span>Total Ambulances</span>
            <span className="ambulance-stat-icon blue-icon">✚</span>
          </div>
          <strong>{loading ? '—' : ambulances.length}</strong>
          <small>Registered fleet units</small>
        </div>

        <div className="ambulance-stat-card">
          <div className="ambulance-stat-top">
            <span>Available Ambulances</span>
            <span className="ambulance-stat-icon green-icon">✓</span>
          </div>
          <strong>{loading ? '—' : available}</strong>
          <small>Ready for deployment</small>
        </div>

        <div className="ambulance-stat-card">
          <div className="ambulance-stat-top">
            <span>Busy / Dispatched</span>
            <span className="ambulance-stat-icon pink-icon">➜</span>
          </div>
          <strong>{loading ? '—' : busy}</strong>
          <small>Currently marked busy</small>
        </div>

        <div className="ambulance-stat-card">
          <div className="ambulance-stat-top">
            <span>Dispatch Time</span>
            <span className="ambulance-stat-icon purple-icon">◷</span>
          </div>
          <strong>{dispatchTime}</strong>
          <small>Dispatch timestamps not provided by current API</small>
        </div>

      </section>

      {/* CHARTS */}
      <section className="ambulance-chart-grid">

        {/* STATUS PIE CHART */}
        <div className="ambulance-panel">
          <div className="ambulance-panel-heading">
            <div>
              <h2>Fleet Status Distribution</h2>
              <p>Current status of registered ambulances</p>
            </div>
          </div>

          {loading ? (
            <div className="ambulance-chart-message">Loading chart...</div>
          ) : ambulances.length === 0 ? (
            <div className="ambulance-chart-message">No ambulance data available.</div>
          ) : (
            <div className="ambulance-pie-chart">
              <ResponsiveContainer width="100%" height="100%">
                <PieChart>
                  <Pie
                    data={statusData}
                    dataKey="value"
                    nameKey="name"
                    cx="50%"
                    cy="50%"
                    innerRadius={65}
                    outerRadius={100}
                    paddingAngle={4}
                    stroke="none"
                  >
                    {statusData.map((_, index) => (
                      <Cell
                        key={index}
                        fill={COLORS[index % COLORS.length]}
                      />
                    ))}
                  </Pie>
                  <Tooltip
                    contentStyle={{
                      background: '#111e32',
                      border: '1px solid #263851',
                      borderRadius: '9px',
                      color: '#e7f0ff',
                    }}
                  />
                  <Legend
                    verticalAlign="bottom"
                    wrapperStyle={{ color: '#9aabc3', fontSize: '11px' }}
                  />
                </PieChart>
              </ResponsiveContainer>
            </div>
          )}
        </div>

        {/* TYPE PIE CHART */}
        <div className="ambulance-panel">
          <div className="ambulance-panel-heading">
            <div>
              <h2>Fleet by Ambulance Type</h2>
              <p>Distribution of registered ambulance categories</p>
            </div>
          </div>

          {loading ? (
            <div className="ambulance-chart-message">Loading chart...</div>
          ) : typeData.length === 0 ? (
            <div className="ambulance-chart-message">No type data available.</div>
          ) : (
            <div className="ambulance-pie-chart">
              <ResponsiveContainer width="100%" height="100%">
                <PieChart>
                  <Pie
                    data={typeData}
                    dataKey="count"
                    nameKey="type"
                    cx="50%"
                    cy="45%"
                    innerRadius={65}
                    outerRadius={100}
                    paddingAngle={4}
                    stroke="none"
                  >
                    {typeData.map((_, index) => (
                      <Cell
                        key={index}
                        fill={COLORS[index % COLORS.length]}
                      />
                    ))}
                  </Pie>
                  <Tooltip
                    contentStyle={{
                      background: '#111e32',
                      border: '1px solid #263851',
                      borderRadius: '9px',
                      color: '#e7f0ff',
                    }}
                  />
                  <Legend
                    verticalAlign="bottom"
                    wrapperStyle={{ color: '#9aabc3', fontSize: '11px' }}
                  />
                </PieChart>
              </ResponsiveContainer>
            </div>
          )}
        </div>

      </section>

      {/* AMBULANCE DIRECTORY */}
      <section className="ambulance-panel ambulance-table-panel">

        <div className="ambulance-table-heading">
          <div>
            <h2>Ambulance Directory</h2>
            <p>Search and monitor registered ambulance units</p>
          </div>

          <span className="ambulance-result-count">
            {loading ? 'Loading...' : `${filteredAmbulances.length} units`}
          </span>
        </div>

        <div className="ambulance-table-controls">

          <div className="ambulance-search-box">
            <span>⌕</span>
            <input
              type="text"
              placeholder="Search unit code, type or department..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />

            {search && (
              <button
                onClick={() => setSearch('')}
                aria-label="Clear search"
              >
                ×
              </button>
            )}
          </div>

          <select
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value)}
            aria-label="Filter ambulances by status"
          >
            <option value="All">All Statuses</option>
            <option value="Available">Available</option>
            <option value="Busy">Busy</option>
            <option value="Maintenance">Maintenance</option>
          </select>

        </div>

        <div className="ambulance-table-scroll">
          <table className="ambulance-table">
            <thead>
              <tr>
                <th>Unit Code</th>
                <th>Unit Type</th>
                <th>Department ID</th>
                <th>Base Location ID</th>
                <th>Status</th>
              </tr>
            </thead>

            <tbody>
              {loading ? (
                <tr>
                  <td colSpan={5} className="ambulance-empty-row">
                    Loading ambulance records...
                  </td>
                </tr>
              ) : filteredAmbulances.length === 0 ? (
                <tr>
                  <td colSpan={5} className="ambulance-empty-row">
                    No ambulances match your search.
                  </td>
                </tr>
              ) : (
                filteredAmbulances.map((ambulance, index) => {
                  const status = getStatus(ambulance.status);

                  return (
                    <tr key={`${ambulance.unitId}-${index}`}>
                      <td className="ambulance-code-cell">
                        {ambulance.unitCode}
                      </td>
                      <td>{ambulance.unitType}</td>
                      <td>{ambulance.deptId}</td>
                      <td>{ambulance.baseLocationId}</td>
                      <td>
                        <span
                          className={`ambulance-status ${
                            status === 'available'
                              ? 'status-available'
                              : status === 'maintenance'
                              ? 'status-maintenance'
                              : ['busy', 'dispatched'].includes(status)
                              ? 'status-busy'
                              : 'status-other'
                          }`}
                        >
                          <span className="ambulance-status-dot" />
                          {ambulance.status}
                        </span>
                      </td>
                    </tr>
                  );
                })
              )}
            </tbody>
          </table>
        </div>

      </section>
    </div>
  );
}

export default Ambulance;
