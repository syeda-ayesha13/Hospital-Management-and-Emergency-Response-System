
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

const API_URL = 'http://localhost:5266/api/rooms';

type Room = {
  roomNo: number | string;
  roomType: string;
  department: string;
  isOccupied: boolean;
};

type RawRoom = Record<string, unknown>;

const readField = (obj: RawRoom, ...names: string[]): unknown => {
  const key = Object.keys(obj).find((k) =>
    names.some((name) => k.toLowerCase() === name.toLowerCase())
  );
  return key ? obj[key] : undefined;
};

const normalizeRoom = (raw: RawRoom): Room => {
  const occupiedValue = readField(
    raw,
    'isOccupied',
    'occupied',
    'is_occupied'
  );

  const isOccupied =
    occupiedValue === true ||
    occupiedValue === 1 ||
    String(occupiedValue).toLowerCase() === 'true';

  const roomNo = readField(raw, 'room_No', 'roomNo', 'room_Id', 'roomId');
  const roomType = readField(raw, 'room_Type', 'roomType', 'type');
  const departmentName = readField(
    raw,
    'dept_Name',
    'departmentName',
    'department'
  );
  const departmentId = readField(raw, 'dept_Id', 'deptId', 'departmentId');

  return {
    roomNo: (roomNo as number | string) ?? '—',
    roomType: String(roomType ?? 'Unspecified'),
    department: String(
      departmentName ?? (departmentId != null ? `Department ${departmentId}` : '—')
    ),
    isOccupied,
  };
};

function Room() {
  const [rooms, setRooms] = useState<Room[]>([]);
  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('All');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const fetchRooms = async () => {
    try {
      setLoading(true);
      setError('');

      const response = await fetch(API_URL);

      if (!response.ok) {
        throw new Error(`Server returned ${response.status}`);
      }

      const result = await response.json();

      // Supports either a direct array or a wrapped API response.
      const roomList = Array.isArray(result)
        ? result
        : result.rooms ?? result.data ?? result.$values ?? [];

      if (!Array.isArray(roomList)) {
        throw new Error('The rooms API did not return a valid room list.');
      }

      setRooms(roomList.map((room: RawRoom) => normalizeRoom(room)));
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : 'Unable to load room data.'
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchRooms();
  }, []);

  const totalRooms = rooms.length;
  const occupiedRooms = rooms.filter((room) => room.isOccupied).length;
  const availableRooms = totalRooms - occupiedRooms;
  const occupancyRate =
    totalRooms > 0 ? (occupiedRooms / totalRooms) * 100 : 0;

  const pieData = [
    { name: 'Occupied', value: occupiedRooms },
    { name: 'Available', value: availableRooms },
  ];

  const roomTypeData = useMemo(() => {
    const counts: Record<string, number> = {};

    rooms.forEach((room) => {
      counts[room.roomType] = (counts[room.roomType] || 0) + 1;
    });

    return Object.entries(counts)
      .map(([type, count]) => ({ type, count }))
      .sort((a, b) => b.count - a.count);
  }, [rooms]);

  const filteredRooms = useMemo(() => {
    const term = search.trim().toLowerCase();

    return rooms.filter((room) => {
      const matchesSearch =
        String(room.roomNo).toLowerCase().includes(term) ||
        room.roomType.toLowerCase().includes(term) ||
        room.department.toLowerCase().includes(term);

      const matchesStatus =
        statusFilter === 'All' ||
        (statusFilter === 'Occupied' && room.isOccupied) ||
        (statusFilter === 'Available' && !room.isOccupied);

      return matchesSearch && matchesStatus;
    });
  }, [rooms, search, statusFilter]);

  return (
    <div className="room-page">
      <div className="room-page-header">
        <div>
          <span className="room-eyebrow">HOSPITAL OPERATIONS</span>
          <h1>Rooms</h1>
          <p>Monitor room availability and occupancy across the hospital.</p>
        </div>

        <button className="room-refresh-btn" onClick={fetchRooms}>
          <span className="refresh-icon">↻</span>
          Refresh
        </button>
      </div>

      {error && (
        <div className="room-error">
          <strong>Could not load room data.</strong>
          <span>{error}</span>
          <span>
            Check that the backend is running and
            <code> {API_URL}</code> is accessible.
          </span>
        </div>
      )}

      <section className="room-stat-grid">
        <div className="room-stat-card">
          <div className="room-stat-top">
            <span>Total Rooms</span>
            <span className="room-stat-icon blue-icon">▦</span>
          </div>
          <strong>{loading ? '—' : totalRooms}</strong>
          <small>Registered hospital rooms</small>
        </div>

        <div className="room-stat-card">
          <div className="room-stat-top">
            <span>Occupied Rooms</span>
            <span className="room-stat-icon pink-icon">▣</span>
          </div>
          <strong>{loading ? '—' : occupiedRooms}</strong>
          <small>Currently occupied</small>
        </div>

        <div className="room-stat-card">
          <div className="room-stat-top">
            <span>Available Rooms</span>
            <span className="room-stat-icon green-icon">✓</span>
          </div>
          <strong>{loading ? '—' : availableRooms}</strong>
          <small>Ready for use</small>
        </div>

        <div className="room-stat-card">
          <div className="room-stat-top">
            <span>Occupancy Rate</span>
            <span className="room-stat-icon purple-icon">◷</span>
          </div>
          <strong>{loading ? '—' : `${occupancyRate.toFixed(1)}%`}</strong>
          <small>Rooms currently in use</small>
        </div>
      </section>

      <section className="room-chart-grid">
        <div className="room-panel room-pie-panel">
          <div className="room-panel-heading">
            <div>
              <h2>Room Occupancy</h2>
              <p>Occupied and available room distribution</p>
            </div>
          </div>

          {loading ? (
            <div className="room-chart-message">Loading chart...</div>
          ) : totalRooms === 0 ? (
            <div className="room-chart-message">No room data available.</div>
          ) : (
            <div className="room-pie-content">
              <div className="room-pie-chart">
                <ResponsiveContainer width="100%" height="100%">
                  <PieChart>
                    <Pie
                      data={pieData}
                      dataKey="value"
                      nameKey="name"
                      cx="50%"
                      cy="50%"
                      innerRadius={65}
                      outerRadius={95}
                      paddingAngle={4}
                      stroke="none"
                    >
                      <Cell fill="#e8798e" />
                      <Cell fill="#28b995" />
                    </Pie>
                    <Tooltip
                      contentStyle={{
                        background: '#111e32',
                        border: '1px solid #263851',
                        borderRadius: '9px',
                        color: '#e7f0ff',
                      }}
                    />
                  </PieChart>
                </ResponsiveContainer>

                <div className="room-pie-center">
                  <strong>{totalRooms}</strong>
                  <span>Total Rooms</span>
                </div>
              </div>

              <div className="room-pie-legend">
                <div>
                  <span className="legend-dot occupied-dot" />
                  <span>Occupied</span>
                  <strong>{occupiedRooms}</strong>
                </div>
                <div>
                  <span className="legend-dot available-dot" />
                  <span>Available</span>
                  <strong>{availableRooms}</strong>
                </div>
              </div>
            </div>
          )}
        </div>

        <div className="room-panel room-bar-panel">
          <div className="room-panel-heading">
            <div>
              <h2>Rooms by Type</h2>
              <p>Number of rooms in each category</p>
            </div>
          </div>

          {loading ? (
            <div className="room-chart-message">Loading chart...</div>
          ) : roomTypeData.length === 0 ? (
            <div className="room-chart-message">No room data available.</div>
          ) : (
            <div className="room-bar-chart">
              <ResponsiveContainer width="100%" height="100%">
                <BarChart
                  data={roomTypeData}
                  margin={{ top: 15, right: 15, left: -15, bottom: 5 }}
                  barCategoryGap="28%"
                >
                  <CartesianGrid
                    stroke="#263851"
                    strokeDasharray="3 3"
                    vertical={false}
                  />
                  <XAxis
                    dataKey="type"
                    tick={{ fill: '#9aabc3', fontSize: 11 }}
                    axisLine={{ stroke: '#263851' }}
                    tickLine={false}
                  />
                  <YAxis
                    allowDecimals={false}
                    tick={{ fill: '#9aabc3', fontSize: 11 }}
                    axisLine={false}
                    tickLine={false}
                  />
                  <Tooltip
                    cursor={{ fill: 'rgba(114,183,255,0.07)' }}
                    contentStyle={{
                      background: '#111e32',
                      border: '1px solid #263851',
                      borderRadius: '9px',
                      color: '#e7f0ff',
                    }}
                  />
                  <Bar
                    dataKey="count"
                    name="Rooms"
                    fill="#72b7ff"
                    radius={[6, 6, 0, 0]}
                    maxBarSize={38}
                  />
                </BarChart>
              </ResponsiveContainer>
            </div>
          )}
        </div>
      </section>

      <section className="room-panel room-table-panel">
        <div className="room-table-heading">
          <div>
            <h2>Room Directory</h2>
            <p>Search and view registered hospital rooms</p>
          </div>
          <span className="room-result-count">
            {loading ? 'Loading...' : `${filteredRooms.length} rooms`}
          </span>
        </div>

        <div className="room-table-controls">
          <div className="room-search-box">
            <span>⌕</span>
            <input
              type="text"
              placeholder="Search room number, type or department..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
            {search && (
              <button
                className="room-clear-search"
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
            aria-label="Filter rooms by status"
          >
            <option value="All">All Rooms</option>
            <option value="Occupied">Occupied</option>
            <option value="Available">Available</option>
          </select>
        </div>

        <div className="room-table-scroll">
          <table className="room-table">
            <thead>
              <tr>
                <th>Room No.</th>
                <th>Room Type</th>
                <th>Department</th>
                <th>Status</th>
              </tr>
            </thead>

            <tbody>
              {loading ? (
                <tr>
                  <td colSpan={4} className="room-empty-row">
                    Loading room records...
                  </td>
                </tr>
              ) : filteredRooms.length === 0 ? (
                <tr>
                  <td colSpan={4} className="room-empty-row">
                    No rooms match your search.
                  </td>
                </tr>
              ) : (
                filteredRooms.map((room, index) => (
                  <tr key={`${room.roomNo}-${index}`}>
                    <td className="room-number-cell">#{room.roomNo}</td>
                    <td>{room.roomType}</td>
                    <td>{room.department}</td>
                    <td>
                      <span
                        className={`room-status ${
                          room.isOccupied ? 'status-occupied' : 'status-available'
                        }`}
                      >
                        <span className="status-indicator" />
                        {room.isOccupied ? 'Occupied' : 'Available'}
                      </span>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </section>
    </div>
  );
}

export default Room;
