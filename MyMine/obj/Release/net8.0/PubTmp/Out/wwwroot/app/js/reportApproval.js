const report = {
    data: {
        session: {}
    },
    init: () => {
        var sessionData = JSON.parse(document.getElementById('data_request').getAttribute('data-session'));
        let date = new Date();
        let lastDate = helper.format_yyyy_mm_dd_date(helper.lastDayOfMonth(new Date().getFullYear(), new Date().getMonth()));
        
        if (sessionData) {
            report.data.session = sessionData;
            $("#filter_date").flatpickr({
                mode: "range",
                dateFormat: "Y-m-d",
                defaultDate: [helper.format_yyyy_mm_dd(new Date(date.getFullYear(), date.getMonth(), 1)), lastDate],
                onClose: function (selectedDates, dateStr, instance) {
                    //...
                    console.log(sessionData, helper.format_yyyy_mm_dd(selectedDates[0]), selectedDates[1]);
                    report.find(sessionData, helper.format_yyyy_mm_dd(selectedDates[0]), helper.format_yyyy_mm_dd(selectedDates[1]))
                },
            });
            let dateRange = $("#filter_date").val().split(" to ");
            report.find(sessionData, dateRange[0], dateRange[1]);
        }
    },
    find: (sessionData, startDate, endDate) => {
        let url = "ReportApproval/Gets/Page";
        if ($.fn.dataTable.isDataTable('#dataTable')) {
            $('#dataTable').DataTable().destroy();
        }
        const table = new DataTable('#dataTable', {
            // "scrollX": true,
            "sort": false,
            "processing": true,  // Menampilkan indikator loading
            "serverSide": true,  // Enable server-side processing
            "ajax": {
                "url": url,
                "type": "GET",
                /*"headers": {
                    "Authorization": "Bearer " + token
                },*/
                "data": function (d) {
                    return {
                        PageNumber: (d.start / d.length) + 1,  // Halaman yang diminta
                        PageSize: d.length,                    // Jumlah data per halaman
                        Draw: d.draw,
                        Search: d.search.value ?? "",
                        reqRoleId: report.data.session.activeRoleId,
                        createdCompanyId: report.data.session.activeCompanyId,
                        startDate: startDate,
                        endDate: endDate,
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
                },
            },
            "columns": [
                {
                    "data": "tanggal",
                    render: function (data, type, row, meta) {
                        return `<div class="fw-bold">${helper.format_yyyy_mm_dd(data)}</div>
                        <div class="fw-bold mb-4 text-success-600">${row.nomor}</div>
                        `;
                    }
                },
                {
                    "data": "tanggal",
                    render: function (data, type, row, meta) {
                        return `<div class="fw-bold">${helper.capitalizeWord(row.pengajuan.replaceAll("_", " "))}</div>
                        `;
                    }
                },
                {
                    "data": "nama",
                    render: function (data, type, row, meta) {
                        return `<div class="fw-bold">${row.nama.toUpperCase() }</div>
                        <div class="fst-italic">${row.nik}</div>
                        `;
                    }
                },
                {
                    "data": "perusahaan",
                    render: function (data, type, row, meta) {
                        return `<div class="fw-bold">${row.perusahaan.toUpperCase()}</div>
                        <div class="fst-italic">${row.departemen.toUpperCase()}</div>
                        `;
                    }
                },
                {
                    "data": "reqStatus",
                    render: function (data, type, row, meta) {
                        let el = statusColor.find(x => x.name == data);
                        return `<div class="${el ? el.class : "" }">
                            <div class="${el ? el.color : ""} mb-8">${row.reqStatus.toUpperCase()}</div>
                            <div class="${el ? el.color : ""} fw-bold mb-4 text-sm">${helper.format_date_full(new Date(row.reqTime))}</div>
                        </div>
                        `;
                    }
                },
                {
                    "data": "notes",
                    render: function (data, type, row, meta) {
                        let el = statusColor.find(x => x.name == data);
                        return `<div class="fw-bold">${row.notes ? helper.capitalizeWord(row.notes.replaceAll("_", " ")) : "-"}</div>
                        `;
                    }
                },
                {
                    "data": "tanggal",
                    render: function (data, type, row, meta) {
                        return `<div class="fw-bold">${row.actionByName ? row.actionByName.toUpperCase() : ""}</div>
                        <div class="fst-italic">${row.actionBy ? helper.capitalizeWord(row.actionBy.replaceAll("_", " ")) : ""}</div>
                        <div class="fst-italic">${row.actionTime ? helper.format_date_full(new Date(row.actionTime)) : ""}</div>
                        `;
                    }
                },
            ]
        });
    },
    exportExcel: () => {
        $("#icon_export").addClass("d-none");
        $("#icon_loader").removeClass("d-none");
        let dateRange = $("#filter_date").val().split(" to ");
        const request = {
            StrStartDate: dateRange[0],
            StrEndDate: dateRange[1],
            ReqRoleId: report.data.session.activeRoleId,
            CreatedCompanyId: report.data.session.activeCompanyId,
        };

        fetch('/ReportApproval/Export/Excel', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(request)
        })
            .then(response => {
                $("#icon_export").removeClass("d-none");
                $("#icon_loader").addClass("d-none");
                if (!response.ok) throw new Error("Gagal export file");
                return response.blob();
            })
            .then(blob => {
                let time = new Date();
                const url = window.URL.createObjectURL(blob);
                const a = document.createElement('a');
                a.href = url;
                a.download = `Export-${helper.format_yyyy_mm_dd(time)}-${time.getHours()}${time.getMinutes()}.xlsx`;
                document.body.appendChild(a);
                a.click();
                a.remove();
            })
            .catch(err => alert(err));
    }
}

$(() => {
    report.init();
});