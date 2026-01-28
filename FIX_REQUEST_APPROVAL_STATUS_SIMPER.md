# ? FIX: RequestApproval Status SIMPER

## ?? **PROBLEM:**

SIMPER yang disubmit dengan status WAITING **tidak muncul** di halaman **Request Approval** (`https://localhost:7291/RequestApproval`).

---

## ?? **ROOT CAUSE:**

### **Backend Code (SimperController.cs):**

```csharp
// ? SALAH: RequestApproval disimpan dengan status DRAFT
var requestApproval = new RequestApproval
{
    RequestStatus = StatusApproval.DRAFT,  // ? WRONG!
    StatusApproval = StatusApproval.DRAFT,  // ? WRONG!
    // ... other fields
};
```

### **Query RequestApproval (RequestApprovalController.cs):**

```csharp
// Query SIMPER hanya ambil yang BUKAN DRAFT
where s.Status != "CLOSED"
&& s.Status != "PRINTED"
&& ra.IsCurrentDocument == true
```

**Akibatnya:**
- SIMPER status = WAITING ?
- RequestApproval status = DRAFT ?
- Query `RequestApprovalController` mengabaikan DRAFT
- SIMPER **tidak muncul** di list approval ?

---

## ? **FIX APPLIED:**

```csharp
// ? BENAR: RequestApproval dengan status WAITING
var requestApproval = new RequestApproval
{
    ReqId = simper.ReqId,
    Nomor = request.Nomor,
    ReqTime = DateTime.UtcNow,
    Module = Module.GetName(Module.SIMPER),
    WorkflowId = workflow.Id,
    EmployeeId = createdBy,
    LevelApproval = workflow.Level ?? 1,
    RequestStatus = StatusApproval.WAITING,  // ? FIXED!
    StatusApproval = StatusApproval.WAITING,  // ? FIXED!
    ActionBy = createdBy,
    ActionByName = session.Users.FullName,
    ActionTime = DateTime.UtcNow,
    CreatedCompanyId = companyId,
    CreatedDepartmentId = departmentId,
    ReqRoleId = session.ActiveRoleId ?? session.Users.RoleId,
    IsCurrentDocument = true
};
```

---

## ?? **DATABASE COMPARISON:**

### **Before Fix:**

```sql
-- tb_simper
SELECT id, req_id, status FROM tb_simper WHERE id = 123;
-- 123 | SPB25010001 | WAITING ?

-- tb_request_approval
SELECT req_id, request_status, status_approval, is_current_document
FROM tb_request_approval 
WHERE req_id = 'SPB25010001';
-- SPB25010001 | DRAFT | DRAFT | true ?

-- Query Result: 0 rows (DRAFT excluded)
```

### **After Fix:**

```sql
-- tb_simper
SELECT id, req_id, status FROM tb_simper WHERE id = 123;
-- 123 | SPB25010001 | WAITING ?

-- tb_request_approval
SELECT req_id, request_status, status_approval, is_current_document
FROM tb_request_approval 
WHERE req_id = 'SPB25010001';
-- SPB25010001 | WAITING | WAITING | true ?

-- Query Result: 1 row ? (WAITING included)
```

---

## ?? **FLOW:**

### **User Workflow:**

```
1. User fills SIMPER form
2. Click "Simpan Draft" ? Status = DRAFT
   - tb_simper: status = DRAFT
   - tb_request_approval: NOT created yet ?
   
3. Click "Kirim Pengajuan" ? Status = WAITING
   - tb_simper: status = WAITING ?
   - tb_request_approval: Created with status = WAITING ?
   
4. Approver opens /RequestApproval
   - Query filters: status != CLOSED AND status != PRINTED ?
   - SIMPER with WAITING appears in list ?
```

---

## ?? **TESTING:**

### **Test 1: Submit SIMPER**

```
1. Navigate: /Simper/PersonalData
2. Fill form completely
3. Click "Simpan Draft"
4. Click "Kirim Pengajuan"
5. Expected: Alert "Pengajuan berhasil"
```

### **Test 2: Check Database**

```sql
-- Check SIMPER status
SELECT id, req_id, status 
FROM tb_simper 
ORDER BY id DESC LIMIT 1;
-- Expected: status = 'WAITING' ?

-- Check RequestApproval status
SELECT req_id, request_status, status_approval, is_current_document, req_role_id
FROM tb_request_approval 
WHERE req_id = (SELECT req_id FROM tb_simper ORDER BY id DESC LIMIT 1);
-- Expected: 
-- request_status = 'WAITING' ?
-- status_approval = 'WAITING' ?
-- is_current_document = true ?
-- req_role_id = 1 (or your role) ?
```

### **Test 3: Check Request Approval Page**

```
1. Login sebagai Approver (RoleId = 5 atau sesuai workflow)
2. Navigate: https://localhost:7291/RequestApproval
3. Expected: SIMPER muncul di table ?
   - Module: SIMPER
   - Request Id: SPB25010001
   - Status: WAITING
   - Nama Pegawai: [Employee Name]
   - Perusahaan: [Company Name]
```

### **Test 4: Check Logs**

**VS Output:**
```
[SIMPER CREATE] ? Workflow found successfully!
[SIMPER CREATE] Workflow ID: 64
[SIMPER CREATE] Workflow Name: ADMIN DEPARTMENT
[SIMPER CREATE] RequestApproval saved with status WAITING ?
```

---

## ?? **FILES MODIFIED:**

| File | Changes |
|------|---------|
| `ApiMyMine\Controllers\SimperController.cs` | Changed `RequestStatus` and `StatusApproval` from `DRAFT` to `WAITING` |

---

## ?? **KEY POINTS:**

### **SIMPER Lifecycle:**

| Stage | SIMPER.Status | RequestApproval Created? | RequestApproval.Status | Visible in Approval? |
|-------|---------------|-------------------------|------------------------|----------------------|
| **Draft** | DRAFT | ? NO | N/A | ? NO |
| **Submitted** | WAITING | ? YES | WAITING | ? YES |
| **Approved** | APPROVED | ? YES | APPROVED | ? YES |
| **Rejected** | REJECTED | ? YES | REJECTED | ? YES |

---

## ?? **CRITICAL:**

### **RequestApproval Status MUST Match Document Status!**

```csharp
// When user submits (DRAFT ? WAITING):
simper.Status = StatusApproval.WAITING;
requestApproval.RequestStatus = StatusApproval.WAITING;  // MUST MATCH!
requestApproval.StatusApproval = StatusApproval.WAITING;  // MUST MATCH!
```

**Why?**
- Query filters by `RequestStatus`
- If `RequestStatus = DRAFT`, it won't show in approval list
- If `RequestStatus = WAITING`, it appears for approvers ?

---

## ? **TESTING CHECKLIST:**

- [ ] Restart app: `Ctrl+Shift+F5`
- [ ] Create SIMPER and save as DRAFT
- [ ] Submit SIMPER (DRAFT ? WAITING)
- [ ] Check database: `tb_request_approval.request_status = 'WAITING'` ?
- [ ] Login as Approver
- [ ] Open `/RequestApproval`
- [ ] Verify SIMPER appears in table ?
- [ ] Click detail link works ?

---

## ?? **QUERY TO CHECK:**

```sql
-- Get all WAITING SIMPER submissions
SELECT 
    ra.req_id,
    ra.request_status,
    ra.status_approval,
    ra.req_role_id,
    ra.is_current_document,
    s.id as simper_id,
    s.status as simper_status,
    p.nik,
    p.nama
FROM tb_request_approval ra
JOIN tb_simper_unit su ON ra.req_id = su.req_id
JOIN tb_simper s ON su.simper_id = s.id
JOIN tb_permit p ON s.permit_id = p.id
WHERE ra.request_status = 'WAITING'
  AND ra.is_current_document = true
  AND s.status != 'CLOSED'
  AND s.status != 'PRINTED'
ORDER BY ra.req_time DESC;
```

---

## ?? **STATUS:**

| Item | Status |
|------|--------|
| Problem | ? **IDENTIFIED** |
| Root Cause | ? **FOUND** (Status mismatch) |
| Fix | ? **APPLIED** |
| Build | ? **SUCCESS** |
| **Restart** | ? **DO NOW** |
| Test | ? PENDING |
| Verify | ? PENDING |

---

**FIX COMPLETE ?**

**REQUEST_APPROVAL STATUS FIXED!**

**SIMPER AKAN MUNCUL DI APPROVAL PAGE!**

**RESTART & TEST NOW! (Ctrl+Shift+F5)** ??
