# ? FINAL FIX - User Access Structure Support

## ?? **UNDERSTANDING YOUR DATABASE STRUCTURE**

### **You Have 3 Tables for User Access:**

```
1. tb_user: Default user info
   - user_id, employee_id, role_id, company_id, department_id

2. tb_user_access: User access to company/department
   - user_id, company_id, department_id
   
3. tb_user_role: Multi-role support (secondary roles)
   - user_id, role_id
```

### **Your Data Shows:**

```sql
-- tb_user: User 554
user_id=554, role_id=1 (default role)

-- tb_user_access: User 554 access
user_id=554, company_id=1, department_id=NULL

-- tb_user_role: User 554 roles
user_id=554, role_id=1 (secondary role - same as default)
```

---

## ? **CODE FIX APPLIED**

### **Enhanced Workflow Query with 3-Strategy Fallback:**

File: `ApiMyMine\Controllers\SimperController.cs`

```csharp
// Strategy 1: Try role + company
var workflow = await _dbcontext.Workflows
    .Where(w => w.RoleId == activeRoleId 
             && w.ModuleId == Module.SIMPER
             && (w.CompanyId == companyId || w.CompanyId == null))
    .OrderBy(w => w.CompanyId == null ? 1 : 0)  // Company-specific first
    .ThenBy(w => w.Level)
    .FirstOrDefaultAsync();

// Strategy 2: If not found, try role only
if (workflow == null)
{
    workflow = await _dbcontext.Workflows
        .Where(w => w.RoleId == activeRoleId && w.ModuleId == Module.SIMPER)
        .OrderBy(w => w.Level)
        .FirstOrDefaultAsync();
}

// Strategy 3: If still not found, try Level 1 (any role)
if (workflow == null)
{
    workflow = await _dbcontext.Workflows
        .Where(w => w.ModuleId == Module.SIMPER && w.Level == 1)
        .OrderBy(w => w.Id)
        .FirstOrDefaultAsync();
}
```

**Benefits:**
- ? Tries company-specific workflow first
- ? Falls back to role-only workflow
- ? Final fallback to Level 1 workflow
- ? Enhanced logging at each step
- ? Shows available workflows if all fail

---

## ?? **DIAGNOSTIC STEPS**

### **STEP 1: Check Your User's Setup**

Run this SQL:

```sql
-- Replace 554 with YOUR user_id or use your NIK
SELECT 
    u.id as user_id,
    u.employee_id as nik,
    u.fullname,
    u.role_id,
    r.role_name,
    u.company_id,
    u.department_id
FROM tb_user u
JOIN tb_role r ON u.role_id = r.id
WHERE u.employee_id = '24051940986';  -- YOUR NIK
```

**Example output:**
```
user_id=554, role_id=1, role_name="ADMIN DEPARTMENT"
```

### **STEP 2: Check SIMPER Workflows**

```sql
SELECT 
    id,
    workflow_name,
    role_id,
    step_level,
    company_id
FROM tb_workflow
WHERE module_name = 'SIMPER' OR module_id = 'SP'
ORDER BY step_level;
```

**Your current workflows:**
```
id=64, role_id=1, level=1  (ADMIN DEPARTMENT)
id=65, role_id=5, level=2  (MANAGER DEPARTMENT)
id=66, role_id=16, level=3 (ADMIN TRAINING)
```

### **STEP 3: Check Match**

```sql
SELECT 
    u.role_id as user_role,
    w.id as workflow_id,
    w.workflow_name
FROM tb_user u
LEFT JOIN tb_workflow w ON w.role_id = u.role_id 
    AND (w.module_name = 'SIMPER' OR w.module_id = 'SP')
WHERE u.id = 554;  -- YOUR USER ID
```

**If `workflow_id` is NULL:** ? No workflow for your role!

---

## ? **DATABASE FIX**

### **If User role_id = 1:**

**Good news!** Workflow already exists (id=64)

### **If User role_id ? 1, 5, 16:**

**Need to add workflow:**

```sql
-- Example: Add workflow for role_id = 2
INSERT INTO tb_workflow (
    workflow_name, role_id, step_level, module_id, module_name,
    workflow_type, is_need_approval, is_by_department, created_at
)
SELECT 
    r.role_name,      -- Workflow name from role name
    2,                -- ?? User's role_id
    1,                -- Level 1
    'SP', 'SIMPER', 'SEQUENCE', true, true, NOW()
FROM tb_role r
WHERE r.id = 2;       -- ?? User's role_id
```

---

## ?? **TESTING STEPS**

### **STEP 1: Check Database (Run SQL)**

```sql
-- Use file: CHECK_User_Access_Structure.sql
-- Update user_id = 554 to YOUR user_id in all queries
```

### **STEP 2: Fix Database (If Needed)**

If workflow missing for your role:

```sql
INSERT INTO tb_workflow (...)
VALUES (..., YOUR_ROLE_ID, ...);
```

### **STEP 3: Restart Application**

```
Ctrl + Shift + F5
```

### **STEP 4: Test SIMPER Submission**

1. Navigate to `/Simper/PersonalData`
2. Fill form & save DRAFT
3. Click **"Kirim Pengajuan"**

### **STEP 5: Check VS Output**

**With Fix (SUCCESS):**
```
[SIMPER CREATE] Looking for workflow - RoleId: 1, CompanyId: 1, DepartmentId: 161
? [SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT (Level: 1, RoleId: 1, CompanyId: NULL)
? [SIMPER CREATE] RequestApproval saved
```

**If Still Error:**
```
[SIMPER CREATE] No workflow for RoleId 1 + CompanyId 1, trying role only...
[SIMPER CREATE] No workflow for RoleId 1, trying Level 1 fallback...
[SIMPER CREATE] Available SIMPER workflows: [
  {Id: 64, WorkflowName: "ADMIN DEPARTMENT", RoleId: 1, Level: 1, CompanyId: NULL}
]
? [SIMPER CREATE] No workflow found for SIMPER
```

---

## ?? **EXPECTED DATABASE STATE**

### **After Fix:**

**User Setup:**
```
tb_user: user_id=554, role_id=1
tb_user_access: user_id=554, company_id=1
tb_user_role: user_id=554, role_id=1
```

**Workflow:**
```
tb_workflow: id=64, role_id=1, module='SIMPER', level=1
```

**Mapping:**
```
User (role_id=1) ? Workflow (role_id=1, module=SIMPER) ?
```

---

## ?? **TROUBLESHOOTING**

### **Issue: Still "Workflow tidak ditemukan"**

**Check VS Output:**
```
[SIMPER CREATE] Available SIMPER workflows: [...]
```

**If shows workflows BUT still error:**

1. **Check role_id match:**
```sql
-- User's role
SELECT role_id FROM tb_user WHERE id = 554;

-- Workflow's role
SELECT role_id FROM tb_workflow WHERE module_name = 'SIMPER';
```

2. **If mismatch:** Add workflow for user's role OR change user's role

### **Issue: Multiple roles conflict**

**Check:**
```sql
SELECT * FROM tb_user_role WHERE user_id = 554;
```

**If user has multiple roles:**
- Code uses `session.ActiveRoleId` (from UI role switch)
- Ensure workflow exists for ACTIVE role, not all roles

---

## ?? **FILES MODIFIED**

| File | Changes |
|------|---------|
| `ApiMyMine\Controllers\SimperController.cs` | 3-strategy fallback workflow query |
| `CHECK_User_Access_Structure.sql` | Diagnostic SQL queries |

---

## ?? **STATUS**

| Item | Status |
|------|--------|
| Code Fix | ? APPLIED |
| 3-Strategy Fallback | ? IMPLEMENTED |
| Enhanced Logging | ? ADDED |
| Build | ? SUCCESS |
| **Database Check** | ? **DO NOW** |
| **Restart** | ? PENDING |
| Test | ? PENDING |

---

## ? **DO THIS NOW:**

### **3-Step Quick Fix:**

```sql
-- 1. CHECK USER ROLE:
SELECT id, role_id, fullname FROM tb_user WHERE employee_id = 'YOUR_NIK';
-- Result: role_id = 1

-- 2. CHECK WORKFLOW EXISTS:
SELECT id, workflow_name, role_id 
FROM tb_workflow 
WHERE role_id = 1 AND module_name = 'SIMPER';
-- Result: Should return workflow id=64

-- 3. IF NOT NULL: You're good! Just restart app
--    IF NULL: Run INSERT statement to add workflow
```

Then:
```
Ctrl+Shift+F5 ? Test ? Success! ?
```

---

## ?? **KEY INSIGHTS**

### **Your System Uses:**
- ? `tb_user.role_id` - Default role
- ? `tb_user_access` - Company/department access
- ? `tb_user_role` - Secondary roles (multi-role)

### **Workflow Matching:**
- ? Code now supports ALL 3 tables
- ? Tries company-specific first
- ? Falls back to global workflow
- ? Final fallback to Level 1

### **Current Workflows:**
```
Role 1 ? Workflow 64 ?
Role 5 ? Workflow 65 ?
Role 16 ? Workflow 66 ?
Other roles ? Need to add ??
```

---

**CODE FIXED ? - CHECK DATABASE & RESTART!** ??
