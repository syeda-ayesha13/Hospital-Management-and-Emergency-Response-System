
export type Emergency = {
  emergencyId: number;
  patientId: number;
  emergencyType: string;
  severityLevel: number;
  priorityScore: number;
  status: string;
  reportedAt: string;
};

export type EmergencyResponse = {
  page: number;
  pageSize: number;
  totalRecords: number;
  totalPages: number;
  data: Emergency[];
};

const API_URL = "https://localhost:7118/api/emergency";

export async function getEmergencies(
  page = 1,
  pageSize = 20
): Promise<EmergencyResponse> {
  const response = await fetch(
    `${API_URL}?page=${page}&pageSize=${pageSize}`
  );

  if (!response.ok) {
    throw new Error("Failed to fetch emergency records.");
  }

  return response.json();
}
