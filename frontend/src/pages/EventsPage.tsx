import { useEffect, useMemo, useRef, useState } from 'react'
import { FixedSizeList as List } from 'react-window'
import { apiGet } from '../lib/api'
import type { EventDto } from '../lib/api';

type SortKey = 'name' | 'startsOn';

export default function EventsPage() {
  const [windowDays, setWindowDays] = useState(30);
  const [sortKey, setSortKey] = useState<SortKey>('startsOn');
  const [asc, setAsc] = useState<boolean>(true);
  const [data, setData] = useState<EventDto[]>([]);
  const [error, setError] = useState<string>('');
  const [loading, setLoading] = useState(false);
  const abortRef = useRef<AbortController | null>(null);

  useEffect(() => {
    // cancel any in-flight request
    abortRef.current?.abort();

    const ac = new AbortController();
    abortRef.current = ac;
    setLoading(true);
    setError('');

    apiGet<EventDto[]>(`/api/events?windowDays=${windowDays}`, ac.signal)
      .then(setData)
      .catch((e: unknown) => {
        const msg = String(e ?? '');
        // Ignore expected aborts (StrictMode or windowDays change)
        if (e instanceof DOMException && e.name === 'AbortError') return;
        if (/aborted/i.test(msg)) return;
        setError(msg);
      })
      .finally(() => {
        if (!ac.signal.aborted) setLoading(false);
      });

    return () => ac.abort();
  }, [windowDays]);

  const handleSort = (key: SortKey) => {
    if (sortKey === key) {
      setAsc(a => !a);        // toggle direction on same column
    } else {
      setSortKey(key);        // switch column
      setAsc(true);           // default to ascending when switching
    }
  };

  const sorted = useMemo(() => {
    const copy = [...data];
    copy.sort((a, b) => {
      let cmp = 0;
      if (sortKey === 'name') {
        cmp = a.name.localeCompare(b.name);
      } else {
        // startsOn
        cmp = new Date(a.startsOn).getTime() - new Date(b.startsOn).getTime();
      }
      return asc ? cmp : -cmp;
    });
    return copy;
  }, [data, sortKey, asc]);

  const arrow = (key: SortKey) =>
    sortKey === key ? (asc ? ' ▲' : ' ▼') : '';

  return (
    <div style={{ width: '90vw' }}>
      <h2>Upcoming Events</h2>

      <div style={{ display: 'flex', gap: 12, alignItems: 'center', marginBottom: 12 }}>
        <label>
          Paging by:
          <select value={windowDays} onChange={e => setWindowDays(Number(e.target.value))} style={{ marginLeft: 8 }}>
            <option value={30}>30 days</option>
            <option value={60}>60 days</option>
            <option value={180}>180 days</option>
          </select>
        </label>

        {/* You can keep these controls if you like; header click now also sorts */}
        <label>
          Sort by:
          <select value={sortKey} onChange={e => setSortKey(e.target.value as SortKey)} style={{ marginLeft: 8 }}>
            <option value="startsOn">Start Date</option>
            <option value="name">Name</option>
          </select>
        </label>
        

        <button onClick={() => setAsc(a => !a)}>
          {asc ? 'Asc ⬆' : 'Desc ⬇'}
        </button>
        <label> You can also sort by clicking on the column headers.</label>
      </div>

      {loading && <p>Loading…</p>}
      {error && <p style={{ color: 'crimson' }}>Error: {error}</p>}

      {!loading && !error && (
        <div style={{ border: '1px solid #ddd', borderRadius: 8 }}>
          {/* Header (clickable for sorting) */}
          <div
            style={{
              display: 'grid',
              gridTemplateColumns: '2fr 2fr 2fr 2fr',
              padding: '8px 12px',
              background: '#f7f7f7',
              fontWeight: 600
            }}
          >
            <div
              role="button"
              tabIndex={0}
              onClick={() => handleSort('name')}
              onKeyDown={(e) => (e.key === 'Enter' || e.key === ' ') && handleSort('name')}
              style={{ cursor: 'pointer', userSelect: 'none' }}
              aria-sort={sortKey === 'name' ? (asc ? 'ascending' : 'descending') : 'none'}
              title="Sort by Name"
            >
              Name{arrow('name')}
            </div>
            <div
              role="button"
              tabIndex={0}
              onClick={() => handleSort('startsOn')}
              onKeyDown={(e) => (e.key === 'Enter' || e.key === ' ') && handleSort('startsOn')}
              style={{ cursor: 'pointer', userSelect: 'none' }}
              aria-sort={sortKey === 'startsOn' ? (asc ? 'ascending' : 'descending') : 'none'}
              title="Sort by Start Date"
            >
              Starts{arrow('startsOn')}
            </div>
            <div>Ends</div>
            <div>Location</div>
          </div>

          {/* Virtualized rows */}
          <List
            height={400}
            itemCount={sorted.length}
            itemSize={44}
            width={'100%'}
          >
            {({ index, style }) => {
              const ev = sorted[index];
              return (
                <div style={{ ...style, display: 'grid', gridTemplateColumns: '2fr 2fr 2fr 2fr', padding: '8px 12px', borderTop: '1px solid #eee' }}>
                  <div>{ev.name}</div>
                  <div>{new Date(ev.startsOn).toLocaleString()}</div>
                  <div>{new Date(ev.endsOn).toLocaleString()}</div>
                  <div>{ev.location}</div>
                </div>
              );
            }}
          </List>
        </div>
      )}
    </div>
  );
}
