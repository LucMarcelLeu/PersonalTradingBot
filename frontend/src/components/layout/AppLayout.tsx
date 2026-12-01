import { Box, Container, useMediaQuery, useTheme } from '@mui/material'
import { Outlet } from 'react-router'
import TopBar from './TopBar'
import BottomNavigation from './BottomNavigation'
import DesktopNavigation from './DesktopNavigation'

function AppLayout() {
    const theme = useTheme()
    const isMobile = useMediaQuery(theme.breakpoints.down('sm'))

    return (
        <Box sx={{ minHeight: '100vh', bgcolor: 'background.default' }}>
            <TopBar />

            {!isMobile && <DesktopNavigation />}

            <Container
                maxWidth="lg"
                sx={{
                    py: 3,
                    pb: { xs: 11, sm: 4 },
                }}
            >
                <Outlet />
            </Container>

            {isMobile && <BottomNavigation />}
        </Box>
    )
}

export default AppLayout