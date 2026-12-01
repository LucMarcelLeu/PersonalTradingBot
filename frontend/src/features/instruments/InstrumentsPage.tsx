import { useEffect, useState } from 'react'
import {
    Alert,
    Button,
    CircularProgress,
    Dialog,
    DialogActions,
    DialogContent,
    DialogTitle,
    Paper,
    Table,
    TableBody,
    TableCell,
    TableContainer,
    TableHead,
    TableRow,
    TextField,
    Typography,
} from '@mui/material'

import {
    createInstrument,
    getInstruments,
} from '../../services/api/instrumentsApi'
import type { Instrument } from '../../services/api/instrumentsApi'

function InstrumentsPage() {
    const [instruments, setInstruments] = useState<Instrument[]>([])
    const [loading, setLoading] = useState(true)
    const [saving, setSaving] = useState(false)
    const [error, setError] = useState<string | null>(null)
    const [dialogOpen, setDialogOpen] = useState(false)

    const [symbol, setSymbol] = useState('')
    const [name, setName] = useState('')
    const [exchange, setExchange] = useState('')
    const [currency, setCurrency] = useState('USD')

    async function loadInstruments() {
        try {
            setLoading(true)
            const result = await getInstruments()
            setInstruments(result)
            setError(null)
        } catch {
            setError('Instrumente konnten nicht geladen werden.')
        } finally {
            setLoading(false)
        }
    }

    useEffect(() => {
        void loadInstruments()
    }, [])

    function resetForm() {
        setSymbol('')
        setName('')
        setExchange('')
        setCurrency('USD')
    }

    async function handleCreate() {
        if (!symbol.trim() || !name.trim() || !exchange.trim() || !currency.trim()) {
            setError('Bitte alle Felder ausfüllen.')
            return
        }

        try {
            setSaving(true)
            setError(null)

            await createInstrument({
                symbol: symbol.trim().toUpperCase(),
                name: name.trim(),
                exchange: exchange.trim(),
                currency: currency.trim().toUpperCase(),
            })

            setDialogOpen(false)
            resetForm()
            await loadInstruments()
        } catch {
            setError('Instrument konnte nicht erstellt werden. Bitte Symbol prüfen.')
        } finally {
            setSaving(false)
        }
    }

    return (
        <>
            <Typography variant="h5" gutterBottom>
                Instrumente
            </Typography>

            <Button
                variant="contained"
                sx={{ mb: 2 }}
                onClick={() => {
                    setError(null)
                    setDialogOpen(true)
                }}
            >
                Instrument hinzufügen
            </Button>

            {error && (
                <Alert severity="error" sx={{ mb: 2 }}>
                    {error}
                </Alert>
            )}

            {loading ? (
                <CircularProgress />
            ) : (
                <TableContainer component={Paper}>
                    <Table>
                        <TableHead>
                            <TableRow>
                                <TableCell>Symbol</TableCell>
                                <TableCell>Name</TableCell>
                                <TableCell>Börse</TableCell>
                                <TableCell>Währung</TableCell>
                                <TableCell>Status</TableCell>
                            </TableRow>
                        </TableHead>
                        <TableBody>
                            {instruments.map((instrument) => (
                                <TableRow key={instrument.id}>
                                    <TableCell>{instrument.symbol}</TableCell>
                                    <TableCell>{instrument.name}</TableCell>
                                    <TableCell>{instrument.exchange}</TableCell>
                                    <TableCell>{instrument.currency}</TableCell>
                                    <TableCell>
                                        {instrument.isActive ? 'Aktiv' : 'Inaktiv'}
                                    </TableCell>
                                </TableRow>
                            ))}

                            {instruments.length === 0 && (
                                <TableRow>
                                    <TableCell colSpan={5}>
                                        Noch keine Instrumente vorhanden.
                                    </TableCell>
                                </TableRow>
                            )}
                        </TableBody>
                    </Table>
                </TableContainer>
            )}

            <Dialog
                open={dialogOpen}
                onClose={() => !saving && setDialogOpen(false)}
                fullWidth
                maxWidth="sm"
            >
                <DialogTitle>Instrument hinzufügen</DialogTitle>

                <DialogContent>
                    <TextField
                        label="Symbol"
                        value={symbol}
                        onChange={(event) => setSymbol(event.target.value)}
                        fullWidth
                        margin="normal"
                        required
                    />

                    <TextField
                        label="Name"
                        value={name}
                        onChange={(event) => setName(event.target.value)}
                        fullWidth
                        margin="normal"
                        required
                    />

                    <TextField
                        label="Börse"
                        value={exchange}
                        onChange={(event) => setExchange(event.target.value)}
                        fullWidth
                        margin="normal"
                        placeholder="z. B. NYSE Arca"
                        required
                    />

                    <TextField
                        label="Währung"
                        value={currency}
                        onChange={(event) => setCurrency(event.target.value)}
                        fullWidth
                        margin="normal"
                        required
                    />
                </DialogContent>

                <DialogActions>
                    <Button
                        onClick={() => setDialogOpen(false)}
                        disabled={saving}
                    >
                        Abbrechen
                    </Button>

                    <Button
                        variant="contained"
                        onClick={() => void handleCreate()}
                        disabled={saving}
                    >
                        {saving ? 'Speichern ...' : 'Speichern'}
                    </Button>
                </DialogActions>
            </Dialog>
        </>
    )
}

export default InstrumentsPage