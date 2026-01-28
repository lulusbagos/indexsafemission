var requestApproval = {
    data: {
        dataTable: "",
        session: {},
        result: [],
        count: 0,
    },
    init: async () => {
        var sessionData = JSON.parse(document.getElementById('data_request').getAttribute('data-session'));
        console.log("sessionData:", sessionData);
        if (sessionData.activeRoleId) {
            requestApproval.data.session = sessionData;
            if ([5, 6, 7, 14].includes(sessionData.activeRoleId)) {
                $("#btn_approved").removeClass("d-none");
            } else {
                $("#btn_approved").addClass("d-none");
            }
        }
        await requestApproval.fetchTableRequest();
    },
    fetchTableRequest: async () => {
        if ($.fn.dataTable.isDataTable('#dataTable')) {
            $('#dataTable').DataTable().destroy();
        }
        requestApproval.data.dataTable = new DataTable('#dataTable', {
            // "scrollX": true,
            "sort": false,
            "processing": true,  // Menampilkan indikator loading
            "serverSide": true,  // Enable server-side processing
            "ajax": {
                "url": "RequestApproval/Gets/Page",
                "type": "GET",
                "data": function (d) {
                    return {
                        PageNumber: (d.start / d.length) + 1,  // Halaman yang diminta
                        PageSize: d.length,                    // Jumlah data per halaman
                        Draw: d.draw,
                        Search: d.search.value ?? "",
                        ReqStatus: $("#status").val(),
                    };
                },
                "dataSrc": function (json) {
                    requestApproval.data.result = json.data;
                    //console.log("dataSrc:", requestApproval.data.result);
                    return json.data;  // Ensure the data format is correct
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
                {
                    "data": "requestApprovalId",
                    "render": function (data, type, row, meta) {
                        let actionLink = `<div class="d-flex align-items-center justify-content-center flex-wrap gap-16">
                            
                        </div>`;
                        if (row.module == "PERMIT") {
                            actionLink = `<a href="/RequestApproval/Detail/${data}" class="w-32-px h-32-px bg-success-focus text-success-main rounded-circle d-inline-flex align-items-center justify-content-center">
                                <iconify-icon icon="lucide:edit"></iconify-icon>
                            </a>`;
                        } else if (row.module.toUpperCase() == "SIMPER") {
                            actionLink = `<a href="/Simper/Approval?id=${row.docIdString}&permitId=${row.docId}" class="w-32-px h-32-px bg-success-focus text-success-main rounded-circle d-inline-flex align-items-center justify-content-center">
                                <iconify-icon icon="lucide:edit"></iconify-icon>
                            </a>`;
                        } else if (row.module == "COMMISSIONING") {
                            actionLink = `<a href="/RequestApproval/DetailCommissioning/${data}" class="w-32-px h-32-px bg-success-focus text-success-main rounded-circle d-inline-flex align-items-center justify-content-center">
                                <iconify-icon icon="lucide:edit"></iconify-icon>
                            </a>`;
                        } else if (row.module == "SPECIAL_PERMIT") {
                            actionLink = `<a href="/RequestApproval/DetailSpecialPermit/${data}" class="w-32-px h-32-px bg-success-focus text-success-main rounded-circle d-inline-flex align-items-center justify-content-center">
                                <iconify-icon icon="lucide:edit"></iconify-icon>
                            </a>`;
                        }
                        return `<div class="d-flex align-items-center justify-content-center flex-wrap gap-16">
                            ${actionLink}
                        </div>`;
                        /*return `<div class="d-flex align-items-center justify-content-center flex-wrap gap-16">
                            <a href="javascript:void(0)" class="w-32-px h-32-px bg-primary-light text-primary-600 rounded-circle d-inline-flex align-items-center justify-content-center">
                                <iconify-icon icon="iconamoon:eye-light"></iconify-icon>
                            </a>
                            <a href="/RequestApproval/Detail/${data}" class="w-32-px h-32-px bg-success-focus text-success-main rounded-circle d-inline-flex align-items-center justify-content-center">
                                <iconify-icon icon="lucide:edit"></iconify-icon>
                            </a>
                            <a href="javascript:void(0)" class="w-32-px h-32-px bg-danger-focus text-danger-main rounded-circle d-inline-flex align-items-center justify-content-center">
                                <iconify-icon icon="mingcute:delete-2-line"></iconify-icon>
                            </a>
                            </div>`;*/
                    }
                },
                {
                    "data": "module",
                    "visible": false, // Hide the `module` column
                },
                {
                    "title": `<div class="d-flex gap-10">
                            ${ [5, 6, 7, 14].includes(requestApproval.data.session.activeRoleId) ? `<div class="form-check style-check d-flex align-items-center">
                                <input class="form-check-input radius-4 border border-neutral-500" type="checkbox" name="checkAll" id="checkAll" value="checkAll">
                            </div>`: ``}                            
                            <label for="checkAll" class="text-primary-light mb-0">${ [5, 6, 7, 14].includes(requestApproval.data.session.activeRoleId) ? `Check All` : `Req Id` }</label>
                        </div>`,
                    "data": "reqId",
                    "render": function (data, type, row, meta) {
                        //return `<div class="fw-semibold"">${data}</div><div>${helper.format_date_fullmonth_witout_time(new Date(row.tanggal))}</div>`
                        return `<div class="d-flex gap-10">
                            ${ [5, 6, 7, 14].includes(requestApproval.data.session.activeRoleId) ? `<div class="form-check style-check d-flex align-items-center">
                                <input class="form-check-input radius-4 border border-neutral-500 row-check" type="checkbox" name="row_req_approval" id="${data}" value="${row.requestApprovalId}">
                            </div>` : ``}
                            <label for="${data}" class="text-primary-light mb-0">${data}</label>
                        </div><div>${helper.format_yyyy_mm_dd(row.reqTime)}</div>`;
                    }
                },
                {
                    "data": "pengajuan",
                    "render": function (data, type, row, meta) {
                        if (row.module == "SPECIAL_PERMIT") {
                            return `<div class="fw-semibold">${data ? data.replaceAll("_", " ") : "-"}</div>
                                <div class="fst-italic">${helper.capitalizeWord(row.tipePengajuan.replaceAll("_", " "))}</div >`
                        }
                        return `<div class="fw-semibold">${data ? data.replaceAll("_", " ") : "-"}</div>
                        <div class="fst-italic">${helper.capitalizeWord(row.tipePengajuan ?? "-")} ${row.module == "COMMISSIONING" ? `/ ${row.equipmentNo}` : "" }</div>`;
                    }
                },
                {
                    "data": "status",
                    "render": function (data, type, row, meta) {
                        let el = statusColor.find(x => x.name == data);
                        let el2 = statusColor.find(x => x.name == row.requestStatus);
                        let str = row.statusApproval == 'REVISION' ? 'NEED APPROVAL' : data;
                        if (data == row.requestStatus) {
                            return `<div id="status_${row.reqId}" class="${el.class} mb-8">${str.replaceAll("_", " ")}</div>`;
                        }
                        if (row.requestStatus == "READY_TO_PRINT") {
                            return `<div class="position-relative rounded-circle justify-content-center align-items-center">
                                <div id="status_${row.reqId}" class="${el2.class} mb-8">${row.requestStatus.replaceAll("_", " ")}</div><br />
                                <span class="position-absolute top-0 start-50 translate-middle-y rounded-pill bg-danger-600 border-0 w-12-px h-12-px"></span>
                            </div>`;
                        }

                        return `<div class="position-relative rounded-circle justify-content-center align-items-center">
                            <div id="status_${row.reqId}" class="${el ? el.class : ""} mb-8">${str ? str.replaceAll("_", " ") : ""}</div><br />
                            <span class="position-absolute top-0 start-50 translate-middle-y rounded-pill bg-danger-600 border-0 w-12-px h-12-px"></span>
                        </div>`;
                    }
                },
                {
                    "data": "nama",
                    "render": function (data, type, row, meta) {
                        if (row.module == "SPECIAL_PERMIT") {
                            return `<div class="fw-semibold">${row.perusahaan}</div>`
                        }
                        return `<div class="fw-semibold">${data}</div><div>${row.employeeId}</div>`;
                    }
                },
                {
                    "data": "perusahaan",
                    "render": function (data, type, row, meta) {
                        return `<div class="fw-semibold">${data ? data.toUpperCase() : "-"}</div>
                            <div class="fst-italic">${row.departemen ? helper.capitalizeWord(row.departemen) : "-"}</div>`;
                    }
                },
            ],
            "pageLength": 5,          // Menentukan panjang halaman default
            "lengthMenu": [5, 10, 25, 50, 100], // Menu untuk memilih jumlah data per halaman
            "language": {
                "search": "Cari:"  // Menambahkan label kustom untuk search box
            },
            "rowGroup": {
                "dataSrc": "module"  // Group by the 'module' column
            }
        });

        // Event: check/uncheck all
        $('#dataTable thead').on('change', '#checkAll', function () {
            const checked = $(this).is(':checked');
            $('#dataTable tbody input.row-check').prop('checked', checked);
        });

        // Optional: Uncheck #checkAll if any row is unchecked
        $('#dataTable tbody').on('change', 'input.row-check', function () {
            if (!$(this).is(':checked')) {
                $('#checkAll').prop('checked', false);
            } else {
                const allChecked = $('#dataTable tbody input.row-check:checked').length === $('#dataTable tbody input.row-check').length;
                $('#checkAll').prop('checked', allChecked);
            }
        });

    },
    onApproved: async () => {
        $("#loader_approver").removeClass("d-none");
        const checkedValues = helper.getCheckedValues();

        if (checkedValues.length === 0) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Select at least one data to be approved..!!!",
            });
            $("#loader_approver").addClass("d-none");
            return;
        }

        console.log("checkedValues: ", checkedValues);

        const promises = requestApproval.data.result
            .filter(x => checkedValues.includes(x.requestApprovalId.toString()))
            .map(x => requestApproval.sendRequest(x));

        await Promise.all(promises);


        console.log("count:", requestApproval.data.count);

        $("#loader_approver").addClass("d-none");

        if (requestApproval.data.count > 0) {
            requestApproval.onRefresh();
            Swal.fire({
                title: "Good job!",
                text: `Terimakasih atas respon pengajuan sejumlah ${requestApproval.data.count} yang telah dikirim!!!`,
                icon: "success"
            });
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Pengajuan gagal dikirim, terjadi kesalahan system..!!!",
            });
        }
    },
    sendRequest: async (d) => {
        let param = {
            "status": "",
            "department": "",
            "ActionBy": d.actionBy,
            "DocId": d.docId ?? null,
            "DocIdString": d.docIdString ?? null,
            "ReqId": d.reqId,
            "EmployeeId": d.employeeId,
            "Module": d.module,
            "EmployeeName": d.employeeName,
            "RequestStatus": "APPROVED",
        };

        console.log("param:",param)

        try {
            const response = await fetch("/RequestApproval/Request/Create/" + (param.DocId ? param.DocId : param.DocIdString), {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(param)
            });

            if (!response.ok) {
                throw new Error(`HTTP error! Status: ${response.status}`);
            }

            const data = await response.json();
            console.log('Success send request:', data);
            console.log("status", data.data.value.reqId, data.data.value.statusApproval);

            if (data.status === 200 || data.status === 201) {
                console.log("done ", data.data.value.reqId);
                requestApproval.data.count = requestApproval.data.count + 1;
                return true;
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Failed...!",
                    text: `${data.message}..!!!`,
                });
                return false;
            }
        } catch (error) {
            console.error('Error:', error);
            return false;
        }
    },
    onRefresh: () => {
        requestApproval.data.dataTable.columns.adjust().draw();
        let count = parseInt($("#badge_ra").text());
        $("#badge_ra").text(count - parseInt(requestApproval.data.count))
    }
}

$(function () {
    requestApproval.init();
});