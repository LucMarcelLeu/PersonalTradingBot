import { apiGet, apiPost } from './apiClient'

export interface TradingSummary {
    realizedProfitLoss: number
    unrealizedProfitLoss: number
    totalProfitLoss: number
}

export interface TradingTransaction {
    id: string
    instrumentId: string
    symbol: string
    name: string
    type: number
    quantity: number
    price: number
    fees: number
    cashBalanceAfter: number
    realizedProfitLoss: number | null
    executedAt: string
}

export async function getTradingSummary(): Promise<TradingSummary> {
    return apiGet<TradingSummary>('/Trading/summary')
}

export async function getTransactions(): Promise<TradingTransaction[]> {
    return apiGet<TradingTransaction[]>('/Trading/transactions')
}

export interface SellRequest {
    positionId: string
    quantity: number
    price: number
    fees: number
}

export async function sellPosition(
    request: SellRequest
): Promise<void> {
    await apiPost('/Trading/sell', request)
}