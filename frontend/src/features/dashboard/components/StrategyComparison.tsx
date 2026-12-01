import {
    Card,
    CardContent,
    LinearProgress,
    Stack,
    Typography,
} from '@mui/material'
import type { StrategyPerformance } from '../dashboard.types'

interface Props {
    strategies: StrategyPerformance[]
}

function StrategyComparison({ strategies }: Props) {
    return (
        <Card>
            <CardContent>
                <Typography variant="h6" sx={{ fontWeight: 700, mb: 2 }}>
                    Strategy Comparison
                </Typography>

                <Stack spacing={2.5}>
                    {strategies.map((strategy) => {
                        const isPositive = strategy.totalReturnPercent >= 0

                        return (
                            <Stack key={strategy.name} spacing={1}>
                                <Stack
                                    direction="row"
                                    sx={{ justifyContent: 'space-between' }}
                                >
                                    <Typography variant="body2">
                                        {strategy.name}
                                    </Typography>

                                    <Typography
                                        variant="body2"
                                        sx={{
                                            fontWeight: 700,
                                            color: isPositive ? 'success.main' : 'error.main',
                                        }}
                                    >
                                        {isPositive ? '+' : ''}
                                        {strategy.totalReturnPercent.toFixed(2)}%
                                    </Typography>
                                </Stack>

                                <LinearProgress
                                    variant="determinate"
                                    value={Math.min(
                                        Math.abs(strategy.totalReturnPercent),
                                        100,
                                    )}
                                    color={isPositive ? 'success' : 'error'}
                                    sx={{ height: 7, borderRadius: 4 }}
                                />

                                <Typography variant="caption" color="text.secondary">
                                    Max. Drawdown: {strategy.maxDrawdownPercent.toFixed(2)}%
                                </Typography>
                            </Stack>
                        )
                    })}
                </Stack>
            </CardContent>
        </Card>
    )
}

export default StrategyComparison