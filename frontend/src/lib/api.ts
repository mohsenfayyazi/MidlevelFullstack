const API_BASE = import.meta.env.VITE_API_BASE || ''; // '' means use Vite proxy

export type EventDto = {
  id: string
  name: string
  startsOn: string
  endsOn: string
  location: string
}

export type TopByCountDto = {
  eventId: string
  name: string
  salesCount: number
}

export type TopByRevenueDto = {
  eventId: string
  name: string
  revenueCents: number
}

export async function apiGet<T>(path: string, signal?: AbortSignal): Promise<T> {
  const res = await fetch(`${API_BASE}${path}`, { signal });
  if (!res.ok) {
    const text = await res.text().catch(() => '');
    throw new Error(`GET ${path} failed: ${res.status} ${res.statusText} ${text}`);
  }
  return res.json() as Promise<T>;
}
