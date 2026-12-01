import { useEffect, useState } from 'react'

import {
    Alert,
    Box,
    Button,
    Card,
    CardContent,
    CircularProgress,
    FormControl,
    InputLabel,
    MenuItem,
    Select,
    Stack,
    TextField,
    Typography,
} from '@mui/material'

import {
    runBuyAndHoldBacktest,
    type BuyAndHoldResult,
} from '../../services/api/buyAndHoldApi'

import {
    runBacktest,
    type BacktestingResult,
} from '../../services/api/backtestingApi'

import {
    getInstruments,
    type Instrument,
} from '../../services/api/instrumentsApi'

type StrategyType =
    | 'buyAndHold'
    | 'swingTrading'
    | 'swingWithSma200'

interface BacktestResults {
    buyAndHold: BuyAndHoldResult
    strategy: BacktestingResult | null
}

const strategies = [
    {
        value: 'buyAndHold',
        label: 'Buy and Hold',
    },
    {
        value: 'swingTrading',
        label: 'Swing Trading',
    },
    {
        value: 'swingWithSma200',
        label: 'Swing + SMA200 Exit',
    },
] as const

function formatCurrency(value: number) {
    return new Intl.NumberFormat('de-CH', {
        style: 'currency',
        currency: 'USD',
    }).format(value)
}

function formatPercent(value: number) {
    return `${value >= 0 ? '+' : ''}${value.toFixed(2)} %`
}

function BacktestingPage() {
    const [instruments, setInstruments] = useState<Instrument[]>([])
    const [instrumentId, setInstrumentId] = useState('')
    const [strategy, setStrategy] =
        useState<StrategyType>('buyAndHold')

    const [startDate, setStartDate] = useState('2021-11-20')
    const [endDate, setEndDate] = useState('2026-11-20')

    const [results, setResults] =
        useState<BacktestResults | null>(null)

    const [loadingInstruments, setLoadingInstruments] = useState(true)
    const [running, setRunning] = useState(false)
    const [error, setError] = useState<string | null>(null)

    useEffect(() => {
        let active = true

        async function loadInstruments() {
            try {
                const data = await getInstruments()

                if (active) {
                    const activeInstruments = data.filter(
                        (instrument) => instrument.isActive,
                    )

                    setInstruments(activeInstruments)

                    if (activeInstruments.length > 0) {
                        setInstrumentId(activeInstruments[0].id)
                    }
                }
            } catch (error) {
                if (active) {
                    setError(
                        error instanceof Error
                            ? error.message
                            : 'Instrumente konnten nicht geladen werden.',
                    )
                }
            } finally {
                if (active) {
                    setLoadingInstruments(false)
                }
            }
        }

        void loadInstruments()

        return () => {
            active = false
        }
    }, [])

    async function handleRunBacktest() {
        if (!instrumentId) {
            setError('Bitte wähle ein Instrument aus.')
            return
        }

        if (startDate >= endDate) {
            setError('Das Startdatum muss vor dem Enddatum liegen.')
            return
        }

        setRunning(true)
        setError(null)
        setResults(null)

        try {
            const buyAndHold = await runBuyAndHoldBacktest(
                instrumentId,
                startDate,
                endDate,
            )

            let strategyResult: BacktestingResult | null = null

            if (strategy === 'swingTrading') {
                strategyResult = await runBacktest(
                    instrumentId,
                    startDate,
                    endDate,
                    false,
                )
            }

            if (strategy === 'swingWithSma200') {
                strategyResult = await runBacktest(
                    instrumentId,
                    startDate,
                    endDate,
                    true,
                )
            }

            setResults({
                buyAndHold,
                strategy: strategyResult,
            })
        } catch (error) {
            setError(
                error instanceof Error
                    ? error.message
                    : 'Backtesting fehlgeschlagen.',
            )
        } finally {
            setRunning(false)
        }
    }

    const selectedInstrument = instruments.find(
        (instrument) => instrument.id === instrumentId,
    )

    const selectedStrategyLabel =
        strategies.find((item) => item.value === strategy)?.label ?? ''

    function renderResult(
        title: string,
        result: BuyAndHoldResult | BacktestingResult,
    ) {
        return (
            <Card sx={{ height: '100%' }}>
                <CardContent>
                    <Stack spacing={2}>
                        <Typography variant="h6">
                            {title}
                        </Typography>

                        <Box>
                            <Typography
                                variant="body2"
                                color="text.secondary"
                            >
                                Endkapital
                            </Typography>
                            <Typography variant="h5">
                                {formatCurrency(result.finalCapital)}
                            </Typography>
                        </Box>

                        <Box>
                            <Typography
                                variant="body2"
                                color="text.secondary"
                            >
                                Gesamtrendite
                            </Typography>
                            <Typography
                                variant="h6"
                                color={
                                    result.totalReturnPercent >= 0
                                        ? 'success.main'
                                        : 'error.main'
                                }
                            >
                                {formatPercent(result.totalReturnPercent)}
                            </Typography>
                        </Box>

                        <Box>
                            <Typography
                                variant="body2"
                                color="text.secondary"
                            >
                                Maximaler Drawdown
                            </Typography>
                            <Typography variant="h6">
                                {result.maxDrawdownPercent.toFixed(2)} %
                            </Typography>
                        </Box>
                    </Stack>
                </CardContent>
            </Card>
        )
    }

    if (loadingInstruments) {
        return (
            <Box sx={{ display: 'flex', justifyContent: 'center', mt: 5 }}>
                <CircularProgress />
            </Box>
        )
    }

    return (
        <Stack spacing={3}>
            <Typography variant="h4" component="h1">
                Backtesting
            </Typography>

            <Typography color="text.secondary">
                Teste deine Anlagestrategien anhand historischer Kursdaten.
            </Typography>

            {error && (
                <Alert severity="error">
                    {error}
                </Alert>
            )}

            <Card>
                <CardContent>
                    <Stack spacing={3}>
                        <Typography variant="h6">
                            Backtest konfigurieren
                        </Typography>

                        <FormControl fullWidth>
                            <InputLabel id="backtest-instrument-label">
                                Instrument
                            </InputLabel>

                            <Select
                                labelId="backtest-instrument-label"
                                value={instrumentId}
                                label="Instrument"
                                onChange={(event) => {
                                    setInstrumentId(event.target.value)
                                    setResults(null)
                                }}
                            >
                                {instruments.map((instrument) => (
                                    <MenuItem
                                        key={instrument.id}
                                        value={instrument.id}
                                    >
                                        {instrument.symbol} – {instrument.name}
                                    </MenuItem>
                                ))}
                            </Select>
                        </FormControl>

                        <FormControl fullWidth>
                            <InputLabel id="backtest-strategy-label">
                                Strategie
                            </InputLabel>

                            <Select
                                labelId="backtest-strategy-label"
                                value={strategy}
                                label="Strategie"
                                onChange={(event) => {
                                    setStrategy(event.target.value as StrategyType)
                                    setResults(null)
                                }}
                            >
                                {strategies.map((item) => (
                                    <MenuItem
                                        key={item.value}
                                        value={item.value}
                                    >
                                        {item.label}
                                    </MenuItem>
                                ))}
                            </Select>
                        </FormControl>

                        <Box
                            sx={{
                                display: 'flex',
                                gap: 2,
                                flexWrap: 'wrap',
                            }}
                        >
                            <TextField
                                label="Startdatum"
                                type="date"
                                value={startDate}
                                onChange={(event) => {
                                    setStartDate(event.target.value)
                                    setResults(null)
                                }}
                                slotProps={{
                                    inputLabel: { shrink: true },
                                }}
                                sx={{ flex: 1, minWidth: 180 }}
                            />

                            <TextField
                                label="Enddatum"
                                type="date"
                                value={endDate}
                                onChange={(event) => {
                                    setEndDate(event.target.value)
                                    setResults(null)
                                }}
                                slotProps={{
                                    inputLabel: { shrink: true },
                                }}
                                sx={{ flex: 1, minWidth: 180 }}
                            />
                        </Box>

                        <Button
                            variant="contained"
                            onClick={handleRunBacktest}
                            disabled={running || !instrumentId}
                        >
                            {running ? (
                                <>
                                    <CircularProgress
                                        size={20}
                                        color="inherit"
                                        sx={{ mr: 1 }}
                                    />
                                    Backtest läuft ...
                                </>
                            ) : (
                                'Backtest starten'
                            )}
                        </Button>
                    </Stack>
                </CardContent>
            </Card>

            {results && (
                <Stack spacing={3}>
                    <Typography variant="h5">
                        Ergebnisse
                    </Typography>

                    <Typography color="text.secondary">
                        {selectedInstrument?.symbol} · {startDate} bis {endDate}
                    </Typography>

                    {renderResult('Buy and Hold', results.buyAndHold)}

                    {results.strategy && (
                        <>
                            <Typography variant="h6">
                                {selectedStrategyLabel}
                            </Typography>

                            {renderResult(
                                selectedStrategyLabel,
                                results.strategy,
                            )}
                        </>
                    )}
                </Stack>
            )}
        </Stack>
    )
}

export default BacktestingPage