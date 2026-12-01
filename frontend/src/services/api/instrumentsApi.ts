import { apiGet, apiPost } from './apiClient'

export interface Instrument {
    id: string
    symbol: string
    name: string
    exchange: string
    currency: string
    isActive: boolean
}

export function getInstruments(): Promise<Instrument[]> {
    return apiGet<Instrument[]>('/Instruments')
}

export interface CreateInstrumentRequest {
    symbol: string
    name: string
    exchange: string
    currency: string
}

export async function createInstrument(
    request: CreateInstrumentRequest,
): Promise<void> {
    await apiPost<unknown>('/Instruments', request)
}