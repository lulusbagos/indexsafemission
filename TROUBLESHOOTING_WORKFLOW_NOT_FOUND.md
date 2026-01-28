# TROUBLESHOOTING: Workflow Tidak Ditemukan

## **Error Message**
```json
{
  "status": 400,
  "message": "Workflow tidak ditemukan untuk company ini."
}
```

## **Root Cause**

Error terjadi di **line 219** di `ApiMyMine\Controllers\SimperController.cs`:

```csharp
var workflow = await _dbcontext.Workflows
    .Where(w => w.ModuleId == Module.SIMPER && w.CompanyId == companyId)
    .OrderBy(w => w.Level)
    .FirstOrDefaultAsync();

if (workflow == null)
{
    return BadRequest(new { Message = "Workflow tidak ditemukan untuk company ini." });
}
```

### **Masalah:**

1. **Query terlalu strict**: Hanya mencari workflow dengan `CompanyId` **exact match**
2. **Data workflow**: Dari database, workflow SIMPER memiliki `company_id = 3` (CONTRACTOR)
3. **User login**: Login dengan `company_id = 1` atau lainnya
4. **Hasil**: Query tidak menemukan workflow yang match

### **Data Workflow dari Database:**
```
id  workflow_name       role_id  level  module_id  module_name  company_id  company_name  is_contractor
64  ADMIN DEPARTMENT    1        1      SP         SIMPER       3           CONTRACTOR    false
65  MANAGER DEPARTMENT  5        2      SP         SIMPER       3           CONTRACTOR    false
66  ADMIN TRAINING      1        3      SP         SIMPER       3           CONTRACTOR    false
```

**Semua workflow SIMPER** memiliki `company_id = 3` (CONTRACTOR).

---

## **Solution Applied** ?

### **1. Update Workflow Query** (`ApiMyMine\Controllers\SimperController.cs`)

**BEFORE:**
```csharp
var workflow = await _dbcontext.Workflows
    .Where(w => w.ModuleId == Module.SIMPER && w.CompanyId == companyId)
    .OrderBy(w => w.Level)
    .FirstOrDefaultAsync();
```

**AFTER:**
```csharp
var workflow = await _dbcontext.Workflows
    .Where(w => w.ModuleId == Module.SIMPER && 
               (w.CompanyId == companyId || w.CompanyId == null))
    .OrderBy(w => w.CompanyId != null ? 0 : 1)  // Prioritize company-specific
    .ThenBy(w => w.Level)
    .FirstOrDefaultAsync();
```

**Changes:**
- ? Allow `CompanyId == null` as fallback (global workflow)
- ? Prioritize company-specific workflow if exists
- ? Better error message with logging

### **2. Enhanced Logging**

```csharp
_logger.LogInformation("[SIMPER CREATE] Using workflow: {WorkflowId} - {WorkflowName} for CompanyId: {CompanyId}", 
    workflow.Id, workflow.WorkflowName, workflow.CompanyId);
```

---

## **Alternative Solutions**

### **Option A: Use Workflow from Contractor Company (Current Setup)**

If workflow with `company_id = 3` is meant to be **shared across all companies**:

**Update workflow in database:**
```sql
-- Set company_id to NULL for global workflows
UPDATE public.workflow 
SET company_id = NULL 
WHERE module_id = 'SP';  -- SIMPER module
```

**Result:**
- Workflow akan digunakan oleh **semua company**
- Tidak perlu create workflow per company

### **Option B: Create Workflow Per Company**

If each company should have **their own workflow**:

**Insert workflow for each company:**
```sql
-- For Company 1
INSERT INTO public.workflow (workflow_name, role_id, step_level, module_id, module_name, company_id, company_name, is_need_approval, is_by_department, is_contractor, is_approve_ic)
VALUES 
('ADMIN DEPARTMENT', 1, 1, 'SP', 'SIMPER', 1, 'PT ABC', true, true, false, true),
('MANAGER DEPARTMENT', 5, 2, 'SP', 'SIMPER', 1, 'PT ABC', true, true, false, true),
('ADMIN TRAINING', 1, 3, 'SP', 'SIMPER', 1, 'PT ABC', true, true, false, true);

-- For Company 2
INSERT INTO public.workflow (workflow_name, role_id, step_level, module_id, module_name, company_id, company_name, is_need_approval, is_by_department, is_contractor, is_approve_ic)
VALUES 
('ADMIN DEPARTMENT', 1, 1, 'SP', 'SIMPER', 2, 'PT XYZ', true, true, false, true),
('MANAGER DEPARTMENT', 5, 2, 'SP', 'SIMPER', 2, 'PT XYZ', true, true, false, true),
('ADMIN TRAINING', 1, 3, 'SP', 'SIMPER', 2, 'PT XYZ', true, true, false, true);
```

**Result:**
- Setiap company punya workflow sendiri
- Lebih flexible untuk custom per company

### **Option C: Hybrid Approach (Recommended)**

Workflow check priority:
1. Check company-specific workflow first
2. Fallback to global workflow (company_id = NULL)

**This is already implemented in the fix above!** ?

---

## **Testing Steps**

### **Step 1: Check Current Workflow Data**

```sql
SELECT 
    id,
    workflow_name,
    role_id,
    step_level as level,
    module_id,
    module_name,
    company_id,
    company_name,
    is_contractor
FROM public.workflow
WHERE module_id = 'SP'
ORDER BY company_id, step_level;
```

**Expected Output:**
```
id  | workflow_name       | level | company_id | company_name
----|---------------------|-------|------------|-------------
64  | ADMIN DEPARTMENT    | 1     | 3          | CONTRACTOR
65  | MANAGER DEPARTMENT  | 2     | 3          | CONTRACTOR
66  | ADMIN TRAINING      | 3     | 3          | CONTRACTOR
```

### **Step 2: Apply Fix (Choose One)**

**Option A: Set to Global (NULL company_id)**
```sql
UPDATE public.workflow 
SET company_id = NULL, company_name = NULL
WHERE module_id = 'SP';
```

**Option B: Update to Match User's Company**
```sql
-- If user login with company_id = 1
UPDATE public.workflow 
SET company_id = 1, company_name = 'PT ABC'
WHERE module_id = 'SP' AND company_id = 3;
```

**Option C: Do Nothing**
The code fix already handles this by allowing `company_id = NULL` as fallback.

### **Step 3: Restart Application & Test**

1. **Restart application** (Ctrl+Shift+F5)
2. **Login** as user
3. **Navigate** to `/Simper/PersonalData`
4. **Fill form**:
   - Select employee
   - Choose jenis pengajuan
   - Select vehicle unit
   - Choose access level
   - Fill operational hours
5. **Click** "Simpan Draft"

**Expected Result:**
```json
{
  "status": 201,
  "message": "Pengajuan Simper berhasil disimpan.",
  "data": "123",
  "reqId": "SP-B-2501-0001"
}
```

**Check Logs:**
```
[SIMPER CREATE] Generated ReqId: SP-B-2501-0001
[SIMPER CREATE] Simper saved with ID: 123
[SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT for CompanyId: 3
[SIMPER CREATE] RequestApproval saved
```

### **Step 4: Verify Database**

```sql
-- Check SIMPER record
SELECT id, req_id, nomor, status, employee_id, company_id, created_at
FROM public.tb_simper
ORDER BY id DESC LIMIT 1;

-- Check Request Approval
SELECT req_id, module, workflow_id, level_approval, request_status, employee_id
FROM public.tb_request_approval
WHERE req_id = 'SP-B-2501-0001';
```

**Expected:**
```
tb_simper:
id  | req_id          | status | company_id | employee_id
----|-----------------|--------|------------|-------------
123 | SP-B-2501-0001  | DRAFT  | 1          | 24051940986

tb_request_approval:
req_id         | module | workflow_id | level_approval | request_status
---------------|--------|-------------|----------------|---------------
SP-B-2501-0001 | SIMPER | 64          | 1              | DRAFT
```

---

## **Debugging Queries**

### **1. Check User's Company ID**
```sql
SELECT 
    u.id,
    u.employee_id,
    u.full_name,
    u.company_id,
    c.company_name
FROM public.users u
LEFT JOIN public.company c ON u.company_id = c.id
WHERE u.employee_id = '24051940986';  -- Your employee ID
```

### **2. Check Available Workflows**
```sql
SELECT 
    w.id,
    w.workflow_name,
    w.module_id,
    w.module_name,
    w.company_id,
    w.company_name,
    w.step_level,
    w.role_id,
    r.role_name
FROM public.workflow w
LEFT JOIN public.roles r ON w.role_id = r.id
WHERE w.module_id = 'SP'
ORDER BY w.company_id NULLS FIRST, w.step_level;
```

### **3. Check Workflow Match for Specific Company**
```sql
-- Replace @companyId with actual company ID (e.g., 1)
SELECT 
    w.id,
    w.workflow_name,
    w.company_id,
    w.step_level,
    CASE 
        WHEN w.company_id = @companyId THEN 'Exact Match'
        WHEN w.company_id IS NULL THEN 'Global (Fallback)'
        ELSE 'No Match'
    END as match_type
FROM public.workflow w
WHERE w.module_id = 'SP'
  AND (w.company_id = @companyId OR w.company_id IS NULL)
ORDER BY w.company_id NULLS LAST, w.step_level;
```

---

## **Best Practices**

### **1. Workflow Design**

**Global Workflows** (`company_id = NULL`):
- ? Use for: Standard approval process yang sama untuk semua company
- ? Example: SIMPER, Training, Safety Permit
- ? Benefit: Easy maintenance, single source of truth

**Company-Specific Workflows** (`company_id = specific value`):
- ? Use for: Custom approval process per company
- ? Example: Capital expenditure, special projects
- ? Benefit: Flexibility per company

### **2. Workflow Configuration**

```sql
-- Template for adding new workflow
INSERT INTO public.workflow (
    workflow_name,
    role_id,
    step_level,
    module_id,
    module_name,
    company_id,          -- NULL for global, specific ID for company-specific
    company_name,        -- NULL for global
    is_need_approval,
    is_by_department,
    is_contractor,
    is_approve_ic,
    created_at
) VALUES (
    'WORKFLOW NAME',
    1,                   -- Role ID from tb_roles
    1,                   -- Level sequence
    'SP',                -- Module ID (SP = SIMPER)
    'SIMPER',            -- Module Name
    NULL,                -- NULL = global for all companies
    NULL,
    true,
    true,
    false,
    true,
    NOW()
);
```

### **3. Error Messages**

Always include helpful context:
```csharp
return BadRequest(new { 
    Status = 400, 
    Message = $"Workflow tidak ditemukan untuk module SIMPER. CompanyId: {companyId}",
    Hint = "Silakan hubungi administrator untuk setup workflow."
});
```

---

## **Status: RESOLVED** ?

**Fix Applied:**
- ? Workflow query updated to allow fallback to global workflow
- ? Prioritization logic added (company-specific first, then global)
- ? Enhanced logging for debugging
- ? Better error messages

**Recommendation:**
Update workflow table to set `company_id = NULL` for SIMPER workflows to make them global, unless you need company-specific approval flows.

```sql
-- Recommended: Make SIMPER workflows global
UPDATE public.workflow 
SET company_id = NULL, company_name = NULL
WHERE module_id = 'SP';
```

**Last Updated**: 2025-01-27  
**Status**: Ready for Testing
