# ========================================
# COMPLETE FIX CHECKLIST
# Follow these steps IN ORDER
# ========================================

## ? STEP 1: VERIFY DATABASE FIX

**Run in pgAdmin:**
```sql
-- Check if workflow is NOW global (company_id should be NULL)
SELECT 
    id,
    workflow_name,
    role_id,
    step_level,
    module_id,
    company_id,
    company_name
FROM public.workflow
WHERE module_id = 'SP'
ORDER BY step_level;
```

**Expected Result:**
```
id | workflow_name       | role_id | level | company_id | company_name
64 | ADMIN DEPARTMENT    | 1       | 1     | NULL       | NULL
65 | MANAGER DEPARTMENT  | 5       | 2     | NULL       | NULL
66 | ADMIN TRAINING      | 16      | 3     | NULL       | NULL
```

**If company_id is NOT NULL**, run this:
```sql
UPDATE public.workflow 
SET company_id = NULL, company_name = NULL, is_contractor = NULL
WHERE module_id = 'SP';
```

---

## ? STEP 2: VERIFY CODE IS CORRECT

**Check SimperController.cs line ~220:**

The workflow query should be:
```csharp
var workflow = await _dbcontext.Workflows
    .Where(w => w.ModuleId == Module.SIMPER && 
               (w.CompanyId == companyId || w.CompanyId == null))
    .OrderBy(w => w.CompanyId != null ? 0 : 1)
    .ThenBy(w => w.Level)
    .FirstOrDefaultAsync();
```

? This is ALREADY CORRECT in your code!

---

## ? STEP 3: FORCE CLEAN RESTART

**Option A: Use PowerShell Script (Recommended)**

1. Open PowerShell as Administrator
2. Navigate to workspace:
   ```powershell
   cd "D:\4. PROJECT\2. Web\indexsafe-2.0-new"
   ```
3. Run:
   ```powershell
   .\Force_Restart_Application.ps1
   ```

**Option B: Manual in Visual Studio**

1. **Stop** debugging (Shift+F5)
2. **Clean Solution**
   - Build menu ? Clean Solution
3. **Delete bin/obj folders**
   - Manually delete:
     - `ApiMyMine\bin`
     - `ApiMyMine\obj`
     - `MyMine\bin`
     - `MyMine\obj`
     - `CoreApp\bin`
     - `CoreApp\obj`
4. **Rebuild Solution** (Ctrl+Shift+B)
5. **Start** debugging (F5)

---

## ? STEP 4: TEST CREATE SIMPER

1. **Login** to application
2. **Navigate** to: `https://localhost:7291/Simper/PersonalData`
3. **Fill form:**
   - Search employee: type NIK or name
   - Select employee from dropdown
   - Choose "Jenis Pengajuan": **Baru**
   - Check "Unit Operasional": **Light Vehicle**
   - Select level: **Full Access** from dropdown
   - Fill "Jam Min": **12**
   - Fill "Jam Actual": **12**
4. **Click** "Simpan Draft"

---

## ? STEP 5: VERIFY SUCCESS

### **A. Browser Response**

**Success looks like:**
```json
{
  "status": 201,
  "message": "Pengajuan Simper berhasil disimpan.",
  "data": "123",
  "reqId": "SPB25010001"
}
```

**Alert/Toast:**
```
? Sukses
Pengajuan Simper berhasil disimpan.
```

### **B. Visual Studio Output**

Check **Output** window (View ? Output ? Show output from: Debug):

**Success logs:**
```
[SIMPER CREATE] Request received...
[SIMPER CREATE] Session data - CompanyId: 1, DepartmentId: 161, CreatedBy: 24051940986
[SIMPER CREATE] Generated ReqId: SPB25010001
[SIMPER CREATE] Simper saved with ID: 123
[SIMPER CREATE] SimperUnit records saved: 1
[SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT for CompanyId: NULL
[SIMPER CREATE] RequestApproval saved
```

**Key line to look for:**
```
[SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT for CompanyId: NULL
                                                                      ^^^^
                                                              This should be NULL!
```

### **C. Browser Console (F12)**

No errors in Console tab.

---

## ? STEP 6: VERIFY DATABASE

**Run in pgAdmin:**
```sql
-- 1. Check SIMPER record
SELECT 
    id, req_id, nomor, status, employee_id, company_id, created_at
FROM public.tb_simper
ORDER BY id DESC LIMIT 1;

-- 2. Check Request Approval
SELECT 
    ra.id, ra.req_id, ra.module, ra.workflow_id, 
    w.workflow_name, ra.level_approval, ra.request_status
FROM public.tb_request_approval ra
LEFT JOIN public.workflow w ON ra.workflow_id = w.id
WHERE ra.module = 'SIMPER'
ORDER BY ra.id DESC LIMIT 1;

-- 3. Check SimperUnit
SELECT 
    id, simper_id, req_id, kendaraan, kewenangan, jam_min, jam_aktual
FROM public.tb_simper_unit
ORDER BY id DESC LIMIT 1;
```

**Expected:**
- tb_simper has new record with status='DRAFT'
- tb_request_approval has record with workflow_id=64
- tb_simper_unit has record with kendaraan='Light Vehicle'

---

## ?? IF STILL ERROR:

### **Error Scenario A: "Workflow tidak ditemukan"**

**Cause:** Database fix not applied OR app not restarted

**Fix:**
1. Run database update SQL again
2. Force clean restart (Step 3)
3. Try again

### **Error Scenario B: "Session tidak valid"**

**Cause:** Session expired

**Fix:**
1. Logout
2. Login again
3. Try create SIMPER

### **Error Scenario C: "PermitId tidak valid"**

**Cause:** Employee not selected or no Mine Permit

**Fix:**
1. Make sure to select employee from search dropdown
2. Employee must have valid Mine Permit first

---

## ?? DIAGNOSTIC QUERIES

If error persists, run this diagnostic:

```sql
-- File: DIAGNOSTIC_Workflow_Not_Found.sql (already created)
-- Check if workflow query would work
DO $$
DECLARE
    test_company_id INTEGER := 1; -- YOUR COMPANY ID
    workflow_found RECORD;
BEGIN
    SELECT *
    INTO workflow_found
    FROM public.workflow
    WHERE module_id = 'SP' 
      AND (company_id = test_company_id OR company_id IS NULL)
    ORDER BY 
        CASE WHEN company_id IS NOT NULL THEN 0 ELSE 1 END,
        step_level
    LIMIT 1;
    
    IF workflow_found.id IS NOT NULL THEN
        RAISE NOTICE 'SUCCESS: Workflow ID % found', workflow_found.id;
    ELSE
        RAISE WARNING 'FAILED: No workflow found';
    END IF;
END $$;
```

---

## ?? FINAL CHECKLIST

Before reporting issue, verify ALL these:

- [ ] Database: workflow.company_id = NULL for module='SP'
- [ ] Database: ADMIN TRAINING role exists (id=16)
- [ ] Code: SimperController.cs has correct workflow query
- [ ] App: Restarted with clean build
- [ ] Test: Used correct URL (/Simper/PersonalData)
- [ ] Test: Selected employee properly
- [ ] Test: Filled all required fields
- [ ] Logs: Checked Visual Studio Output window
- [ ] Browser: Checked F12 Console for errors

---

## ?? STATUS SUMMARY

| Item | Status | Action Required |
|------|--------|-----------------|
| Database Fix | ? Applied | Verify company_id=NULL |
| Code Fix | ? Correct | No action needed |
| App Restart | ? PENDING | **DO THIS NOW** |
| Test Create | ? PENDING | After restart |
| Verify DB | ? PENDING | After success |

---

**CURRENT BLOCKER:** Application needs FORCE RESTART with clean build

**SOLUTION:** Run `Force_Restart_Application.ps1` OR do manual clean rebuild in Visual Studio

**NEXT:** After restart, test create SIMPER immediately and report results
