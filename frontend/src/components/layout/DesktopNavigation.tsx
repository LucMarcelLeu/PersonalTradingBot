import { Box, Button } from '@mui/material'
import {
    Dashboard,
    AccountBalanceWallet,
    AutoGraph,
    Assessment,
    ShowChart,
} from '@mui/icons-material'
import { useLocation, useNavigate } from 'react-router'

const navigationItems = [
    { label: 'Dashboard', path: '/', icon: <Dashboard /> },
    { label: 'Portfolio', path: '/portfolio', icon: <AccountBalanceWallet /> },
    { label: 'Instrumente', path: '/instruments', icon: <ShowChart /> },
    { label: 'Strategien', path: '/strategies', icon: <AutoGraph /> },
    { label: 'Backtesting', path: '/backtesting', icon: <Assessment /> },
]

function DesktopNavigation() {
    const navigate = useNavigate()
    const location = useLocation()

    return (
        <Box
            sx={{
                display: 'flex',
                justifyContent: 'center',
                gap: 1,
                borderBottom: 1,
                borderColor: 'divider',
                py: 1,
            }}
        >
            {navigationItems.map((item) => (
                <Button
                    key={item.path}
                    startIcon={item.icon}
                    color={location.pathname === item.path ? 'primary' : 'inherit'}
                    variant={location.pathname === item.path ? 'contained' : 'text'}
                    onClick={() => navigate(item.path)}
                >
                    {item.label}
                </Button>
            ))}
        </Box>
    )
}

export default DesktopNavigation