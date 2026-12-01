import {
    Chip,
    Paper,
    Table,
    TableBody,
    TableCell,
    TableContainer,
    TableHead,
    TableRow,
    Typography,
} from '@mui/material'

import type { TradingTransaction } from '../../../services/api/tradingApi'

interface Props {
    transactions: TradingTransaction[]
}

function formatCurrency(value: number) {
    return new Intl.NumberFormat('de-CH', {
        style: 'currency',
        currency: 'USD',
    }).format(value)
}

function TransactionHistory({ transactions }: Props) {
    return (
        <Paper sx={{ p: 2 }}>
            <Typography variant="h6" sx={{ mb: 2, fontWeight: 700 }}>
                Transaktionshistorie
            </Typography>

            <TableContainer>
                <Table size="small" sx={{ minWidth: 1000 }}>
                    <TableHead>
                        <TableRow>
                            <TableCell>Datum</TableCell>
                            <TableCell>Instrument</TableCell>
                            <TableCell>Typ</TableCell>
                            <TableCell align="right">Menge</TableCell>
                            <TableCell align="right">Preis</TableCell>
                            <TableCell align="right">Gebühren</TableCell>
                            <TableCell align="right">Kontostand</TableCell>
                            <TableCell align="right">Gewinn / Verlust</TableCell>
                        </TableRow>
                    </TableHead>

                    <TableBody>
                        {transactions.map((transaction) => (
                            <TableRow key={transaction.id}>
                                <TableCell>
                                    {new Date(transaction.executedAt).toLocaleDateString('de-CH')}
                                </TableCell>

                                <TableCell>
                                    <Typography variant="body2" sx={{ fontWeight: 600 }}>
                                        {transaction.symbol}
                                    </Typography>
                                    <Typography variant="caption" color="text.secondary">
                                        {transaction.name}
                                    </Typography>
                                </TableCell>
                                <TableCell>
                                    <Chip
                                        size="small"
                                        label={transaction.type === 1 ? 'Kauf' : 'Verkauf'}
                                        color={transaction.type === 1 ? 'primary' : 'success'}
                                    />
                                </TableCell>
                                <TableCell align="right">
                                    {transaction.quantity}
                                </TableCell>
                                <TableCell align="right">
                                    {formatCurrency(transaction.price)}
                                </TableCell>
                                <TableCell align="right">
                                    {formatCurrency(transaction.fees)}
                                </TableCell>
                                <TableCell align="right">
                                    {formatCurrency(transaction.cashBalanceAfter)}
                                </TableCell>
                                <TableCell align="right">
                                    {transaction.realizedProfitLoss !== null
                                        ? formatCurrency(transaction.realizedProfitLoss)
                                        : '–'}
                                </TableCell>
                            </TableRow>
                        ))}

                        {transactions.length === 0 && (
                            <TableRow>
                                <TableCell colSpan={8} align="center">
                                    Keine Transaktionen vorhanden.
                                </TableCell>
                            </TableRow>
                        )}
                    </TableBody>
                </Table>
            </TableContainer>
        </Paper>
    )
}

export default TransactionHistory