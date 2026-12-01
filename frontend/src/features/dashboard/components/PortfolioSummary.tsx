import { Card, CardContent, Grid, Typography } from '@mui/material'
import type { PortfolioSummary as PortfolioSummaryType } from '../dashboard.types'

interface Props {
    portfolio: PortfolioSummaryType
}

function PortfolioSummary({ portfolio }: Props) {
    const profit = portfolio.currentValue - portfolio.initialCapital

    const isPositive = profit >= 0

    return (
        <Card>
            <CardContent>
                <Typography color="text.secondary" variant="body2">
                    Buy-and-Hold Endwert
                </Typography>

                <Typography variant="h4" sx={{ mt: 1, fontWeight: 700 }}>
                    {portfolio.currentValue.toLocaleString('en-US', {
                        style: 'currency',
                        currency: portfolio.currency,
                    })}
                </Typography>

                <Typography
                    variant="body1"
                    color={isPositive ? 'success.main' : 'error.main'}
                    sx={{ mt: 1 }}
                >
                    {isPositive ? '+' : ''}
                    {portfolio.totalReturnPercent.toFixed(2)}%
                    {' · '}
                    {isPositive ? '+' : ''}
                    {profit.toLocaleString('en-US', {
                        style: 'currency',
                        currency: portfolio.currency,
                    })}
                </Typography>

                <Grid container spacing={2} sx={{ mt: 2 }}>
                    <Grid size={{ xs: 6 }}>
                        <Typography variant="caption" color="text.secondary">
                            Startkapital
                        </Typography>
                        <Typography variant="body1">
                            {portfolio.initialCapital.toLocaleString('en-US', {
                                style: 'currency',
                                currency: portfolio.currency,
                            })}
                        </Typography>
                    </Grid>

                    <Grid size={{ xs: 6 }}>
                        <Typography variant="caption" color="text.secondary">
                            Maximaler Drawdown
                        </Typography>
                        <Typography variant="body1">
                            {portfolio.maxDrawdownPercent.toFixed(2)}%
                        </Typography>
                    </Grid>
                </Grid>
            </CardContent>
        </Card>
    )
}

export default PortfolioSummary