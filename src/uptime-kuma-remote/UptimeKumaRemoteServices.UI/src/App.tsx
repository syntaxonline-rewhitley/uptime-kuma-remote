import { Navigate, Route, Routes } from 'react-router-dom'
import { AppLayout } from './layout/AppLayout'
import { MonitorsPage } from './pages/MonitorsPage'
import { SchedulesPage } from './pages/SchedulesPage'

function App() {
  return (
    <Routes>
      <Route element={<AppLayout />}>
        <Route index element={<Navigate to="/monitors" replace />} />
        <Route path="monitors" element={<MonitorsPage />} />
        <Route path="schedules" element={<SchedulesPage />} />
      </Route>
    </Routes>
  )
}

export default App
