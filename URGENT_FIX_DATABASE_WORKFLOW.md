# ?? URGENT FIX - Workflow Missing in Database

## ?? **CURRENT ERROR:**

```json
{
  "status": 400,
  "message": "Workflow tidak ditemukan untuk module SIMPER dengan Role ID 1. Silakan hubungi administrator."
}
```

---

## ?? **ROOT CAUSE:**

Code sudah benar (mencari workflow berdasarkan RoleId), **TAPI**:

? **Database tidak punya workflow untuk Role ID 1 + Module SIMPER**

---

## ? **SOLUTION:**

### **Option 1: PowerShell Script (RECOMMENDED)** ?

**Run this script to automatically check and fix:**

1. Open PowerShell
2. Navigate to project directory:
```powershell
cd "D:\4. PROJECT\2. Web\indexsafe-2.0-new\"
```

3. Run fix script:
```powershell
.\Fix_SIMPER_Workflow.ps1
```

**Script will:**
- ? Check existing workflows
- ? Insert missing workflows (Role 1, 2, 3)
- ? Verify after fix

---

### **Option 2: Manual SQL (ALTERNATIVE)**

Open pgAdmin or any PostgreSQL client and run:

```sql
-- 1. CHECK: Existing workflows
SELECT id, workflow_name, module_id, role_id, level
FROM public.workflow
WHERE module_id = 'SP'
ORDER BY level;
```

**Expected result:** Should show workflows with `role_id = 1, 2, 3`

**If EMPTY or Missing Role 1:**

```sql
-- 2. FIX: Insert missing workflows
INSERT INTO public.workflow (
    workflow_name, module_id, module_name, role_id, company_id, 
    level, is_by_department, is_approve_ic, created_at
)
VALUES 
    ('ADMIN DEPARTMENT', 'SP', 'SIMPER', 1, NULL, 1, false, false, NOW()),
    ('ADMIN HSE', 'SP', 'SIMPER', 2, NULL, 2, false, false, NOW()),
    ('KADEPT HSE', 'SP', 'SIMPER', 3, NULL, 3, false, false, NOW());
```

```sql
-- 3. VERIFY: Check again
SELECT 
    w.id,
    w.workflow_name,
    w.module_id,
    w.role_id,
    r.role_name,
    w.level
FROM public.workflow w
LEFT JOIN public.role r ON w.role_id = r.id
WHERE w.module_id = 'SP'
ORDER BY w.level;
```

**Expected result:**
```
id  | workflow_name    | module_id | role_id | role_name        | level
----|------------------|-----------|---------|------------------|------
64  | ADMIN DEPARTMENT | SP        | 1       | ADMIN DEPARTMENT | 1
65  | ADMIN HSE        | SP        | 2       | ADMIN HSE        | 2
66  | KADEPT HSE       | SP        | 3       | KADEPT HSE       | 3
```

---

### **Option 3: Update Existing Workflow**

If workflow exists but `role_id = NULL`:

```sql
-- Check for NULL role_id
SELECT id, workflow_name, module_id, role_id, level
FROM public.workflow
WHERE module_id = 'SP' AND role_id IS NULL;
```

**If found:**

```sql
-- Update to set role_id
UPDATE public.workflow
SET role_id = 1  -- ADMIN DEPARTMENT
WHERE module_id = 'SP' AND level = 1 AND role_id IS NULL;

UPDATE public.workflow
SET role_id = 2  -- ADMIN HSE
WHERE module_id = 'SP' AND level = 2 AND role_id IS NULL;

UPDATE public.workflow
SET role_id = 3  -- KADEPT HSE
WHERE module_id = 'SP' AND level = 3 AND role_id IS NULL;
```

---

## ?? **TESTING STEPS**

### **Step 1: Fix Database** ?

Run **ONE** of the options above (PowerShell recommended)

### **Step 2: Verify Database** ?

```sql
SELECT id, workflow_name, role_id, level
FROM workflow
WHERE module_id = 'SP' AND role_id = 1;
```

**Must return:**
```
id=64, workflow_name='ADMIN DEPARTMENT', role_id=1, level=1
```

### **Step 3: Restart Application** ?

```
Ctrl + Shift + F5
```

### **Step 4: Test SIMPER Submission** ?

1. Navigate to `/Simper/PersonalData`
2. Fill form and save DRAFT
3. Click **"Kirim Pengajuan"**
4. **Check Visual Studio Output:**

```
[SIMPER CREATE] Looking for workflow with RoleId: 1, Module: SP
? [SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT (Level: 1, RoleId: 1)
? [SIMPER CREATE] RequestApproval saved
```

5. **Check Browser:**
```
? "Pengajuan Simper berhasil disimpan."
```

---

## ?? **DIAGNOSTIC QUERIES**

### **Check User's Role:**

```sql
SELECT 
    u.employee_id,
    u.full_name,
    u.role_id,
    r.role_name
FROM users u
JOIN role r ON u.role_id = r.id
WHERE u.employee_id = '24051940986';  -- Replace with your NIK
```

### **Check Workflow for User's Role:**

```sql
SELECT 
    w.id,
    w.workflow_name,
    w.module_id,
    w.role_id,
    w.level
FROM workflow w
WHERE w.role_id = 1  -- Replace with user's role_id
  AND w.module_id = 'SP';
```

### **Check All SIMPER Workflows:**

```sql
SELECT 
    w.id,
    w.workflow_name,
    w.module_id,
    w.role_id,
    r.role_name,
    w.level,
    w.company_id
FROM workflow w
LEFT JOIN role r ON w.role_id = r.id
WHERE w.module_id = 'SP'
ORDER BY w.level;
```

---

## ?? **EXPECTED DATABASE STATE**

### **After Fix:**

**Table: `workflow`**

| id | workflow_name    | module_id | role_id | role_name        | level | company_id |
|----|------------------|-----------|---------|------------------|-------|------------|
| 64 | ADMIN DEPARTMENT | SP        | 1       | ADMIN DEPARTMENT | 1     | NULL       |
| 65 | ADMIN HSE        | SP        | 2       | ADMIN HSE        | 2     | NULL       |
| 66 | KADEPT HSE       | SP        | 3       | KADEPT HSE       | 3     | NULL       |

? **Key Points:**
- `module_id = 'SP'` (SIMPER)
- `role_id` must NOT be NULL
- `company_id = NULL` (global workflow)
- Each level has different role

---

## ?? **TROUBLESHOOTING**

### **Issue: PowerShell script fails**

**Error:** `psql: command not found`

**Solution:**
1. Install PostgreSQL client tools
2. OR use pgAdmin to run SQL manually

### **Issue: Workflow insert fails**

**Error:** `duplicate key value violates unique constraint`

**Solution:**
Workflow already exists. Check with:
```sql
SELECT * FROM workflow WHERE module_id = 'SP';
```

Then update `role_id` instead of insert.

### **Issue: Role ID doesn't match**

**Check user's actual role:**
```sql
SELECT role_id FROM users WHERE employee_id = 'YOUR_NIK';
```

**Then insert workflow for that role:**
```sql
INSERT INTO workflow (...)
VALUES (..., YOUR_ROLE_ID, ...);
```

---

## ?? **FILES CREATED**

| File | Purpose |
|------|---------|
| `Fix_SIMPER_Workflow.ps1` | PowerShell script to auto-fix |
| `Check_SIMPER_Workflow.sql` | SQL queries for manual fix |

---

## ? **QUICK ACTION CHECKLIST**

- [ ] **Step 1:** Run `Fix_SIMPER_Workflow.ps1` OR execute SQL manually
- [ ] **Step 2:** Verify workflow exists with `role_id = 1`
- [ ] **Step 3:** Restart application (Ctrl+Shift+F5)
- [ ] **Step 4:** Test SIMPER submission
- [ ] **Step 5:** Check VS Output for success log
- [ ] **Step 6:** Verify database `tb_request_approval` created

---

## ?? **SUCCESS INDICATORS**

### **Database:**
```sql
SELECT COUNT(*) FROM workflow 
WHERE module_id = 'SP' AND role_id IS NOT NULL;
```
**Result:** Should be >= 3

### **Application Log:**
```
[SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT (Level: 1, RoleId: 1)
```

### **Browser:**
```
? Alert: "Pengajuan Simper berhasil disimpan."
```

### **Database:**
```sql
SELECT * FROM tb_request_approval 
WHERE module = 'SIMPER' 
ORDER BY id DESC LIMIT 1;
```
**Result:** `workflow_id = 64, req_role_id = 1, request_status = WAITING`

---

## ?? **DO THIS NOW:**

### **FASTEST FIX (3 steps):**

1. **Run PowerShell:**
```powershell
cd "D:\4. PROJECT\2. Web\indexsafe-2.0-new\"
.\Fix_SIMPER_Workflow.ps1
```

2. **Restart App:**
```
Ctrl + Shift + F5
```

3. **Test:**
- Kirim Pengajuan SIMPER
- Check success ?

---

**DATABASE FIX REQUIRED! DO THIS FIRST BEFORE TESTING!** ??
