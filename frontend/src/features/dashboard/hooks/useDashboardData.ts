import { useEffect, useState } from 'react'

import {
    runBuyAndHoldBacktest,
    type BuyAndHoldResult,
} from '../../../services/api/buyAndHoldApi'

import {
    runBacktest,
    type BacktestingResult,
} from '../../../services/api/backtestingApi'

import {
    type TradingSummary,
    getTransactions,
    type TradingTransaction,
} from '../../../services/api/tradingApi'

import {
    getPortfolio,
    type PortfolioPosition,
} from '../../../services/api/portfolioApi'

import {
    getInstruments,
    type Instrument,
} from '../../../services/api/instrumentsApi'

const START_DATE = '2021-11-20'
const END_DATE = '2026-11-20'

interface DashboardData {
    buyAndHold: BuyAndHoldResult
    swingTrading: BacktestingResult
    swingWithSma200: BacktestingResult
    tradingSummary: TradingSummary
    transactions: TradingTransaction[]
    portfolio: PortfolioPosition[]
}

interface DashboardState {
    data: DashboardData | null
    instruments: Instrument[]
    loading: boolean
    error: string | null
}

export function useDashboardData(instrumentId: string) {
    const [state, setState] = useState<DashboardState>({
        data: null,
        instruments: [],
        loading: true,
        error: null,
    })

    useEffect(() => {
        let active = true

        async function loadDashboard() {
            try {
                const [
                    buyAndHold,
                    swingTrading,
                    swingWithSma200,
                    allTransactions,
                    allPortfolio,
                    instruments,
                ] = await Promise.all([
                    runBuyAndHoldBacktest(
                        instrumentId,
                        START_DATE,
                        END_DATE,
                    ),
                    runBacktest(
                        instrumentId,
                        START_DATE,
                        END_DATE,
                        false,
                    ),
                    runBacktest(
                        instrumentId,
                        START_DATE,
                        END_DATE,
                        true,
                    ),
                    getTransactions(),
                    getPortfolio(),
                    getInstruments(),
                ])

                // Nur Daten des ausgewählten Instruments verwenden
                const transactions = allTransactions.filter(
                    (transaction) =>
                        transaction.instrumentId === instrumentId,
                )

                const portfolio = allPortfolio.filter(
                    (position) =>
                        position.instrumentId === instrumentId,
                )

                // Gewinn/Verlust für das ausgewählte Instrument berechnen
                const realizedProfitLoss = transactions.reduce(
                    (total, transaction) =>
                        total + (transaction.realizedProfitLoss ?? 0),
                    0,
                )

                const unrealizedProfitLoss = portfolio.reduce(
                    (total, position) =>
                        total + (position.unrealizedProfitLoss ?? 0),
                    0,
                )

                const tradingSummary: TradingSummary = {
                    realizedProfitLoss,
                    unrealizedProfitLoss,
                    totalProfitLoss:
                        realizedProfitLoss + unrealizedProfitLoss,
                }

                if (active) {
                    setState({
                        data: {
                            buyAndHold,
                            swingTrading,
                            swingWithSma200,
                            tradingSummary,
                            transactions,
                            portfolio,
                        },
                        instruments,
                        loading: false,
                        error: null,
                    })
                }
            } catch (error) {
                if (active) {
                    setState((previous) => ({
                        ...previous,
                        loading: false,
                        error:
                            error instanceof Error
                                ? error.message
                                : 'Unbekannter Fehler beim Laden der Daten',
                    }))
                }
            }
        }

        if (instrumentId) {
            setState((previous) => ({
                ...previous,
                loading: true,
                error: null,
            }))

            void loadDashboard()
        }

        return () => {
            active = false
        }
    }, [instrumentId])

    return state
}