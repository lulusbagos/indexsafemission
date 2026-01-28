# ? FINAL FIX: Workflow Dari Session - SIMPER

## ?? **SOLUSI FINAL**

Error **"Workflow tidak ditemukan"** diperbaiki dengan menggunakan **RoleId dari session user** untuk mencari workflow, **bukan** mencari berdasarkan module saja.

---

## ?? **ROOT CAUSE (FINAL)**

### **Masalah Sebelumnya:**

```csharp
// ? SALAH: Mencari workflow berdasarkan Module saja
var workflow = await _dbcontext.Workflows
    .Where(w => w.ModuleId == Module.SIMPER && w.CompanyId == null)
    .FirstOrDefaultAsync();
```

**Problem:**
- Workflow table punya **banyak** workflow untuk module SIMPER
- Setiap workflow untuk **role berbeda** (ADMIN DEPARTMENT, ADMIN HSE, etc.)
- Query tidak tahu **workflow mana** yang sesuai dengan user

---

## ? **SOLUSI FINAL**

### **Gunakan RoleId Dari Session:**

```csharp
// ? BENAR: Ambil workflow berdasarkan RoleId user
var activeRoleId = session.ActiveRoleId ?? session.Users.RoleId;

var workflow = await _dbcontext.Workflows
    .Where(w => w.RoleId == activeRoleId && w.ModuleId == Module.SIMPER)
    .OrderBy(w => w.Level)
    .FirstOrDefaultAsync();

// Fallback jika tidak ditemukan
if (workflow == null)
{
    workflow = await _dbcontext.Workflows
        .Where(w => w.ModuleId == Module.SIMPER && w.Level == 1)
        .OrderBy(w => w.Id)
        .FirstOrDefaultAsync();
}
```

**Keuntungan:**
- ? Setiap user dapat workflow sesuai **role mereka**
- ? ADMIN DEPARTMENT ? workflow Level 1 (ADMIN DEPARTMENT)
- ? ADMIN HSE ? workflow Level 2 (ADMIN HSE)
- ? Ada **fallback** jika role tidak punya workflow
- ? **Flexible** untuk multi-role system

---

## ?? **TESTING STEPS**

### **Step 1: Restart API** ?

```
Ctrl + Shift + F5
```

### **Step 2: Check Session RoleId**

Login dengan user dan check session:

**Browser Console (F12):**
```javascript
// After login, check:
console.log('Active Role:', app.activeRoleId);
console.log('Active Role Name:', app.activeRoleName);
```

**Expected:**
```
Active Role: 1
Active Role Name: ADMIN DEPARTMENT
```

### **Step 3: Verify Workflow for Role**

```sql
-- Check workflow untuk role user
SELECT id, workflow_name, module_id, role_id, level
FROM public.workflow
WHERE module_id = 'SP' AND role_id = 1;  -- Replace 1 with your role ID
```

**Expected result:**
```
id  | workflow_name    | module_id | role_id | level
----|------------------|-----------|---------|------
64  | ADMIN DEPARTMENT | SP        | 1       | 1
```

### **Step 4: Test Create SIMPER (WAITING)**

1. Navigate to `/Simper/PersonalData`
2. Fill form & save DRAFT first
3. Click **"Kirim Pengajuan"**
4. **Check Visual Studio Output:**

```
[SIMPER CREATE] Looking for workflow with RoleId: 1, Module: SP
[SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT (Level: 1, RoleId: 1)
? [SIMPER CREATE] RequestApproval saved
```

5. **Check Browser:**
```
? Alert: "Pengajuan Simper berhasil disimpan."
```

### **Step 5: Verify Database**

```sql
-- Check RequestApproval
SELECT id, req_id, workflow_id, level_approval, req_role_id, request_status
FROM public.tb_request_approval
WHERE module = 'SIMPER'
ORDER BY id DESC LIMIT 1;
```

**Expected:**
```
workflow_id = 64 (dari role 1)
level_approval = 1
req_role_id = 1 (role user)
request_status = WAITING
```

---

## ?? **UNDERSTANDING THE FIX**

### **Session Structure:**

```json
{
  "ActiveRoleId": 1,
  "ActiveRoleName": "ADMIN DEPARTMENT",
  "Users": {
    "EmployeeId": "24051940986",
    "RoleId": 1,
    "CompanyId": 1,
    "DepartmentId": 161
  }
}
```

### **Workflow Mapping:**

| User Role ID | Role Name         | Workflow ID | Level | Module |
|--------------|-------------------|-------------|-------|--------|
| 1            | ADMIN DEPARTMENT  | 64          | 1     | SP     |
| 2            | ADMIN HSE         | 65          | 2     | SP     |
| 3            | KADEPT HSE        | 66          | 3     | SP     |

### **Flow:**

```
1. User login ? ActiveRoleId = 1 (ADMIN DEPARTMENT)
2. Create SIMPER ? Query workflow WHERE role_id = 1 AND module_id = 'SP'
3. Found workflow_id = 64 (ADMIN DEPARTMENT - Level 1)
4. Save RequestApproval dengan workflow_id = 64
5. ? SUCCESS!
```

---

## ?? **TROUBLESHOOTING**

### **Scenario A: Workflow still not found**

**Check user's role:**
```sql
SELECT u.id, u.employee_id, u.full_name, u.role_id, r.role_name
FROM public.users u
JOIN public.role r ON u.role_id = r.id
WHERE u.employee_id = '24051940986';  -- Replace with your NIK
```

**Check if workflow exists for that role:**
```sql
SELECT * FROM public.workflow 
WHERE role_id = 1 AND module_id = 'SP';  -- Replace 1 with user's role_id
```

**If NO RESULT:**
- Workflow belum dibuat untuk role tersebut
- **Solution:** Insert workflow untuk role itu, ATAU fallback akan ke Level 1

### **Scenario B: User has multiple roles**

**Check UserRoles:**
```sql
SELECT ur.user_id, ur.role_id, r.role_name
FROM public.user_role ur
JOIN public.role r ON ur.role_id = r.id
WHERE ur.user_id = 123;  -- Replace with user ID
```

**Solution:**
- User harus **switch role** di UI
- Pastikan `session.ActiveRoleId` terisi dengan role yang benar

### **Scenario C: Fallback triggered**

**Log akan show:**
```
[SIMPER CREATE] No workflow found for RoleId 99, trying fallback...
[SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT (Level: 1, RoleId: 1)
```

**Meaning:**
- Role user (99) tidak punya workflow
- System pakai workflow Level 1 (default)
- ? Masih bisa jalan, tapi sebaiknya buat workflow untuk role itu

---

## ?? **FILES MODIFIED**

| File | Changes |
|------|---------|
| `ApiMyMine\Controllers\SimperController.cs` | Use `RoleId` from session to find workflow, with fallback |

---

## ?? **STATUS**

| Item | Status |
|------|--------|
| Root Cause | ? FINAL IDENTIFIED |
| Code Fix | ? APPLIED |
| Build | ? SUCCESS |
| **Restart** | ? **DO NOW** |
| Test | ? PENDING |

---

## ? **QUICK ACTION**

**DO THIS NOW:**

1. ? **Restart aplikasi:**
```
Ctrl + Shift + F5
```

2. ? **Check session role:**
```javascript
// Browser F12:
console.log(app.activeRoleId, app.activeRoleName);
```

3. ? **Verify workflow exists:**
```sql
SELECT * FROM workflow 
WHERE role_id = 1 AND module_id = 'SP';
```

4. ? **Test kirim pengajuan**

5. ? **Check VS Output:**
```
[SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT (Level: 1, RoleId: 1)
```

6. ? **Verify database:**
```sql
SELECT workflow_id, req_role_id 
FROM tb_request_approval 
WHERE module = 'SIMPER' 
ORDER BY id DESC LIMIT 1;
```

---

## ?? **COMPARISON**

### **? BEFORE (WRONG):**
```csharp
// Search by module only - tidak tahu workflow mana yang sesuai
var workflow = await _dbcontext.Workflows
    .Where(w => w.ModuleId == Module.SIMPER && w.CompanyId == null)
    .FirstOrDefaultAsync();
```

**Result:** ? Error "Workflow tidak ditemukan"

### **? AFTER (CORRECT):**
```csharp
// Search by RoleId + Module - tahu persis workflow user
var activeRoleId = session.ActiveRoleId ?? session.Users.RoleId;
var workflow = await _dbcontext.Workflows
    .Where(w => w.RoleId == activeRoleId && w.ModuleId == Module.SIMPER)
    .FirstOrDefaultAsync();
```

**Result:** ? Found workflow_id = 64 (ADMIN DEPARTMENT)

---

## ?? **KEY TAKEAWAY**

**Workflow harus dicari berdasarkan:**
1. ? **RoleId** (dari session user) - **PRIMARY**
2. ? **ModuleId** (SP untuk SIMPER) - **SECONDARY**
3. ? **Level** (untuk ordering) - **OPTIONAL**

**JANGAN mencari berdasarkan:**
- ? **CompanyId** saja
- ? **Module** saja
- ? Hardcoded workflow ID

---

**FIX COMPLETE ? - READY FOR FINAL TEST**

**SILAKAN RESTART & TEST SEKARANG!** ??
