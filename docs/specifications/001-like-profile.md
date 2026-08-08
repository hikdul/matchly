# Feature 001 — Like Profile

## Goal

Allow a user to express that they like another user.

The feature must enforce the basic business rules for liking a profile.

---

## User Story

As a user,

I want to like another user's profile,

so that I can express my interest in that profile.

---

# Business Rules

## BR-001 — A user can like another user

Given two different users,

when the first user likes the second user,

the operation must succeed.

---

## BR-002 — A user cannot like themselves

Given a user,

when that user attempts to like their own profile,

the operation must be rejected.

---

## BR-003 — A user cannot like the same profile twice

Given two users,

when the first user has already liked the second user,

and the first user tries to like the second user again,

the second operation must be rejected.

---

# Acceptance Criteria

### AC-001 — Successful like

- User A exists.
- User B exists.
- User A is different from User B.
- User A likes User B.
- The operation succeeds.

### AC-002 — Self-like rejection

- User A exists.
- User A attempts to like User A.
- The operation fails.
- The failure represents a business rule violation.

### AC-003 — Duplicate like rejection

- User A exists.
- User B exists.
- User A likes User B.
- User A attempts to like User B again.
- The second operation fails.

---

# Out of Scope

This feature does NOT implement:

- Matches
- Messaging
- Notifications
- Recommendations
- Authentication
- Persistence
- HTTP endpoints
- UI
- Payments
- Subscription logic

---

# Technical Constraints

The business behavior belongs to the Domain layer.

The implementation must not require:

- ASP.NET Core
- Entity Framework Core
- PostgreSQL
- HTTP
- external services

The behavior must be testable without infrastructure.

---

# Definition of Done

The feature is complete when:

1. All acceptance criteria have automated tests.
2. Tests initially fail before implementation.
3. Production code makes all tests pass.
4. Architecture tests pass.
5. `dotnet build` passes.
6. `dotnet test` passes.
7. No unrelated functionality is implemented.
8. No unrelated files are modified.
