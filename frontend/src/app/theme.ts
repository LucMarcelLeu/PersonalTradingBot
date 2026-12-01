import { createTheme } from '@mui/material/styles'

const theme = createTheme({
    palette: {
        mode: 'dark',
        primary: {
            main: '#90caf9',
        },
        background: {
            default: '#101418',
            paper: '#1a222b',
        },
    },
    shape: {
        borderRadius: 12,
    },
})

export default theme