# ? FIX APPLIED: EmployeeId Empty Issue

## ?? ROOT CAUSE IDENTIFIED

Error `"Workflow tidak ditemukan"` terjadi karena **`EmployeeId` kosong** di `formData`:

```javascript
// BEFORE (WRONG):
EmployeeId: $('#employee_id').val(),  // Returns empty string ""
```

Ini menyebabkan session validation gagal di API, sehingga `companyId` dan `createdBy` jadi undefined/null, yang membuat workflow query gagal.

---

## ? FIXES APPLIED

### **Fix 1: insertData() Function**
File: `MyMine\Views\Simper\PersonalData.cshtml`

```javascript
// AFTER (FIXED):
const employeeId = $('#nik').val() || @ViewData["NIK"] || "";

var formData = {
    EmployeeId: employeeId,  // Now uses actual NIK
    // ...rest of data
};
```

### **Fix 2: selectEmployee() Function**
```javascript
function selectEmployee(employee) {
    const nik = employee.nik || employee.NIK;
    
    $('#nik').val(nik);
    $('#employee_id').val(nik);  // ? ADDED: Set hidden field
    // ...rest of code
}
```

### **Fix 3: getId() Function**
```javascript
function getId() {
    var employeeId = data.employeeId || data.nik || "";
    $('#employee_id').val(employeeId);  // ? ADDED: Set from permit data
    console.log('[getId] Setting employee_id:', employeeId);
    // ...rest of code
}
```

---

## ?? TESTING STEPS

### **Step 1: Restart Application**

```
Visual Studio:
Ctrl + Shift + F5 (Hard Restart)

OR

1. Stop (Shift+F5)
2. Rebuild (Ctrl+Shift+B)
3. Start (F5)
```

### **Step 2: Test Create SIMPER**

1. Navigate to `/Simper/PersonalData`
2. Search employee by NIK/Name
3. Select employee from dropdown
4. **Open Browser Console (F12)**
5. Check console logs:

```javascript
// Should see these logs:
[selectEmployee] Employee selected: {...}
[selectEmployee] Setting company_id: 1
[insertData] Collected data: {
    employeeId: "24051940986",  // ? Should NOT be empty!
    permitId: 7359,
    companyId: 1,
    nik: "24051940986"
}
[insertData] FormData to be sent: {
    EmployeeId: "24051940986",  // ? Key field!
    ...
}
```

6. Fill form:
   - Jenis Pengajuan: Baru
   - Unit Operasional: Light Vehicle
   - Level: Full Access
   - Jam Min: 12
   - Jam Actual: 12

7. Click "Simpan Draft"

### **Step 3: Expected Success**

**Browser Alert:**
```
? Sukses
Pengajuan Simper berhasil disimpan.
```

**API Response (F12 Network tab):**
```json
{
  "success": true,
  "message": "Data berhasil disimpan",
  "data": {
    "status": "DRAFT",
    "id": "123",
    "reqId": "SPB25010001"
  }
}
```

**Visual Studio Output:**
```
[SIMPER CREATE] Request received...
[SIMPER CREATE] Session data - CompanyId: 1, DepartmentId: 161, CreatedBy: 24051940986
[SIMPER CREATE] Generated ReqId: SPB25010001
[SIMPER CREATE] Simper saved with ID: 123
[SIMPER CREATE] Using workflow: 64 - ADMIN DEPARTMENT for CompanyId: NULL
[SIMPER CREATE] SimperUnit records saved: 1
[SIMPER CREATE] RequestApproval saved
```

---

## ?? VERIFICATION

### **Check Browser Console:**
```javascript
// Before clicking "Simpan Draft", check:
console.log($('#nik').val());           // Should show: "24051940986"
console.log($('#employee_id').val());    // Should show: "24051940986"
console.log($('#company_id').val());     // Should show: "1"
console.log($('#permit_id').val());      // Should show: "7359"
```

### **Check Database:**
```sql
-- Check SIMPER record
SELECT id, req_id, employee_id, company_id, status
FROM public.tb_simper
ORDER BY id DESC LIMIT 1;

-- Check Request Approval
SELECT req_id, module, employee_id, workflow_id, request_status
FROM public.tb_request_approval
WHERE module = 'SIMPER'
ORDER BY id DESC LIMIT 1;
```

**Expected:**
```
tb_simper:
id=123, req_id='SPB25010001', employee_id='24051940986', company_id=1, status='DRAFT'

tb_request_approval:
req_id='SPB25010001', module='SIMPER', employee_id='24051940986', workflow_id=64
```

---

## ?? IF STILL ERROR:

### **Error A: EmployeeId still empty**

**Check:**
```javascript
// In browser console before submit:
console.log('NIK:', $('#nik').val());
console.log('EmployeeId hidden:', $('#employee_id').val());
```

**Fix:**
- Make sure you **selected employee** from dropdown (not just typed)
- Check that `selectEmployee()` function was called
- Clear cache and hard refresh (Ctrl+Shift+R)

### **Error B: Workflow tidak ditemukan**

**Check database:**
```sql
SELECT id, workflow_name, module_id, company_id
FROM public.workflow
WHERE module_id = 'SP';
```

**Must show:** `company_id = NULL` for all 3 workflows

**If NOT NULL, run:**
```sql
UPDATE public.workflow 
SET company_id = NULL, company_name = NULL
WHERE module_id = 'SP';
```

Then restart app again.

### **Error C: Session tidak valid**

**Solution:**
1. Logout
2. Login again
3. Test create SIMPER

---

## ?? DIAGNOSTIC CHECKLIST

Before reporting issue, verify:

- [x] Code changes applied (3 functions fixed)
- [ ] Application restarted with clean build
- [ ] Employee selected from dropdown (not just typed)
- [ ] Browser console shows correct employeeId
- [ ] Browser console shows correct company_id
- [ ] Database workflow has company_id=NULL
- [ ] Visual Studio Output window checked
- [ ] Network tab shows correct request payload

---

## ?? FILES MODIFIED

| File | Changes |
|------|---------|
| `MyMine\Views\Simper\PersonalData.cshtml` | Fixed `insertData()`, `selectEmployee()`, `getId()` |

---

## ?? STATUS

| Item | Status | Notes |
|------|--------|-------|
| Root Cause | ? IDENTIFIED | EmployeeId empty |
| Code Fix | ? APPLIED | 3 functions fixed |
| Build | ? SUCCESS | No compilation errors |
| App Restart | ? REQUIRED | **DO THIS NOW** |
| Test | ? PENDING | After restart |
| Verification | ? PENDING | After success |

---

## ? QUICK ACTION

**DO THIS NOW:**

1. **Restart app:** `Ctrl + Shift + F5`
2. **Navigate:** `/Simper/PersonalData`
3. **Search & select employee**
4. **Open F12 Console**
5. **Check logs** for employeeId value
6. **Fill form** and submit
7. **Report result** with:
   - Screenshot of success/error
   - Browser console logs
   - Visual Studio Output logs
   - Database verification

---

**FIX COMPLETE - READY FOR TESTING** ?

**NEXT: RESTART APP & TEST** ?
