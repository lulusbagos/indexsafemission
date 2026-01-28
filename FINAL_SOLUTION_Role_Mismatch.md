# ?? FINAL SOLUTION - User Role Mismatch

## ?? **CURRENT STATE (FROM YOUR DATABASE):**

### **Existing SIMPER Workflows:**

| ID | Workflow Name       | Role ID | Step Level | Module |
|----|---------------------|---------|------------|--------|
| 64 | ADMIN DEPARTMENT    | 1       | 1          | SIMPER |
| 65 | MANAGER DEPARTMENT  | 5       | 2          | SIMPER |
| 66 | ADMIN TRAINING      | 16      | 3          | SIMPER |

### **Problem:**

User login dengan **role_id yang TIDAK ADA** di workflow SIMPER!

Contoh:
- User role_id = **2** (ADMIN HSE)
- Workflow SIMPER hanya untuk role_id: **1, 5, 16**
- Result: ? **"Workflow tidak ditemukan"**

---

## ?? **STEP 1: IDENTIFY USER'S ROLE**

### **Run this SQL to check:**

```sql
-- Check user's role
SELECT 
    u.employee_id,
    u.full_name,
    u.role_id,
    r.role_name
FROM public.users u
JOIN public.role r ON u.role_id = r.id
WHERE u.employee_id = '24051940986';  -- Replace with your NIK
```

**Example output:**
```
employee_id  | full_name        | role_id | role_name
-------------|------------------|---------|----------------
24051940986  | Lulus Hermawan   | 2       | ADMIN HSE
```

**In this case:** User has `role_id = 2`, but workflow only has `1, 5, 16` ?

---

## ? **STEP 2: CHOOSE FIX OPTION**

### **Option A: Add Workflow for User's Role** ? (RECOMMENDED)

If user **SHOULD** be able to create SIMPER with their current role:

```sql
-- Add workflow for role_id = 2 (ADMIN HSE)
INSERT INTO public.workflow (
    workflow_name,
    role_id,
    step_level,
    module_id,
    module_name,
    workflow_type,
    is_need_approval,
    is_by_department,
    created_at
)
VALUES (
    'ADMIN HSE',       -- ?? Match with role name
    2,                 -- ?? User's role_id
    1,                 -- Level 1 (first approver)
    'SP',
    'SIMPER',
    'SEQUENCE',
    true,
    true,
    NOW()
);
```

**Verify:**
```sql
SELECT id, workflow_name, role_id, step_level
FROM workflow
WHERE module_name = 'SIMPER' AND role_id = 2;
```

---

### **Option B: Change User's Role**

If user **SHOULD NOT** use their current role for SIMPER:

```sql
-- Change user to ADMIN DEPARTMENT (role_id = 1)
UPDATE public.users
SET role_id = 1  -- ADMIN DEPARTMENT
WHERE employee_id = '24051940986';
```

**Use case:**
- User's role is wrong in database
- User should be ADMIN DEPARTMENT, not their current role

---

### **Option C: Add Secondary Role (UserRole table)**

If user has **MULTIPLE roles**:

```sql
-- Add ADMIN DEPARTMENT role for this user
INSERT INTO public.user_role (user_id, role_id)
SELECT u.id, 1  -- role_id = 1 (ADMIN DEPARTMENT)
FROM public.users u
WHERE u.employee_id = '24051940986'
  AND NOT EXISTS (
      SELECT 1 FROM public.user_role ur 
      WHERE ur.user_id = u.id AND ur.role_id = 1
  );
```

**Then user can switch role in UI to use SIMPER**

---

## ?? **STEP 3: VERIFY FIX**

### **After applying fix:**

```sql
-- Verify workflow exists for user's role
SELECT 
    u.employee_id,
    u.role_id as user_role_id,
    r.role_name as user_role_name,
    w.id as workflow_id,
    w.workflow_name,
    w.step_level
FROM public.users u
JOIN public.role r ON u.role_id = r.id
LEFT JOIN public.workflow w ON w.role_id = u.role_id AND w.module_name = 'SIMPER'
WHERE u.employee_id = '24051940986';
```

**Expected result:**
```
workflow_id should NOT be NULL!

Example:
workflow_id = 67 (new workflow for user's role)
OR
workflow_id = 64 (if user role changed to 1)
```

---

## ?? **STEP 4: RESTART & TEST**

### **1. Restart Application:**
```
Ctrl + Shift + F5
```

### **2. Test SIMPER Submission:**

1. Navigate to `/Simper/PersonalData`
2. Fill form and save DRAFT
3. Click **"Kirim Pengajuan"**

### **3. Check Visual Studio Output:**

**Before Fix (ERROR):**
```
[SIMPER CREATE] Looking for workflow with RoleId: 2, Module: SP
? [SIMPER CREATE] No workflow found for RoleId 2, trying fallback...
? [SIMPER CREATE] No workflow found for module SIMPER
```

**After Fix (SUCCESS):**
```
[SIMPER CREATE] Looking for workflow with RoleId: 2, Module: SP
? [SIMPER CREATE] Using workflow: 67 - ADMIN HSE (Level: 1, RoleId: 2)
? [SIMPER CREATE] RequestApproval saved
```

### **4. Check Browser:**
```
? Alert: "Pengajuan Simper berhasil disimpan."
```

---

## ?? **COMPARISON TABLE**

### **Current Workflows:**

| Workflow ID | Workflow Name      | Role ID | Role Name (Assumed)    | Level |
|-------------|--------------------|---------|------------------------|-------|
| 64          | ADMIN DEPARTMENT   | 1       | ADMIN DEPARTMENT       | 1     |
| 65          | MANAGER DEPARTMENT | 5       | MANAGER DEPARTMENT     | 2     |
| 66          | ADMIN TRAINING     | 16      | ADMIN TRAINING         | 3     |

### **If User has role_id = 2 (ADMIN HSE):**

**BEFORE FIX:**
```
? No workflow for role_id = 2
? Error: "Workflow tidak ditemukan dengan Role ID 2"
```

**AFTER FIX (Option A):**
```
? Added workflow ID 67 for role_id = 2
? User can create SIMPER
```

---

## ?? **DIAGNOSTIC CHECKLIST**

Run these queries to understand the issue:

### **1. Check user's current role:**
```sql
SELECT employee_id, role_id, full_name
FROM users
WHERE employee_id = 'YOUR_NIK';
```

### **2. Check available SIMPER workflows:**
```sql
SELECT id, workflow_name, role_id, step_level
FROM workflow
WHERE module_name = 'SIMPER'
ORDER BY step_level;
```

### **3. Check if match exists:**
```sql
SELECT 
    u.role_id as user_role,
    w.id as workflow_id,
    w.workflow_name
FROM users u
LEFT JOIN workflow w ON w.role_id = u.role_id AND w.module_name = 'SIMPER'
WHERE u.employee_id = 'YOUR_NIK';
```

**If `workflow_id` is NULL:** ? No workflow for user's role!

---

## ?? **RECOMMENDED FIX FLOW**

### **For Most Cases (Option A):**

```sql
-- Step 1: Identify user's role
SELECT role_id, role_name 
FROM users u
JOIN role r ON u.role_id = r.id
WHERE employee_id = 'YOUR_NIK';

-- Result: role_id = 2 (ADMIN HSE)

-- Step 2: Add workflow for that role
INSERT INTO workflow (
    workflow_name, role_id, step_level, module_id, module_name,
    workflow_type, is_need_approval, is_by_department, created_at
)
VALUES (
    'ADMIN HSE', 2, 1, 'SP', 'SIMPER', 'SEQUENCE', true, true, NOW()
);

-- Step 3: Verify
SELECT * FROM workflow WHERE role_id = 2 AND module_name = 'SIMPER';
-- Should return new workflow

-- Step 4: Restart app and test
```

---

## ?? **SUMMARY**

### **Root Cause:**
- User's `role_id` ? Any workflow's `role_id` for SIMPER
- Code looks for workflow WHERE `role_id = user's role_id`
- No match found ? Error

### **Solution:**
- **Add workflow** for user's role_id (Option A) ?
- **OR change** user's role_id (Option B)
- **OR add** secondary role (Option C)

### **After Fix:**
- Workflow found for user's role ?
- SIMPER submission works ?

---

## ?? **FILES TO USE:**

1. **`DIAGNOSTIC_User_Role_vs_Workflow.sql`** - Run this to diagnose
2. **This document** - Choose fix option
3. Then restart & test

---

## ? **DO THIS NOW:**

```sql
-- 1. CHECK USER'S ROLE:
SELECT employee_id, role_id, full_name 
FROM users 
WHERE employee_id = '24051940986';

-- 2. IF role_id NOT IN (1, 5, 16):
--    ADD WORKFLOW FOR THAT ROLE:

INSERT INTO workflow (
    workflow_name, role_id, step_level, module_id, module_name,
    workflow_type, is_need_approval, is_by_department, created_at
)
VALUES (
    'ROLE_NAME_HERE',  -- ?? Replace with actual role name
    YOUR_ROLE_ID_HERE, -- ?? Replace with user's role_id
    1, 'SP', 'SIMPER', 'SEQUENCE', true, true, NOW()
);

-- 3. VERIFY:
SELECT * FROM workflow WHERE role_id = YOUR_ROLE_ID_HERE AND module_name = 'SIMPER';

-- 4. RESTART APP (Ctrl+Shift+F5)

-- 5. TEST SIMPER SUBMISSION
```

---

**USER ROLE ? WORKFLOW ROLE! FIX DATABASE FIRST!** ??
