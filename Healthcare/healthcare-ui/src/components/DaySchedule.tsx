import React, { useEffect, useState } from "react";
import { DoctorApi } from "../apiClient";
import dayjs from "dayjs";

export default function DaySchedule({ doctorId }: { doctorId: number }) {
  const [date, setDate] = useState(dayjs().format("YYYY-MM-DD"));
  const [data, setData] = useState<any | null>(null);
  const [loading, setLoading] = useState(false);

  const load = async () => {
    setLoading(true);
    try {
      const res = await DoctorApi.daySchedule(doctorId, date);
      setData(res);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); }, [doctorId, date]);

  return (
    <div>
      <h3>Schedule for Doctor #{doctorId}</h3>
      <input type="date" value={date} onChange={e => setDate(e.target.value)} />
      <button onClick={load} disabled={loading}>Refresh</button>
      {loading && <p>Loading…</p>}
      {data && (
        <ul>
          {data.appointments.length === 0 && <li>No appointments.</li>}
          {data.appointments.map((a: any) => (
            <li key={a.id}>
              {dayjs(a.start).format("HH:mm")}–{dayjs(a.end).format("HH:mm")} · {a.patientName}
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
