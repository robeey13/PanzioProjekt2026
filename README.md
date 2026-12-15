# PanzioProjekt2026

The bookings endpoint supports optional status, guest ID, and stay date-range filters, plus optional sorting:

```text
GET /api/Booking?guestId=3&bookingStatus=Confirmed&dateFrom=2026-01-01&dateTo=2026-01-31&sortBy=Price&descending=true&page=2&pageSize=20
```

The response includes `currentPage`, `maxPage`, `pageSize`, `totalCount`, and the page's `items`. `maxPage` is `0` when no bookings match. In Swagger UI, `sortBy` is an enum dropdown with `Price`, `CheckIn`, `CheckOut`, and `CreatedAt`. `descending` is a boolean and defaults to `false` (ascending). Pagination uses `page` (1-based, default `1`) and `pageSize` (default `10`); both must be positive. Date bounds are inclusive and match stays overlapping the requested range; filters can be used independently. Status values use names such as `Pending` or `Confirmed`.