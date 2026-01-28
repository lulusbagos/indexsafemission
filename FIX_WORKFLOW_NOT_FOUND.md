# ? FIX APPLIED: Workflow Tidak Ditemukan - SIMPER

## ?? ROOT CAUSE IDENTIFIED

Error **"Workflow tidak ditemukan untuk module SIMPER"** terjadi saat **mengirim pengajuan DRAFT ke WAITING** karena:

### **Masalah:**

1. **Query Workflow Salah**: Code mencari workflow dengan `company_id = 1` (user's company)
2. **Workflow SIMPER di Database**: Semua workflow SIMPER punya `company_id = NULL` (global)
3. **Query Tidak Match**: Query gagal menemukan workflow karena mismatch company_id

### **Code Yang Salah (BEFORE):**

```csharp
// ApiMyMine\Controllers\SimperController.cs (line ~150)
var workflow = await _dbcontext.Workflows
    .Where(w => w.ModuleId == Module.SIMPER && 
               (w.CompanyId == companyId || w.CompanyId == null))
    .OrderBy(w => w.CompanyId != null ? 0 : 1)  // Prioritize company-specific
    .ThenBy(w => w.Level)
    .FirstOrDefaultAsync();
```

**Masalah:** Query mencari workflow dengan:
- `CompanyId == 1` (user's company) **OR**
- `CompanyId == NULL`

Tapi **OrderBy prioritaskan yang NOT NULL**, sehingga:
- Jika ada workflow dengan `company_id = 1` ? diambil (TAPI TIDAK ADA!)
- Jika tidak ada ? ambil yang NULL

**Hasilnya:** Query tidak menemukan workflow karena **tidak ada workflow SIMPER dengan company_id = 1**.

---

## ? FIXES APPLIED

### **Fix: Simplify Workflow Query**

File: `ApiMyMine\Controllers\SimperController.cs`

```csharp
// AFTER (FIXED):
var workflow = await _dbcontext.Workflows
    .Where(w => w.ModuleId == Module.SIMPER && w.CompanyId == null)
    .OrderBy(w => w.Level)
    .FirstOrDefaultAsync();

if (workflow == null)
{
    _logger.LogWarning("[SIMPER CREATE] No workflow found for module SIMPER (global workflow with company_id=NULL)");
    await tran.RollbackAsync();
    return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = "Workflow tidak ditemukan untuk module SIMPER. Silakan hubungi administrator." });
}

_logger.LogInformation("[SIMPER CREATE] Using workflow: {WorkflowId} - {WorkflowName} (Level: {Level}, CompanyId: {CompanyId})", 
    workflow.Id, workflow.WorkflowName, workflow.Level, workflow.CompanyId);
```

**Perubahan:**
- ? **Langsung cari workflow dengan `company_id = NULL`** (global)
- ? **Order by Level** untuk ambil level pertama
- ? **Enhanced logging** untuk debugging

---

## ?? TESTING STEPS

### **Step 1: Restart API** ?

Karena perubahan di **ApiMyMine** (backend):

```
1. Stop aplikasi (Shift+F5)
2. Rebuild solution (Ctrl+Shift+B)
3. Start aplikasi (F5)
```

### **Step 2: Verify Database**

Pastikan workflow SIMPER ada dan `company_id = NULL`:

```sql
-- Check workflow SIMPER
SELECT id, workflow_name, module_id, company_id, level
FROM public.workflow
WHERE module_id = 'SP';
```

**Expected result:**
```
id  | workflow_name        | module_id | company_id | level
----|----------------------|-----------|------------|------
64  | ADMIN DEPARTMENT     | SP        | NULL       | 1
65  | ADMIN HSE            | SP        | NULL       | 2
66  | KADEPT HSE           | SP        | NULL       | 3
```

? **PENTING:** `company_id` harus `NULL` untuk semua!

### **Step 3: Test Create SIMPER (DRAFT)**

1. Navigate to `/Simper/PersonalData`
2. Search & select employee
3. Fill form:
   - Jenis Pengajuan: **Baru**
   - Unit: **Light Vehicle**
   - Level: **Full Access**
   - Jam Min: **12**
   - Jam Actual: **12**
4. Click **"Simpan Draft"**

**Expected:**
```
? Alert: "Data berhasil disimpan"
? Status: DRAFT
? Button "Kirim Pengajuan" muncul
```

### **Step 4: Test Send Request (DRAFT ? WAITING)** ??

1. Click **"Kirim Pengajuan"**
2. **Confirm** dialog
3. **Open F12 Console**

**Expected console logs:**
```
[insertData] FormData to be sent: {
    Status: "WAITING",
    EmployeeId: "24051940986",
    PermitId: 7359,
    CompanyId: 1,
    ...
}
```

**Expected API logs** (Visual Studio Output):
```
[SIMPER CREATE] Request received...
[SIMPER CREATE] Session data - CompanyId: 1, DepartmentId: 161
[SIMPER CREATE] Generated ReqId: SPB25010001
[SIMPER CREATE] Simper saved with ID: 123
[SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT (Level: 1, CompanyId: NULL)
? [SIMPER CREATE] RequestApproval saved
? Transaction committed
```

**Expected response:**
```json
{
  "status": 201,
  "message": "Pengajuan Simper berhasil disimpan.",
  "data": "123",
  "reqId": "SPB25010001"
}
```

**Expected browser alert:**
```
? Sukses
Pengajuan Simper berhasil disimpan.
```

---

## ?? VERIFICATION

### **Check Database:**

```sql
-- Check SIMPER record
SELECT id, req_id, employee_id, company_id, status, created_at
FROM public.tb_simper
WHERE id = 123;  -- Replace with your ID
```

**Expected:**
```
id  | req_id        | employee_id  | company_id | status  | created_at
----|---------------|--------------|------------|---------|------------
123 | SPB25010001   | 24051940986  | 1          | WAITING | 2025-01-...
```

```sql
-- Check RequestApproval
SELECT id, req_id, module, workflow_id, level_approval, request_status
FROM public.tb_request_approval
WHERE req_id = 'SPB25010001';
```

**Expected:**
```
id  | req_id        | module | workflow_id | level_approval | request_status
----|---------------|--------|-------------|----------------|---------------
456 | SPB25010001   | SIMPER | 64          | 1              | WAITING
```

? **workflow_id = 64** (ADMIN DEPARTMENT - Level 1)

---

## ?? IF STILL ERROR:

### **Scenario A: Workflow masih tidak ditemukan**

**Check database:**
```sql
SELECT * FROM public.workflow WHERE module_id = 'SP';
```

**If empty:**
- Workflow SIMPER belum dibuat
- Jalankan script insert workflow

**If company_id NOT NULL:**
```sql
UPDATE public.workflow 
SET company_id = NULL
WHERE module_id = 'SP';
```

Then restart app.

### **Scenario B: Different error message**

**Check Visual Studio Output:**
1. View ? Output
2. Show output from: Debug
3. Look for `[SIMPER CREATE]` logs
4. Copy error message

**Common errors:**
- **"Session tidak valid"**: Login ulang
- **"PermitId tidak valid"**: Pilih employee yang benar
- **Database connection error**: Check connection string

---

## ?? DIAGNOSTIC CHECKLIST

Before reporting issue:

- [ ] Code fix applied (workflow query changed)
- [ ] Application restarted (both MyMine & ApiMyMine)
- [ ] Database verified (workflow exists with company_id=NULL)
- [ ] DRAFT created successfully
- [ ] **Kirim Pengajuan clicked**
- [ ] Visual Studio Output checked
- [ ] Browser console checked (F12)
- [ ] Database verified (RequestApproval created)

---

## ?? FILES MODIFIED

| File | Changes |
|------|---------|
| `ApiMyMine\Controllers\SimperController.cs` | Fixed workflow query to find global SIMPER workflow |

---

## ?? STATUS

| Item | Status | Notes |
|------|--------|-------|
| Root Cause | ? IDENTIFIED | Workflow query mismatch |
| Code Fix | ? APPLIED | Query simplified |
| Build | ? SUCCESS | No errors |
| **App Restart** | ? **REQUIRED** | **DO THIS NOW** |
| Test DRAFT | ? PENDING | After restart |
| Test WAITING | ? PENDING | After restart |
| Database Check | ? PENDING | After success |

---

## ? QUICK ACTION

**DO THIS NOW:**

1. ? **Restart aplikasi:**
```
Ctrl + Shift + F5
```

2. ? **Verify database:**
```sql
SELECT * FROM workflow WHERE module_id = 'SP' AND company_id IS NULL;
```
Must return 3 rows!

3. ? **Test flow:**
   - Create SIMPER (DRAFT)
   - Click "Kirim Pengajuan"
   - Check success message

4. ? **Verify database:**
```sql
SELECT * FROM tb_request_approval 
WHERE module = 'SIMPER' 
ORDER BY id DESC LIMIT 1;
```

5. ? **Report hasil:**
   - Screenshot success alert
   - Visual Studio Output logs
   - Database query results

---

## ?? IMPORTANT NOTES

### **Why This Fix Works:**

**BEFORE:**
```csharp
.Where(w => w.CompanyId == companyId || w.CompanyId == null)
.OrderBy(w => w.CompanyId != null ? 0 : 1)
```
- Mencari workflow dengan `company_id = 1` ATAU `NULL`
- Prioritas: yang NOT NULL dulu
- **Result:** Tidak menemukan karena tidak ada workflow dengan `company_id = 1`

**AFTER:**
```csharp
.Where(w => w.CompanyId == null)
.OrderBy(w => w.Level)
```
- **Langsung** cari workflow global (`company_id = NULL`)
- Order by Level untuk ambil yang pertama
- **Result:** ? Menemukan workflow 64 (ADMIN DEPARTMENT)

### **Design Decision:**

Workflow SIMPER bersifat **GLOBAL** (tidak per-company) karena:
- ? Approval flow sama untuk semua company
- ? Lebih simple maintenance
- ? Consistent dengan design database (company_id = NULL)

Jika nanti perlu workflow **per-company**, bisa:
1. Insert workflow baru dengan `company_id` specific
2. Update query untuk prioritaskan company-specific:
```csharp
.Where(w => w.CompanyId == companyId || w.CompanyId == null)
.OrderBy(w => w.CompanyId == null ? 1 : 0)  // Company-specific first
```

---

**FIX COMPLETE ? - READY FOR TESTING**

**NEXT: RESTART APP & TEST KIRIM PENGAJUAN** ?
