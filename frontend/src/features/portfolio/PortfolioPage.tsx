import { useState } from 'react'

import {
    Alert,
    Box,
    Button,
    Card,
    CardContent,
    CircularProgress,
    Dialog,
    DialogActions,
    DialogContent,
    DialogTitle,
    Stack,
    TextField,
    Typography,
} from '@mui/material'
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutlined'
import AddIcon from '@mui/icons-material/Add'
import { usePortfolioData } from './hooks/usePortfolioData'
import { deletePosition } from '../../services/api/portfolioApi'
import PositionForm from './PositionForm'

import SellIcon from '@mui/icons-material/Sell'
import { sellPosition } from '../../services/api/tradingApi'

function formatCurrency(value: number, currency: string) {
    return new Intl.NumberFormat('de-CH', {
        style: 'currency',
        currency,
        maximumFractionDigits: 2,
    }).format(value)
}

export default function PortfolioPage() {
    const [formOpen, setFormOpen] = useState(false)
    const [deleteId, setDeleteId] = useState<string | null>(null)
    const [actionError, setActionError] = useState<string | null>(null)
    const [refreshKey, setRefreshKey] = useState(0)

    const { positions, loading, error } = usePortfolioData(refreshKey)

    const [sellPositionId, setSellPositionId] = useState<string | null>(null)
    const [sellQuantity, setSellQuantity] = useState('')
    const [sellPrice, setSellPrice] = useState('')
    const [sellFees, setSellFees] = useState('1')
    const [sellMaxQuantity, setSellMaxQuantity] = useState(0)

    const handleRefresh = () => {
        setRefreshKey((current) => current + 1)
    }

    const handleDelete = async () => {
        if (!deleteId) return

        try {
            setActionError(null)
            await deletePosition(deleteId)
            setDeleteId(null)
            handleRefresh()
        } catch (err) {
            setActionError(
                err instanceof Error ? err.message : 'Position konnte nicht gelöscht werden.',
            )
        }
    }

    const handleSell = async () => {
        if (!sellPositionId) return

        const quantity = Number(sellQuantity)
        const price = Number(sellPrice)
        const fees = Number(sellFees)

        if (
            !Number.isFinite(quantity) ||
            !Number.isFinite(price) ||
            !Number.isFinite(fees) ||
            quantity <= 0 ||
            quantity > sellMaxQuantity ||
            price <= 0 ||
            fees < 0
        ) {
            setActionError('Bitte überprüfe Menge, Verkaufskurs und Gebühren.')
            return
        }

        try {
            setActionError(null)

            await sellPosition({
                positionId: sellPositionId,
                quantity,
                price,
                fees,
            })

            setSellPositionId(null)
            setSellQuantity('')
            setSellPrice('')
            setSellFees('1')
            handleRefresh()
        } catch (err) {
            setActionError(
                err instanceof Error ? err.message : 'Verkauf fehlgeschlagen.',
            )
        }
    }

    if (loading) {
        return (
            <Box sx={{ display: 'flex', justifyContent: 'center', py: 6 }}>
                <CircularProgress />
            </Box>
        )
    }

    if (error) {
        return <Alert severity="error">{error}</Alert>
    }

    const totalCost = positions.reduce(
        (sum, position) => sum + position.costBasis,
        0,
    )

    const totalMarketValue = positions.reduce(
        (sum, position) => sum + (position.marketValue ?? 0),
        0,
    )

    const totalProfitLoss = positions.reduce(
        (sum, position) => sum + (position.unrealizedProfitLoss ?? 0),
        0,
    )

    const currency = positions[0]?.currency ?? 'USD'

    return (
        <Stack spacing={3}>
            <Stack
                direction="row"
                sx={{ justifyContent: 'space-between', alignItems: 'center' }}
            >
                <Box>
                    <Typography variant="h4" sx={{ fontWeight: 700 }}>
                        Portfolio
                    </Typography>
                    <Typography color="text.secondary">
                        Übersicht deiner Positionen
                    </Typography>
                </Box>

                <Button
                    variant="contained"
                    startIcon={<AddIcon />}
                    onClick={() => setFormOpen(true)}
                >
                    Hinzufügen
                </Button>
            </Stack>

            {actionError && <Alert severity="error">{actionError}</Alert>}

            {positions.length > 0 && (
                <Card>
                    <CardContent>
                        <Stack spacing={2}>
                            <Box>
                                <Typography color="text.secondary" variant="body2">
                                    Marktwert
                                </Typography>
                                <Typography variant="h4" sx={{ fontWeight: 700 }}>
                                    {formatCurrency(totalMarketValue, currency)}
                                </Typography>
                            </Box>

                            <Stack direction="row" spacing={4}>
                                <Box>
                                    <Typography color="text.secondary" variant="body2">
                                        Einstandswert
                                    </Typography>
                                    <Typography sx={{ fontWeight: 600 }}>
                                        {formatCurrency(totalCost, currency)}
                                    </Typography>
                                </Box>

                                <Box>
                                    <Typography color="text.secondary" variant="body2">
                                        Gewinn / Verlust
                                    </Typography>
                                    <Typography
                                        sx={{
                                            fontWeight: 600,
                                            color: totalProfitLoss >= 0 ? 'success.main' : 'error.main',
                                        }}
                                    >
                                        {formatCurrency(totalProfitLoss, currency)}
                                    </Typography>
                                </Box>
                            </Stack>
                        </Stack>
                    </CardContent>
                </Card>
            )}

            <Box>
                <Typography variant="h6" sx={{ fontWeight: 700, mb: 2 }}>
                    Positionen
                </Typography>

                {positions.length === 0 ? (
                    <Alert severity="info">
                        Dein Portfolio enthält noch keine Positionen.
                    </Alert>
                ) : (
                    <Stack spacing={2}>
                        {positions.map((position) => (
                            <Card key={position.positionId}>
                                <CardContent>
                                    <Stack spacing={1}>
                                        <Stack
                                            direction="row"
                                            sx={{ justifyContent: 'space-between', alignItems: 'center' }}
                                        >
                                            <Box>
                                                <Typography sx={{ fontWeight: 700 }}>
                                                    {position.symbol}
                                                </Typography>
                                                <Typography variant="body2" color="text.secondary">
                                                    {position.name}
                                                </Typography>
                                            </Box>

                                            <Typography sx={{ fontWeight: 700 }}>
                                                {position.marketValue !== null
                                                    ? formatCurrency(position.marketValue, position.currency)
                                                    : '–'}
                                            </Typography>
                                        </Stack>

                                        <Stack
                                            direction="row"
                                            sx={{ justifyContent: 'space-between', alignItems: 'center' }}
                                        >
                                            <Typography variant="body2" color="text.secondary">
                                                {position.quantity} Stück · Kaufkurs{' '}
                                                {formatCurrency(position.entryPrice, position.currency)}
                                            </Typography>

                                            <Typography
                                                variant="body2"
                                                sx={{
                                                    fontWeight: 600,
                                                    color:
                                                        (position.unrealizedProfitLoss ?? 0) >= 0
                                                            ? 'success.main'
                                                            : 'error.main',
                                                }}
                                            >
                                                {position.returnPercent?.toFixed(2) ?? '–'} %
                                            </Typography>
                                        </Stack>

                                        <Stack
                                            direction="row"
                                            sx={{ justifyContent: 'space-between', alignItems: 'center' }}
                                        >
                                            <Typography variant="caption" color="text.secondary">
                                                Kursdatum: {position.latestPriceDate ?? 'Keine Kursdaten'}
                                            </Typography>

                                            <Stack direction="row" spacing={1}>
                                                <Button
                                                    color="primary"
                                                    size="small"
                                                    startIcon={<SellIcon />}
                                                    onClick={() => {
                                                        setSellPositionId(position.positionId)
                                                        setSellMaxQuantity(position.quantity)
                                                        setSellQuantity('')
                                                        setSellPrice(position.currentPrice?.toString() ?? '')
                                                        setSellFees('1')
                                                        Number(sellQuantity) > sellMaxQuantity
                                                    }}
                                                >
                                                    Verkaufen
                                                </Button>

                                                <Button
                                                    color="error"
                                                    size="small"
                                                    startIcon={<DeleteOutlineIcon />}
                                                    onClick={() => setDeleteId(position.positionId)}
                                                >
                                                    Löschen
                                                </Button>
                                            </Stack>
                                        </Stack>
                                    </Stack>
                                </CardContent>
                            </Card>
                        ))}
                    </Stack>
                )}
            </Box>

            <PositionForm
                open={formOpen}
                onClose={() => setFormOpen(false)}
                onCreated={handleRefresh}
            />

            <Dialog
                open={sellPositionId !== null}
                onClose={() => setSellPositionId(null)}
                fullWidth
                maxWidth="xs"
            >
                <DialogTitle>Position verkaufen</DialogTitle>

                <DialogContent>
                    <Stack spacing={2} sx={{ pt: 1 }}>
                        <TextField
                            label={`Menge (max. ${sellMaxQuantity})`}
                            type="number"
                            value={sellQuantity}
                            onChange={(event) => setSellQuantity(event.target.value)}
                            slotProps={{
                                htmlInput: {
                                    min: 0.00000001,
                                    max: sellMaxQuantity,
                                    step: 'any',
                                },
                            }}
                            fullWidth
                        />

                        <TextField
                            label="Verkaufskurs"
                            type="number"
                            value={sellPrice}
                            onChange={(event) => setSellPrice(event.target.value)}
                            fullWidth
                        />

                        <TextField
                            label="Gebühren"
                            type="number"
                            value={sellFees}
                            onChange={(event) => setSellFees(event.target.value)}
                            fullWidth
                        />
                    </Stack>
                </DialogContent>

                <DialogActions>
                    <Button onClick={() => setSellPositionId(null)}>
                        Abbrechen
                    </Button>

                    <Button
                        variant="contained"
                        onClick={handleSell}
                        disabled={
                            !sellQuantity ||
                            !sellPrice ||
                            Number(sellQuantity) <= 0 ||
                            Number(sellPrice) <= 0 ||
                            Number(sellFees) < 0
                        }
                    >
                        Verkaufen
                    </Button>
                </DialogActions>
            </Dialog>

            <Dialog open={deleteId !== null} onClose={() => setDeleteId(null)}>
                <DialogTitle>Position löschen?</DialogTitle>
                <DialogContent>
                    Möchtest du diese Position wirklich aus deinem Portfolio entfernen?
                </DialogContent>
                <DialogActions>
                    <Button onClick={() => setDeleteId(null)}>Abbrechen</Button>
                    <Button color="error" onClick={handleDelete}>
                        Löschen
                    </Button>
                </DialogActions>
            </Dialog>
        </Stack>
    )
}