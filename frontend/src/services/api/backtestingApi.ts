import { apiPost } from './apiClient'

export interface BacktestingResult {
    instrumentId: string
    startDate: string
    endDate: string
    initialCapital: number
    finalCapital: number
    totalTrades: number
    winningTrades: number
    losingTrades: number
    breakEvenTrades: number
    totalReturnPercent: number
    maxDrawdownPercent: number
}

export async function runBacktest(
    instrumentId: string,
    startDate: string,
    endDate: string,
    exitBelowSma200 = false,
): Promise<BacktestingResult> {
    const params = new URLSearchParams({
        instrumentId,
        startDate,
        endDate,
        exitBelowSma200: String(exitBelowSma200),
    })

    return apiPost<BacktestingResult>(
        `/Backtesting?${params.toString()}`,
    )
}