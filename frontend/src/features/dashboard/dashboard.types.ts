export interface PortfolioSummary {
    initialCapital: number
    currentValue: number
    totalReturnPercent: number
    maxDrawdownPercent: number
    currency: string
}

export interface StrategyPerformance {
    name: string
    totalReturnPercent: number
    maxDrawdownPercent: number
}