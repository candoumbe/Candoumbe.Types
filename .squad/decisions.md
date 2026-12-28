# Squad Decisions

## Active Decisions

### 2026-12-28T11:15:25Z: Canonical .slnx solution format

**By:** Cyrille NDOUMBE

**What:**
- Candoumbe.Types now uses `Candoumbe.Types.slnx` as the canonical solution file for issue #445.
- The legacy `Candoumbe.Types.sln` was removed and local/tool references were updated to the `.slnx` format.

**Why:**
- Consolidate solution tooling around the migrated `.slnx` solution while preserving build and test behavior.

**Validation:**
- Solution listing, build, and the VSTest suite passed independently.

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here
- Keep history focused on work, decisions focused on direction
