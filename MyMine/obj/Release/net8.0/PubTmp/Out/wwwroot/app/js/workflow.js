var workflow = {
    data: {
        groupColumn: 3,
    },
    init: () => {
        workflow.fetchWorkflow();
        workflow.fetchModule();
        workflow.fetchRole();
    },
    fetchWorkflow: () => {
        // Hancurkan DataTable lama
        $('#dataTable').DataTable().destroy();
        const table = new DataTable('#dataTable', {
            "bPaginate": false,
            "processing": true,  // Menampilkan indikator loading
            "serverSide": true,  // Enable server-side processing
            "ajax": {
                "url": "Workflow/gets",
                "type": "GET",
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
                { "data": "companyId", 'visible': false },
                { "data": "companyName" },
                { "data": "moduleId", 'visible': false },
                { "data": "moduleName" },
                { "data": "workflowName" },
                { "data": "roleName" },
                { "data": "level" },
                {
                    "data": "isByDepartment",
                    "render": function (data, type, row, meta) {
                        return `${data ? "Yes" : "No"}`;
                    }
                },
                /*{                             // Kolom kesembilan untuk action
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
                },*/
            ],
            columnDefs: [{ visible: false, targets: workflow.data.groupColumn }],
            order: [[workflow.data.groupColumn, 'asc']],
            drawCallback: function (settings) {
                var api = this.api();
                var rows = api.rows({ page: 'current' }).nodes();
                var last = null;

                api.column(workflow.data.groupColumn, { page: 'current' })
                    .data()
                    .each(function (group, i) {
                        if (last !== group) {
                            $(rows)
                                .eq(i)
                                .before(
                                    '<tr class="group bg-primary-success-gradient"><td colspan="6">' +
                                    group.replace("_", " ") +
                                    '</td></tr>'
                                );

                            last = group;
                        }
                    });
            }
        });
    },
    fetchModule: async () => {
        const response = await fetch("Workflow/Module/All", {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            let select = $('#module');
            select.append('<option value="" selected>Pilih Module</option>');
            result.forEach(function (d, i) {
                var option = $('<option></option>')
                    .attr('value', d.value)
                    .text(d.name.replace("_", " "));
                select.append(option);
            });
        }
    },
    fetchRole: async () => {
        const response = await fetch("Workflow/Role/All", {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            let select = $('#role');
            select.append('<option value="" disabled selected>Pilih Role</option>');
            result.data.forEach(function (d, i) {
                var option = $('<option></option>')
                    .attr('value', d.id)
                    .text(d.roleName);
                select.append(option);
            });
        }
    },
    onValidate: () => {
        // Reset validasi sebelumnya
        $('#formWorkflow .form-control, #formWorkflow .form-select').removeClass('is-invalid');
        $('#formWorkflow .invalid-feedback').hide();

        var isValid = true;
        // Fungsi untuk memvalidasi format email menggunakan regex
        function validateEmail(email) {
            var re = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
            return re.test(String(email).toLowerCase());
        }

        // Iterasi seluruh elemen dalam form yang memiliki attribute "required"
        $('#formWorkflow [required]').each(function () {
            var $this = $(this);
            if ($this.is(':radio') || $this.is(':checkbox')) {
                // Jika radio atau checkbox, periksa apakah ada yang dipilih
                if ($('input[name="' + $this.attr('name') + '"]:checked').length === 0) {
                    $this.closest('.form-check-radio').find('.invalid-feedback').show();
                    $this.closest('.form-checkbox').find('.invalid-feedback').show();
                    $this.closest('.form-check').addClass('is-invalid');
                    isValid = false;
                }
            } else {
                if ($this.val() === '' || $this.val() === null) {
                    $this.addClass('is-invalid');
                    $this.closest('.is-check').find('.invalid-feedback').show();
                    isValid = false;
                }

                // Validasi email
                if ($this.attr('type') === 'email' && !validateEmail($this.val())) {
                    $this.addClass('is-invalid');
                    $this.closest('.is-check').find('.invalid-feedback').text('Harus diisi dengan email yang valid.').show();
                    isValid = false;
                }
            }
        });

        // Jika form valid
        if (isValid) {
            return true;
        } else {
            return false;
        }
    },
    onSave: async () => {
        let isValid = workflow.onValidate();
        if (isValid) {
            let param = {
                WorkflowName: $("#workflow_name").val(),
                RoleId: $("#role").val(),
                Level: $("#workflow_level").val(),
                ModuleId: $("#module").val(),
                ModuleName: $("#module option:selected").text(),
                WorkflowType: $("input[name='radioType']:checked").val(),
                IsNeedApproval: $('#is_need_approval').prop('checked'),
                IsByDepartment: $('#is_by_department').prop('checked'),
            }

            console.log("data:", param);
            const response = await fetch("Workflow/Save", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(param)
            });
            if (response.ok) {
                const result = await response.json();
                if (result.status == 200) {
                    workflow.fetchWorkflow();
                    Swal.fire({
                        title: "Good job!",
                        text: "Data workflow telah disimpan!!!",
                        icon: "success"
                    });
                } else {
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "Datat gagal disimpan!!!",
                        //footer: '<a href="#">Why do I have this issue?</a>'
                    });
                }
                $('#modalWorkflow').modal('hide');
                console.log(result);
            }
        }
    }
}

$(document).ready(function () {
    workflow.init();
});