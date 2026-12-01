import {
    BottomNavigation as MuiBottomNavigation,
    BottomNavigationAction,
    Paper,
} from '@mui/material'
import {
    Dashboard,
    AccountBalanceWallet,
    AutoGraph,
    Assessment,
    ShowChart,
} from '@mui/icons-material'
import { useLocation, useNavigate } from 'react-router'

function BottomNavigation() {
    const navigate = useNavigate()
    const location = useLocation()

    return (
        <Paper
            sx={{
                position: 'fixed',
                bottom: 0,
                left: 0,
                right: 0,
                display: { xs: 'block', sm: 'none' },
                zIndex: 1100,
            }}
            elevation={3}
        >
            <MuiBottomNavigation
                value={location.pathname}
                onChange={(_, path) => navigate(path)}
                showLabels
            >
                <BottomNavigationAction
                    label="Dashboard"
                    value="/"
                    icon={<Dashboard />}
                />
                <BottomNavigationAction
                    label="Portfolio"
                    value="/portfolio"
                    icon={<AccountBalanceWallet />}
                />
                <BottomNavigationAction
                    label="Instrumente"
                    value="/instruments"
                    icon={<ShowChart />}
                />
                <BottomNavigationAction
                    label="Strategien"
                    value="/strategies"
                    icon={<AutoGraph />}
                />
                <BottomNavigationAction
                    label="Backtesting"
                    value="/backtesting"
                    icon={<Assessment />}
                />
            </MuiBottomNavigation>
        </Paper>
    )
}

export default BottomNavigation