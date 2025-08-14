import { useEffect, useRef, useState } from 'react'
import { apiGet } from '../lib/api'
import type { TopByCountDto, TopByRevenueDto } from '../lib/api'

export default function SalesSummaryPage() {
  const [countRows, setCountRows] = useState<TopByCountDto[]>([])
  const [revenueRows, setRevenueRows] = useState<TopByRevenueDto[]>([])
  const [error, setError] = useState<string>('')
  const [loading, setLoading] = useState(false)
  const abortRef = useRef<AbortController | null>(null)

useEffect(() => {
  // cancel any in-flight request (from prior render)
  abortRef.current?.abort();

  const ac = new AbortController();
  abortRef.current = ac;

  setLoading(true);
  setError('');

  Promise.all([
    apiGet<TopByCountDto[]>('/api/sales/top5/count', ac.signal),
    apiGet<TopByRevenueDto[]>('/api/sales/top5/revenue', ac.signal),
  ])
    .then(([c, r]) => {
      if (ac.signal.aborted) return; // bail if this request was aborted
      setCountRows(c);
      setRevenueRows(r);
    })
    .catch((e: unknown) => {
      // Ignore expected aborts from StrictMode/cleanup
      if (e instanceof DOMException && e.name === 'AbortError') return;
      const msg = (e as any)?.message ?? String(e);
      setError(msg);
    })
    .finally(() => {
      if (!ac.signal.aborted) setLoading(false);
    });

  return () => ac.abort();
}, []);


  return (
    <div>
      <h2>Sales Summary</h2>
      {loading && <p>Loading…</p>}
      {error && <p style={{ color: 'crimson' }}>Error: {error}</p>}

      {!loading && !error && (
        <div style={{ display: 'grid', gap: 24 }}>
          <section>
            <h3>Top 5 by Tickets Sold</h3>
            <table width="100%" cellPadding={8} style={{ borderCollapse: 'collapse' }}>
              <thead>
                <tr style={{ background: '#f7f7f7' }}>
                  <th align="left">Event</th>
                  <th align="right">Sales Count</th>
                </tr>
              </thead>
              <tbody>
                {countRows.map((r) => (
                  <tr key={r.eventId} style={{ borderTop: '1px solid #eee' }}>
                    <td>{r.name}</td>
                    <td align="right">{r.salesCount.toLocaleString()}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </section>

          <section>
            <h3>Top 5 by Revenue</h3>
            <table width="100%" cellPadding={8} style={{ borderCollapse: 'collapse' }}>
              <thead>
                <tr style={{ background: '#f7f7f7' }}>
                  <th align="left">Event</th>
                  <th align="right">Revenue</th>
                </tr>
              </thead>
              <tbody>
                {revenueRows.map((r) => (
                  <tr key={r.eventId} style={{ borderTop: '1px solid #eee' }}>
                    <td>{r.name}</td>
                    <td align="right">
                      ${(r.revenueCents / 100).toLocaleString(undefined, { minimumFractionDigits: 2 })}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </section>
        </div>
      )}
    </div>
  )
}
