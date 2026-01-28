# QUICK FIX: Workflow SIMPER Issue

## **Run This SQL Immediately:**

```sql
-- Option 1: Set workflow SIMPER to GLOBAL (Recommended)
UPDATE public.workflow 
SET company_id = NULL, company_name = NULL
WHERE module_id = 'SP';

-- Verify the change
SELECT id, workflow_name, module_id, company_id, company_name, step_level
FROM public.workflow
WHERE module_id = 'SP'
ORDER BY step_level;
```

## **Expected Result:**
```
id  | workflow_name       | module_id | company_id | company_name | step_level
----|---------------------|-----------|------------|--------------|------------
64  | ADMIN DEPARTMENT    | SP        | NULL       | NULL         | 1
65  | MANAGER DEPARTMENT  | SP        | NULL       | NULL         | 2
66  | ADMIN TRAINING      | SP        | NULL       | NULL         | 3
```

---

## **After Running SQL:**

1. **Restart Application** (Ctrl + Shift + F5)
2. **Test Create SIMPER** at `/Simper/PersonalData`
3. **Expected Log Output:**
```
[SIMPER CREATE] Generated ReqId: SP-B-2501-0001
[SIMPER CREATE] Simper saved with ID: 123
[SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT for CompanyId: NULL
[SIMPER CREATE] SimperUnit records saved: 1
[SIMPER CREATE] RequestApproval saved
```

4. **Expected Success Response:**
```json
{
  "status": 201,
  "message": "Pengajuan Simper berhasil disimpan.",
  "data": "123",
  "reqId": "SP-B-2501-0001"
}
```

---

## **Why This Works:**

The code already has the fix:
```csharp
var workflow = await _dbcontext.Workflows
    .Where(w => w.ModuleId == Module.SIMPER && 
               (w.CompanyId == companyId || w.CompanyId == null))  // ? Allows NULL
    .OrderBy(w => w.CompanyId != null ? 0 : 1)  // ? Prioritizes company-specific
    .ThenBy(w => w.Level)
    .FirstOrDefaultAsync();
```

**By setting `company_id = NULL`, the workflow becomes GLOBAL and will be used by ALL companies.**

---

## **Alternative (If You Want Company-Specific):**

If you want workflow ONLY for company_id = 1 (PT INDEXIM COALINDO):

```sql
-- Update workflow SIMPER for company 1
UPDATE public.workflow 
SET company_id = 1, company_name = 'PT INDEXIM COALINDO'
WHERE module_id = 'SP';
```

But this requires creating separate workflows for each company if they have different approval flows.

---

**JUST RUN THE SQL ABOVE, RESTART APP, AND TEST!** ??
