const specialPermit = {
    init: () => {
        specialPermit.fetchModule();
        specialPermit.fetchActivityType();
        specialPermit.find();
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
                "url": "SpecialPermit/Gets/Page",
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
                {                             // Kolom kesembilan untuk action
                    "targets": 0,
                    "data": "id",
                    "render": function (data, type, row, meta) {
                        return `<div class="d-flex align-items-center justify-content-center flex-wrap gap-16">
                        <a href="/SpecialPermit/Create/${data}" class="w-32-px h-32-px bg-success-focus text-success-main rounded-circle d-inline-flex align-items-center justify-content-center">
                            <iconify-icon icon="lucide:edit"></iconify-icon>
                        </a>
                        <a href="javascript:void(0)" class="w-32-px h-32-px bg-danger-focus text-danger-main rounded-circle d-inline-flex align-items-center justify-content-center">
                            <iconify-icon icon="mingcute:delete-2-line"></iconify-icon>
                        </a>
                        </div>`;
                    }
                },
                {
                    "data": "activityType",
                    render: function (data, type, row, meta) {
                        return `${data.replaceAll("_", " ")} <br />${row.reqId}`;
                    }
                },
                {
                    data: "status",
                    render: function (data, type, row, meta) {
                        let el = statusColor.find(x => x.name == data);
                        return `<div class="${el.class}"><div class="${el.color} mb-8">${data ? helper.capitalizeWord(data.replaceAll("_", " ")) : "-"}</div>
                            <div class="${el.color}">${row.roleName ? helper.capitalizeWord(row.roleName).replaceAll("Superintendent", "Supt") : "&nbsp;"}</div>`;
                    }
                },
                {
                    "data": "issueDate",
                    render: function (data, type, row, meta) {
                        return `${helper.format_yyyy_mm_dd(data)} <br /> ${row.issueTime}`;
                    }
                },
                {
                    "data": "pjoName",
                    "render": function (data, type, row, meta) {
                        return `${data} <br />${row.pjoNik ?? "-"}`;
                    }
                },
                {
                    "data": "implementingContractor",
                    render: function (data, type, row, meta) {
                        return `${data ? helper.capitalizeWord(row.department) : "-"}<br />${data ? helper.capitalizeWord(data) : "-"}`;
                    }
                },
                {
                    data: "startDate",
                    render: function (data, type, row, meta) {
                        let word = "";
                        word = `<div class="fw-semibold text-success">mulai: ${helper.format_date_fullmonth_witout_time(new Date(data))}</div>
                            <div class="fw-semibold text-danger">selesai: ${helper.format_date_fullmonth_witout_time(new Date(row.endDate))}</div>`
                        return word;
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
    fetchActivityType: async () => {
        const response = await fetch("SpecialPermit/JenisKegiatan/All", {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            let select = $('#jenis_kegiatan');
            select.append('<option value="" selected>Pilih Kegiatan</option>');
            result.forEach(function (d, i) {
                var option = $('<option></option>')
                    .attr('value', d.Value)
                    .text(helper.capitalizeWord(d.Name.replaceAll("_", " ")));
                select.append(option);
            });
        }
        
    }
}

$(document).ready(function () {
    specialPermit.init()
});