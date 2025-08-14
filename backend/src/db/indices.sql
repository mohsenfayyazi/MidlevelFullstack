indices-- Helpful indexes for query performance
CREATE INDEX IF NOT EXISTS IX_Events_StartsOn ON Events(StartsOn);
CREATE INDEX IF NOT EXISTS IX_TicketSales_EventId ON TicketSales(EventId);
CREATE INDEX IF NOT EXISTS IX_TicketSales_PurchaseDate ON TicketSales(PurchaseDate);
