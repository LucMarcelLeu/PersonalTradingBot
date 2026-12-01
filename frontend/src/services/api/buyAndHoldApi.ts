import { apiPost } from './apiClient'

export interface BuyAndHoldResult {
    instrumentId: string
    startDate: string
    endDate: string
    initialCapital: number
    finalCapital: number
    totalReturnPercent: number
    maxDrawdownPercent: number
}

export async function runBuyAndHoldBacktest(
    instrumentId: string,
    startDate: string,
    endDate: string,
): Promise<BuyAndHoldResult> {
    const params = new URLSearchParams({
        instrumentId,
        startDate,
        endDate,
    })

    return apiPost<BuyAndHoldResult>(
        `/BuyAndHold?${params.toString()}`,
    )
}