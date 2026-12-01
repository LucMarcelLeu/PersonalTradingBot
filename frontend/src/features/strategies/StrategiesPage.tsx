import {
    Box,
    Card,
    CardContent,
    Chip,
    Grid,
    Stack,
    Typography,
} from '@mui/material'

interface Strategy {
    name: string
    description: string
    type: string
    reference?: boolean
}

const strategies: Strategy[] = [
    {
        name: 'Buy and Hold',
        description:
            'Langfristig investieren und Positionen halten. Es gibt keine aktiven Ein- und Ausstiege. Diese Strategie dient als Referenz für alle Vergleiche.',
        type: 'Langfristige Anlagestrategie',
        reference: true,
    },
    {
        name: 'Swing Trading',
        description:
            'Aktive Ein- und Ausstiege anhand der bestehenden Trend-Pullback-Logik. Ziel ist es, mittelfristige Kursbewegungen zu nutzen.',
        type: 'Aktive Handelsstrategie',
    },
    {
        name: 'Swing + SMA200 Exit',
        description:
            'Swing Trading mit einer zusätzlichen Ausstiegsregel. Eine Position wird geschlossen, wenn der Kurs unter den SMA200 fällt.',
        type: 'Aktive Handelsstrategie',
    },
]

function StrategiesPage() {
    return (
        <Stack spacing={3}>
            <Typography variant="h4" component="h1">
                Strategien
            </Typography>

            <Typography color="text.secondary">
                Übersicht der verfügbaren Anlagestrategien und Handelsansätze.
            </Typography>

            <Grid container spacing={3}>
                {strategies.map((strategy) => (
                    <Grid key={strategy.name} size={{ xs: 12, md: 6 }}>
                        <Card sx={{ height: '100%' }}>
                            <CardContent>
                                <Stack spacing={2}>
                                    <Box
                                        sx={{
                                            display: 'flex',
                                            alignItems: 'center',
                                            justifyContent: 'space-between',
                                            flexDirection: 'row',
                                        }}
                                    >
                                        <Typography variant="h6">
                                            {strategy.name}
                                        </Typography>

                                        {strategy.reference && (
                                            <Chip
                                                label="Bevorzugt"
                                                color="success"
                                                size="small"
                                            />
                                        )}
                                    </Box>

                                    <Chip
                                        label={strategy.type}
                                        variant="outlined"
                                        size="small"
                                        sx={{ alignSelf: 'flex-start' }}
                                    />

                                    <Typography color="text.secondary">
                                        {strategy.description}
                                    </Typography>
                                </Stack>
                            </CardContent>
                        </Card>
                    </Grid>
                ))}
            </Grid>
        </Stack>
    )
}

export default StrategiesPage