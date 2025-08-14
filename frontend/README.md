# Frontend - Events & Sales Summary

A simple JavaScript frontend that connects to the backend API and displays event information.

## Prerequisites
- Node.js 18 or later
- Backend API running locally (see backend README)

## Setup
1. Clone the repository.
2. Navigate to the frontend folder.
3. Install dependencies:
   ```bash
   npm install
   ```
4. Create a `.env` file (or update configuration) to point to your API URL:
   ```
   VITE_API_BASE_URL=http://localhost:5045
   ```

## Run (Development)
```bash
npm run dev
```
Open the provided local URL (e.g., http://localhost:5173) in your browser.

## Build (Production)
```bash
npm run build
npm run preview
```

## Features
- Fetches event data from `/api/events`.
- Sortable table by **Name** and **Start Date**.
- Sales summary page showing top 5 events by count and by revenue.
- Error handling for API failures.

## Pages
- **Events Page**: Displays events with sorting.
- **Sales Summary Page**: Displays top 5 sales data from:
  - `/api/sales/top5/count`
  - `/api/sales/top5/revenue`

## License
This project is for demonstration purposes only.
