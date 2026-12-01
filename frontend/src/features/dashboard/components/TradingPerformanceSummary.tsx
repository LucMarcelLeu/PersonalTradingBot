import { Card, CardContent, Grid, Typography } from '@mui/material'
import type { TradingSummary } from '../../../services/api/tradingApi'

interface Props {
    summary: TradingSummary
}

function formatCurrency(value: number) {
    return new Intl.NumberFormat('de-CH', {
        style: 'currency',
        currency: 'USD',
    }).format(value)
}

function TradingPerformanceSummary({ summary }: Props) {
    const metrics = [
        {
            label: 'Realisierter Gewinn / Verlust',
            value: summary.realizedProfitLoss,
        },
        {
            label: 'Offener Gewinn / Verlust',
            value: summary.unrealizedProfitLoss,
        },
        {
            label: 'Gesamtgewinn / Verlust',
            value: summary.totalProfitLoss,
        },
    ]

    return (
        <Grid container spacing={2}>
            {metrics.map((metric) => (
                <Grid key={metric.label} size={{ xs: 12, sm: 4 }}>
                    <Card>
                        <CardContent>
                            <Typography
                                variant="body2"
                                color="text.secondary"
                            >
                                {metric.label}
                            </Typography>
                            <Typography
                                variant="h5"
                                sx={{ fontWeight: 700, mt: 1 }}
                                color={
                                    metric.value >= 0
                                        ? 'success.main'
                                        : 'error.main'
                                }
                            >
                                {formatCurrency(metric.value)}
                            </Typography>
                        </CardContent>
                    </Card>
                </Grid>
            ))}
        </Grid>
    )
}

export default TradingPerformanceSummary