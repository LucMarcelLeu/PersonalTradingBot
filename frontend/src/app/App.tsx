import { BrowserRouter, Navigate, Route, Routes } from 'react-router'
import AppLayout from '../components/layout/AppLayout'
import DashboardPage from '../features/dashboard/DashboardPage'
import PortfolioPage from '../features/portfolio/PortfolioPage'
import StrategiesPage from '../features/strategies/StrategiesPage'
import BacktestingPage from '../features/backtesting/BacktestingPage'
import InstrumentsPage from '../features/instruments/InstrumentsPage'

function App() {
    return (
        <BrowserRouter>
            <Routes>
                <Route element={<AppLayout />}>
                    <Route path="/" element={<DashboardPage />} />
                    <Route path="/portfolio" element={<PortfolioPage />} />
                    <Route path="/instruments" element={<InstrumentsPage />} />
                    <Route path="/strategies" element={<StrategiesPage />} />
                    <Route path="/backtesting" element={<BacktestingPage />} />
                    <Route path="*" element={<Navigate to="/" replace />} />
                </Route>
            </Routes>
        </BrowserRouter>
    )
}

export default App