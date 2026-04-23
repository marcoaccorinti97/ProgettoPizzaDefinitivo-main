# Review SOP

## Severity model

- Critical: security vulnerabilities, broken auth, data corruption risk.
- High: role leakage, incorrect business invariants, non-idempotent critical flows.
- Medium: maintainability concerns, missing non-critical tests.
- Low: style and readability suggestions.

## Merge decision

- Block on Critical and High.
- Allow Medium with warning and follow-up ticket.
- Allow Low with optional improvements.

## Mandatory checks

1. Auth endpoint correctness
2. Role policy enforcement
3. API status code semantics
4. Tests for changed behavior
5. No sensitive secrets in code
