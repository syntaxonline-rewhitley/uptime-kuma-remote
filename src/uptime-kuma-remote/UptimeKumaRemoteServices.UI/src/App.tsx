import { Navigate, Route, Routes } from 'react-router-dom'
import { AppLayout } from './layout/AppLayout'
import { MonitorDetailPage } from './pages/MonitorDetailPage'
import { MonitorsPage } from './pages/MonitorsPage'
import { NewMonitorPage } from './pages/NewMonitorPage'
import { NewSchedulePage } from './pages/NewSchedulePage'
import { ScheduleDetailPage } from './pages/ScheduleDetailPage'
import { SchedulesPage } from './pages/SchedulesPage'

function App() {
  return (
    <Routes>
      <Route element={<AppLayout />}>
        <Route index element={<Navigate to="/monitors" replace />} />
        <Route path="monitors" element={<MonitorsPage />} />
        <Route path="monitors/new" element={<NewMonitorPage />} />
        <Route path="monitors/:id" element={<MonitorDetailPage />} />
        <Route path="schedules" element={<SchedulesPage />} />
        <Route path="schedules/new" element={<NewSchedulePage />} />
        <Route path="schedules/:id" element={<ScheduleDetailPage />} />
      </Route>
    </Routes>
  )
}

export default App
