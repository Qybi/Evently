# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Stack

Design canvas only (Claude Design canvas). No frontend code in the repo yet; screens are designed against the existing `Evently.Api` HTTP endpoints.

## Users

One role-based app, navigation driven by the user's permissions (roles were replaced by per-user permissions):

- **Attendees**: discover published events, buy tickets (cart → order → payment), keep their tickets.
- **Organizers**: create and manage events, categories and ticket types; publish, reschedule, cancel; read event statistics.
- **Door staff**: check attendees in at the venue, on a phone.

## Product Purpose

Evently runs the full life of an event: an organizer drafts and publishes it, attendees buy tickets, and staff check them in at the door, with live statistics on sales and check-ins. Success: a ticket bought in under a minute, a check-in decided in a glance, and an organizer who always knows how an event is doing.

## Positioning

A learning-grade modular monolith (personal take on a course reference). The frontend must faithfully express the backend's real domain: its modules (Users, Events, Ticketing, Attendance), statuses and eventual consistency, not a generic ticketing template.

## Operating Context

- Organizers work at a desk, managing several events and their ticket types.
- Attendees browse and buy on any device.
- Check-in happens on a phone at the venue entrance, often in poor light, with a queue waiting.
- Cross-module updates are eventually consistent (outbox/inbox, ~15 s interval): statistics and ticket issuance can lag the action that caused them.

## Capabilities and Constraints

Domain, from the code:

- **Users**: register, profile (first/last name, email), permissions (`users:*`, `events:*`, `ticket-types:*`, `categories:*`, `carts:*`, `orders:*`, `tickets:*`, `event-statistics:read`). Auth via Keycloak.
- **Events**: Category (name, archived); Event (title, description, location, starts/ends UTC, status Draft → Published → Completed, or Canceled); TicketType (name, price, currency, quantity). Publish, reschedule, cancel, change price.
- **Ticketing**: Cart (Redis), Order (Pending, Paid, Refunded, Canceled; total, tickets issued), OrderItem, Payment (amount, refunded amount), Ticket (code `tc_<guid>`, archived), TicketType availability.
- **Attendance**: Attendee, Ticket (used at), check-in outcomes: checked in, duplicate attempt, invalid attempt; EventStatistics read model in MongoDB (tickets sold, checked in, duplicate and invalid check-in tickets).
- No search filters beyond the existing endpoints; no seat maps, no images in the domain.

## Brand Commitments

Name: Evently. No logo, palette or voice committed yet.

## Evidence on Hand

No real events, customers, testimonials or imagery exist. Any shown data is sample data and must be labelled as such; never invent claims or metrics.

## Product Principles

1. The domain is the interface: statuses, permissions and module boundaries are visible and named as in the backend.
2. Eventual consistency is honest: show pending states rather than pretending updates are instant.
3. The door is the hardest screen: check-in must work one-handed, fast, and in the dark.
4. One app, many hats: each user sees only what their permissions allow.

## Accessibility & Inclusion

- WCAG 2.2 AA required.
- Bilingual: English and Italian.
- Check-in designed mobile-first for low light and one-handed use.
