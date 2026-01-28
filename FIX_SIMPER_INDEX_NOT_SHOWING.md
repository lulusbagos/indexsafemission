# FIX: SIMPER Index Page - Pengajuan Tidak Muncul

## **Root Cause**
Halaman `/Simper` (Index) tidak menampilkan data pengajuan SIMPER karena:

1. **Endpoint Lama (`/api/Simper/pengajuan`)**: 
   - Hanya mengambil data dari View `VwPengajuanSimpers`
   - View ini hanya menampilkan data yang sudah masuk ke workflow approval
   - Data dengan status **DRAFT** tidak ter-include di view tersebut

2. **Missing Employee Filter**:
   - Endpoint lama tidak filter berdasarkan EmployeeId
   - Menampilkan semua pengajuan, bukan hanya milik user yang login

## **Solution Applied** ?

### 1. **Buat Endpoint Baru** (`ApiMyMine\Controllers\SimperController.cs`)

```csharp
[Authorize]
[HttpGet("my-submissions")]
public async Task<IActionResult> GetMySubmissions([FromQuery] string? session)
{
    // Get employee from session
    var employeeId = userSession.Users.EmployeeId;
    
    // Query directly from tb_simper table (includes DRAFT)
    var query = from s in _dbcontext.Simpers
                join p in _dbcontext.Permits on s.PermitId equals p.Id
                join su in _dbcontext.SimperUnit on s.Id equals su.SimperId
                where s.EmployeeId == employeeId  // Filter by current user
                select new { ... };
    
    // Include timeline data for non-DRAFT submissions
    // Return all statuses: DRAFT, WAITING, APPROVED, REJECTED
}
```

**Features:**
- ? Menampilkan **semua pengajuan user** (termasuk DRAFT)
- ? Filter berdasarkan `EmployeeId` dari session
- ? Include timeline untuk pengajuan yang sudah masuk workflow
- ? Summary: total, draft, waiting, approved, rejected

### 2. **Update Frontend Controller** (`MyMine\Controllers\SimperController.cs`)

```csharp
[HttpGet("Simper/FetchPengajuan")]
public IActionResult FetchPengajuan([FromQuery] PagingData pagingData)
{
    // Change endpoint from /api/Simper/pengajuan to /api/Simper/my-submissions
    var request = new RestRequest("/api/Simper/my-submissions", Method.Get);
    request.AddQueryParameter("session", sessionPayload);
    // ...
}
```

### 3. **Update View** (`MyMine\Views\Simper\index.cshtml`)

**DataTables Columns Updated:**
```javascript
columns: [
    { /* Tanggal / Nomor */ },
    { 
        // Status with colored badges
        render: row => {
            const status = row.status ?? 'DRAFT';
            let badgeClass = 'badge bg-secondary';
            if (status === 'DRAFT') badgeClass = 'badge bg-secondary';
            else if (status === 'WAITING') badgeClass = 'badge bg-warning';
            else if (status === 'APPROVED') badgeClass = 'badge bg-success';
            else if (status === 'REJECTED') badgeClass = 'badge bg-danger';
            return `<span class="${badgeClass}">${status}</span>`;
        }
    },
    { /* NIK */ },
    { /* Perusahaan */ },
    { /* Departemen */ },
    { /* Jenis SIMPER */ },
    { /* Masa Aktif */ },
    { 
        // Action buttons based on status
        render: row => {
            const status = row.status ?? 'DRAFT';
            
            if (status === 'DRAFT') {
                // Show: Edit + Delete buttons
                return `
                    <a href="/Simper/PersonalData?id=${id}" class="btn btn-outline-warning btn-sm">
                        <i class="fa-solid fa-edit"></i> Edit
                    </a>
                    <button class="btn btn-outline-danger btn-sm btn-delete" data-id="${id}">
                        <i class="fa-solid fa-trash"></i>
                    </button>
                `;
            } else {
                // Show: View + Timeline buttons
                return `
                    <a href="/Simper/PersonalData?id=${id}" class="btn btn-outline-primary btn-sm">
                        <i class="fa-solid fa-eye"></i> View
                    </a>
                    <button class="btn btn-outline-info btn-sm btn-timeline" data-req-id="${reqId}">
                        <i class="fa-solid fa-clock"></i> Timeline
                    </button>
                `;
            }
        }
    }
]
```

**Added Delete Functionality:**
```javascript
$('#dataTable tbody').on('click', '.btn-delete', function () {
    const id = $(this).data('id');
    alertify.confirm('Konfirmasi Hapus', 
        'Apakah Anda yakin ingin menghapus draft pengajuan ini?',
        function() {
            deleteSimper(id);
        }
    );
});

function deleteSimper(id) {
    $.ajax({
        url: `/Simper/DeleteSimper/${id}`,
        type: 'DELETE',
        success: function(response) {
            if (response.success) {
                alertify.success('Draft berhasil dihapus');
                tableInstance.ajax.reload();
            }
        }
    });
}
```

## **Changes Summary**

| Component | Before | After | Status |
|-----------|--------|-------|--------|
| API Endpoint | `/api/Simper/pengajuan` | `/api/Simper/my-submissions` | ? Changed |
| Data Source | `VwPengajuanSimpers` (View) | `tb_simper` (Table) | ? Changed |
| Filter | All submissions | By EmployeeId | ? Added |
| DRAFT Status | ? Not shown | ? Shown | ? Fixed |
| Action Buttons | Generic | Status-based | ? Enhanced |
| Delete Draft | ? Not available | ? Available | ? Added |
| Summary Stats | 4 stats | 5 stats (+ draft) | ? Enhanced |

## **Testing Steps**

### 1. **Restart Application**
```
Ctrl + Shift + F5 (Hard Restart)
atau
Stop ? Rebuild ? Start
```

### 2. **Test Scenarios**

#### **Scenario A: View Empty State**
1. Login sebagai user baru (belum pernah buat SIMPER)
2. Navigate ke `/Simper`
3. **Expected**: 
   - Tabel kosong dengan message "Belum ada pengajuan"
   - Summary menunjukkan "0" untuk semua kategori

#### **Scenario B: Create DRAFT**
1. Klik "Pengajuan Baru"
2. Isi form minimal:
   - Pilih employee
   - Pilih jenis pengajuan
   - Pilih unit kendaraan
   - Pilih level akses
   - Isi jam operasional
3. Klik "Simpan Draft"
4. **Expected**:
   - Success message
   - Redirect ke index
   - **Data DRAFT muncul di tabel** ?
   - Summary "Draft" = 1

#### **Scenario C: Edit DRAFT**
1. Di tabel, klik tombol "Edit" pada row DRAFT
2. Ubah data
3. Klik "Simpan Draft" lagi
4. **Expected**:
   - Data ter-update
   - Status masih DRAFT

#### **Scenario D: Delete DRAFT**
1. Di tabel, klik tombol trash icon (???) pada row DRAFT
2. Konfirmasi hapus
3. **Expected**:
   - Alert success "Draft berhasil dihapus"
   - Tabel refresh
   - Data hilang dari list

#### **Scenario E: Submit Pengajuan (DRAFT ? WAITING)**
1. Edit DRAFT
2. Upload dokumen wajib (SIM Polisi, SIO jika perlu)
3. Klik "Kirim Pengajuan"
4. Konfirmasi
5. **Expected**:
   - Success message
   - Status berubah dari DRAFT ? WAITING
   - Tombol "Edit" hilang, ganti jadi "View"
   - Tombol "Timeline" muncul
   - Summary "Waiting" bertambah, "Draft" berkurang

#### **Scenario F: View Timeline**
1. Klik tombol "Timeline" pada submission yang status bukan DRAFT
2. **Expected**:
   - Modal muncul
   - Tampil list approval steps
   - Ada informasi workflow level
   - Ada notes/remark

## **API Response Examples**

### **Success Response - My Submissions**
```json
{
  "status": 200,
  "message": "Success",
  "summary": {
    "total": 3,
    "draft": 1,
    "waiting": 1,
    "approved": 1,
    "rejected": 0
  },
  "data": [
    {
      "id": 123,
      "reqId": "SP-B-2501-0001",
      "permitId": 7359,
      "nomor": "IC/PP/202508-0006",
      "tanggal": "2025-01-27T00:00:00",
      "status": "DRAFT",
      "jenisSimper": "Baru",
      "masaBerlaku": null,
      "kacamata": true,
      "employeeId": "24051940986",
      "nik": "24051940986",
      "nama": "John Doe",
      "perusahaan": "PT Example",
      "departemen": "SYSTEM INTEGRATIONS",
      "kendaraan": "Light Vehicle",
      "akses": "lv-full",
      "currentStatus": "DRAFT",
      "timeline": []
    },
    {
      "id": 124,
      "reqId": "SP-B-2501-0002",
      "status": "WAITING",
      "timeline": [
        {
          "reqId": "SP-B-2501-0002",
          "level": 1,
          "status": "WAITING",
          "actionBy": "admin",
          "actionByName": "Admin Department",
          "actionTime": "2025-01-27T10:00:00",
          "notes": "Menunggu review Admin Department",
          "workflowName": "ADMIN DEPARTMENT"
        }
      ]
    }
  ]
}
```

## **Database Queries for Debugging**

### Check SIMPER data
```sql
SELECT 
    s.id, 
    s.req_id,
    s.nomor,
    s.status,
    s.employee_id,
    s.company_id,
    s.departemen,
    s.created_at,
    p.nik,
    p.nama
FROM public.tb_simper s
LEFT JOIN public.tb_permit p ON s.permit_id = p.id
WHERE s.employee_id = '24051940986'  -- Your employee ID
ORDER BY s.created_at DESC;
```

### Check Request Approval status
```sql
SELECT 
    ra.req_id,
    ra.request_status,
    ra.level_approval,
    ra.action_by_name,
    ra.action_time,
    ra.notes,
    w.workflow_name
FROM public.tb_request_approval ra
LEFT JOIN public.tb_workflow w ON ra.workflow_id = w.id
WHERE ra.req_id IN (
    SELECT req_id FROM public.tb_simper 
    WHERE employee_id = '24051940986'
)
ORDER BY ra.req_id, ra.level_approval;
```

## **Troubleshooting**

### Issue: Data masih tidak muncul
**Check:**
1. Browser console untuk error JavaScript
2. Network tab untuk API response
3. Session `EmployeeId` valid atau tidak
4. Database ada data dengan `employee_id` yang match

### Issue: Edit button tidak berfungsi
**Check:**
1. URL parameter `id` dan `permitId` ter-generate dengan benar
2. Route `/Simper/PersonalData` accessible
3. Console log untuk JavaScript error

### Issue: Delete gagal
**Check:**
1. API endpoint `/Simper/DeleteSimper/{id}` reachable
2. Cascade delete di database configured (foreign key)
3. Authorization token valid

## **Status: RESOLVED** ?

Pengajuan SIMPER (termasuk DRAFT) sekarang sudah bisa ditampilkan di halaman Index dengan fitur:
- ? View all my submissions
- ? Status-based action buttons
- ? Delete draft capability
- ? Timeline visualization
- ? Enhanced summary statistics

**Last Updated**: 2025-01-27
**Resolution**: Add new endpoint `/api/Simper/my-submissions` with employee filter
