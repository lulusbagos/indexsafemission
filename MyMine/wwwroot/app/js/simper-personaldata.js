// PersonalData.cshtml JavaScript Logic
// This file contains all the JS logic for SIMPER Personal Data form

var baseLink = "/Controller/Function";
const timelineState = {
    badge: null,
    status: null,
    remark: null,
    list: null
};

const documentMappings = {
    sim: 'SIM',
    sio: 'SIO',
    Full: 'FULL',
    Restricted: 'RESTRICTED',
    ketentuan: 'KETENTUAN',
    Probation: 'PROBATION'
};

const uploaderRegistry = {};
const pendingUploads = {};
const completedUploads = new Set();

function markDocumentFromServer(documentName, label) {
    if (!documentName) {
        return;
    }
    const normalized = documentName.toUpperCase();
    const handler = uploaderRegistry[normalized];
    if (handler?.markUploaded) {
        handler.markUploaded(label);
    }
}

async function loadUploadedDocuments(simperId) {
    if (!simperId) {
        return;
    }

    try {
        const response = await fetch(`/Simper/Documents/${simperId}`);
        if (!response.ok) {
            throw new Error(`Gagal memuat dokumen (status ${response.status})`);
        }

        const payload = await response.json().catch(() => null);
        const docs = payload?.data ?? payload?.Data ?? [];
        docs.forEach(doc => {
            const normalized = (doc.documentName ?? doc.DocumentName ?? '').toUpperCase();
            if (!normalized) {
                return;
            }
            completedUploads.add(normalized);
            const label = doc.fileName ?? doc.Filename ?? 'Dokumen terunggah';
            markDocumentFromServer(normalized, label);
        });
    } catch (error) {
        console.error('[loadUploadedDocuments] Error:', error);
    }
}

// ========================================
// FUNCTION DECLARATIONS (Must be before $(document).ready))
// ========================================

function renderTimeline(items) {
    if (!timelineState.list) {
        console.warn('[renderTimeline] timelineState.list not initialized');
        return;
    }

    if (!items || !items.length) {
        if (timelineState.badge) {
            timelineState.badge.attr('class', mapStatusBadgeClass()).text('Belum diajukan');
        }
        if (timelineState.status) {
            timelineState.status.text('Proses persetujuan belum dimulai.');
        }
        if (timelineState.remark) {
            timelineState.remark.text('-');
        }
        timelineState.list.html('<div class="text-muted small py-2">Timeline masih kosong.</div>');
        return;
    }

    const latest = getLatestTimelineStep(items);
    const latestLabel = formatStatusLabel(latest?.requestStatus);
    if (timelineState.badge) {
        timelineState.badge.attr('class', mapStatusBadgeClass(latest?.requestStatus)).text(latestLabel);
    }
    if (timelineState.status) {
        timelineState.status.text(`${latestLabel} oleh ${latest?.roleName ?? '-'}`);
    }
    if (timelineState.remark) {
        timelineState.remark.text(latest?.notes || 'Tidak ada catatan.');
    }

    const html = items.map(function (step) {
        const statusLabel = formatStatusLabel(step?.requestStatus);
        const badgeClass = mapStatusBadgeClass(step?.requestStatus);
        const actionTime = step?.actionTime || step?.reqTime;
        return `
            <div class="timeline-item">
                <div class="d-flex justify-content-between align-items-center mb-1">
                    <span class="${badgeClass}">${statusLabel}</span>
                    <span class="small text-muted">${formatTimelineDate(actionTime)}</span>
                </div>
                <div class="small fw-semibold">${step?.roleName ?? '-'}</div>
                <div class="text-muted small mb-1">${step?.actionByName ?? ''}</div>
                <p class="text-muted small mb-0">${step?.notes ? step.notes : ''}</p>
            </div>`;
    }).join('');

    timelineState.list.html(html);
}

function mapStatusBadgeClass(status) {
    const classes = {
        APPROVED: 'badge text-bg-success',
        REJECTED: 'badge text-bg-danger',
        REVISION: 'badge text-bg-warning text-dark',
        WAITING: 'badge text-bg-warning text-dark',
        READY_TO_PRINT: 'badge text-bg-primary',
        CLOSED: 'badge text-bg-secondary',
        DRAFT: 'badge text-bg-secondary'
    };
    const key = (status || '').toUpperCase();
    return classes[key] || 'badge text-bg-secondary';
}

function formatStatusLabel(status) {
    if (!status) {
        return 'PENDING';
    }
    return status.replace(/_/g, ' ').toUpperCase();
}

function formatTimelineDate(value) {
    if (!value) {
        return '-';
    }
    const date = new Date(value);
    if (Number.isNaN(date.getTime())) {
        return '-';
    }
    return date.toLocaleString('id-ID', { day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' });
}

function getLatestTimelineStep(items) {
    for (let i = items.length - 1; i >= 0; i--) {
        if (items[i]?.requestStatus) {
            return items[i];
        }
    }
    return items[items.length - 1];
}

function setupEmployeeSearch() {
    let searchTimeout;
    const searchInput = $('#nik-search');
    const resultsDropdown = $('#custom-search-results');
    
    // Handle input event for search
    searchInput.on('input', function() {
        clearTimeout(searchTimeout);
        const query = $(this).val().trim();
        
        if (query.length < 3) {
            resultsDropdown.removeClass('active').empty();
            return;
        }
        
        searchTimeout = setTimeout(function() {
            searchEmployees(query);
        }, 300);
    });
    
    // Handle click outside to close dropdown
    $(document).on('click', function(e) {
        if (!$(e.target).closest('.input-wrapper').length) {
            resultsDropdown.removeClass('active');
        }
    });
}

// ? Search employees function
async function searchEmployees(query) {
    const resultsDropdown = $('#custom-search-results');
    console.log('[searchEmployees] Triggered with query:', query);
    
    try {
        resultsDropdown.html('<div class="search-item"><div class="spinner-border spinner-border-sm" role="status"></div><span class="ms-2">Mencari...</span></div>');
        resultsDropdown.addClass('active');
        
        const response = await fetch(`/Simper/FindEmployees?q=${encodeURIComponent(query)}`, {
            method: 'GET',
            headers: { 'Content-Type': 'application/json' }
        });
        console.log('[searchEmployees] Response status:', response.status);
        
        if (!response.ok) {
            const text = await response.text();
            console.error('[searchEmployees] Non-OK response:', response.status, text);
            throw new Error(`Gagal memuat data karyawan (${response.status})`);
        }
        
        const result = await response.json();
        const employees = result?.data ?? [];
        
        console.log('[searchEmployees] API payload:', result);
        console.log('[searchEmployees] Found employees count:', employees.length);
        
        if (employees.length === 0) {
            console.warn('[searchEmployees] API returned empty list for query:', query);
            resultsDropdown.html('<div class="search-item text-muted">Tidak ada data ditemukan</div>');
            return;
        }
        
        // Render results
        resultsDropdown.empty();
        employees.forEach(emp => {
            const initial = (emp.nama || 'U').charAt(0).toUpperCase();
            const item = $(`
                <div class="search-item" data-employee='${JSON.stringify(emp)}'>
                    <div class="avatar-char">${initial}</div>
                    <div class="flex-grow-1">
                        <div class="fw-semibold">${emp.nik || '-'} </div>
                        <div class="small text-muted">${emp.nama || '-'}</div>
                        <div class="small text-muted">${emp.departemen || '-'}</div>
                    </div>
                </div>
            `);
             
             item.on('click', function() {
                 const employeeData = JSON.parse($(this).attr('data-employee'));
                 console.log('[searchEmployees] Employee selected from dropdown:', employeeData);
                 selectEmployee(employeeData);
             });
             
             resultsDropdown.append(item);
         });
 
    } catch (error) {
        console.error('[searchEmployees] Error stack:', error);
        resultsDropdown.html('<div class="search-item text-danger">Terjadi kesalahan saat mencari data</div>');
    }
}

function selectEmployee(employee) {
    console.log('[selectEmployee] Employee selected:', employee);
    
    const nik = employee.nik || employee.NIK;
    const nama = employee.nama || employee.Nama;
    const permitId = employee.id || employee.Id;

    $('#nik-search').val(`${nik} - ${nama}`);
    $('#nik').val(nik);
    $('#nama').val(nama);
    $('#departemen').val(employee.departemen || employee.Departemen);
    $('#permit_id').val(permitId || "");
    $('#employee_id').val(nik || "");
    
    var companyId = employee.createdCompanyId || employee.companyId || employee.idPerusahaan;
    console.log('[selectEmployee] Setting company_id:', companyId);
    $('#company_id').val(companyId || "");
    $('#nomor').val(employee.nomor || "");
    $('#custom-search-results').removeClass('active');
    $('#nik').trigger('change');

    if (!$('#tanggal_pengajuan').val()) {
        var today = new Date().toISOString().split('T')[0];
        $('#tanggal_pengajuan').val(today);
    }

    if (window.simper && typeof window.simper.populateData === 'function') {
        window.simper.populateData(employee);
    }
}

async function uploadSimperDocument(file, documentName) {
    const simperId = $('#id').val();
    if (!simperId) {
        throw new Error('Simpan data SIMPER terlebih dahulu sebelum mengunggah dokumen.');
    }

    const payload = {
        SimperId: Number(simperId),
        DocumentName: documentName,
        FileType: file.type || null,
        Filename: file.name
    };

    const formData = new FormData();
    formData.append('Module', 'SIMPER');
    formData.append('Data', JSON.stringify(payload));
    formData.append('File', file);

    const response = await fetch('/Simper/Upload', {
        method: 'POST',
        body: formData
    });

    if (!response.ok) {
        const errorText = await response.text();
        throw new Error(errorText || 'Gagal mengunggah dokumen.');
    }

    const result = await response.json().catch(() => null);
    if (result?.status && result.status !== 200) {
        throw new Error(result.message || 'Gagal mengunggah dokumen.');
    }

    return result;
}

function setupUploader(config) {
    const input = document.getElementById(config.input);
    const zone = document.getElementById(config.zone);
    const preview = document.getElementById(config.preview);
    const icon = zone?.querySelector('i');

    if (!input || !zone || !preview || !icon) return;

    const defaultPreviewText = preview.textContent;
    const setIdleState = () => {
        zone.classList.remove('active');
        preview.textContent = defaultPreviewText || 'Belum ada file';
        preview.className = 'text-muted small d-block';
        icon.className = 'fa-solid fa-cloud-arrow-up fa-2x text-secondary mb-2';
        input.value = '';
        if (config.documentName) {
            completedUploads.delete(config.documentName);
        }
    };
    const setPendingState = (file) => {
        zone.classList.add('active');
        preview.textContent = `${file.name} (akan diunggah saat pengajuan)`;
        preview.className = 'text-warning small d-block';
        icon.className = 'fa-solid fa-clock fa-2x text-warning mb-2';
    };
    const setSuccessState = (label) => {
        zone.classList.add('active');
        preview.textContent = label || 'Dokumen terunggah';
        preview.className = 'text-success fw-semibold small d-block';
        icon.className = 'fa-solid fa-check fa-2x text-success mb-2';
    };
    const startUpload = (file) => {
        zone.classList.add('active');
        preview.textContent = 'Mengunggah...';
        preview.className = 'text-muted small d-block';
        icon.className = 'fa-solid fa-circle-notch fa-spin fa-2x text-primary mb-2';

        return uploadSimperDocument(file, config.documentName)
            .then(() => {
                setSuccessState(file.name);
                delete pendingUploads[config.documentName];
                completedUploads.add(config.documentName);
            })
            .catch(error => {
                console.error('[uploadSimperDocument] Error:', error);
                preview.textContent = error.message || 'Gagal mengunggah dokumen';
                preview.className = 'text-danger small d-block';
                icon.className = 'fa-solid fa-triangle-exclamation fa-2x text-danger mb-2';
                completedUploads.delete(config.documentName);
                Swal.fire('Gagal', error.message || 'Gagal mengunggah dokumen.', 'error');
                throw error;
            });
    };

    const markUploaded = (label) => {
        setSuccessState(label);
        delete pendingUploads[config.documentName];
        completedUploads.add(config.documentName);
    };

    if (config.documentName) {
        uploaderRegistry[config.documentName] = {
            uploadFile: startUpload,
            markPending: setPendingState,
            reset: setIdleState,
            markUploaded: markUploaded
        };
    }

    input.addEventListener('change', function () {
        const file = this.files && this.files[0] ? this.files[0] : null;
        if (!file) {
            if (config.documentName) {
                delete pendingUploads[config.documentName];
                completedUploads.delete(config.documentName);
            }
            setIdleState();
            return;
        }

        if (config.documentName) {
            const hasSimperId = Boolean($('#id').val());
            if (!hasSimperId) {
                pendingUploads[config.documentName] = file;
                completedUploads.delete(config.documentName);
                setPendingState(file);
                this.value = '';
                return;
            }

            delete pendingUploads[config.documentName];
            startUpload(file).catch(() => {});
            this.value = '';
            return;
        }

        zone.classList.add('active');
        preview.textContent = file.name;
        preview.className = 'text-success fw-semibold small d-block';
        icon.className = 'fa-solid fa-check fa-2x text-success mb-2';
    });
}

function processPendingUploads() {
    const entries = Object.entries(pendingUploads);
    if (!entries.length) {
        return Promise.resolve();
    }

    let chain = Promise.resolve();
    entries.forEach(([documentName, file]) => {
        const handler = uploaderRegistry[documentName];
        if (!handler?.uploadFile || !file) {
            return;
        }
        chain = chain.then(() => handler.uploadFile(file));
    });

    return chain.finally(() => {
        Object.keys(pendingUploads).forEach(key => delete pendingUploads[key]);
    });
}

function mapSelectToCheckbox(selectEl, prefix) {
    var val = selectEl.value;
    $(`#${prefix}-full, #${prefix}-restricted, #${prefix}-probation`).prop('checked', false);
    if(val) $(`#${val}`).prop('checked', true);
}

function updateVisibility() {
    const selectedValues = $("input[name='jenis_kendaraan[]']:checked").map(function () { return $(this).val(); }).get();
    const needsSio = selectedValues.some(val => val !== "Light Vehicle");
    const sioUploaderColumn = $('#sioUploader').closest('.col-md-6');

    if (needsSio) {
        $('#masa-berlaku-sio-container').fadeIn();
        sioUploaderColumn.fadeIn();
    } else {
        $('#masa-berlaku-sio-container').fadeOut();
        sioUploaderColumn.fadeOut();
    }
}

function updateSimperVisibility() {
    const selectedVehicles = $(".jenis-kendaraan:checked").map(function () { return $(this).val(); }).get();
    $("#jenis-simper").hide();
    $(".simper-options").hide();
    if (selectedVehicles.length > 0) {
        $("#jenis-simper").fadeIn();
        selectedVehicles.forEach((vehicle) => {
            switch (vehicle) {
                case "Light Vehicle": $("#simper-lv").fadeIn(); break;
                case "Light Truck": $("#simper-lt").fadeIn(); break;
                case "Bus": $("#simper-bus").fadeIn(); break;
                case "Heavy Equipment": $("#simper-he").fadeIn(); break;
                case "Miscellaneous": $("#simper-misc").fadeIn(); break;
            }
        });
    }
}

function getId() {
    var permitId = $('#displayPermitId').text().trim();
    if (!permitId || permitId === "0") return;

    $.ajax({
        url: `/MinePermit/GetId/${permitId}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            console.log('[getId] Response:', response);
            if (response.success && response.permitData) {
                var data = response.permitData;
                if (data.nik && data.nama) $('#nik-search').val(`${data.nik} - ${data.nama}`);

                $('#nik').val(data.nik || "");
                $('#nama').val(data.nama || "");
                $('#nomor').val(data.nomor || "");
                $('#perusahaan').val(data.perusahaan || "");
                $('#departemen').val(data.departemen || "");
                $('#permit_id').val(data.id || "");
                
                var employeeId = data.employeeId || data.nik || "";
                $('#employee_id').val(employeeId);
                console.log('[getId] Setting employee_id:', employeeId);
                
                var companyId = data.companyId || data.idPerusahaan || data.createdCompanyId;
                console.log('[getId] Setting company_id:', companyId);
                $('#company_id').val(companyId || "");
                
                $('#tanggal').val(data.tanggal ? data.tanggal.split('T')[0] : '');
                $('#status_simper').val(data.status || 'WAITING');
                updateMasaAktifFromPermitDate(data.tanggal);
                
                if (!$('#tanggal_pengajuan').val()) {
                    var today = new Date().toISOString().split('T')[0];
                    $('#tanggal_pengajuan').val(today);
                }
            }
        },
        error: function(xhr, status, error) {
            console.error('[getId] Error:', error);
        }
    });
}

function getSimper() {
    var simperId = $('#displayId').text().trim();
    console.log('[getSimper] simperId:', simperId);
    
    if (!simperId || simperId === "0") {
        console.log('[getSimper] No simperId, skipping');
        return;
    }

    // ? Keep button visible for edit/resubmit
    $("#btn_send_request").removeClass('d-none');

    $.ajax({
        url: `/Simper/GetSimperUnit/${simperId}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            console.log('[getSimper] Response:', response);
            
            if (response.status === 200 && response.data && response.data.length > 0) {
                var data = response.data[0];
                console.log('[getSimper] SIMPER data loaded:', data);
                
                $('#id').val(data.id || "");
                $('#employee_id').val(data.employeeId || "");
                $('#req_id').val(data.reqId || "");
                
                $('#nomor_sim').val(data.nomorSim || "");
                if (data.masaBerlaku) {
                    $('#masa_berlaku_sim').val(data.masaBerlaku.split('T')[0]);
                }
                if (data.masaBerlakuSio) {
                    $('#masa_berlaku_sio').val(data.masaBerlakuSio.split('T')[0]);
                }
                
                var permitId = data.permitId || $('#displayPermitId').text().trim();
                if (permitId && permitId !== "0") {
                    console.log('[getSimper] Loading permit data for permitId:', permitId);
                    loadPermitData(permitId);
                }
                
                if (data.tanggal) {
                    $('#tanggal_pengajuan').val(data.tanggal.split('T')[0]);
                }
                
                if (data.reqId) {
                    fetchTimeline(data.reqId);
                }

                $(".jenis-kendaraan").prop("checked", false);
                if (data.kendaraan) {
                    data.kendaraan.split(", ").forEach(k => {
                        $(`.jenis-kendaraan[value='${k}']`).prop("checked", true);
                    });
                }

                $("input[name='simper[]']").prop("checked", false);
                if (data.akses) {
                    data.akses.split(", ").map(s => s.trim()).forEach(s => {
                        $(`input[name='simper[]'][value='${s}']`).prop("checked", true);
                        let prefix = s.split('-')[0];
                        $(`select[onchange*="'${prefix}'"]`).val(s);
                    });
                }

                if (data.jenisSimper) {
                    $(`input[name='jenis_simper'][value='${data.jenisSimper.trim()}']`).prop("checked", true);
                }

                $('#kacamata').prop("checked", (data.kacamata === true || data.kacamata === "true"));
                
                $("#jam_min").val(data.jamMin);
                $("#jam_aktual").val(data.jamAktual);

                $('#status_simper').val(data.status || 'WAITING');
                
                updateVisibility();
                updateSimperVisibility();
                
                if (data.id) {
                    loadUploadedDocuments(data.id);
                }

                console.log('[getSimper] Data loaded successfully');
            } else {
                console.warn('[getSimper] No data returned from API');
            }
        },
        error: function(xhr, status, error) {
            console.error('[getSimper] Error:', error);
            console.error('[getSimper] Response:', xhr.responseText);
        }
    });
}

function loadPermitData(permitId) {
    console.log('[loadPermitData] Loading permit for ID:', permitId);
    
    $.ajax({
        url: `/MinePermit/GetId/${permitId}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            console.log('[loadPermitData] Response:', response);
            if (response.success && response.permitData) {
                var data = response.permitData;
                
                if (data.nik && data.nama) {
                    $('#nik-search').val(`${data.nik} - ${data.nama}`);
                }
                $('#nik').val(data.nik || "");
                $('#nama').val(data.nama || "");
                $('#nomor').val(data.nomor || "");
                $('#perusahaan').val(data.perusahaan || "");
                $('#departemen').val(data.departemen || "");
                $('#permit_id').val(data.id || "");
                
                var employeeId = data.employeeId || data.nik || "";
                $('#employee_id').val(employeeId);
                console.log('[loadPermitData] Setting employee_id:', employeeId);
                
                var companyId = data.companyId || data.idPerusahaan || data.createdCompanyId;
                console.log('[loadPermitData] Setting company_id:', companyId);
                $('#company_id').val(companyId || "");
                
                $('#tanggal').val(data.tanggal ? data.tanggal.split('T')[0] : '');
                updateMasaAktifFromPermitDate(data.tanggal);
                
                console.log('[loadPermitData] Permit data loaded successfully');
            }
        },
        error: function(xhr, status, error) {
            console.error('[loadPermitData] Error:', error);
        }
    });
}

function whenSimperReady(callback) {
    if (window.simper) { callback(window.simper); return; }
    const handler = () => { document.removeEventListener('simperReady', handler); callback(window.simper); };
    document.addEventListener('simperReady', handler);
}

function updateMasaAktifFromPermitDate(dateValue) {
    whenSimperReady(simperInstance => {
        if (typeof simperInstance.setMinePermitDate === 'function') {
            simperInstance.setMinePermitDate(dateValue);
        }
    });
}

function insertData(status) {
    var link = "/Simper/Insert";
    var jenisKendaraan = $('.jenis-kendaraan:checked').map(function(){return $(this).val();}).get();
    var simper = $('input[name="simper[]"]:checked').map(function(){return $(this).val();}).get();
    var jenis_simper = $('input[name="jenis_simper"]:checked').val() || '';
    const shouldNotifyApprover = status === 'WAITING';

    if (simper.length === 0) {
        Swal.fire("Perhatian", "Harap pilih setidaknya satu jenis akses SIMPER.", "warning");
        return;
    }

    const permitIdRaw = $('#permit_id').val();
    const permitId = Number(permitIdRaw);
    if (!permitId) {
        Swal.fire("Perhatian", "Harap pilih karyawan / Mine Permit terlebih dahulu.", "warning");
        return;
    }

    const parseNumber = (value, fallback = 0) => {
        const numericValue = Number(value);
        return Number.isFinite(numericValue) ? numericValue : fallback;
    };

    const companyIdValue = Number($('#company_id').val());
    const normalizedCompanyId = Number.isFinite(companyIdValue) && companyIdValue > 0 ? companyIdValue : null;
    const employeeId = $('#nik').val() || "";
    const simperId = $('#id').val();
    const simperIdNumber = simperId ? Number(simperId) : null;
    
    console.log('[insertData] Collected data:', {
        id: simperIdNumber,
        employeeId: employeeId,
        permitId: permitId,
        companyId: normalizedCompanyId,
        nik: $('#nik').val(),
        status: status
    });

    var formData = {
        Id: simperIdNumber,
        Tanggal: $('#tanggal_pengajuan').val() || null,
        Nomor: $('#nomor').val() || '',
        NomorSim: $('#nomor_sim').val() || null,
        Status: status,
        Kacamata: $('#kacamata').is(':checked'),
        MasaBerlaku: $('#masa_berlaku_sim').val() || null,
        MasaBerlakuSio: $('#masa_berlaku_sio').val() || null,
        Kendaraan: jenisKendaraan.join(", "),
        Akses: simper.join(", "),
        JenisSimper: jenis_simper,
        JamMin: $('#jam_min').val() || null,
        JamAktual: $('#jam_aktual').val() || null,
        PermitId: permitId,
        EmployeeId: employeeId,
        CompanyId: normalizedCompanyId,
        Nik: $('#nik').val() || ""
    };

    // ? Debugging:
    console.log('[insertData] Final form data:', formData);

    $.ajax({
        url: link,
        type: 'POST',
        contentType: 'application/json',
        dataType: 'json',
        data: JSON.stringify(formData),
        success: function (response) {
            console.log('[insertData] Response:', response);
            
            if (response.success) {
                var simperId = response.simperId;
                Swal.fire({
                    title: "Berhasil",
                    text: `Data SIMPER berhasil disimpan (ID: ${simperId}).`,
                    icon: "success",
                    showCancelButton: true,
                    confirmButtonText: "Lihat Data",
                    cancelButtonText: "Tutup"
                }).then((result) => {
                    if (result.isConfirmed) {
                        window.location.href = `/Simper/Detail/${simperId}`;
                    } else {
                        window.location.reload();
                    }
                });
            } else {
                Swal.fire("Gagal", response.message || "Terjadi kesalahan saat menyimpan data.", "error");
            }
        },
        error: function (xhr, status, error) {
            console.error('[insertData] Error:', error);
            Swal.fire("Gagal", "Terjadi kesalahan saat menyimpan data.", "error");
        }
    });
}
