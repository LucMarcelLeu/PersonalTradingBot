import { useEffect, useState } from 'react'
import {
    Alert,
    Button,
    Dialog,
    DialogActions,
    DialogContent,
    DialogTitle,
    MenuItem,
    Stack,
    TextField,
} from '@mui/material'
import { getInstruments, type Instrument } from '../../services/api/instrumentsApi'
import {
    createPosition,
    type CreatePositionRequest,
} from '../../services/api/portfolioApi'

interface PositionFormProps {
    open: boolean
    onClose: () => void
    onCreated: () => void
}

export default function PositionForm({
    open,
    onClose,
    onCreated,
}: PositionFormProps) {
    const [instruments, setInstruments] = useState<Instrument[]>([])
    const [instrumentId, setInstrumentId] = useState('')
    const [quantity, setQuantity] = useState('10')
    const [entryPrice, setEntryPrice] = useState('')
    const [purchaseDate, setPurchaseDate] = useState(
        new Date().toISOString().slice(0, 10),
    )
    const [fees, setFees] = useState('0')
    const [error, setError] = useState<string | null>(null)
    const [saving, setSaving] = useState(false)

    useEffect(() => {
        if (!open) return

        getInstruments()
            .then((data) => {
                setInstruments(data.filter((item) => item.isActive))
            })
            .catch(() => {
                setError('Instrumente konnten nicht geladen werden.')
            })
    }, [open])

    const handleSubmit = async () => {
        const request: CreatePositionRequest = {
            instrumentId,
            quantity: Number(quantity),
            entryPrice: Number(entryPrice),
            purchaseDate,
            fees: Number(fees),
        }

        if (
            !instrumentId ||
            !Number.isFinite(request.quantity) ||
            request.quantity <= 0 ||
            !Number.isFinite(request.entryPrice) ||
            request.entryPrice <= 0 ||
            !Number.isFinite(request.fees) ||
            request.fees < 0 ||
            !purchaseDate
        ) {
            setError('Bitte überprüfe deine Eingaben.')
            return
        }

        try {
            setSaving(true)
            setError(null)
            await createPosition(request)
            onCreated()
            onClose()
        } catch (err) {
            setError(
                err instanceof Error ? err.message : 'Position konnte nicht gespeichert werden.',
            )
        } finally {
            setSaving(false)
        }
    }

    return (
        <Dialog open={open} onClose={onClose} fullWidth maxWidth="sm">
            <DialogTitle>Position hinzufügen</DialogTitle>

            <DialogContent>
                <Stack spacing={2} sx={{ pt: 1 }}>
                    {error && <Alert severity="error">{error}</Alert>}

                    <TextField
                        select
                        label="Instrument"
                        value={instrumentId}
                        onChange={(event) => setInstrumentId(event.target.value)}
                        fullWidth
                    >
                        {instruments.map((instrument) => (
                            <MenuItem key={instrument.id} value={instrument.id}>
                                {instrument.symbol} – {instrument.name}
                            </MenuItem>
                        ))}
                    </TextField>

                    <TextField
                        label="Stückzahl"
                        type="number"
                        value={quantity}
                        onChange={(event) => setQuantity(event.target.value)}
                        fullWidth
                    />

                    <TextField
                        label="Kaufkurs"
                        type="number"
                        value={entryPrice}
                        onChange={(event) => setEntryPrice(event.target.value)}
                        fullWidth
                    />

                    <TextField
                        label="Kaufdatum"
                        type="date"
                        value={purchaseDate}
                        onChange={(event) => setPurchaseDate(event.target.value)}
                        slotProps={{ inputLabel: { shrink: true } }}
                        fullWidth
                    />

                    <TextField
                        label="Gebühren"
                        type="number"
                        value={fees}
                        onChange={(event) => setFees(event.target.value)}
                        fullWidth
                    />
                </Stack>
            </DialogContent>

            <DialogActions sx={{ px: 3, pb: 2 }}>
                <Button onClick={onClose} disabled={saving}>
                    Abbrechen
                </Button>
                <Button
                    variant="contained"
                    onClick={handleSubmit}
                    disabled={saving || instruments.length === 0}
                >
                    Position speichern
                </Button>
            </DialogActions>
        </Dialog>
    )
}