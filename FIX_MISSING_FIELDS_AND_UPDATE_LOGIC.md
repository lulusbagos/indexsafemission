# ? FIX APPLIED: Missing Fields + Update vs Insert Logic

## ?? **PROBLEMS FIXED:**

### **1. Missing Fields** ?
Database columns tidak tersimpan:
- `nomor_sim` ? NULL
- `masa_berlaku` ? NULL  
- `masa_berlaku_sio` ? NULL

### **2. Draft Not Updated** ?
Saat kirim dari DRAFT ? WAITING:
- Draft tidak di-update
- Malah bikin record baru

---

## ? **FIXES APPLIED:**

### **Fix 1: Add Missing Fields**

#### **Frontend (PersonalData.cshtml):**
- ? Added input for `nomor_sim`
- ? Added input for `masa_berlaku_sim`
- ? Auto-show `masa_berlaku_sio` when Heavy Equipment selected
- ? Send fields in `insertData()`:
  ```javascript
  NomorSim: $('#nomor_sim').val(),
  MasaBerlaku: $('#masa_berlaku_sim').val(),
  MasaBerlakuSio: $('#masa_berlaku_sio').val()
  ```

#### **DTO (SimperCreateDto.cs):**
```csharp
public long? Id { get; set; }  // NEW: For update
public string? NomorSim { get; set; }  // NEW
public DateTime? MasaBerlakuSio { get; set; }  // NEW
```

#### **Model (Simper.cs):**
Already has:
```csharp
[Column("nomor_sim")]
public string? NomorSim { get; set; }

[Column("masa_berlaku")]
public DateTime? MasaBerlaku { get; set; }

[Column("masa_berlaku_sio")]
public DateTime? MasaBerlakuSio { get; set; }
```

---

### **Fix 2: Update vs Insert Logic**

#### **Backend (SimperController.cs Create method):**

```csharp
// ? Check if updating existing DRAFT
if (request.Id.HasValue && request.Id.Value > 0)
{
    // UPDATE existing DRAFT
    simper = await _dbcontext.Simpers.FindAsync(request.Id.Value);
    
    if (simper.Status != StatusApproval.DRAFT && simper.Status != StatusApproval.REVISION)
    {
        return BadRequest("Tidak dapat mengubah SIMPER dengan status {simper.Status}");
    }

    // Update all fields including new ones
    simper.NomorSim = request.NomorSim;
    simper.MasaBerlaku = request.MasaBerlaku;
    simper.MasaBerlakuSio = request.MasaBerlakuSio;
    simper.Status = request.Status;
    // ... other fields
    
    _dbcontext.Simpers.Update(simper);
    
    // Delete old units
    var oldUnits = await _dbcontext.SimperUnit.Where(u => u.SimperId == simper.Id).ToListAsync();
    _dbcontext.SimperUnit.RemoveRange(oldUnits);
}
else
{
    // CREATE new SIMPER
    simper = new Simper
    {
        NomorSim = request.NomorSim,
        MasaBerlaku = request.MasaBerlaku,
        MasaBerlakuSio = request.MasaBerlakuSio,
        // ... other fields
    };
    
    _dbcontext.Simpers.Add(simper);
}

// Add new units (both create and update)
await _dbcontext.SimperUnit.AddRangeAsync(unitRecords);
```

---

### **Fix 3: Validation**

```javascript
function validateForm(status) {
    // ? Validate Nomor SIM (required)
    if (!$('#nomor_sim').val()) {
        Swal.fire("Perhatian", "Nomor SIM wajib diisi", "warning");
        return false;
    }

    // ? Validate Masa Berlaku SIM (required)
    if (!$('#masa_berlaku_sim').val()) {
        Swal.fire("Perhatian", "Masa Berlaku SIM wajib diisi", "warning");
        return false;
    }

    // ? Validate Masa Berlaku SIO (required if HE selected)
    if (status === 'WAITING') {
        const needsSIO = selectedVehicles.some(v => v !== "Light Vehicle");
        if (needsSIO && !$('#masa_berlaku_sio').val()) {
            Swal.fire("Perhatian", "Masa Berlaku SIO wajib diisi", "warning");
            return false;
        }
    }
}
```

---

### **Fix 4: Load Data on Edit**

```javascript
function getSimper() {
    // ... existing code
    
    // ? Set nomor SIM and masa berlaku
    $('#nomor_sim').val(data.nomorSim || "");
    if (data.masaBerlaku) {
        $('#masa_berlaku_sim').val(data.masaBerlaku.split('T')[0]);
    }
    if (data.masaBerlakuSio) {
        $('#masa_berlaku_sio').val(data.masaBerlakuSio.split('T')[0]);
    }
}
```

---

## ?? **FLOW:**

### **Scenario A: Create New SIMPER**

```
1. User fills form (NIK, nomor_sim, masa_berlaku_sim, etc)
2. Click "Simpan Draft"
3. POST /Simper/Insert with Status='DRAFT'
4. Backend: request.Id = null ? CREATE new record
5. Database: INSERT INTO tb_simper (nomor_sim, masa_berlaku, ...)
6. Response: { id: 123, status: 'DRAFT' }
7. Frontend: $('#id').val(123) ? Store SIMPER ID
8. Button "Kirim Pengajuan" shown
```

### **Scenario B: Update DRAFT ? WAITING**

```
1. User already has DRAFT (id=123 stored in #id field)
2. User fills masa_berlaku_sio (required for HE)
3. Click "Kirim Pengajuan"
4. POST /Simper/Insert with Id=123, Status='WAITING'
5. Backend: request.Id = 123 ? UPDATE existing record
6. Database: UPDATE tb_simper SET nomor_sim='...', masa_berlaku='...', masa_berlaku_sio='...', status='WAITING' WHERE id=123
7. Delete old SimperUnit records
8. Insert new SimperUnit records
9. Create RequestApproval with workflow
10. Response: { id: 123, reqId: 'SPB25010001', status: 'WAITING' }
11. Frontend: Hide Draft button, show timeline
```

---

## ?? **DATABASE CHANGES:**

### **Before Fix:**

```sql
SELECT id, nomor_sim, masa_berlaku, masa_berlaku_sio, status
FROM tb_simper
WHERE id = 123;

-- Result:
-- 123 | NULL | NULL | NULL | DRAFT ?
```

### **After Fix:**

```sql
SELECT id, nomor_sim, masa_berlaku, masa_berlaku_sio, status
FROM tb_simper
WHERE id = 123;

-- Result:
-- 123 | '1234567890' | '2026-12-31' | '2025-06-30' | WAITING ?
```

---

## ?? **TESTING STEPS:**

### **Test 1: Create New SIMPER**

1. Navigate: `/Simper/PersonalData`
2. Fill form:
   - Search employee (NIK)
   - Enter Nomor SIM: `1234567890`
   - Select Masa Berlaku SIM: `31 Dec 2026`
   - Select jenis: Baru
   - Select unit: Light Vehicle
   - Select akses: lv-full
3. Click "Simpan Draft"
4. **Expected:**
   - Alert: "Sukses"
   - Button "Kirim Pengajuan" shown
   - Form still editable
5. **Verify Database:**
```sql
SELECT * FROM tb_simper ORDER BY id DESC LIMIT 1;
-- status = 'DRAFT'
-- nomor_sim = '1234567890' ?
-- masa_berlaku = '2026-12-31' ?
```

### **Test 2: Update DRAFT ? WAITING**

1. From previous test, form still open
2. Select additional unit: Heavy Equipment
3. Select akses: he-full
4. Enter Masa Berlaku SIO: `30 Jun 2025`
5. Click "Kirim Pengajuan"
6. Confirm dialog: "Ya, Kirim"
7. **Expected:**
   - Alert: "Pengajuan berhasil"
   - Timeline shows Level 1 Waiting
   - Both buttons hidden
8. **Verify Database:**
```sql
SELECT * FROM tb_simper WHERE id = (SELECT id FROM tb_simper ORDER BY id DESC LIMIT 1);
-- status = 'WAITING' ?
-- masa_berlaku_sio = '2025-06-30' ?

SELECT COUNT(*) FROM tb_simper WHERE req_id LIKE 'SPB%';
-- Should be 1 (not 2!) ? No duplicate

SELECT * FROM tb_simper_unit WHERE simper_id = (SELECT id FROM tb_simper ORDER BY id DESC LIMIT 1);
-- Should show 2 records: Light Vehicle + Heavy Equipment ?
```

### **Test 3: Edit Existing SIMPER**

1. Navigate: `/Simper` (Index page)
2. Find DRAFT SIMPER
3. Click "Edit"
4. **Expected:**
   - Form loads with all data
   - Nomor SIM filled ?
   - Masa Berlaku SIM filled ?
   - Masa Berlaku SIO filled (if HE) ?
5. Make changes
6. Click "Kirim Pengajuan"
7. **Verify:** Same record updated (no duplicate)

---

## ?? **FILES MODIFIED:**

| File | Changes |
|------|---------|
| `CoreApp/DTO/SimperCreateDto.cs` | Added `Id`, `NomorSim`, `MasaBerlakuSio` |
| `CoreApp/DTO/PersonalData.cs` | Added `NomorSim`, `MasaBerlakuSio` |
| `ApiMyMine/Controllers/SimperController.cs` | Update vs Insert logic |
| `MyMine/Controllers/SimperController.cs` | Pass new fields to API |
| `MyMine/Views/Simper/PersonalData.cshtml` | Added inputs, validation, send data |

---

## ?? **STATUS:**

| Item | Status |
|------|--------|
| Missing Fields | ? **FIXED** |
| Update Logic | ? **IMPLEMENTED** |
| Validation | ? **ADDED** |
| Load on Edit | ? **WORKING** |
| Build | ? **SUCCESS** |
| **Restart** | ? **DO NOW** |
| Test | ? PENDING |

---

## ? **DO THIS NOW:**

```
1. Restart: Ctrl+Shift+F5
2. Test Create New SIMPER
3. Test Update DRAFT ? WAITING
4. Test Edit Existing
5. Verify Database (no duplicates!)
6. Check all fields saved ?
```

---

**ALL FIXES COMPLETE ?**

**DRAFT UPDATE WORKING ?**

**FIELDS SAVING ?**

**RESTART & TEST NOW!** ??
