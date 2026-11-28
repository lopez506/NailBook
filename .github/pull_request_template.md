## What changes

<!-- One or two lines: what this PR does. -->

## Why

<!-- The reason or the roadmap stage it belongs to. -->

## How to test

<!-- Steps or commands to check it works. -->

## Security checklist

<!-- Threat list from docs/06-seguridad.md (part 7 C). Mark each item or write "N/A" with a reason. -->

Design questions (apply to every new feature):
- [ ] Does it receive new data? Which?
- [ ] Who can call it (public, session, token)?
- [ ] What happens if someone abuses it (bulk calls, bad input, other users' ids)?

Checks:
- [ ] **Inputs:** all input is validated on the server (type, length, range); nothing from the client is trusted.
- [ ] **Authorization:** the endpoint is denied by default and each caller only reaches their own data.
- [ ] **Sensitive data:** no secrets, tokens or personal data in code, tests, docs or logs; examples are fake.
- [ ] **Errors:** failures fail safely and do not leak internal details; error paths are tested.
- [ ] **Logs:** security-relevant events are recorded without secrets or full personal data.