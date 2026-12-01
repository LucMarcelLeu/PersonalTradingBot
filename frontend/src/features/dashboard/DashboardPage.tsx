import { useState } from 'react'

import {
    Alert,
    Box,
    CircularProgress,
    FormControl,
    Grid,
    InputLabel,
    MenuItem,
    Select,
    Stack,
    Typography,
} from '@mui/material'

import PortfolioSummary from './components/PortfolioSummary'
import StrategyComparison from './components/StrategyComparison'
import TradingPerformanceSummary from './components/TradingPerformanceSummary'
import TransactionHistory from './components/TransactionHistory'
import ActualPortfolioSummary from './components/ActualPortfolioSummary'
import { useDashboardData } from './hooks/useDashboardData'

const DEFAULT_INSTRUMENT_ID = 'cc0aa10a-53ef-41cb-a503-ec0aedfa8ca0'

function DashboardPage() {
    const [instrumentId, setInstrumentId] = useState(DEFAULT_INSTRUMENT_ID)

    const { data, instruments, loading, error } =
        useDashboardData(instrumentId)

    if (loading) {
        return (
            <Box sx={{ display: 'flex', flexDirection: 'column', alignItems: 'center', gap: 2, mt: 5 }}>
                <CircularProgress />
                <Typography>Lade Dashboard-Daten ...</Typography>
            </Box>
        )
    }

    if (error) {
        return <Alert severity="error">{error}</Alert>
    }

    if (!data) {
        return <Alert severity="info">Keine Dashboard-Daten verfügbar.</Alert>
    }

    const selectedInstrument = instruments.find(
        (instrument) => instrument.id === instrumentId,
    )

    const strategies = [
        {
            name: 'Buy and Hold',
            finalCapital: data.buyAndHold.finalCapital,
            totalReturnPercent: data.buyAndHold.totalReturnPercent,
            maxDrawdownPercent: data.buyAndHold.maxDrawdownPercent,
        },
        {
            name: 'Swing Trading',
            finalCapital: data.swingTrading.finalCapital,
            totalReturnPercent: data.swingTrading.totalReturnPercent,
            maxDrawdownPercent: data.swingTrading.maxDrawdownPercent,
        },
        {
            name: 'Swing + SMA200 Exit',
            finalCapital: data.swingWithSma200.finalCapital,
            totalReturnPercent: data.swingWithSma200.totalReturnPercent,
            maxDrawdownPercent: data.swingWithSma200.maxDrawdownPercent,
        },
    ]

    return (
        <Stack spacing={3}>
            <Typography variant="h4" component="h1">
                Dashboard
            </Typography>

            <FormControl sx={{ minWidth: 250, maxWidth: 400 }}>
                <InputLabel id="instrument-select-label">
                    Instrument
                </InputLabel>

                <Select
                    labelId="instrument-select-label"
                    value={instrumentId}
                    label="Instrument"
                    onChange={(event) => setInstrumentId(event.target.value)}
                >
                    {instruments
                        .filter((instrument) => instrument.isActive)
                        .map((instrument) => (
                            <MenuItem
                                key={instrument.id}
                                value={instrument.id}
                            >
                                {instrument.symbol} – {instrument.name}
                            </MenuItem>
                        ))}
                </Select>
            </FormControl>

            <TradingPerformanceSummary summary={data.tradingSummary} />

            <ActualPortfolioSummary positions={data.portfolio} />

            <TransactionHistory transactions={data.transactions} />

            <Grid container spacing={3}>
                <Grid size={{ xs: 12, md: 5 }}>
                    <PortfolioSummary
                        portfolio={{
                            initialCapital: data.buyAndHold.initialCapital,
                            currentValue: data.buyAndHold.finalCapital,
                            totalReturnPercent:
                                data.buyAndHold.totalReturnPercent,
                            maxDrawdownPercent:
                                data.buyAndHold.maxDrawdownPercent,
                            currency: 'USD',
                        }}
                    />
                </Grid>

                <Grid size={{ xs: 12, md: 7 }}>
                    <StrategyComparison strategies={strategies} />
                </Grid>
            </Grid>

            <Typography variant="caption" color="text.secondary">
                {selectedInstrument?.symbol ?? 'Instrument'} ·
                Buy-and-Hold-Simulation · {data.buyAndHold.startDate} bis{' '}
                {data.buyAndHold.endDate} · Historische Backtests, keine
                Prognose.
            </Typography>

            <Alert severity="info">
                Swing-Trading-Ergebnisse dienen aktuell dem Vergleich mit der
                Buy-and-Hold-Strategie. Sie sind keine Anlageempfehlung.
            </Alert>
        </Stack>
    )
}

export default DashboardPage