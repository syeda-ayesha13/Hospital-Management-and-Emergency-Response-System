import { useEffect, useMemo, useState } from 'react';
import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer,
} from 'recharts';

type Bed = {
  bed_No: number;
  ward_No: number;
  ward_Name: string;
  isOccupied: boolean;
};

type BedSummary = {
  totalBeds: number;
  occupiedBeds: number;
  availableBeds: number;
  occupancyRate: number;
};

type Ward = {
  ward_No: number;
  ward_Name: string;
  total: number;
  occupied: number;
  available: number;
};

function WardsBeds() {
  const [beds, setBeds] = useState<Bed[]>([]);
  const [summary, setSummary] = useState<BedSummary | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [search, setSearch] = useState('');
  const [filter, setFilter] = useState('All');

  useEffect(() => {
    const fetchData = async () => {
      try {
        const [bedsResponse, summaryResponse] = await Promise.all([
          fetch('http://localhost:5266/api/beds'),
          fetch('http://localhost:5266/api/beds/summary'),
        ]);

        if (!bedsResponse.ok || !summaryResponse.ok) {
          throw new Error('Unable to load hospital bed data.');
        }

        const [bedsData, summaryData] = await Promise.all([
          bedsResponse.json(),
          summaryResponse.json(),
        ]);

        setBeds(bedsData);
        setSummary(summaryData);
      } catch (err) {
        console.error(err);
        setError('Unable to load bed data. Check your backend connection.');
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, []);

  const wards = useMemo(() => {
  const grouped = beds.reduce((acc, bed) => {
    const wardName = bed.ward_Name || `Ward ${bed.ward_No}`;

    if (!acc[wardName]) {
      acc[wardName] = {
        ward_No: bed.ward_No,
        ward_Name: wardName,
        total: 0,
        occupied: 0,
        available: 0,
      };
    }

    const ward = acc[wardName];

    ward.total++;

    if (bed.isOccupied) {
      ward.occupied++;
    } else {
      ward.available++;
    }

    return acc;
  }, {} as Record<string, Ward>);

  return Object.values(grouped).sort(
    (a, b) => a.ward_Name.localeCompare(b.ward_Name)
  );
}, [beds]);

  const filteredBeds = beds.filter((bed) => {
    const matchesSearch =
      bed.ward_Name.toLowerCase().includes(search.toLowerCase()) ||
      bed.ward_No.toString().includes(search) ||
      bed.bed_No.toString().includes(search);

    const matchesFilter =
      filter === 'All' ||
      (filter === 'Occupied' && bed.isOccupied) ||
      (filter === 'Available' && !bed.isOccupied);

    return matchesSearch && matchesFilter;
  });

  const chartHeight = Math.max(490, wards.length * 8);

  const cardStyle: React.CSSProperties = {
    background: '#101b2d',
    border: '1px solid #1d3049',
    borderRadius: '13px',
    padding: '21px',
    minWidth: 0,
  };

  const mutedStyle: React.CSSProperties = {
    color: '#8494ae',
    fontSize: '12px',
  };

  const valueStyle: React.CSSProperties = {
    fontSize: '29px',
    fontWeight: 700,
    color: '#f1f6ff',
    margin: '12px 0 5px',
  };

  return (
    <div className="wards-beds-page">
      <div style={{ marginBottom: '28px' }}>
        <span style={{
          color: '#70baff',
          fontSize: '10px',
          fontWeight: 700,
          letterSpacing: '1.8px',
        }}>
          HOSPITAL OPERATIONS
        </span>

        <h1 style={{
          fontSize: '28px',
          color: '#f1f6ff',
          margin: '10px 0 7px',
        }}>
          Wards & Beds
        </h1>

        <p style={{ color: '#8494ae', fontSize: '13px', margin: 0 }}>
          Monitor ward capacity, bed availability and current occupancy.
        </p>
      </div>

      {error && (
        <div style={{
          padding: '14px',
          background: '#48283e',
          color: '#f49ab5',
          borderRadius: '9px',
          marginBottom: '20px',
        }}>
          {error}
        </div>
      )}

      {/* SUMMARY CARDS */}

      <section style={{
        display: 'grid',
        gridTemplateColumns: 'repeat(auto-fit, minmax(190px, 1fr))',
        gap: '17px',
        marginBottom: '28px',
      }}>
        <div style={cardStyle}>
          <span style={mutedStyle}>Total Beds</span>
          <div style={valueStyle}>
            {loading ? '...' : summary?.totalBeds ?? '—'}
          </div>
          <span style={mutedStyle}>Across all wards</span>
        </div>

        <div style={cardStyle}>
          <span style={mutedStyle}>Occupied Beds</span>
          <div style={{ ...valueStyle, color: '#f0788c' }}>
            {loading ? '...' : summary?.occupiedBeds ?? '—'}
          </div>
          <span style={mutedStyle}>Currently occupied</span>
        </div>

        <div style={cardStyle}>
          <span style={mutedStyle}>Available Beds</span>
          <div style={{ ...valueStyle, color: '#28c995' }}>
            {loading ? '...' : summary?.availableBeds ?? '—'}
          </div>
          <span style={mutedStyle}>Ready for admission</span>
        </div>

        <div style={cardStyle}>
          <span style={mutedStyle}>Occupancy Rate</span>
          <div style={valueStyle}>
            {loading
              ? '...'
              : `${Number(summary?.occupancyRate ?? 0).toFixed(1)}%`}
          </div>

          <div style={{
            height: '7px',
            background: '#263851',
            borderRadius: '10px',
            marginTop: '14px',
            overflow: 'hidden',
          }}>
            <div style={{
              height: '100%',
              width: `${summary?.occupancyRate ?? 0}%`,
              background: '#72b7ff',
              borderRadius: '10px',
            }} />
          </div>
        </div>
      </section>

      {/* WARD OCCUPANCY CHART */}

      <section style={{
        ...cardStyle,
        marginBottom: '28px',
      }}>
        <div style={{
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center',
          flexWrap: 'wrap',
          gap: '8px',
          marginBottom: '20px',
        }}>
          <div>
            <h2 style={{
              color: '#e7f0ff',
              fontSize: '16px',
              margin: '0 0 6px',
            }}>
              Bed Occupancy & Availability
            </h2>
          </div>
        </div>

        <div style={{
          display: 'flex',
          gap: '20px',
          flexWrap: 'wrap',
          marginBottom: '16px',
        }}>
          <span style={{
            color: '#f0788c',
            fontSize: '12px',
          }}>
            ● Occupied Beds
          </span>

          <span style={{
            color: '#28c995',
            fontSize: '12px',
          }}>
            ● Available Beds
          </span>
        </div>

        {loading ? (
          <p style={{ color: '#8494ae', padding: '30px' }}>
            Loading ward information...
          </p>
        ) : wards.length === 0 ? (
          <p style={{ color: '#8494ae', padding: '30px' }}>
            No ward data available.
          </p>
        ) : (
          <div style={{
            maxHeight: '650px',
            overflowY: 'auto',
            overflowX: 'hidden',
            paddingRight: '12px',
          }}>
            <div style={{
              width: '100%',
              height: chartHeight,
              minWidth: '300px',
            }}>
              <ResponsiveContainer width="100%" height="100%">
                
                <BarChart
                  data={wards}
                  layout="horizontal"
                  margin={{
                    top: 5,
                    right: 25,
                    left: 10,
                    bottom: 5,
                  }}
                  barCategoryGap="24%"
                  barGap={4}
                >
                  <CartesianGrid
                    stroke="#263851"
                    strokeDasharray="3 3"
                    horizontal={false}
                  />

<XAxis
  type="category"
  dataKey="ward_Name"
  stroke="#8494ae"
  tick={{ fill: '#b8c8dd', fontSize: 10 }}
  axisLine={false}
  tickLine={false}
  interval={0}
  angle={-45}
  textAnchor="end"
  height={90}
/>

<YAxis
  type="number"
  allowDecimals={false}
  width={40}
  tickCount={5}
  stroke="#8494ae"
  tick={{ fill: '#8494ae', fontSize: 11 }}
  axisLine={false}
  tickLine={false}
/>

                  <Tooltip
                    cursor={{ fill: '#1b2b42' }}
                    contentStyle={{
                      background: '#111e32',
                      border: '1px solid #345578',
                      borderRadius: '9px',
                      color: '#e7f0ff',
                      fontSize: '12px',
                    }}
                    formatter={(value, name) => [
  value,
  name === 'Occupied Beds'
    ? 'Occupied Beds'
    : 'Available Beds',
]}
                    labelFormatter={(label) => `Ward: ${label}`}
                  />

                  <Legend
                    wrapperStyle={{
                      display: 'none',
                    }}
                  />

                  <Bar
                    dataKey="occupied"
                    name="Occupied Beds"
                    fill="#e8798e"
                    radius={[0, 4, 4, 0]}
                    barSize={10}
                  />

                  <Bar
                    dataKey="available"
                    name="Available Beds"
                    fill="#28b995"
                    radius={[0, 4, 4, 0]}
                    barSize={10}
                  />
                </BarChart>
              </ResponsiveContainer>
            </div>
          </div>
        )}
      </section>

      {/* BED REGISTRY */}

      <section style={cardStyle}>
        <div style={{
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center',
          flexWrap: 'wrap',
          gap: '15px',
          marginBottom: '20px',
        }}>
          <div>
            <h2 style={{
              color: '#e7f0ff',
              margin: '0 0 6px',
              fontSize: '19px',
            }}>
              Bed Registry
            </h2>

            <p style={{ ...mutedStyle, margin: 0 }}>
              Individual bed status across the hospital
            </p>
          </div>

          <div style={{
            display: 'flex',
            gap: '10px',
            flexWrap: 'wrap',
          }}>
            <input
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Search bed or ward..."
              style={{
                padding: '10px 13px',
                border: '1px solid #263851',
                borderRadius: '8px',
                background: '#0d1525',
                color: '#e7f0ff',
                outline: 'none',
                minWidth: '190px',
                fontSize: '12px',
              }}
            />

            <select
              value={filter}
              onChange={(e) => setFilter(e.target.value)}
              style={{
                padding: '10px 13px',
                border: '1px solid #263851',
                borderRadius: '8px',
                background: '#0d1525',
                color: '#e7f0ff',
                fontSize: '12px',
              }}
            >
              <option value="All">All Beds</option>
              <option value="Occupied">Occupied</option>
              <option value="Available">Available</option>
            </select>
          </div>
        </div>

        <div style={{ overflowX: 'auto' }}>
          <table style={{
            width: '100%',
            borderCollapse: 'collapse',
            minWidth: '550px',
          }}>
            <thead>
              <tr style={{
                background: '#0d1525',
                textAlign: 'left',
              }}>
                {['Bed ID', 'Ward', 'Ward ID', 'Status'].map((heading) => (
                  <th key={heading} style={{
                    padding: '14px',
                    color: '#8494ae',
                    fontSize: '11px',
                    fontWeight: 600,
                    borderBottom: '1px solid #263851',
                  }}>
                    {heading}
                  </th>
                ))}
              </tr>
            </thead>

            <tbody>
              {filteredBeds.map((bed) => (
                <tr key={bed.bed_No}>
                  <td style={{
                    padding: '14px',
                    color: '#e7f0ff',
                    borderBottom: '1px solid #1c2a40',
                    fontSize: '12px',
                  }}>
                    <strong>#{bed.bed_No}</strong>
                  </td>

                  <td style={{
                    padding: '14px',
                    color: '#c9d8ed',
                    borderBottom: '1px solid #1c2a40',
                    fontSize: '12px',
                  }}>
                    {bed.ward_Name}
                  </td>

                  <td style={{
                    padding: '14px',
                    color: '#9aabc3',
                    borderBottom: '1px solid #1c2a40',
                    fontSize: '12px',
                  }}>
                    {bed.ward_No}
                  </td>

                  <td style={{
                    padding: '14px',
                    borderBottom: '1px solid #1c2a40',
                  }}>
                    <span style={{
                      background: bed.isOccupied ? '#48283e' : '#153d37',
                      color: bed.isOccupied ? '#f49ab5' : '#57d6ae',
                      padding: '6px 11px',
                      borderRadius: '20px',
                      fontSize: '11px',
                      fontWeight: 600,
                    }}>
                      {bed.isOccupied ? 'Occupied' : 'Available'}
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {!loading && filteredBeds.length === 0 && (
          <div style={{
            textAlign: 'center',
            padding: '30px',
            color: '#8494ae',
          }}>
            No beds found.
          </div>
        )}

        <div style={{
          marginTop: '15px',
          color: '#71839e',
          fontSize: '11px',
        }}>
          Showing {filteredBeds.length} of {beds.length} beds
        </div>
      </section>
    </div>
  );
}

export default WardsBeds;