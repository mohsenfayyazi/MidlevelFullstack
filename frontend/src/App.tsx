import { NavLink, Route, Routes } from 'react-router-dom'
import EventsPage from './pages/EventsPage'
import SalesSummaryPage from './pages/SalesSummaryPage'

export default function App() {
  return (
    <div style={{ padding: 16, fontFamily: 'system-ui, sans-serif' }}>
      <nav style={{ display: 'flex', gap: 12, marginBottom: 16 }}>
        <NavLink to="/" end>Events</NavLink>
        <NavLink to="/sales">Sales Summary</NavLink>
      </nav>
      <Routes>
        <Route path="/" element={<EventsPage />} />
        <Route path="/sales" element={<SalesSummaryPage />} />
      </Routes>
    </div>
  )
}
