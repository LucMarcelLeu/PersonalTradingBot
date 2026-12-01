import { AppBar, Toolbar, Typography } from '@mui/material'

function TopBar() {
    return (
        <AppBar position="sticky" color="inherit" elevation={0}>
            <Toolbar>
                <Typography
                    variant="h6"
                    sx={{ fontWeight: 700 }}
                >
                    Personal Trading Bot
                </Typography>
            </Toolbar>
        </AppBar>
    )
}

export default TopBar