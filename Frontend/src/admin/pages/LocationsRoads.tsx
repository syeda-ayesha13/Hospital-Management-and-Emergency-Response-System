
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
  ScatterChart,
  Scatter,
  ZAxis,
  Line,
} from 'recharts';

const API_BASE = 'http://localhost:5266/api';

type Location = {
  location_Id: number;
  location_Name: string;
  location_Type: string;
  latitude: number;
  longitude: number;
};

type Road = {
  road_Id: number;
  from_Location_Id: number;
  fromLocation: string;
  to_Location_Id: number;
  toLocation: string;
  distance_Km: number;
  travel_Time_Min: number;
  road_Type: string;
};

type DirectoryTab = 'Locations' | 'Roads';

const COLORS = ['#72b7ff', '#28b995', '#b99aff', '#e8798e'];

const ROAD_TYPE_COLORS: Record<string, string> = {
  Highway: '#72b7ff',
  'City Road': '#28c995',
  District: '#e8798e',
  'District Road': '#e8798e',
  Other: '#b99aff',
};

function formatMinutes(value: number) {
  return `${value.toFixed(1)} min`;
}

function LocationsRoads() {
  const [locations, setLocations] = useState<Location[]>([]);
  const [roads, setRoads] = useState<Road[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const [activeTab, setActiveTab] = useState<DirectoryTab>('Locations');

  const [locationSearch, setLocationSearch] = useState('');
  const [roadSearch, setRoadSearch] = useState('');
  const [locationTypeFilter, setLocationTypeFilter] = useState('All');
  const [roadTypeFilter, setRoadTypeFilter] = useState('All');

  // Load both existing APIs
  useEffect(() => {
    const loadData = async () => {
      try {
        setLoading(true);
        setError('');

        const [locationsResponse, roadsResponse] = await Promise.all([
          fetch(`${API_BASE}/locations`),
          fetch(`${API_BASE}/roads`),
        ]);

        if (!locationsResponse.ok) {
          throw new Error(`Locations API returned ${locationsResponse.status}`);
        }

        if (!roadsResponse.ok) {
          throw new Error(`Roads API returned ${roadsResponse.status}`);
        }

        const locationsData = await locationsResponse.json();
        const roadsData = await roadsResponse.json();

        const locationList = Array.isArray(locationsData)
          ? locationsData
          : locationsData?.$values ?? locationsData?.data ?? [];

        const roadList = Array.isArray(roadsData)
          ? roadsData
          : roadsData?.$values ?? roadsData?.data ?? [];

        setLocations(locationList);
        setRoads(roadList);
      } catch (err) {
        console.error('Locations & Roads loading error:', err);
        setError(
          err instanceof Error
            ? err.message
            : 'Unable to load locations and roads.'
        );
      } finally {
        setLoading(false);
      }
    };

    loadData();
  }, []);

  // Count how many roads connect to each location
  const locationConnectivity = useMemo(() => {
    const connectionCounts = new Map<number, number>();

    locations.forEach((location) => {
      connectionCounts.set(Number(location.location_Id), 0);
    });

    roads.forEach((road) => {
      const fromId = Number(road.from_Location_Id);
      const toId = Number(road.to_Location_Id);

      connectionCounts.set(
        fromId,
        (connectionCounts.get(fromId) || 0) + 1
      );

      connectionCounts.set(
        toId,
        (connectionCounts.get(toId) || 0) + 1
      );
    });

    return connectionCounts;
  }, [locations, roads]);

  const connectivityChartData = useMemo(() => {
    const counts = {
      Hub: 0,
      Connected: 0,
      Endpoint: 0,
      Isolated: 0,
    };

    for (const count of locationConnectivity.values()) {
      if (count >= 5) {
        counts.Hub++;
      } else if (count >= 2) {
        counts.Connected++;
      } else if (count === 1) {
        counts.Endpoint++;
      } else {
        counts.Isolated++;
      }
    }

    return [
      { name: 'Hub (5+ roads)', value: counts.Hub },
      { name: 'Connected (2–4)', value: counts.Connected },
      { name: 'Endpoint (1 road)', value: counts.Endpoint },
      { name: 'Isolated (0 roads)', value: counts.Isolated },
    ].filter((item) => item.value > 0);
  }, [locationConnectivity]);

  // Summary calculations
  const connectedLocations = useMemo(() => {
    return Array.from(locationConnectivity.values()).filter(
      (count) => count > 0
    ).length;
  }, [locationConnectivity]);

  const averageTravelTime = useMemo(() => {
    const validTimes = roads
      .map((road) => Number(road.travel_Time_Min))
      .filter((time) => Number.isFinite(time) && time > 0);

    if (validTimes.length === 0) return 0;

    return (
      validTimes.reduce((sum, time) => sum + time, 0) /
      validTimes.length
    );
  }, [roads]);

  const minTravelTime = useMemo(() => {
    const validTimes = roads
      .map((road) => Number(road.travel_Time_Min))
      .filter((time) => Number.isFinite(time) && time > 0);

    return validTimes.length ? Math.min(...validTimes) : 0;
  }, [roads]);

  const maxTravelTime = useMemo(() => {
    const validTimes = roads
      .map((road) => Number(road.travel_Time_Min))
      .filter((time) => Number.isFinite(time) && time > 0);

    return validTimes.length ? Math.max(...validTimes) : 0;
  }, [roads]);

  // Roads grouped by road type
  const roadsByType = useMemo(() => {
    const grouped: Record<string, number> = {};

    roads.forEach((road) => {
      const type = road.road_Type || 'Other';
      grouped[type] = (grouped[type] || 0) + 1;
    });

    return Object.entries(grouped)
      .map(([roadType, count]) => ({ roadType, count }))
      .sort((a, b) => b.count - a.count);
  }, [roads]);

  const locationTypes = useMemo(
    () => [
      'All',
      ...Array.from(
        new Set(locations.map((l) => l.location_Type || 'Other'))
      ),
    ],
    [locations]
  );

  const roadTypes = useMemo(
    () => [
      'All',
      ...Array.from(
        new Set(roads.map((r) => r.road_Type || 'Other'))
      ),
    ],
    [roads]
  );

  const filteredLocations = useMemo(() => {
    const search = locationSearch.toLowerCase().trim();

    return locations.filter((location) => {
      const matchesSearch =
        String(location.location_Id).includes(search) ||
        (location.location_Name || '').toLowerCase().includes(search) ||
        (location.location_Type || '').toLowerCase().includes(search);

      const matchesType =
        locationTypeFilter === 'All' ||
        location.location_Type === locationTypeFilter;

      return matchesSearch && matchesType;
    });
  }, [locations, locationSearch, locationTypeFilter]);

  const filteredRoads = useMemo(() => {
    const search = roadSearch.toLowerCase().trim();

    return roads.filter((road) => {
      const matchesSearch =
        String(road.road_Id).includes(search) ||
        (road.fromLocation || '').toLowerCase().includes(search) ||
        (road.toLocation || '').toLowerCase().includes(search) ||
        (road.road_Type || '').toLowerCase().includes(search);

      const matchesType =
        roadTypeFilter === 'All' || road.road_Type === roadTypeFilter;

      return matchesSearch && matchesType;
    });
  }, [roads, roadSearch, roadTypeFilter]);

  // Prepare valid scatter plot data
  const scatterData = useMemo(() => {
    return roads
      .map((road) => ({
        ...road,
        x: Number(road.distance_Km),
        y: Number(road.travel_Time_Min),
        roadType: road.road_Type || 'Other',
      }))
      .filter(
        (road) =>
          Number.isFinite(road.x) &&
          Number.isFinite(road.y) &&
          road.x > 0 &&
          road.y > 0
      );
  }, [roads]);

  // Available road types for scatter plot
  const scatterRoadTypes = useMemo(
    () => [...new Set(scatterData.map((road) => road.roadType))],
    [scatterData]
  );

  // Pearson correlation coefficient
  const correlation = useMemo(() => {
    const n = scatterData.length;

    if (n < 2) return 0;

    const meanX =
      scatterData.reduce((sum, road) => sum + road.x, 0) / n;

    const meanY =
      scatterData.reduce((sum, road) => sum + road.y, 0) / n;

    const numerator = scatterData.reduce(
      (sum, road) =>
        sum + (road.x - meanX) * (road.y - meanY),
      0
    );

    const denominatorX = Math.sqrt(
      scatterData.reduce(
        (sum, road) => sum + Math.pow(road.x - meanX, 2),
        0
      )
    );

    const denominatorY = Math.sqrt(
      scatterData.reduce(
        (sum, road) => sum + Math.pow(road.y - meanY, 2),
        0
      )
    );

    if (!denominatorX || !denominatorY) return 0;

    return numerator / (denominatorX * denominatorY);
  }, [scatterData]);

  // Calculate linear regression trend line
  const trendLineData = useMemo(() => {
    const n = scatterData.length;

    if (n < 2) return [];

    const meanX =
      scatterData.reduce((sum, road) => sum + road.x, 0) / n;

    const meanY =
      scatterData.reduce((sum, road) => sum + road.y, 0) / n;

    const numerator = scatterData.reduce(
      (sum, road) =>
        sum + (road.x - meanX) * (road.y - meanY),
      0
    );

    const denominator = scatterData.reduce(
      (sum, road) => sum + Math.pow(road.x - meanX, 2),
      0
    );

    if (!denominator) return [];

    const slope = numerator / denominator;
    const intercept = meanY - slope * meanX;

    const minX = Math.min(...scatterData.map((road) => road.x));
    const maxX = Math.max(...scatterData.map((road) => road.x));

    return [
      { x: minX, y: slope * minX + intercept },
      { x: maxX, y: slope * maxX + intercept },
    ];
  }, [scatterData]);

  const correlationDescription =
    Math.abs(correlation) >= 0.7
      ? 'Strong relationship'
      : Math.abs(correlation) >= 0.4
      ? 'Moderate relationship'
      : 'Weak relationship';

  if (loading) {
    return (
      <div className="lr-page">
        <div className="lr-loading">
          Loading locations and road network...
        </div>
      </div>
    );
  }

  return (
    <div className="lr-page">
      <div className="lr-page-header">
        <div>
          <span className="lr-eyebrow">HOSPITAL OPERATIONS</span>
          <h1>Locations &amp; Roads</h1>
          <p>
            Monitor registered locations, road connections and route travel
            times.
          </p>
        </div>

        <div className="lr-live-indicator">
          <span />
          Live API Data
        </div>
      </div>

      {error && (
        <div className="lr-error">
          <strong>Unable to load data.</strong> {error}
          <p>
            Check that the backend is running and both API endpoints are
            available.
          </p>
        </div>
      )}

      {/* Summary cards */}
      <section className="lr-stats-grid">
        <div className="lr-stat-card lr-blue">
          <div className="lr-stat-top">
            <span>Total Locations</span>
            <span className="lr-stat-icon">⌖</span>
          </div>
          <strong>{locations.length}</strong>
          <small>Registered locations</small>
        </div>

        <div className="lr-stat-card lr-green">
          <div className="lr-stat-top">
            <span>Total Roads</span>
            <span className="lr-stat-icon">↗</span>
          </div>
          <strong>{roads.length}</strong>
          <small>Registered road connections</small>
        </div>

        <div className="lr-stat-card lr-purple">
          <div className="lr-stat-top">
            <span>Connected Locations</span>
            <span className="lr-stat-icon">⌘</span>
          </div>
          <strong>{connectedLocations}</strong>
          <small>Unique locations linked by roads</small>
        </div>

        <div className="lr-stat-card lr-pink">
          <div className="lr-stat-top">
            <span>Average Travel Time</span>
            <span className="lr-stat-icon">◷</span>
          </div>
          <strong>{formatMinutes(averageTravelTime)}</strong>
          <small>Across roads with valid travel times</small>
        </div>
      </section>

      {/* Connectivity pie chart and road type bar chart */}
      <section className="lr-chart-grid">
        <div className="lr-panel">
          <div className="lr-panel-heading">
            <div>
              <h2>Location Connectivity</h2>
              <p>Locations grouped by number of connecting roads</p>
            </div>
            <span className="lr-chart-tag">NETWORK INSIGHT</span>
          </div>

          {connectivityChartData.length > 0 ? (
            <>
              <div className="lr-pie-wrap">
                <ResponsiveContainer width="100%" height={280}>
                  <PieChart>
                    <Pie
                      data={connectivityChartData}
                      dataKey="value"
                      nameKey="name"
                      cx="50%"
                      cy="48%"
                      innerRadius={65}
                      outerRadius={100}
                      paddingAngle={3}
                    >
                      {connectivityChartData.map((entry, index) => (
                        <Cell
                          key={entry.name}
                          fill={COLORS[index % COLORS.length]}
                        />
                      ))}
                    </Pie>

                    <Tooltip
                      formatter={(value) => [
                        `${value} locations`,
                        'Count',
                      ]}
                      contentStyle={{
                        background: '#101b2d',
                        border: '1px solid #263851',
                        borderRadius: 10,
                        color: '#e7f0ff',
                      }}
                    />

                    <Legend
                      verticalAlign="bottom"
                      iconType="circle"
                      wrapperStyle={{
                        color: '#9aabc3',
                        fontSize: 11,
                      }}
                    />
                  </PieChart>
                </ResponsiveContainer>
              </div>

              <p className="lr-chart-note">
                A hub has at least 5 road connections. Connected locations
                have 2–4, endpoints have 1, and isolated locations have none.
              </p>
            </>
          ) : (
            <div className="lr-empty-chart">
              No location connectivity data available.
            </div>
          )}
        </div>

        <div className="lr-panel">
          <div className="lr-panel-heading">
            <div>
              <h2>Roads by Type</h2>
              <p>Number of roads in each category</p>
            </div>
            <span className="lr-chart-tag">ROAD NETWORK</span>
          </div>

          {roadsByType.length > 0 ? (
            <ResponsiveContainer width="100%" height={300}>
              <BarChart
                data={roadsByType}
                margin={{ top: 12, right: 12, left: -12, bottom: 12 }}
                barCategoryGap="5%"
              >
                <CartesianGrid
                  stroke="#263851"
                  strokeDasharray="3 3"
                  vertical={false}
                />

                <XAxis
                  dataKey="roadType"
                  stroke="#8494ae"
                  tick={{ fill: '#9aabc3', fontSize: 11 }}
                  axisLine={false}
                  tickLine={false}
                />

                <YAxis
                  allowDecimals={false}
                  stroke="#8494ae"
                  tick={{ fill: '#9aabc3', fontSize: 11 }}
                  axisLine={false}
                  tickLine={false}
                />

                <Tooltip
                  contentStyle={{
                    background: '#101b2d',
                    border: '1px solid #263851',
                    borderRadius: 10,
                    color: '#e7f0ff',
                  }}
                />

                <Bar
                  dataKey="count"
                  name="Number of Roads"
                  fill="#72b7ff"
                  radius={[6, 6, 0, 0]}
                  barSize={48}
                />
              </BarChart>
            </ResponsiveContainer>
          ) : (
            <div className="lr-empty-chart">
              No road data available.
            </div>
          )}
        </div>
      </section>

      {/* Distance vs Travel Time scatter analysis */}
      <section className="lr-panel lr-travel-panel">
        <div className="lr-panel-heading">
          <div>
            <h2>Distance vs Travel Time</h2>
            <p>
              Relationship between road distance and estimated travel time
            </p>
          </div>
          <span className="lr-chart-tag">CORRELATION ANALYSIS</span>
        </div>

        <div className="lr-travel-metrics">
          <div className="lr-travel-metric">
            <span className="lr-metric-dot lr-dot-green" />
            <div>
              <small>Fastest Road</small>
              <strong>
                {minTravelTime > 0 ? formatMinutes(minTravelTime) : '—'}
              </strong>
            </div>
          </div>

          <div className="lr-travel-metric">
            <span className="lr-metric-dot lr-dot-blue" />
            <div>
              <small>Average Time</small>
              <strong>
                {averageTravelTime > 0
                  ? formatMinutes(averageTravelTime)
                  : '—'}
              </strong>
            </div>
          </div>

          <div className="lr-travel-metric">
            <span className="lr-metric-dot lr-dot-pink" />
            <div>
              <small>Slowest Road</small>
              <strong>
                {maxTravelTime > 0 ? formatMinutes(maxTravelTime) : '—'}
              </strong>
            </div>
          </div>
        </div>

        <div className="lr-correlation-summary">
          <div className="lr-correlation-value">
            <small>Correlation coefficient (r)</small>
            <strong>
              {scatterData.length >= 2
                ? `${correlation >= 0 ? '+' : ''}${correlation.toFixed(2)}`
                : '—'}
            </strong>
          </div>

          <div className="lr-correlation-description">
            <strong>
              {scatterData.length >= 2
                ? correlationDescription
                : 'Insufficient data'}
            </strong>
            <p>
              {scatterData.length < 2
                ? 'At least two valid road records are needed.'
                : correlation > 0
                ? 'Travel time generally increases as distance increases.'
                : correlation < 0
                ? 'Travel time generally decreases as distance increases.'
                : 'There is no clear linear relationship in the data.'}
            </p>
          </div>
        </div>

        {scatterData.length > 0 ? (
          <div className="lr-scatter-chart">
            <ResponsiveContainer width="100%" height={380}>
              <ScatterChart
  margin={{ top: 20, right: 25, bottom: 30, left: 15 }}
>
  <CartesianGrid
    stroke="#263851"
    strokeDasharray="3 3"
  />

  <XAxis
    type="number"
    dataKey="x"
    name="Distance"
    unit=" km"
    stroke="#8494ae"
    tick={{ fill: '#9aabc3', fontSize: 11 }}
    axisLine={false}
    tickLine={false}
    label={{
      value: 'Road Distance (km)',
      position: 'insideBottom',
      offset: -20,
      fill: '#9aabc3',
      fontSize: 12,
    }}
  />

  <YAxis
    type="number"
    dataKey="y"
    name="Travel Time"
    unit=" min"
    stroke="#8494ae"
    tick={{ fill: '#9aabc3', fontSize: 11 }}
    axisLine={false}
    tickLine={false}
    label={{
      value: 'Travel Time (minutes)',
      angle: -90,
      position: 'insideLeft',
      fill: '#9aabc3',
      fontSize: 11,
    }}
  />

  <ZAxis range={[65, 65]} />

  <Tooltip
    cursor={{
      strokeDasharray: '4 4',
      stroke: '#8494ae',
    }}
    content={({ active, payload }) => {
      if (!active || !payload?.length) return null;

      const road = payload[0].payload as Road & {
        x: number;
        y: number;
        roadType: string;
      };

      return (
        <div className="lr-scatter-tooltip">
          <strong>
            {road.fromLocation} → {road.toLocation}
          </strong>
          <span>Road ID: #{road.road_Id}</span>
          <span>Distance: {road.x.toFixed(1)} km</span>
          <span>Travel time: {road.y.toFixed(1)} min</span>
          <span>Road type: {road.roadType}</span>
        </div>
      );
    }}
  />

  <Legend
    verticalAlign="top"
    height={38}
    wrapperStyle={{
      color: '#9aabc3',
      fontSize: 11,
    }}
  />

  {/* Individual road categories */}
  {scatterRoadTypes.map((type) => (
    <Scatter
      key={type}
      name={type}
      data={scatterData.filter(
        (road) => road.roadType === type
      )}
      dataKey="y"
      fill={ROAD_TYPE_COLORS[type] || '#b99aff'}
      fillOpacity={0.9}
      shape="circle"
    />
  ))}

  {/* Regression trend line */}
  {trendLineData.length === 2 && (
    <Line
      name="Overall trend"
      data={trendLineData}
      dataKey="y"
      type="linear"
      stroke="#e7f0ff"
      strokeWidth={2}
      strokeDasharray="6 4"
      dot={false}
      activeDot={false}
      legendType="none"
      isAnimationActive={false}
    />
  )}
</ScatterChart>
            </ResponsiveContainer>
          </div>
        ) : (
          <div className="lr-empty-chart">
            No valid distance and travel-time records available.
          </div>
        )}

        <p className="lr-chart-note">
          Each dot represents one road. Colours distinguish road types, and
          the dashed line shows the overall linear trend. The correlation
          coefficient measures the strength and direction of the linear
          relationship. Travel times are dataset estimates, not live traffic
          measurements.
        </p>
      </section>

      {/* Network directory */}
      <section className="lr-panel lr-table-panel">
        <div className="lr-directory-header">
          <div>
            <h2>Network Directory</h2>
            <p>
              Search and browse registered locations and road connections
            </p>
          </div>

          <div className="lr-directory-tabs">
            <button
              type="button"
              className={`lr-directory-tab ${
                activeTab === 'Locations' ? 'active' : ''
              }`}
              onClick={() => setActiveTab('Locations')}
            >
              <span>⌖</span>
              Locations
              <span className="lr-tab-count">{locations.length}</span>
            </button>

            <button
              type="button"
              className={`lr-directory-tab ${
                activeTab === 'Roads' ? 'active' : ''
              }`}
              onClick={() => setActiveTab('Roads')}
            >
              <span>↗</span>
              Roads
              <span className="lr-tab-count">{roads.length}</span>
            </button>
          </div>
        </div>

        {/* Locations table */}
        {activeTab === 'Locations' && (
          <>
            <div className="lr-panel-heading lr-table-heading">
              <div>
                <h2>Locations Directory</h2>
                <p>Search and browse all registered locations</p>
              </div>
              <span className="lr-record-count">
                {filteredLocations.length} records
              </span>
            </div>

            <div className="lr-table-controls">
              <input
                type="text"
                placeholder="Search by name, ID or type..."
                value={locationSearch}
                onChange={(e) => setLocationSearch(e.target.value)}
              />

              <select
                value={locationTypeFilter}
                onChange={(e) => setLocationTypeFilter(e.target.value)}
              >
                {locationTypes.map((type) => (
                  <option key={type} value={type}>
                    {type === 'All' ? 'All Location Types' : type}
                  </option>
                ))}
              </select>
            </div>

            <div className="lr-table-scroll">
              <table className="lr-table">
                <thead>
                  <tr>
                    <th>Location ID</th>
                    <th>Location Name</th>
                    <th>Type</th>
                    <th>Connections</th>
                    <th>Latitude</th>
                    <th>Longitude</th>
                  </tr>
                </thead>

                <tbody>
                  {filteredLocations.length > 0 ? (
                    filteredLocations.map((location) => (
                      <tr key={location.location_Id}>
                        <td>#{location.location_Id}</td>
                        <td className="lr-primary-cell">
                          {location.location_Name}
                        </td>
                        <td>
                          <span className="lr-type-pill">
                            {location.location_Type}
                          </span>
                        </td>
                        <td>
                          {locationConnectivity.get(
                            Number(location.location_Id)
                          ) || 0}
                        </td>
                        <td>{Number(location.latitude).toFixed(4)}</td>
                        <td>{Number(location.longitude).toFixed(4)}</td>
                      </tr>
                    ))
                  ) : (
                    <tr>
                      <td colSpan={6} className="lr-no-results">
                        No matching locations found.
                      </td>
                    </tr>
                  )}
                </tbody>
              </table>
            </div>
          </>
        )}

        {/* Roads table */}
        {activeTab === 'Roads' && (
          <>
            <div className="lr-panel-heading lr-table-heading">
              <div>
                <h2>Road Network Directory</h2>
                <p>Browse routes, distances and estimated travel times</p>
              </div>
              <span className="lr-record-count">
                {filteredRoads.length} records
              </span>
            </div>

            <div className="lr-table-controls">
              <input
                type="text"
                placeholder="Search by road, source or destination..."
                value={roadSearch}
                onChange={(e) => setRoadSearch(e.target.value)}
              />

              <select
                value={roadTypeFilter}
                onChange={(e) => setRoadTypeFilter(e.target.value)}
              >
                {roadTypes.map((type) => (
                  <option key={type} value={type}>
                    {type === 'All' ? 'All Road Types' : type}
                  </option>
                ))}
              </select>
            </div>

            <div className="lr-table-scroll">
              <table className="lr-table">
                <thead>
                  <tr>
                    <th>Road ID</th>
                    <th>From</th>
                    <th>To</th>
                    <th>Distance</th>
                    <th>Travel Time</th>
                    <th>Road Type</th>
                  </tr>
                </thead>

                <tbody>
                  {filteredRoads.length > 0 ? (
                    filteredRoads.map((road) => (
                      <tr key={road.road_Id}>
                        <td>#{road.road_Id}</td>
                        <td className="lr-primary-cell">
                          {road.fromLocation}
                        </td>
                        <td className="lr-primary-cell">
                          {road.toLocation}
                        </td>
                        <td>
                          {Number(road.distance_Km).toFixed(1)} km
                        </td>
                        <td>
                          <span className="lr-time-value">
                            {Number(road.travel_Time_Min).toFixed(0)} min
                          </span>
                        </td>
                        <td>
                          <span className="lr-type-pill">
                            {road.road_Type}
                          </span>
                        </td>
                      </tr>
                    ))
                  ) : (
                    <tr>
                      <td colSpan={6} className="lr-no-results">
                        No matching roads found.
                      </td>
                    </tr>
                  )}
                </tbody>
              </table>
            </div>
          </>
        )}
      </section>
    </div>
  );
}

export default LocationsRoads;
