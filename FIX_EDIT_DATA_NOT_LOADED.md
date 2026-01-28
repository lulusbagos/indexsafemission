# ? FIX APPLIED: Data Tidak Muncul Saat Edit

## ?? ROOT CAUSE IDENTIFIED

Saat klik tombol **Edit** di halaman Index SIMPER, data tidak muncul di form PersonalData karena:

### **Masalah:**
1. **Logic Loading Salah**: `getId()` dan `getSimper()` sama-sama dipanggil tanpa cek kondisi
2. **getId()** hanya load data **Permit**, bukan data **SIMPER** yang sudah disimpan
3. **getSimper()** tidak load data **Permit** yang dibutuhkan untuk menampilkan info employee

### **Flow Yang Salah (BEFORE):**
```
Page Load ? getId() ? getSimper()
            ?           ?
        Load Permit  Return early if no simperId
            ?
        Data SIMPER tidak termuat!
```

---

## ? FIXES APPLIED

### **Fix 1: Smart Page Load Detection**
File: `MyMine\Views\Simper\PersonalData.cshtml`

```javascript
$(document).ready(function () {
    // ... other init code
    
    // FIX: Check which mode we're in
    var simperId = $('#displayId').text().trim();
    var permitId = $('#displayPermitId').text().trim();
    
    console.log('[Page Load] simperId:', simperId, 'permitId:', permitId);
    
    if (simperId && simperId !== "0") {
        // EDIT MODE: Load existing SIMPER data
        console.log('[Page Load] EDIT MODE - Loading SIMPER data');
        getSimper();  // ? Load SIMPER + Permit data
    } else if (permitId && permitId !== "0") {
        // CREATE MODE: Load permit data only
        console.log('[Page Load] CREATE MODE - Loading Permit data');
        getId();  // ? Load Permit data only
    } else {
        // NEW MODE: User will search for employee
        console.log('[Page Load] NEW MODE - Waiting for employee selection');
    }
});
```

**Sekarang:**
- ? **EDIT MODE** (ada `simperId`): Load data SIMPER lengkap
- ? **CREATE MODE** (ada `permitId`): Load data Permit saja
- ? **NEW MODE** (tidak ada keduanya): User pilih employee manual

---

### **Fix 2: Enhanced getSimper() Function**

```javascript
function getSimper() {
    var simperId = $('#displayId').text().trim();
    console.log('[getSimper] simperId:', simperId);
    
    if (!simperId || simperId === "0") {
        console.log('[getSimper] No simperId, skipping');
        return;
    }

    $.ajax({
        url: `/Simper/GetSimperUnit/${simperId}`,
        type: 'GET',
        success: function (response) {
            if (response.status === 200 && response.data && response.data.length > 0) {
                var data = response.data[0];
                
                // Set SIMPER fields
                $('#id').val(data.id);
                $('#employee_id').val(data.employeeId);
                $('#req_id').val(data.reqId);
                
                // ? FIX: Also load permit data
                var permitId = data.permitId || $('#displayPermitId').text().trim();
                if (permitId && permitId !== "0") {
                    loadPermitData(permitId);  // ? NEW: Load permit info
                }
                
                // Load all SIMPER data (kendaraan, akses, jam, etc)
                // ... rest of code
            }
        }
    });
}
```

---

### **Fix 3: New loadPermitData() Helper Function**

```javascript
// ? NEW: Helper function to load permit data
function loadPermitData(permitId) {
    console.log('[loadPermitData] Loading permit for ID:', permitId);
    
    $.ajax({
        url: `/MinePermit/GetId/${permitId}`,
        type: 'GET',
        success: function (response) {
            if (response.success && response.permitData) {
                var data = response.permitData;
                
                // Set all permit fields
                if (data.nik && data.nama) {
                    $('#nik-search').val(`${data.nik} - ${data.nama}`);
                }
                $('#nik').val(data.nik);
                $('#nama').val(data.nama);
                $('#nomor').val(data.nomor);
                $('#departemen').val(data.departemen);
                $('#employee_id').val(data.employeeId || data.nik);
                $('#company_id').val(data.companyId);
                
                // Set masa aktif
                updateMasaAktifFromPermitDate(data.tanggal);
            }
        }
    });
}
```

---

## ?? TESTING STEPS

### **Step 1: Restart Application**

```
Ctrl + Shift + F5
```

### **Step 2: Test EDIT Mode**

1. Navigate to `/Simper` (Index page)
2. Find a SIMPER with status **DRAFT**
3. Click **Edit** button
4. **Open F12 Console**
5. **Check console logs:**

```javascript
// Should see:
[Page Load] simperId: 123 permitId: 7359
[Page Load] EDIT MODE - Loading SIMPER data
[getSimper] simperId: 123
[getSimper] Response: {status: 200, data: [{...}]}
[getSimper] SIMPER data loaded: {...}
[getSimper] Loading permit data for permitId: 7359
[loadPermitData] Loading permit for ID: 7359
[loadPermitData] Response: {success: true, permitData: {...}}
[loadPermitData] Setting employee_id: 24051940986
[loadPermitData] Setting company_id: 1
[loadPermitData] Permit data loaded successfully
[getSimper] Data loaded successfully
```

6. **Verify form is filled:**
   - ? NIK / Nama Pegawai field filled
   - ? Nama Lengkap filled
   - ? Departemen filled
   - ? Nomor Permit filled
   - ? Masa Aktif MinePermit displayed
   - ? Jenis Pengajuan selected (radio button)
   - ? Unit Operasional checked (checkboxes)
   - ? Level akses selected (dropdowns)
   - ? Jam Min & Jam Aktual filled
   - ? Kacamata checked (if applicable)

### **Step 3: Test CREATE Mode**

1. From Mine Permit page, click **"Buat SIMPER"**
2. Should navigate to `/Simper/PersonalData?permitId=7359`
3. **Check console:**

```javascript
[Page Load] simperId:  permitId: 7359
[Page Load] CREATE MODE - Loading Permit data
[getId] Response: {success: true, permitData: {...}}
```

4. **Verify:** Only permit data loaded, SIMPER fields empty

### **Step 4: Test NEW Mode**

1. Navigate directly to `/Simper/PersonalData` (no query params)
2. **Check console:**

```javascript
[Page Load] simperId:  permitId: 
[Page Load] NEW MODE - Waiting for employee selection
```

3. **Verify:** All fields empty, waiting for employee search

---

## ?? VERIFICATION CHECKLIST

### **Edit Mode (Has simperId):**
- [ ] NIK/Nama field populated
- [ ] All permit fields filled
- [ ] Jenis Pengajuan radio selected
- [ ] Unit Kendaraan checkboxes checked
- [ ] Level akses dropdowns selected
- [ ] Jam Min & Aktual filled
- [ ] Kacamata checkbox state correct
- [ ] Timeline shows approval history
- [ ] Button shows "Kirim Pengajuan" (not "Simpan Draft")

### **Create Mode (Has permitId only):**
- [ ] Permit data loaded
- [ ] Employee info displayed
- [ ] SIMPER fields empty/default
- [ ] Button shows "Simpan Draft"

### **New Mode (No params):**
- [ ] All fields empty
- [ ] Search box ready for input
- [ ] Button shows "Simpan Draft"

---

## ?? IF STILL NOT WORKING:

### **Scenario A: Data masih kosong saat edit**

**Check F12 Console:**
```javascript
// Look for:
[Page Load] simperId: 0 permitId: 0
```

**Possible cause:** Query parameters tidak terbaca

**Fix:**
1. Check URL format: `/Simper/PersonalData?id=123&permitId=7359`
2. Check `@Context.Request.Query["id"]` dan `@Context.Request.Query["permitId"]`
3. Hard refresh page (Ctrl+Shift+R)

### **Scenario B: Employee info tidak muncul**

**Check console:**
```javascript
[loadPermitData] Error: ...
```

**Fix:**
1. Check API endpoint `/MinePermit/GetId/{permitId}` accessible
2. Check `permitId` valid di database
3. Check API return format matches expected structure

### **Scenario C: SIMPER data tidak muncul**

**Check console:**
```javascript
[getSimper] No data returned from API
```

**Fix:**
1. Check API endpoint `/Simper/GetSimperUnit/{simperId}` accessible
2. Verify `simperId` exists in database
3. Check database query returns data

---

## ?? DIAGNOSTIC QUERIES

### **Check SIMPER Data:**
```sql
-- Check if SIMPER exists
SELECT id, permit_id, req_id, employee_id, status, created_at
FROM public.tb_simper
WHERE id = 123;  -- Replace with your simperId

-- Check SIMPER Unit data
SELECT * FROM public.tb_simper_unit
WHERE simper_id = 123;
```

### **Check Permit Data:**
```sql
-- Check Permit exists
SELECT id, nik, nama, nomor, perusahaan, departemen, status
FROM public.tb_permit
WHERE id = 7359;  -- Replace with your permitId
```

---

## ?? FILES MODIFIED

| File | Changes |
|------|---------|
| `MyMine\Views\Simper\PersonalData.cshtml` | Fixed page load logic, enhanced `getSimper()`, added `loadPermitData()` |

---

## ?? STATUS

| Item | Status | Notes |
|------|--------|-------|
| Root Cause | ? IDENTIFIED | Loading logic confusion |
| Code Fix | ? APPLIED | Smart mode detection |
| New Function | ? ADDED | `loadPermitData()` helper |
| Build | ? SUCCESS | No errors |
| **App Restart** | ? **REQUIRED** | **DO THIS NOW** |
| Test Edit Mode | ? PENDING | After restart |
| Test Create Mode | ? PENDING | After restart |

---

## ? QUICK ACTION

**DO THIS NOW:**

1. **Restart app:** `Ctrl + Shift + F5`
2. **Navigate:** `/Simper` (Index page)
3. **Click Edit** on a DRAFT SIMPER
4. **Open F12 Console**
5. **Verify logs** show correct loading sequence
6. **Check form** all fields populated
7. **Report result** with:
   - Screenshot of filled form
   - Console logs (copy text)
   - Note which fields filled/empty

---

**FIX COMPLETE - READY FOR TESTING** ?

**NEXT: RESTART APP & TEST EDIT** ?
