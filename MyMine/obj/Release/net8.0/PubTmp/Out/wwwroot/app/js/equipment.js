const equipment = {
    init: () => {
        const table = new DataTable('#dataTable', {
            "processing": true,
            "serverSide": true,
            "ajax": {
                "url": "Equipment/gets/page",
                "type": "GET",
                "data": function (d) {
                    return {
                        PageNumber: (d.start / d.length) + 1,
                        PageSize: d.length,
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
                {
                    "data": "eqpNumber",
                    render: function (data, type, row, meta) {
                        return `<span>${data}</span><br /><span>${row.plateNumber}</span>`;
                    }
                },
                { "data": "eqpCategory" },
                { "data": "eqpType" },
                {
                    "data": "eqpModel",
                    render: function (data, type, row, meta) {
                        return `<span>${data}</span><br /><span>${row.eqpProduct} - ${row.yearProduction}</span>`;
                    }
                },
                { "data": "companyOwner" },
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
    },
}

$(document).ready(function () {
    equipment.init();
});