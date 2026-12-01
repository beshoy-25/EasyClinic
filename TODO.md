# EasyClinic: Deferred Items

## Clean Architecture phase
- [ ] Replace FakeUserStore with ASP.NET Core Identity
- [ ] Refresh Token
- [ ] Data Protection
- [ ] Repository / Unit of Work (or IAppDbContext abstraction)
- [x] Cascade -> Restrict on remaining FKs (Doctor->Specialization, DoctorService->*)
- [ ] Soft Delete for patients and medical records
- [ ] Clinic time zone for working-hours check
- [ ] Validators for PATCH DTOs
- [ ] Double-booking rule per doctor.
- [ ] Double-booking rule per doctor
- [ ] Daily limit check when rescheduling via PUT/PATCH
- [ ] Dispatch domain events after SaveChanges (Infrastructure)
- [x] Make the other 6 entities inherit Entity
- [ ] Translate unique-constraint violations (DbUpdateException) to 409 in Infrastructure
- [ ] Same duplicate check for MedicalService.Name and AppointmentStatus.Name (decide if needed)
- [x] Decision: IAppDbContext in Application (EF Core package only, no provider). Handlers return DTOs/Results, never IQueryable or entities.
- [x] Repository / Unit of Work: not needed (IAppDbContext.SaveChangesAsync is the UoW)
- [ ] Add FluentValidation to Application (29-3), move validators, drop FluentValidation.AspNetCore from API
- [ ] Application tests need SQLite in-memory, not the EF InMemory provider (Module 32)
- [ ] Architecture tests: Application must not reference Infrastructure or any EF provider

## Course modules skipped (return after Clean Architecture)
- [ ] Module 21: Performance (Rate Limiting on /login first, then caching)
- [ ] Module 22: Docker
- [ ] Module 23: Observability
- [ ] Module 24: Background Services
- [ ] Module 14: API Versioning

## Optional
- [ ] Swagger OperationFilter for 401/403
- [ ] Scalar
