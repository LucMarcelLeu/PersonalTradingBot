import { Card, CardContent, Grid, Typography } from '@mui/material'
import type { PortfolioPosition } from '../../../services/api/portfolioApi'

interface Props {
    positions: PortfolioPosition[]
}

function ActualPortfolioSummary({ positions }: Props) {
    const costBasis = positions.reduce(
        (total, position) => total + position.costBasis,
        0,
    )

    const marketValue = positions.reduce(
        (total, position) => total + (position.marketValue ?? 0),
        0,
    )

    const profitLoss = positions.reduce(
        (total, position) =>
            total + (position.unrealizedProfitLoss ?? 0),
        0,
    )

    const returnPercent =
        costBasis > 0 ? (profitLoss / costBasis) * 100 : 0

    const currency = positions[0]?.currency ?? 'USD'

    const formatCurrency = (value: number) =>
        value.toLocaleString('en-US', {
            style: 'currency',
            currency,
        })

    const isPositive = profitLoss >= 0

    return (
        <Card>
            <CardContent>
                <Typography color="text.secondary" variant="body2">
                    Mein Portfolio · {positions.length} Positionen
                </Typography>

                <Typography variant="h4" sx={{ mt: 1, fontWeight: 700 }}>
                    {formatCurrency(marketValue)}
                </Typography>

                <Typography
                    variant="body1"
                    color={isPositive ? 'success.main' : 'error.main'}
                    sx={{ mt: 1 }}
                >
                    {isPositive ? '+' : ''}
                    {returnPercent.toFixed(2)}%
                    {' · '}
                    {isPositive ? '+' : ''}
                    {formatCurrency(profitLoss)}
                </Typography>

                <Grid container spacing={2} sx={{ mt: 2 }}>
                    <Grid size={{ xs: 6 }}>
                        <Typography variant="caption" color="text.secondary">
                            Einstandswert
                        </Typography>
                        <Typography variant="body1">
                            {formatCurrency(costBasis)}
                        </Typography>
                    </Grid>

                    <Grid size={{ xs: 6 }}>
                        <Typography variant="caption" color="text.secondary">
                            Gewinn / Verlust
                        </Typography>
                        <Typography variant="body1">
                            {formatCurrency(profitLoss)}
                        </Typography>
                    </Grid>
                </Grid>
            </CardContent>
        </Card>
    )
}

export default ActualPortfolioSummary