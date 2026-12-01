import { useEffect, useState } from 'react'
import { getPortfolio, type PortfolioPosition } from '../../../services/api/portfolioApi'

export function usePortfolioData(refreshKey = 0) {
    const [positions, setPositions] = useState<PortfolioPosition[]>([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState<string | null>(null)

    useEffect(() => {
        setLoading(true)
        setError(null)

        getPortfolio()
            .then(setPositions)
            .catch((err: unknown) => {
                setError(
                    err instanceof Error
                        ? err.message
                        : 'Portfolio konnte nicht geladen werden.',
                )
            })
            .finally(() => setLoading(false))
    }, [refreshKey])

    return { positions, loading, error }
}