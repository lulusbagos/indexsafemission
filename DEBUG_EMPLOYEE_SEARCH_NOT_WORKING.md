# ?? DEBUG: List Karyawan Tidak Muncul

## ? **QUICK DEBUG STEPS:**

### **1. Buka Browser Console (F12)**

```
Chrome/Edge: F12 atau Ctrl+Shift+I
Firefox: F12 atau Ctrl+Shift+K
```

### **2. Navigate ke halaman:**

```
https://localhost:7291/Simper/Create
```

### **3. Check Console untuk:**

#### **A. Script Loading:**

? **Expected:**
```
[Page Load] simperId: , permitId: 
[Page Load] NEW MODE - Waiting for employee selection
```

? **If you see errors like:**
```
Uncaught ReferenceError: $ is not defined
Uncaught ReferenceError: setupEmployeeSearch is not defined
simper-personaldata.js:1 Failed to load
```

**Fix:** Scripts tidak load dengan benar.

---

#### **B. Type in NIK Search Field:**

Ketik minimal **3 karakter** (misal: "123")

? **Expected:**
```
[searchEmployees] Found employees: 2
```

? **If you see:**
```
[searchEmployees] Found employees: 0
```

**Possible Issues:**
1. API returns empty array
2. No employees match search
3. Company/Department filter too strict

---

#### **C. Check Network Tab:**

1. Open **Network** tab (F12)
2. Type in search field
3. Look for request: `/Simper/FindEmployees?q=123`

? **Expected:**
- Status: **200 OK**
- Response preview shows employee array

? **If you see:**
- Status: **401 Unauthorized** ? Session expired
- Status: **500 Internal Server Error** ? Backend error
- No request at all ? JavaScript not working

---

## ?? **COMMON ISSUES & FIXES:**

### **Issue 1: Scripts Not Loading**

**Symptoms:**
```
Uncaught ReferenceError: setupEmployeeSearch is not defined
```

**Fix:**
Check `_Layout.cshtml` has:
```razor
@RenderSection("Scripts", required: false)
```

**Verify Create.cshtml has:**
```razor
@section Scripts {
    <script src="~/app/js/simper-personaldata.js"></script>
}
```

---

### **Issue 2: jQuery Not Loaded**

**Symptoms:**
```
Uncaught ReferenceError: $ is not defined
```

**Fix:**
Make sure jQuery loads BEFORE `simper-personaldata.js`:
```razor
@section Scripts {
    <script src="https://code.jquery.com/jquery-3.6.4.min.js"></script>
    <script src="~/app/js/simper-personaldata.js"></script>
}
```

---

### **Issue 3: API Returns Empty Array**

**Symptoms:**
```
[searchEmployees] Found employees: 0
```

**Debug API Directly:**

Open new tab:
```
https://localhost:7291/Simper/FindEmployees?q=123
```

**Expected Response:**
```json
{
  "status": 200,
  "message": "Success",
  "data": [
    {
      "nik": "123456",
      "nama": "John Doe",
      "departemen": "IT",
      "id": 100
    }
  ]
}
```

**If empty `data: []`:**

Check session has correct CompanyId and DepartmentId:
```javascript
// In Console:
console.log(sessionStorage);
console.log(localStorage);
```

---

### **Issue 4: Dropdown Not Showing**

**Symptoms:**
- API returns data ?
- Console shows "Found employees: 2" ?
- But dropdown doesn't appear ?

**Debug:**

```javascript
// In Console:
$('#custom-search-results').hasClass('active')  // Should be true
$('#custom-search-results').children().length   // Should be > 0
```

**Fix:**

Check CSS:
```css
.search-results-dropdown.active {
    display: block;  /* Must be 'block' not 'none' */
}
```

---

### **Issue 5: Session Expired**

**Symptoms:**
```
401 Unauthorized
```

**Fix:**
1. Logout
2. Login again
3. Try search

---

## ?? **MANUAL TEST API:**

### **Test 1: FindEmployees API**

```bash
# Open new browser tab:
https://localhost:7291/Simper/FindEmployees?q=John

# Expected: JSON with employee list
```

### **Test 2: Check Session**

```javascript
// In Browser Console (F12):
fetch('/Simper/FindEmployees?q=test')
  .then(r => r.json())
  .then(d => console.log(d));
```

---

## ?? **DETAILED DEBUGGING:**

### **Step 1: Check Script Load Order**

```javascript
// In Console:
typeof jQuery !== 'undefined'  // true
typeof setupEmployeeSearch !== 'undefined'  // true
typeof searchEmployees !== 'undefined'  // true
```

### **Step 2: Manually Trigger Search**

```javascript
// In Console:
searchEmployees('test');
```

**Expected:** Dropdown should appear with results

### **Step 3: Check Dropdown Elements**

```javascript
// In Console:
$('#nik-search').length  // 1
$('#custom-search-results').length  // 1
$('.search-results-dropdown').length  // 1
```

### **Step 4: Check Event Listeners**

```javascript
// In Console:
$._data($('#nik-search')[0], 'events')
// Should show: { input: [...] }
```

---

## ?? **FORCE FIX (If Nothing Works):**

### **Option 1: Hard Reload**

```
Ctrl + Shift + R (Windows)
Cmd + Shift + R (Mac)
```

### **Option 2: Clear Cache**

```
F12 ? Network tab ? 
?? Disable cache
```

### **Option 3: Verify File Path**

Check file exists:
```
MyMine/wwwroot/app/js/simper-personaldata.js
```

### **Option 4: Check _Layout.cshtml**

Make sure it has:
```razor
@RenderSection("Scripts", required: false)
```

---

## ?? **REPORTING RESULTS:**

Setelah debug, report hasil dengan format:

```
1. Console Errors: [copy paste error messages]
2. Network Tab: [screenshot or status code]
3. API Response: [copy JSON response]
4. Script Loading: [? or ? for each script]
```

---

## ? **QUICK CHECKLIST:**

- [ ] F12 ? Console tab opened
- [ ] No red errors in console
- [ ] jQuery loaded (`$ is not undefined`)
- [ ] simper-personaldata.js loaded
- [ ] Typed 3+ characters in search
- [ ] Network shows FindEmployees request
- [ ] API returns 200 OK
- [ ] Response has `data: [...]` array
- [ ] Dropdown element exists (`#custom-search-results`)
- [ ] Dropdown has class `active`

---

**FOLLOW THESE STEPS AND REPORT WHAT YOU FIND!** ??

**Include:**
1. Console errors (screenshot)
2. Network request status
3. API response (JSON)
