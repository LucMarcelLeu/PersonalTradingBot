const API_BASE_URL = '/api'

export async function apiGet<T>(url: string): Promise<T> {
    return request<T>(url, 'GET')
}

export async function apiPost<T>(
    url: string,
    body?: unknown,
): Promise<T> {
    return request<T>(url, 'POST', body)
}

export async function apiDelete<T>(url: string): Promise<T> {
    return request<T>(url, 'DELETE')
}

async function request<T>(
    url: string,
    method: string,
    body?: unknown,
): Promise<T> {
    const response = await fetch(`${API_BASE_URL}${url}`, {
        method,
        headers: {
            Accept: 'application/json',
            ...(body !== undefined && {
                'Content-Type': 'application/json',
            }),
        },
        body: body !== undefined ? JSON.stringify(body) : undefined,
    })

    if (!response.ok) {
        throw new Error(`API-Fehler: ${response.status} ${response.statusText}`)
    }

    const text = await response.text()

    if (!text) {
        return undefined as T
    }

    return JSON.parse(text) as T

    return response.json() as Promise<T>
}