import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TenantService } from './tenant';
import { Tenant } from '../models/tenant';

// Unit tests for TenantService (Lecture 9, slide 47: HttpTestingController).
// No real API is called: HttpTestingController catches the requests so we can check them
// and answer them with fake data (flush).
describe('TenantService', () => {
  let service: TenantService;
  let httpMock: HttpTestingController;
  const baseUrl = 'http://localhost:5100/api/Tenant';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(TenantService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  // Fails the test if a request was made that we did not expect
  afterEach(() => httpMock.verify());

  it('getTenants() sends GET to /api/Tenant and returns the list', () => {
    const fakeTenants: Tenant[] = [
      { tenantId: 'T001', householdId: 'H001', name: 'Alice Johnson', email: 'alice@email.com', moveInDate: '2023-01-15' },
      { tenantId: 'T002', householdId: 'H001', name: 'Brian Smith', email: 'brian@email.com', moveInDate: '2023-03-01' }
    ];
    let result: Tenant[] = [];

    service.getTenants().subscribe(tenants => (result = tenants));

    const req = httpMock.expectOne(baseUrl);
    expect(req.request.method).toBe('GET');
    req.flush(fakeTenants);                     // answer with the fake data
    expect(result.length).toBe(2);
    expect(result[0].name).toBe('Alice Johnson');
  });

  it('createTenant() sends POST with the tenant in the body', () => {
    const tenant: Tenant = { tenantId: 'T006', householdId: 'H001', name: 'Anna Jensen', email: 'anna@example.com', moveInDate: '2026-11-01' };

    service.createTenant(tenant).subscribe();

    const req = httpMock.expectOne(baseUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(tenant);
    req.flush(null);
  });

  it('deleteTenant() sends DELETE to /api/Tenant/{id}', () => {
    service.deleteTenant('T003').subscribe();

    const req = httpMock.expectOne(`${baseUrl}/T003`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });
});
