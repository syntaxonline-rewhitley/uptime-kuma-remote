import { Navigate, Route, Routes } from 'react-router-dom'
import { AppLayout } from './layout/AppLayout'
import { ConsoleLogPage } from './pages/ConsoleLogPage'
import { DashboardPage } from './pages/DashboardPage'
import { EditMonitorPage } from './pages/EditMonitorPage'
import { EditSchedulePage } from './pages/EditSchedulePage'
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
        <Route index element={<Navigate to="/dashboard" replace />} />
        <Route path="dashboard" element={<DashboardPage />} />
        <Route path="monitors" element={<MonitorsPage />} />
        <Route path="monitors/new" element={<NewMonitorPage />} />
        <Route path="monitors/:id" element={<MonitorDetailPage />} />
        <Route path="monitors/:id/edit" element={<EditMonitorPage />} />
        <Route path="schedules" element={<SchedulesPage />} />
        <Route path="schedules/new" element={<NewSchedulePage />} />
        <Route path="schedules/:id" element={<ScheduleDetailPage />} />
        <Route path="schedules/:id/edit" element={<EditSchedulePage />} />
        <Route path="console" element={<ConsoleLogPage />} />
      </Route>
    </Routes>
  )
}

export default App
