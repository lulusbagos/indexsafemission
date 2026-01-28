var user = {
    init: function () {
        const table = new DataTable('#dataTable', {
            "processing": true,  // Menampilkan indikator loading
            "serverSide": true,  // Enable server-side processing
            "ajax": {
                "url": "Users/gets/page",
                "type": "GET",
                /*"headers": {
                    "Authorization": "Bearer " + token
                },*/
                "data": function (d) {
                    console.log("param:", d.search);
                    return {
                        PageNumber: (d.start / d.length) + 1,  // Halaman yang diminta
                        PageSize: d.length,                    // Jumlah data per halaman
                        Draw: d.draw,
                        Search: d.search.value ?? "",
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
                //{ "data": "id" },
                { "data": "employeeId" },
                {
                    "data": "fullName",
                    "render": function (data, type, row, meta) {
                        return `<div>${row.fullName}</div><div class="fst-italic">${row.email}</div>`;
                    }
                },
                {
                    "data": "companyName",
                    "render": function (data, type, row, meta) {
                        return `<div>${row.companyName}</div><div class="fst-italic">${row.department}</div>`;
                    }
                },
                {
                    "data": "roleName",
                    "render": function (data, type, row, meta) {
                        /*let html = "", i = 0, bgArray = ["bg-dark-primary-gradient", "bg-dark-success-gradient",
                            "bg-dark-lilac-gradient", "bg-dark-danger-gradient", "bg-dark-warning-gradient"];

                        data.forEach((d) => {
                            html = html + `<span class="badge text-sm fw-semibold ${bgArray[i]} px-20 py-9 radius-4 text-white">${d.roleName}</span>`;
                            i++;
                        });
                        return `<div class="d-flex gap-3">${html}</div>`;*/
                        return `<div>${row.workflowName}</div><div class="fst-italic">${row.moduleName}</div>`;
                    }
                },
                {                             // Kolom kesembilan untuk action
                    "targets": 8,
                    "data": "id",
                    "render": function (data, type, row, meta) {
                        return `<div class="d-flex align-items-center justify-content-center flex-wrap gap-16">
                        <a href="javascript:void(0)" class="w-32-px h-32-px bg-primary-light text-primary-600 rounded-circle d-inline-flex align-items-center justify-content-center">
                            <iconify-icon icon="iconamoon:eye-light"></iconify-icon>
                        </a>
                        <a href="javascript:void(0)" class="w-32-px h-32-px bg-success-focus text-success-main rounded-circle d-inline-flex align-items-center justify-content-center">
                            <iconify-icon icon="lucide:edit"></iconify-icon>
                        </a>
                        <a href="javascript:void(0)" class="w-32-px h-32-px bg-danger-focus text-danger-main rounded-circle d-inline-flex align-items-center justify-content-center">
                            <iconify-icon icon="mingcute:delete-2-line"></iconify-icon>
                        </a>
                        </div>`;
                    }
                },
            ],
            "pageLength": 5,          // Menentukan panjang halaman default
            "pagingType": "simple_numbers", // Tipe pagination
            "lengthMenu": [5, 10, 25, 50], // Menu untuk memilih jumlah data per halaman
            "language": {
                "search": "Cari:"  // Menambahkan label kustom untuk search box
            },
        });
    }
}
$(document).ready(function () {
    user.init();
});