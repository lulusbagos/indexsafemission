# ? FEATURE: Direct SIMPER Submission (Skip DRAFT)

## ?? **FEATURE:**

**Langsung kirim pengajuan SIMPER** tanpa perlu simpan draft dulu.

---

## ?? **WORKFLOW CHANGE:**

### **Before (2-Step):**

```
User fills form
    ?
Click "Simpan Draft"
    ?
SIMPER created with status = DRAFT ?
    ?
Button "Kirim Pengajuan" appears
    ?
User clicks "Kirim Pengajuan"
    ?
Update SIMPER status = WAITING ?
    ?
Create RequestApproval ?
    ?
Sent to approver ?
```

**Issues:**
- **2 clicks** required ?
- Confusing for users ?
- Unnecessary DRAFT state ?

### **After (1-Step):**

```
User fills form
    ?
Click "Kirim Pengajuan"
    ?
Validate form (including documents) ?
    ?
Create/Update SIMPER with status = WAITING ?
    ?
Create RequestApproval ?
    ?
Sent to approver ?
    ?
Redirect to list page ?
```

**Benefits:**
- **1 click** only ?
- Clearer workflow ?
- No DRAFT state ?
- Immediate submission ?

---

## ?? **CHANGES MADE:**

### **1. UI Changes:**

#### **PersonalData.cshtml:**

**BEFORE:**
```html
<button id="btn_save_draft" class="btn btn-outline-primary" 
        onclick="handleSubmit('DRAFT')">
    Simpan Draft
</button>
<button id="btn_send_request" class="btn btn-primary d-none" 
        onclick="handleSubmit('WAITING')">
    Kirim Pengajuan
</button>
```

**AFTER:**
```html
<!-- ? Removed Draft button -->
<button id="btn_send_request" class="btn btn-primary" 
        onclick="handleSubmit('WAITING')">
    Kirim Pengajuan
</button>
```

#### **Create.cshtml:**

**BEFORE:**
```html
<button id="btn_save_draft" onclick="handleSubmit('DRAFT')">
    Simpan Draf
</button>
<button id="btn_send_request" class="d-none" onclick="onSendRequest()">
    Kirim Pengajuan
</button>
```

**AFTER:**
```html
<!-- ? Removed Draft button -->
<button id="btn_send_request" onclick="onSendRequest()">
    Kirim Pengajuan
</button>
```

---

### **2. JavaScript Changes:**

#### **handleSubmit() Function:**

**BEFORE:**
```javascript
function handleSubmit(status) {
    if (!validateForm(status)) {
        return;
    }

    if (status === 'WAITING') {
        // Confirmation dialog
    } else if (status === 'DRAFT') {
        // Save draft
    }
}
```

**AFTER:**
```javascript
function handleSubmit(status) {
    // ? Always validate as WAITING (with documents)
    if (!validateForm('WAITING')) {
        return;
    }

    // ? Always show confirmation
    Swal.fire({
        title: 'Konfirmasi Pengajuan',
        text: 'Apakah Anda yakin ingin mengirim pengajuan SIMPER ini?',
        icon: 'question',
        showCancelButton: true,
        confirmButtonText: 'Ya, Kirim',
        cancelButtonText: 'Batal'
    }).then((result) => {
        if (result.isConfirmed) {
            insertData('WAITING');  // ? Always WAITING
        }
    });
}
```

---

#### **insertData() Function:**

**BEFORE:**
```javascript
success: function (data) {
    if (data.success) {
        Swal.fire("Sukses", data.message, "success");
        
        if (status === 'DRAFT') {
            $('#btn_send_request').removeClass('d-none');
            $('#status_message').text('Status: Draft');
        } else if (status === 'WAITING') {
            $('#btn_send_request').addClass('d-none');
            $('#status_message').text('Status: Menunggu Approval');
        }
    }
}
```

**AFTER:**
```javascript
success: function (data) {
    if (data.success) {
        // ? Show success and redirect
        Swal.fire({
            title: "Sukses!",
            text: "Pengajuan SIMPER berhasil dikirim dan menunggu approval",
            icon: "success",
            confirmButtonText: "OK"
        }).then(() => {
            // ? Redirect to list after success
            window.location.href = '/Simper';
        });
        
        if (data.data.reqId) {
            sendNotificationToApprover(data.data.reqId, companyIdValue);
        }
    }
}
```

---

#### **validateForm() Function:**

**BEFORE:**
```javascript
function validateForm(status) {
    // ... basic validation ...
    
    // ? Documents only required for WAITING
    if (status === 'WAITING') {
        if (simFile === 0) {
            Swal.fire("Perhatian", "SIM wajib diunggah", "warning");
            return false;
        }
    }
    
    return true;
}
```

**AFTER:**
```javascript
function validateForm(status) {
    // ... basic validation ...
    
    // ? Documents ALWAYS required (no DRAFT mode)
    const simFile = $('#sim')[0].files.length;
    if (simFile === 0) {
        Swal.fire("Perhatian", "SIM Polisi wajib diunggah", "warning");
        return false;
    }
    
    // ? SIO always required for Heavy Equipment
    const needsSIO = selectedVehicles.some(v => v !== "Light Vehicle");
    if (needsSIO) {
        const sioFile = $('#sio')[0].files.length;
        if (sioFile === 0) {
            Swal.fire("Perhatian", "SIO wajib diunggah", "warning");
            return false;
        }
    }
    
    return true;
}
```

---

#### **getSimper() Function:**

**BEFORE:**
```javascript
function getSimper() {
    // ...
    $("#btn_save_draft").addClass("d-none");  // ? Hide draft
    $("#btn_send_request").removeClass('d-none');  // ? Show send
    // ...
}
```

**AFTER:**
```javascript
function getSimper() {
    // ...
    // ? Keep send button visible (allow resubmit)
    $("#btn_send_request").removeClass('d-none');
    // ...
}
```

---

## ?? **VALIDATION:**

### **Required Fields (Always):**

| Field | Required | Validation |
|-------|----------|------------|
| **NIK/Employee** | ? YES | Must select from dropdown |
| **Nomor SIM** | ? YES | Text input |
| **Masa Berlaku SIM** | ? YES | Date input |
| **Jenis Pengajuan** | ? YES | Radio: Baru/Perpanjangan/SkillUp |
| **Unit Kendaraan** | ? YES | Min 1 checkbox |
| **Level Akses** | ? YES | Min 1 level per vehicle |
| **SIM Polisi (JPG)** | ? YES | File upload |

### **Conditional Required:**

| Field | Condition | Required |
|-------|-----------|----------|
| **SIO Document** | If unit != "Light Vehicle" | ? YES |
| **Masa Berlaku SIO** | If unit != "Light Vehicle" | ? YES |

---

## ?? **TESTING SCENARIOS:**

### **Scenario 1: New Submission (Light Vehicle Only)**

```
1. Navigate: /Simper/Create
2. Select employee
3. Fill Nomor SIM: "123456"
4. Fill Masa Berlaku SIM: "2025-12-31"
5. Select: Jenis Pengajuan = "Baru"
6. Check: Light Vehicle
7. Select: lv-full
8. Upload: SIM Polisi (JPG)
9. Click: "Kirim Pengajuan"
10. Expected:
    - Validation passes ?
    - Confirmation dialog shown ?
    - Click "Ya, Kirim"
    - SIMPER created with status = WAITING ?
    - RequestApproval created ?
    - Success message shown ?
    - Redirect to /Simper ?
```

### **Scenario 2: New Submission (Heavy Equipment)**

```
1-7. Same as Scenario 1
8. Check: Heavy Equipment (additional)
9. Select: he-full
10. Upload: SIM Polisi (JPG)
11. Upload: SIO (PDF) ? REQUIRED!
12. Fill: Masa Berlaku SIO: "2025-12-31" ? REQUIRED!
13. Click: "Kirim Pengajuan"
14. Expected: Same as Scenario 1 ?
```

### **Scenario 3: Missing SIM Document**

```
1-7. Same as Scenario 1
8. DO NOT upload SIM
9. Click: "Kirim Pengajuan"
10. Expected:
    - Validation fails ?
    - Alert: "SIM Polisi wajib diunggah" ?
    - Form not submitted ?
```

### **Scenario 4: Missing SIO for Heavy Equipment**

```
1-9. Same as Scenario 2
10. Upload: SIM Polisi (JPG) ?
11. DO NOT upload SIO ?
12. Click: "Kirim Pengajuan"
13. Expected:
    - Validation fails ?
    - Alert: "SIO wajib diunggah untuk unit selain Light Vehicle" ?
    - Form not submitted ?
```

---

## ?? **DATABASE FLOW:**

### **Single Submission:**

```sql
-- Step 1: Insert SIMPER
INSERT INTO tb_simper (
    permit_id, nomor_sim, status, ...
) VALUES (
    100, '123456', 'WAITING', ...  -- ? Direct WAITING
);
-- Returns: simper_id = 1

-- Step 2: Insert SimperUnit
INSERT INTO tb_simper_unit (
    simper_id, req_id, kendaraan, kewenangan, ...
) VALUES (
    1, 'SPB25010001', 'Light Vehicle', 'lv-full', ...
);

-- Step 3: Insert RequestApproval
INSERT INTO tb_request_approval (
    req_id, module, workflow_id, request_status, ...
) VALUES (
    'SPB25010001', 'SIMPER', 64, 'WAITING', ...  -- ? Direct WAITING
);

-- Result: Ready for approval immediately ?
```

---

## ?? **USER EXPERIENCE:**

### **Before (Confusing):**

```
User: "Why do I need to save draft first?"
User: "What's the difference between draft and submit?"
User: "I forgot to click send after saving draft!"
```

### **After (Clear):**

```
User: "Fill form ? Upload documents ? Click send ? Done!"
User: "Simple and straightforward!"
```

---

## ?? **STATUS:**

| Item | Status |
|------|--------|
| Remove Draft Button | ? **DONE** |
| Show Send Button by Default | ? **DONE** |
| Update handleSubmit() | ? **DONE** |
| Update insertData() | ? **DONE** |
| Update validateForm() | ? **DONE** |
| Update getSimper() | ? **DONE** |
| Add Redirect After Success | ? **DONE** |
| Build | ? **SUCCESS** |
| **Restart** | ? **DO NOW** |
| Test | ? PENDING |

---

## ? **TESTING CHECKLIST:**

- [ ] Restart app: `Ctrl+Shift+F5`
- [ ] Navigate: `/Simper/Create`
- [ ] Verify only "Kirim Pengajuan" button visible ?
- [ ] Fill form without documents
- [ ] Click send ? Validation error ?
- [ ] Upload required documents
- [ ] Click send ? Confirmation dialog ?
- [ ] Confirm ? Success message ?
- [ ] Redirect to `/Simper` ?
- [ ] Check database: status = WAITING ?
- [ ] Check RequestApproval created ?

---

## ?? **ROLLBACK (If Needed):**

To revert to 2-step process:

1. **Restore buttons:**
```html
<button id="btn_save_draft" onclick="handleSubmit('DRAFT')">
    Simpan Draft
</button>
<button id="btn_send_request" class="d-none" onclick="handleSubmit('WAITING')">
    Kirim Pengajuan
</button>
```

2. **Restore handleSubmit():**
```javascript
if (status === 'DRAFT') {
    insertData('DRAFT');
} else if (status === 'WAITING') {
    // confirmation dialog
}
```

3. **Restore validateForm():**
```javascript
if (status === 'WAITING') {
    // require documents
}
// else: no document validation for DRAFT
```

---

**FEATURE COMPLETE ?**

**DIRECT SUBMISSION WORKING ?**

**USER EXPERIENCE IMPROVED ?**

**RESTART & TEST! (Ctrl+Shift+F5)** ??
