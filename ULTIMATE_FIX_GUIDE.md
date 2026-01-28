# ?? ULTIMATE FIX - Workflow Not Found

## ? **DO THIS NOW (3 STEPS):**

### **STEP 1: Fix Database (CRITICAL!)**

Open **pgAdmin** atau **psql** dan jalankan:

```sql
-- Check if workflow exists
SELECT id, workflow_name, role_id, step_level, module_id, module_name
FROM tb_workflow
WHERE role_id = 1 AND module_id = 'SP';
```

**If NO RESULT (empty):**

```sql
-- Add workflow for Role 1
INSERT INTO tb_workflow (
    workflow_name, role_id, step_level, module_id, module_name,
    workflow_type, is_need_approval, is_by_department, created_at
)
VALUES (
    'ADMIN DEPARTMENT', 1, 1, 'SP', 'SIMPER', 
    'SEQUENCE', true, true, NOW()
);
```

**Verify:**
```sql
SELECT id, workflow_name, role_id, module_id 
FROM tb_workflow 
WHERE role_id = 1 AND module_id = 'SP';
```

**Must return:** 1 row with `workflow_name = 'ADMIN DEPARTMENT'`

---

### **STEP 2: Restart Application**

```
Ctrl + Shift + F5
```

---

### **STEP 3: Test & Check Logs**

1. Navigate to `/Simper/PersonalData`
2. Fill form & save DRAFT
3. Click **"Kirim Pengajuan"**
4. **CHECK VISUAL STUDIO OUTPUT:**

**Look for these logs:**

```
[SIMPER CREATE] ========================================
[SIMPER CREATE] WORKFLOW SEARCH START
[SIMPER CREATE] RoleId: 1, CompanyId: 1, DepartmentId: 161
[SIMPER CREATE] Available SIMPER workflows in database: [...]
? [SIMPER CREATE] ? Workflow found successfully!
? [SIMPER CREATE] Workflow ID: 64
? [SIMPER CREATE] Workflow Name: ADMIN DEPARTMENT
? [SIMPER CREATE] Role ID: 1
? [SIMPER CREATE] Level: 1
[SIMPER CREATE] ========================================
```

**If still error, logs will show:**
```
? [SIMPER CREATE] WORKFLOW NOT FOUND - CRITICAL ERROR
? [SIMPER CREATE] User RoleId: 1
? [SIMPER CREATE] Available workflows: [...]
```

**Copy this log and send to me!**

---

## ?? **DIAGNOSTIC QUERIES**

### **Check User's Role:**

```sql
SELECT id, employee_id, fullname, role_id 
FROM tb_user 
WHERE employee_id = '24051940986';  -- Your NIK
```

### **Check All SIMPER Workflows:**

```sql
SELECT id, workflow_name, role_id, step_level, module_id, module_name
FROM tb_workflow
WHERE module_id = 'SP' OR module_name LIKE '%SIMPER%'
ORDER BY step_level;
```

### **Check Match:**

```sql
SELECT 
    u.role_id as user_role,
    w.id as workflow_id,
    w.workflow_name
FROM tb_user u
LEFT JOIN tb_workflow w ON w.role_id = u.role_id AND w.module_id = 'SP'
WHERE u.employee_id = '24051940986';  -- Your NIK
```

**If `workflow_id` is NULL:** ? No workflow for your role!

---

## ?? **WHAT THE ENHANCED CODE DOES:**

### **New Features:**

1. **Extensive Logging:**
   - Shows ALL available SIMPER workflows
   - Shows exact search criteria
   - Shows which workflow was found (or why not found)

2. **Fallback Strategy:**
   - First: Try user's role + SIMPER
   - Second: Try any SIMPER workflow at Level 1
   - Third: Show detailed error with all available workflows

3. **Better Error Message:**
   ```
   "Workflow tidak ditemukan untuk module SIMPER dengan Role ID 1. 
    Database memiliki 3 workflow SIMPER. 
    Silakan hubungi administrator untuk setup workflow untuk role Anda."
   ```

---

## ?? **EXPECTED RESULTS:**

### **After Database Fix:**

**Database:**
```
tb_workflow: id=64, role_id=1, module_id='SP', module_name='SIMPER'
```

**Visual Studio Output:**
```
? [SIMPER CREATE] ? Workflow found successfully!
? [SIMPER CREATE] Workflow ID: 64
```

**Browser:**
```
? Alert: "Pengajuan Simper berhasil disimpan."
```

**Database:**
```sql
SELECT * FROM tb_request_approval 
WHERE module = 'SIMPER' 
ORDER BY id DESC LIMIT 1;

-- Should show:
-- workflow_id = 64
-- req_role_id = 1
-- request_status = WAITING
```

---

## ?? **TROUBLESHOOTING:**

### **Issue: SQL INSERT fails**

**Error:** `duplicate key violation`

**Solution:** Workflow already exists, just UPDATE it:

```sql
UPDATE tb_workflow
SET module_id = 'SP', module_name = 'SIMPER'
WHERE role_id = 1 AND id = 64;
```

### **Issue: VS Output shows "No workflow found"**

**Check the log line:**
```
[SIMPER CREATE] Available workflows: [...]
```

**If shows workflows:**
- Check if any workflow has `role_id = 1`
- If NO: Run INSERT statement
- If YES: Check `module_id = 'SP'`

**If empty array `[]`:**
- No SIMPER workflows at all in database!
- Run INSERT statement for multiple roles:

```sql
INSERT INTO tb_workflow (workflow_name, role_id, step_level, module_id, module_name, workflow_type, is_need_approval, is_by_department, created_at)
VALUES 
    ('ADMIN DEPARTMENT', 1, 1, 'SP', 'SIMPER', 'SEQUENCE', true, true, NOW()),
    ('MANAGER DEPARTMENT', 5, 2, 'SP', 'SIMPER', 'SEQUENCE', true, true, NOW()),
    ('ADMIN TRAINING', 16, 3, 'SP', 'SIMPER', 'SEQUENCE', true, true, NOW());
```

---

## ?? **FILES MODIFIED:**

| File | Changes |
|------|---------|
| `ApiMyMine\Controllers\SimperController.cs` | Enhanced workflow query with extensive logging |
| `ULTIMATE_FIX_Workflow.sql` | Diagnostic & fix SQL queries |

---

## ? **FINAL CHECKLIST:**

- [ ] **Step 1:** Run SQL to check workflow exists
- [ ] **Step 2:** If missing, run INSERT statement
- [ ] **Step 3:** Verify with SELECT query
- [ ] **Step 4:** Restart app (Ctrl+Shift+F5)
- [ ] **Step 5:** Test SIMPER submission
- [ ] **Step 6:** Check VS Output logs
- [ ] **Step 7:** Verify success OR copy error logs
- [ ] **Step 8:** If still error, send VS Output logs

---

## ?? **KEY POINTS:**

### **Why Error Happens:**
- Database missing workflow for user's role + SIMPER module
- Code looks for: `role_id = 1` AND `module_id = 'SP'`
- If not found: Error

### **How to Fix:**
1. Add workflow to database ?
2. Restart app ?
3. Enhanced logging will show what's happening ?

### **How to Verify:**
- VS Output shows "? Workflow found successfully!" ?
- Browser shows success alert ?
- Database shows new RequestApproval record ?

---

**DATABASE FIX IS REQUIRED! DO IT NOW!** ?

**THEN: Restart ? Test ? Check Logs ? Report!** ??
