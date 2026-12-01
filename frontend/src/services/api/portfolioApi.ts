import { apiGet, apiPost, apiDelete } from './apiClient'


export interface PortfolioPosition {
    positionId: string
    instrumentId: string
    symbol: string
    name: string
    currency: string
    quantity: number
    entryPrice: number
    purchaseDate: string
    fees: number
    costBasis: number
    currentPrice: number | null
    latestPriceDate: string | null
    marketValue: number | null
    unrealizedProfitLoss: number | null
    returnPercent: number | null
}

export interface CreatePositionRequest {
    instrumentId: string
    quantity: number
    entryPrice: number
    purchaseDate: string
    fees: number
}

export function getPortfolio(): Promise<PortfolioPosition[]> {
    return apiGet<PortfolioPosition[]>('/Portfolio')
}

export async function createPosition(
    request: CreatePositionRequest,
): Promise<void> {
    await apiPost<unknown>('/Portfolio', request)
}

export async function deletePosition(positionId: string): Promise<void> {
    await apiDelete<void>(`/Portfolio/${positionId}`)
}
