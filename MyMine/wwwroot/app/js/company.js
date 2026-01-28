const company = {
    init: () => {
        const table = new DataTable('#dataTable', {
            "processing": true,  // Menampilkan indikator loading
            "serverSide": true,  // Enable server-side processing
            "ajax": {
                "url": "Company/gets/page",  // Ganti dengan URL API Anda
                "type": "GET",
                /*"headers": {
                    "Authorization": "Bearer " + token
                },*/
                "data": function (d) {
                    console.log("param:", d.search);
                    // Kirim parameter untuk paging, DataTables akan mengirimkan parameter "start" dan "length" untuk pagging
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
                /*{ "data": "id" },*/
                { "data": "code" },
                { "data": "companyName" },
                { "data": "description" },
                { "data": "companyEmail" },
                { "data": "status" },
                { "data": "createdBy" },
                { "data": "updatedBy" },
                { "data": "deletedAt" },
                {                             // Kolom kesembilan untuk action
                    "targets": 8,
                    "data": "code",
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
    company.init();
});