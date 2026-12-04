import { useEffect, useState } from "react";
import { getEmergencies } from "../../../services/emergencyService";
import "./EmergencyDashboard.css";

type Emergency = {
  id: string;
  patient: string;
  patientKind: "Existing" | "Temporary";
  type: string;
  severity: string;
  status: string;
  time: string;
};

function EmergencyDashboard() {
  const [emergencies, setEmergencies] = useState<Emergency[]>([]);
  const [loading, setLoading] = useState(true);
  const [apiError, setApiError] = useState("");

  const [patientKind, setPatientKind] =
    useState<"Existing" | "Temporary">("Existing");

  const [patient, setPatient] = useState("");
  const [type, setType] = useState("");
  const [severity, setSeverity] = useState("Level 3");
  const [error, setError] = useState("");

  useEffect(() => {
    async function loadEmergencies() {
      try {
        const response = await getEmergencies(1, 20);

        const formattedData: Emergency[] = response.data.map((item) => ({
          id: `ER-${item.emergencyId}`,
          patient: String(item.patientId),
          patientKind: "Existing",
          type: item.emergencyType,
          severity: `Level ${item.severityLevel}`,
          status: item.status,
          time: new Date(item.reportedAt).toLocaleTimeString([], {
            hour: "2-digit",
            minute: "2-digit",
          }),
        }));

        setEmergencies(formattedData);
      } catch {
        setApiError("Could not load emergency records.");
      } finally {
        setLoading(false);
      }
    }

    loadEmergencies();
  }, []);

  function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();

    if (!patient.trim() || !type.trim()) {
      setError("Please fill in all required fields.");
      return;
    }

    setError("");

    const newEmergency: Emergency = {
      id: `LOCAL-${Date.now()}`,
      patient: patient,
      patientKind: patientKind,
      type: type,
      severity: severity,
      status: "Pending",
      time: new Date().toLocaleTimeString([], {
        hour: "2-digit",
        minute: "2-digit",
      }),
    };

    setEmergencies((previous) => [newEmergency, ...previous]);

    setPatient("");
    setType("");
    setSeverity("Level 3");
    setPatientKind("Existing");
  }

  const totalEmergencies = emergencies.length;

  const criticalEmergencies = emergencies.filter(
    (item) => item.severity === "Level 1"
  ).length;

  const pendingEmergencies = emergencies.filter(
    (item) => item.status.toLowerCase() === "pending"
  ).length;

  return (
    <div className="er-dashboard">
      <header className="er-header">
        <div>
          <h1>Emergency Response</h1>
          <p>Emergency coordination and management dashboard</p>
        </div>
      </header>

      <section className="er-stats">
        <div className="er-stat-card">
          <h3>Total Emergencies</h3>
          <p>{totalEmergencies}</p>
        </div>

        <div className="er-stat-card">
          <h3>Critical Cases</h3>
          <p>{criticalEmergencies}</p>
        </div>

        <div className="er-stat-card">
          <h3>Pending Cases</h3>
          <p>{pendingEmergencies}</p>
        </div>
      </section>

      <section className="er-form-section">
        <h2>Register New Emergency</h2>

        <form onSubmit={handleSubmit} className="er-form">
          <div className="er-field">
            <label>Patient Type</label>
            <select
              value={patientKind}
              onChange={(e) =>
                setPatientKind(e.target.value as "Existing" | "Temporary")
              }
            >
              <option value="Existing">Existing Patient</option>
              <option value="Temporary">Temporary Patient</option>
            </select>
          </div>

          <div className="er-field">
            <label>Patient ID / Name</label>
            <input
              type="text"
              value={patient}
              onChange={(e) => setPatient(e.target.value)}
              placeholder={
                patientKind === "Existing"
                  ? "Enter patient ID"
                  : "Enter patient name"
              }
            />
          </div>

          <div className="er-field">
            <label>Emergency Type</label>
            <input
              type="text"
              value={type}
              onChange={(e) => setType(e.target.value)}
              placeholder="Enter emergency type"
            />
          </div>

          <div className="er-field">
            <label>Severity Level</label>
            <select
              value={severity}
              onChange={(e) => setSeverity(e.target.value)}
            >
              <option value="Level 1">Level 1 - Critical</option>
              <option value="Level 2">Level 2 - High</option>
              <option value="Level 3">Level 3 - Moderate</option>
              <option value="Level 4">Level 4 - Low</option>
              <option value="Level 5">Level 5 - Minor</option>
            </select>
          </div>

          {error && <p className="er-error">{error}</p>}

          <button type="submit" className="er-submit-btn">
            Register Emergency
          </button>
        </form>
      </section>

      <section className="er-table-section">
        <h2>Recent Emergencies</h2>

        {loading && <p>Loading emergencies...</p>}

        {apiError && <p className="er-error">{apiError}</p>}

        {!loading && !apiError && (
          <div className="er-table-wrapper">
            <table className="er-table">
              <thead>
                <tr>
                  <th>Emergency ID</th>
                  <th>Patient ID</th>
                  <th>Emergency Type</th>
                  <th>Severity</th>
                  <th>Status</th>
                  <th>Reported At</th>
                </tr>
              </thead>

              <tbody>
                {emergencies.length === 0 ? (
                  <tr>
                    <td colSpan={6}>No emergency records found.</td>
                  </tr>
                ) : (
                  emergencies.map((item) => (
                    <tr key={item.id}>
                      <td>{item.id}</td>
                      <td>{item.patient}</td>
                      <td>{item.type}</td>
                      <td>{item.severity}</td>
                      <td>{item.status}</td>
                      <td>{item.time}</td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </div>
  );
}
export default EmergencyDashboard;
