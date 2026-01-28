const permit = {
    init: () => {
        permit.find();
        if (![1, 8, 9].includes(app.profile.session.activeRoleId)) {
            $("#div_request .btn").addClass("d-none");
            $("#div_request").html(`<span class="text-warning-900 fw-bold text-end">Untuk pengajuan Permit melalui Admin Departemen masing-masing</span>`);
        }
    },
    find: () => {
        let status = $("#status").val();
        //console.log("status:", status);
        // Hancurkan DataTable yang sudah ada (jika ada)
        if ($.fn.dataTable.isDataTable('#dataTable')) {
            $('#dataTable').DataTable().destroy();
        }
        const table = new DataTable('#dataTable', {
            // "scrollX": true,
            "sort": false,
            "processing": true,  // Menampilkan indikator loading
            "serverSide": true,  // Enable server-side processing
            "ajax": {
                "url": "MinePermit/Gets/Page",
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
                        let url = `/MinePermit/Create/${data}`;
                        if (row.pengajuan == "MINE_PERMIT_VISITOR") {
                            url = `/MinePermit/CreateOther/${data}`
                        }
                        return `<div class="d-flex align-items-center justify-content-center flex-wrap gap-16">
                        <a href="${url}" class="w-32-px h-32-px bg-success-focus text-success-main rounded-circle d-inline-flex align-items-center justify-content-center">
                            <iconify-icon icon="lucide:edit"></iconify-icon>
                        </a>                        
                        <a href="javascript:void(0)" class="w-32-px h-32-px bg-warning-focus text-warning-main rounded-circle d-inline-flex align-items-center justify-content-center" onclick="permit.fetchWorkflow('${row.reqId}', this)">
                            <iconify-icon icon="hugeicons:flowchart-02" class="icon_workflow"></iconify-icon>
                            <iconify-icon icon="svg-spinners:wind-toy" class="loading_workflow fs-4 d-none"></iconify-icon>
                        </a>
                        <a href="javascript:void(0)" class="w-32-px h-32-px bg-danger-focus text-danger-main rounded-circle d-inline-flex align-items-center justify-content-center" onclick="permit.cancel('${row.id}', this)">
                            <iconify-icon icon="mdi:archive-cancel" class="icon_cancel"></iconify-icon>
                            <iconify-icon icon="svg-spinners:wind-toy" class="loading_workflow fs-4 d-none"></iconify-icon>
                        </a>
                        </div>`;
                        /*`<a href="javascript:void(0)" class="w-32-px h-32-px bg-danger-focus text-danger-main rounded-circle d-inline-flex align-items-center justify-content-center">
                            <iconify-icon icon="mingcute:delete-2-line"></iconify-icon>
                        </a>`*/
                    }
                },
                /*{ "data": "id" },*/
                {
                    "data": "tanggal",
                    render: function (data, type, row, meta) {
                        return `<div class="fw-bold">${helper.capitalizeWord(row.pengajuan.replaceAll("_", " "))}</div>
                        <div class="fw-bold mb-4 text-success-600">${row.nomor}</div>
                        <div>${helper.format_yyyy_mm_dd(data)}</div>
                        `;
                    }
                },
                /*{ "data": "nomor" },
                {
                    data: "pengajuan",
                    render: function (data, type, row, meta) {
                        return helper.capitalizeWord(data.replaceAll("_", " "));
                    }
                },*/
                {
                    data: "status",
                    render: function (data, type, row, meta) {
                        // console.log(data)
                        let el = statusColor.find(x => x.name == data);

                        return `<div class="${el ? el.class : "" }">
                                <div class="d-flex gap-10">
                                    <div>
                                        <div class="${el ? el.color : ""} mb-8">${data ? helper.capitalizeWord(data.replaceAll("_", " ")) : "-"} by</div>
                                        <div class="${el ? el.color : ""}">${row.roleName ? helper.capitalizeWord(row.roleName).replaceAll("Superintendent", "Supt") : "&nbsp;"}</div>
                                    </div>
                                </div>
                            </div>`;
                    }
                },
                //{ "data": "nik" },
                {
                    "data": "nama",
                    "render": function (data, type, row, meta) {
                        return `<div class="fw-bold">${data}</div>${row.nik}`;
                    }
                },
                {
                    "data": "perusahaan",
                    render: function (data, type, row, meta) {
                        return `<span class="fw-bold">${data ? data.toUpperCase() : "-"}</span><br />
                        <span class="fst-italic">${row.departemen ? helper.capitalizeWord(row.departemen) : "-"}</span>`;
                    }
                },
                /*{
                    "data": "departemen",
                    render: function (data, type, row, meta) {
                        return data ? helper.capitalizeWord(data) : "-";
                    }
                },*/
                {
                    data: "actionBy",
                    render: function (data, type, row, meta) {
                        return `<span class="fw-bold">${data ? data.toUpperCase() : "-"}</span><br />
                        <span class="fst-italic">${row.departemen ? helper.capitalizeWord(row.departemen) : "-"}</span>`;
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
    fetchWorkflow: async (reqId, el) => {
        $(el).find(".loading_workflow").removeClass("d-none");
        $(el).find(".icon_workflow").addClass("d-none");

        const response = await fetch("/RequestApproval/Gets/ByReq/" + reqId, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const res = await response.json();
            console.log("res:", res);
            $("#list_workflow").empty();
            $("#loading_icon").css("visibility", "hidden");
            $(el).find(".loading_workflow").addClass("d-none");
            $(el).find(".icon_workflow").removeClass("d-none");
            if (res.status == 200) {
                let beforeApproval = res.data[res.data.length - 2];
                //console.log("beforeApproval:", beforeApproval);
                if (beforeApproval.requestStatus == 'REVISION') {
                    $("#list-notes").removeClass("d-none");
                    $("#action_before").html(`${beforeApproval.requestStatus} action before by ${beforeApproval.roleName} [${beforeApproval.actionByName}]`)
                    $("#reason_notes").val(beforeApproval.notes);

                    $("#btn_complete").removeClass("d-none");
                    $("#list_approval_process").addClass("d-none");

                    $(".upload_document").removeClass("d-none");
                } else if (beforeApproval.requestStatus == 'REJECTED') {
                    $("#list-notes").removeClass("d-none");
                    $("#action_before").html(`${beforeApproval.requestStatus} action before by ${beforeApproval.roleName} [${beforeApproval.actionByName}]`)
                    $("#reason_notes").val(beforeApproval.notes);

                    $("#btn_complete").removeClass("d-none");
                    $("#list_approval_process").addClass("d-none");
                    $("#btn_complete").text("Closed").addClass("text-danger, btn-outline-danger-600");

                    $(".upload_document").removeClass("d-none");
                    console.log("==>>", permit)
                    //let el = statusColor.find(x => x.name == permit.row.status);
                    //$("#status").html(`<span class="${el.class}">${permit.row.data.status} action by ${permit.row.data.actionBy} for Closed Confirm</span>`);
                } else {
                    $("#btn_complete").addClass("d-none");
                    $("#list_approval_process").removeClass("d-none");

                    $(".upload_document").addClass("d-none");
                }

                res.data.forEach((item) => {
                    let el = statusColor.find(x => x.name == item.requestStatus);
                    //console.log("item:", item)
                    const listItem = `<li class="tl-item" ng-repeat="item in retailer_history">
                        <div class="timestamp">
                            ${helper.format_date_full(new Date(item.reqTime))}
                        </div>
                        <div class="item-title ${el.color}">${helper.capitalizeWord(item.requestStatus.replaceAll("_", " "))} by ${item.roleName}<br />
                            <div class="timestamp2">
                                ${item.actionTime ? helper.format_date_full(new Date(item.actionTime)) : ""}
                            </div>
                        </div >
                        <div class="item-detail reason text-md">${item.notes ? "notes: " + item.notes : " "}</div>
                    </li>`;
                    $('#list_workflow').append(listItem);
                });
                
                /*if (res.data[res.data.length - 1].status == 'READY_TO_PRINT') {
                    alert("print")
                    $("#print_li").removeClass("d-none");
                } else {
                    $("#print_li").addClass("d-none");
                }*/
                let approved = res.data.findLast((d) => d.requestStatus != "READY_TO_PRINT" && d.requestStatus == "APPROVED");
                res.data.sign = approved;
                $("#modal .modal-header").text("Progress: " + res.data[0].nama + " ~ " + res.data[0].nomor);
                $("#modal").modal('show');
            }
        }
    },
    cancel: async (id) => {
        let param = {
            Id: id
        }
        Swal.fire({
            title: "Are you sure cancel?",
            text: "Are you sure you want to cancel your permit application",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "Yes, cancel it!"
        }).then(async (result) => {
            if (result.isConfirmed) {
                const response = await fetch("/MinePermit/Cancel", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify(param),
                });
                if (response.ok) {
                    const result = await response.json();
                    if (result.status == 200) {
                        permit.find();
                        Swal.fire({
                            title: "Cancel!",
                            text: "Your permit request has been canceled.",
                            icon: "success"
                        });
                    } else {
                        Swal.fire({
                            icon: "error",
                            title: "Oops...",
                            text: "Something went wrong!",
                        });
                    }                    
                } else {

                }
                
            }
        });
    }
}

$(document).ready(function () {
    permit.init();
});