const commissioning = {
    init: () => {
        commissioning.fetchModule();
        commissioning.find();
    },
    find: () => {
        let status = $("#status").val();
        if ($.fn.dataTable.isDataTable('#dataTable')) {
            $('#dataTable').DataTable().destroy();
        }
        const table = new DataTable('#dataTable', {
            //"scrollX": true,
            "processing": true,
            "serverSide": true,
            "ajax": {
                "url": "Commissioning/Gets/Page",
                "type": "GET",
                /*"headers": {
                    "Authorization": "Bearer " + token
                },*/
                "data": function (d) {
                    return {
                        PageNumber: (d.start / d.length) + 1,
                        PageSize: d.length,
                        Draw: d.draw,
                        Search: d.search.value ?? "",
                        reqStatus: status
                    };
                },
                "dataSrc": function (json) {
                    // return json.data.data;  // Menyediakan data yang sesuai dengan format DataTables
                    return json.data;
                },
                "beforeSend": function () {
                    // Optional: Tampilkan loader sebelum request dimulai
                },
                "complete": function () {
                    // Optional: Hapus loader setelah request selesai
                },
                "error": function (xhr, error, thrown) {
                    console.error("Error: ", thrown);
                }
            },
            "columns": [
                /*{ "data": "id" },*/
                {
                    "data": "submitionDate",
                    render: function (data, type, row, meta) {
                        return `<bold>${helper.capitalizeWord(row.submissionType.replaceAll("_", " "))}</bold><br />${helper.format_yyyy_mm_dd(data)}`;
                    }
                },
                {
                    data: "status",
                    render: function (data, type, row, meta) {
                        let el = statusColor.find(x => x.name == data);
                        if (data == 'DRAFT') {
                            return `<div class="${el.class}"><div class="${el.color} mb-8">${data ? helper.capitalizeWord(data.replaceAll("_", " ")) : "-"}`;
                        }
                        return `<div class="${el.class}"><div class="${el.color} mb-8">${data ? helper.capitalizeWord(data.replaceAll("_", " ")) : "-"} for approval </div>
                            <div class="${el.color}">${row.roleName ? helper.capitalizeWord(row.roleName).replaceAll("Superintendent", "Supt") : "&nbsp;"}</div>`;
                    }
                },
                {
                    "data": "commissioningAccess",
                    render: function (data, type, row, meta) {
                        return `<div><span class="fw-semibold">${data ? data.replaceAll("_", " ") : "-"}</span></div>`;
                    }
                },
                {
                    "data": "equipmentNo",
                    render: function (data, type, row, meta) {
                        return `<div><span class="fw-semibold">${data ? data : "-"} - ${row.equipmentPlateNo} </span></div>
                            <div class="fst-italic">${row.equipmentCategory ? helper.capitalizeWord(row.equipmentCategory.replaceAll("_", " ")) : "-"}</div>`;
                    }
                },
                {
                    "data": "equipmentMerk",
                    render: function (data, type, row, meta) {
                        return `<div class="fw-semibold">${data ? data : "-"}</div>
                            <div class="fst-italic">${row.equipmentModel ? helper.capitalizeWord(row.equipmentModel.replaceAll("_", " ")) : "-"}</div>`;
                    }
                },
                {
                    "data": "equipmentCompanyName",
                    render: function (data, type, row, meta) {
                        return `<div class="fw-semibold">${data ? data : "-"}</div><div class="fst-italic">${row.equipmentDepartment ? row.equipmentDepartment : "-"}</div>`;
                    }
                },
                {
                    "targets": 8,
                    "data": "id",
                    "render": function (data, type, row, meta) {
                        /*`<a href="javascript:void(0)" class="w-32-px h-32-px bg-danger-focus text-danger-main rounded-circle d-inline-flex align-items-center justify-content-center">
                            <iconify-icon icon="mingcute:delete-2-line"></iconify-icon>
                        </a>`;*/
                        return `<div class="d-flex align-items-center justify-content-center flex-wrap gap-16">
                        <div id="loader_${row.id}" class="spinner-border text-success d-none" role="status">
                            <span class="visually-hidden">Loading...</span>
                        </div>
                        <a id="pdf_${row.id}" href="javascript:void(0)" class="w-32-px h-32-px bg-danger-focus text-danger-main rounded-circle d-inline-flex align-items-center justify-content-center" onclick="commissioning.showPDF('${data}')">
                            <iconify-icon icon="hugeicons:pdf-02"></iconify-icon>
                        </a>
                        <a href="Commissioning/Create/${data}" class="w-32-px h-32-px bg-success-focus text-success-main rounded-circle d-inline-flex align-items-center justify-content-center">
                            <iconify-icon icon="lucide:edit"></iconify-icon>
                        </a>
                        
                        </div>`;
                    }
                },
            ],
            "pageLength": 5,          // Menentukan panjang halaman default
            //"pagingType": "simple_numbers", // Tipe pagination
            "lengthMenu": [5, 10, 25, 50, 100], // Menu untuk memilih jumlah data per halaman
            "language": {
                "search": "Cari:"  // Menambahkan label kustom untuk search box
            },
        });
    },
    fetchModule: async () => {
        const response = await fetch("Workflow/StatusApproval/All", {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            let select = $('#status');
            select.append('<option value="" selected>Pilih Status</option>');
            result.forEach(function (d, i) {
                var option = $('<option></option>')
                    .attr('value', d.value)
                    .text(helper.capitalizeWord(d.name.replaceAll("_", " ")));
                select.append(option);
            });
        }
    },
    showPDF: async (id) => {
        $("#loader_" + id).removeClass("d-none");
        $("#pdf_" + id).addClass("d-none");
        /*fetch(`/Commissioning/Get/PDF/${id}`)
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    let filename = data.path.replaceAll("\\", "~");
                    console.log("filename:", filename);
                    commissioning.onShowFile(filename);
                    *//*document.getElementById('pdfFrame').src = data.path;
                    var myModal = new bootstrap.Modal(document.getElementById('pdfModal'));
                    myModal.show();*//*
                }
            });*/
        const response = await fetch(`/Commissioning/Get/PDF/${id}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            }
        });
        if (response.ok) {            
            const contentType = response.headers.get('Content-Type');
            if (contentType === 'application/pdf') {
                const pdfBlob = await response.blob();
                const pdfUrl = URL.createObjectURL(pdfBlob);
                const pdfViewer = $('<object>')
                    .attr('data', pdfUrl)
                    .attr('type', contentType)
                    .css('width', '100%')
                    .css('height', '100%');
                $('#file-container').empty().append(pdfViewer);
                $('.uploaded-img').addClass('d-none');
                $("#file-container").removeClass("d-none");
                $("#pdfModal").modal('show');
                $("#loader_" + id).addClass("d-none");
                $("#pdf_" + id).removeClass("d-none");
            } else {
                alert('Unsupported file type.');
                $("#loader_" + id).addClass("d-none");
                $("#pdf_" + id).removeClass("d-none");
            }
        }
    },
    onShowFile: async (filename) => {
        //console.log("filename:", filename);
        const response = await fetch('/Attachment/File/ByFilename/' + filename, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            }
        });

        // Mengecek jika response OK
        if (response.ok) {
            $("#pdfModal").modal('show');
            const contentType = response.headers.get('Content-Type');
            const disposition = response.headers.get('Content-Disposition');
            let fileName = 'file';

            if (disposition) {
                fileName = disposition.split('filename=')[1].replace(/"/g, '');
            }
            if (contentType === 'application/pdf') {
                const pdfBlob = await response.blob();
                const pdfUrl = URL.createObjectURL(pdfBlob);
                const pdfViewer = $('<object>')
                    .attr('data', pdfUrl)
                    .attr('type', contentType)
                    .css('width', '100%')
                    .css('height', '100%');
                $('#file-container').empty().append(pdfViewer);
                $('.uploaded-img').addClass('d-none');
                $("#file-container").removeClass("d-none");
            } else {
                alert('Unsupported file type.');
            }
        } else {
            console.log("Failed to fetch file. Response not ok.");
        }
    },
}

$(() => {
    commissioning.init();
});