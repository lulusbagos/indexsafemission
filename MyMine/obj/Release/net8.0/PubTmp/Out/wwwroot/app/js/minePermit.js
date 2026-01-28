const minePermit = {
    data: {
        session: {},
        permit: {},
        empty_element: [],
    },
    init: async () => {
        var sessionData = JSON.parse(document.getElementById('form_permit').getAttribute('data-session'));
        if (sessionData) {
            console.log("sessionData: ", sessionData);
            minePermit.data.session = sessionData;
        }

        // const permitId = helper.getParameterFromPath();
        await minePermit.onInitEventListener();
        await minePermit.fetchCompany();
        await minePermit.fetchLocation();
        var elementData = document.getElementById('data_permit').getAttribute('data-permit');
        if (elementData != "null") {
            var permitData = JSON.parse(elementData);
            console.log("permitData:", permitData);
            minePermit.data.permit = permitData;
            if (permitData) {
                await minePermit.fetchJabatan();
                await minePermit.fetchPermit(permitData);
                await minePermit.fetchDocument(permitData);
                $("#btn_send_request").removeClass("d-none");
                if (permitData.status == "DRAFT") {
                    $("#div_button_action").removeClass("d-none");
                    $("#div_status_action").addClass("d-none");
                } else {
                    let el = statusColor.find(x => x.name == permitData.status);
                    $("#div_button_action").addClass("d-none");
                    $("#div_status_action").removeClass("d-none");
                    $("#div_status_action").text(helper.capitalizeWord(permitData.status) + " approval").addClass(el.class);
                }
                $(".init_hide").show();
            } else {
                $("#div_button_action").removeClass("d-none");
                $(".init_hide").hide();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: "Server error occurred. unable to display data. Please try again later.",
                    //footer: '<a href="#">Why do I have this issue?</a>'
                });
            }
        } else {
            $("#div_button_action").removeClass("d-none");
        }

        $('#foto_ktp').on('change', function () {
            var $this = $(this);
            var $label = $this.closest('label');

            // Periksa apakah ada file yang dipilih
            if (this.files.length > 0) {
                // File dipilih, hapus kelas is-invalid
                $label.removeClass('is-invalid');
                $label.addClass('is-valid'); // Menambahkan kelas is-valid (opsional)

                // Tambahkan teks nama file yang dipilih
                //$label.text("File terpilih: " + this.files[0].name);
            } else {
                // Tidak ada file yang dipilih, tambahkan kelas is-invalid
                $label.addClass('is-invalid');
                $label.removeClass('is-valid'); // Menghapus kelas is-valid

                // Mengatur ulang teks label
                $label.text("Click to upload");
            }
        });
    },
    fetchPermit: async (permit) => {
        console.log("fetch permit:", permit);
        $('#pills-attachment-tab').removeClass('disabled');
        $("#type_permit").removeClass("d-none");
        $("#permit_id").val(permit.id);
        $("#nomor").val(permit.nomor);
        $("#reqid").val(permit.reqId);
        helper.setRadiosChecked("radioRequest", permit.pengajuan);
        helper.setRadiosChecked("radioMinePermit", permit.tipePengajuan);
        $("#nik").val(permit.nik)
        $("#employee_name").val(permit.nama);
        $("#employee_department").val(permit.departemen);        
        $("#employee_position").val(permit.posisi);
        $("#employee_email").val(permit.email);
        $("#work_start_date").val(helper.format_yyyy_mm_dd(permit.mulaiKerja));
        $("#nik_ktp").val(permit.ktp);
        $("#birth_place").val(permit.tmpLahir);
        $("#birth_date").val(helper.format_yyyy_mm_dd(permit.tglLahir));
        $("#religion").val(permit.agama);
        helper.setRadiosChecked("radioGender", permit.kelamin);
        $("#marital_status").val(permit.pernikahan);
        $("#citizen").val(permit.warganegara);
        $("#country").val(permit.negara);
        $("#blood_type").val(permit.darah);
        $("#last_education").val(permit.pendidikan);
        $("#address").val(permit.alamat);
        $("#city").val(permit.kabupaten);
        $("#subdistrict").val(permit.kecamatan);
        $("#village").val(permit.kelurahan);
        $("#province").val(permit.provinsi);
        $("#phone_number").val(permit.noHp);
        $("#whatsapp").val(permit.noWa);
        $("#private_email").val(permit.emailPribadi);
        $("#emergency_phone").val(permit.kontakDarurat);
        $("#emergency_name").val(permit.kontakNama);
        $("#emergency_relation").val(permit.kontakHubungan);
        helper.setCheckboxesChecked("checkAccess", permit.aksesLokasi.split(","));
        if (permit.nilaiInduksi) {
            $("#nilai_induksi").text(`hasil nilai induksi: ${permit.nilaiInduksi}`);
            if (permit.nilaiInduksi <= 50) {
                $("#nilai_induksi").addClass("text-danger")
            } else if (permit.nilaiInduksi <= 70) {
                $("#nilai_induksi").addClass("text-warning-700")
            } else {
                $("#nilai_induksi").addClass("text-success-700")
            }
        }

        if (permit.nomor) {
            $("#identity_register").removeClass("d-none");
        }

        if (permit.aksesLokasi.includes("GHND") || permit.aksesLokasi.includes("BLAST")) {
            $('#attachment_bahan_peledak').removeClass("d-none");
        } else {
            $('#attachment_bahan_peledak').addClass("d-none");
        }
        
        if (permit.tipePengajuan == "PERPANJANGAN") {
            $('#attachment_foto_permit').removeClass('d-none');
        } else {
            $('#attachment_foto_permit').addClass('d-none');
        }

        if (permit.warganegara == "WNA") {
            $("#attachment_wna").removeClass("d-none");
        }

        if (permit.oneDbMcus && permit.oneDbMcus.length > 0) {
            //alert("mcu")
            let html = ``;
            permit.oneDbMcus.forEach((x) => {
                html = `<div id="attachment_mcu_${x.idMcu}" class="d-flex gap-20 my-12">
                    <div>
                        <label for="logo" class="form-label fw-semibold text-primary-light text-sm mb-8">
                        <div class="my-8">Tanggal MCU: ${helper.format_date_fullmonth_witout_time(new Date(x.tglMcu))} - <span class="fst-italic">${x.hasilMcu}</span></div>
                        <div>Keterangan: ${x.ketMcu }</div>
                        </label >
                    </div>
                    <div class="mb-8 upload-container">
                        <button id="btn_${x.idMcu}" class="btn btn-sm btn-outline-success-600 radius-8 px-20 py-11 d-flex align-items-center gap-2" data-url="${x.urlFilePath}" onclick="minePermit.onShowOndb(this)">
                            <iconify-icon icon="solar:download-outline" class="text-xl icon"></iconify-icon> 
                            <iconify-icon icon="svg-spinners:blocks-shuffle-3" class="text-xl loader_file d-none"></iconify-icon> 
                            Unduh File
                        </button>
                    </div>
                </div>`
                $("#attachment_mcu").append(html);
            });
        }

        if (permit.oneDbEmployee) {
            let html = `<div class=" d-inline-flex align-items-center gap-20">
                    <div>
                        <label for="logo" class="form-label fw-semibold text-primary-light text-sm mb-8">Pendukung [pdf] </label>
                    </div>
                    <div class="mb-8 upload-container d-inline-flex align-items-center gap-3">
                        <button id="btn_support" class="btn btn-sm btn-outline-success-600 radius-8 px-20 py-11 d-flex align-items-center gap-2" data-url="${permit.oneDbEmployee.urlFilePath}" onclick="minePermit.onShowOndb(this)">
                            <iconify-icon icon="solar:download-outline" class="text-xl icon"></iconify-icon> 
                            <iconify-icon icon="svg-spinners:blocks-shuffle-3" class="text-xl loader_file d-none"></iconify-icon> 
                            Unduh File
                        </button>
                    </div>
                </div>`;
            $("#attachment_support").html(html)
        }

        setTimeout(() => {
            $("#employee_company").val(permit.companyId);
            $('#employee_company').trigger('change');            
        }, 300)
        
        setTimeout(() => {
            $("#employee_level").val(permit.idJabatan);
            $('#employee_level').trigger('change');
        }, 1000);
        $("#link_induksi").attr("href", permit.inductionLink).text(permit.inductionLink);
    },
    fetchDocument: async (permitData) => {
        const response = await fetch("/MinePermit/Documents/" + permitData.id, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            if (result.status == 200) {
                result.data.forEach(function (d) {
                    let filePath = d.filePath.replace(/\\/g, '~');
                    if (d.documentName == "FOTO") {
                        $.ajax({
                            // url: '/MinePermit/File/ById/' + d.id, // Endpoint yang mengembalikan file
                            url: '/Attachment/File/ByFilename/' + filePath,
                            type: 'GET',
                            xhrFields: {
                                responseType: 'blob'  // Menetapkan tipe respons sebagai 'blob'
                            },
                            success: function (response, status, xhr) {
                                // Mendapatkan nama file dari header atau respons (misalnya jika file di-download)
                                var filename = xhr.getResponseHeader('Content-Disposition')
                                    ? xhr.getResponseHeader('Content-Disposition').split('filename=')[1].replace(/"/g, '')
                                    : 'file';  // Nama default jika tidak ditemukan di header

                                // Mendapatkan Content-Type dari header respons
                                var contentType = xhr.getResponseHeader('Content-Type');
                                
                                if (contentType && contentType.startsWith('image')) {
                                    var imgBlob = response;  // File biner gambar
                                    var imgUrl = URL.createObjectURL(imgBlob);
                                    $('#uploaded-img__preview').attr('src', imgUrl); // Menampilkan gambar
                                    $('.uploaded-img').removeClass('d-none'); // Menampilkan elemen gambar
                                }
                                // Menangani file PDF
                                /*else if (contentType === 'application/pdf') {
                                    var pdfBlob = response;  // File biner PDF
                                    var pdfUrl = URL.createObjectURL(pdfBlob);
                                    var pdfViewer = $('<object>')
                                        .attr('data', pdfUrl)
                                        .attr('type', contentType)
                                        .attr('width', '100%')
                                        .attr('height', '500px');
                                    $('#file-container').empty().append(pdfViewer); // Menampilkan PDF
                                    $('.uploaded-img').removeClass('d-none'); // Menampilkan elemen PDF
                                } else
                                {
                                    console.log("contentType:", contentType)
                                    console.log("contentType:", contentType)
                                    alert('Unsupported file type.');
                                }*/
                            },
                            error: function (xhr, status, error) {
                                // Log status dan error untuk debugging
                                //console.error("AJAX Error Status:", status);
                                //console.error("AJAX Error Response Text:", xhr.responseText); // Jika ada pesan dari server
                                console.error("AJAX Error Code:", xhr.status); // Kode status HTTP
                                //console.error("AJAX Error Text:", error); // Pesan error spesifik

                                // Jika status error 404, beri informasi bahwa file tidak ditemukan
                                if (xhr.status === 404) {
                                    Swal.fire({
                                        icon: "error",
                                        title: "Oops...",
                                        text: "File not found. Please check the filename of " + d.filename,
                                        //footer: '<a href="#">Why do I have this issue?</a>'
                                    });
                                } else if (xhr.status === 500) {
                                    Swal.fire({
                                        icon: "error",
                                        title: "Oops...",
                                        text: "Server error occurred. Please try again later.",
                                        //footer: '<a href="#">Why do I have this issue?</a>'
                                    });
                                } else {
                                    Swal.fire({
                                        icon: "error",
                                        title: "Oops...",
                                        text: "Error loading file: " + error,
                                        //footer: '<a href="#">Why do I have this issue?</a>'
                                    });
                                }
                            }
                        });
                    }
                    $('#' + d.documentName).removeClass("d-none").addClass('text-success').text("File uploaded successfully.");
                    $('#show_' + d.documentName).attr('onclick', 'minePermit.onShowFile("' + filePath + '")').removeClass("d-none");
                });
            }
        }
    },
    onInitEventListener: async () => {
        // Fungsi untuk menghapus gambar yang diunggah
        $(".uploaded-img__remove").on("click", function () {
            $("#upload-file").val("");
            $(".uploaded-img").addClass("d-none");
        });

        // Periksa radio permit ketika halaman dimuat
        if ($('#request_normal').is(':checked')) {
            $('#type_permit').removeClass('d-none');
            $('#type_permit').addClass("form-check-radio");
            $('#rd_request_baru').attr('required', true);
        }

        // Periksa radio perpanjangan ketika halaman dimuar
        if ($('#rd_request_perpanjangan').is(':checked')) {
            $('#attachment_foto_permit').removeClass('d-none');
        } else {
            $('#attachment_foto_permit').addClass('d-none');
        }

        // Event listener ketika radio button berubah
        $('input[name="radioRequest"], input[name="radioMinePermit"]').on('change', function () {
            // Jika radio button "rd_request_baru" dipilih
            if ($('#request_normal').is(':checked')) {
                $('#type_permit').removeClass('d-none'); // Tampilkan #type_permit
                $('#type_permit').addClass("form-check-radio");
                $('#rd_request_baru').attr('required', true);
            } else {
                $('#type_permit').addClass('d-none'); // Sembunyikan #type_permit
                $('#type_permit').removeClass("form-check-radio");
                $('#rd_request_baru').removeAttr('required');
                $('input[name="radioMinePermit"]').prop('checked', false);
            }

            if ($("#request_temporary").is(":checked")) {
                $("#div_work_end_date").removeClass("d-none");
                let startDate = $(work_start_date).val();
                if (startDate) {
                    let endDate = helper.dateAddMonth(new Date(startDate), 3);
                    console.log("endDate:", endDate);
                    $("#work_end_date").val(helper.format_yyyy_mm_dd(endDate));
                }
            } else if ($("#request_visitor").is(":checked")) {
                $("#div_work_end_date").removeClass("d-none");
                let startDate = $(work_start_date).val();
                if (startDate) {
                    let endDate = helper.dateAddDay(new Date(startDate), 7);
                    console.log("endDate:", endDate);
                    $("#work_end_date").val(helper.format_yyyy_mm_dd(endDate));
                }
            } else {
                $("#div_work_end_date").addClass("d-none");
            }

            // Jika radio button "rd_request_perpanjangan" dipilih
            if ($('#rd_request_perpanjangan').is(':checked')) {
                $('#attachment_foto_permit').removeClass('d-none');
            } else {
                $('#attachment_foto_permit').addClass('d-none');
            }
            $(".init_hide").show();

            $("#work_start_date").val("");
            $("#work_end_date").val("");
        });

        // Menghapus invalid-feedback dan is-invalid jika input diisi
        $(document).on('input change', '#formCompany [required], #formIdentity [required]', function () {
            var $this = $(this);
            // Cek apakah elemen ini memiliki nilai, jika ya hapus invalid-feedback dan is-invalid
            if ($this.val() !== '' && $this.val() !== null) {
                $this.removeClass('is-invalid');
                //$this.closest('.mb-3').find('.invalid-feedback').hide();
            }

            // Jika elemen adalah radio atau checkbox, cek jika sudah ada yang dipilih
            if ($this.is(':radio') || $this.is(':checkbox')) {
                var name = $this.attr('name');
                if ($('input[name="' + name + '"]:checked').length > 0) {
                    $this.closest('.form-check').removeClass('is-invalid');
                    $this.closest('.form-check').find('.invalid-feedback').hide();

                    $this.closest('.form-check-radio').removeClass('is-invalid');
                    $this.closest('.form-check-radio').find('.invalid-feedback').hide();

                    $this.closest('.form-checkbox').find('.invalid-feedback').hide();
                }
            }
        });

        // Panggil fungsi validasi ketika ada perubahan pada checkbox dalam #location_type
        $(document).on('change', '#location_type input[name="checkAccess"]', function () {
            var isChecked = false;
            //var value = $(this).attr('value');
            let arr = [];

            // Cek apakah ada checkbox yang dipilih di dalam #location_type
            $('#location_type input[name="checkAccess"]').each(function () {
                if ($(this).prop('checked')) {
                    arr.push($(this).attr("value"))
                    isChecked = true;
                }
            });
            // Jika tidak ada yang dipilih, tampilkan pesan error
            if (!isChecked) {
                $('#location_type').closest('.form-checkbox').find('.invalid-feedback').show(); // Menampilkan pesan error
            } else {
                $('#location_type').closest('.form-checkbox').find('.invalid-feedback').hide() // Menyembunyikan pesan error
            }

            if (arr.includes("GHND") || arr.includes("BLAST")) {
                $('#attachment_bahan_peledak').removeClass("d-none");
            } else {
                $('#attachment_bahan_peledak').addClass("d-none");
            }
        });

        // cek kewarganegaraan
        $('#citizen').on('change', function () {
            if (this.value == 'WNA') {
                $('#attachment_wna').removeClass("d-none");
                $('#country').val(null);
            } else {
                $('#attachment_wna').addClass("d-none");
                $('#country').val('INDONESIA');
            }
        })

        // menangani perubahan pada input file
        $('#attachmentDocument input[type="file"]').on('change', function () {
            var $this = $(this);
            var $label = $this.closest('label');

            // Periksa apakah ada file yang dipilih
            if (this.files.length > 0) {
                // Jika ada file yang dipilih, hapus kelas is-invalid
                $label.removeClass('is-invalid-file');
                $label.addClass('is-valid-file');
                
                // $label.text("File: " + this.files[0].name);
            } else {
                // Jika tidak ada file yang dipilih, tambahkan kelas is-invalid
                $label.addClass('is-invalid-file');
                $label.removeClass('is-valid-file');

                //$label.text("Click to upload");
            }
        });

        $('#employee_company').on('change', async function () {
            await minePermit.fetchJabatan();
        });
    },
    fetchCompany: async () => {
        //return new Promise((resolve) => {
        let sessionData = minePermit.data.session;
        sessionData.accesses.sort((a, b) => (a.companyId > b.companyId) ? 1 : ((b.companyId > a.companyId) ? -1 : 0));
        sessionData.roles.sort((a, b) => (a.id > b.id) ? 1 : ((b.id > a.id) ? -1 : 0));
        // console.log("sessionData:", sessionData);
        let selectCompany = $('#employee_company');
        selectCompany.append('<option value="" disabled selected>Pilih Perusahaan</option>');
        sessionData.accesses.forEach(function (d, i) {
            let code = `[ ${d.companyCode.replaceAll("PT.", "").replaceAll("PT", "").trim()} ]`;
            var option = $('<option></option>')
                .attr('value', d.companyId)
                .attr('code', code)
                .text(`${d.companyName} - ${code}`);
            selectCompany.append(option);
        });
        if (sessionData.accesses.length > 0) {
            $('#employee_company option:eq(1)').prop('selected', true);
            $('#employee_company').trigger('change');
        }
        selectCompany.select2({
            placeholder: "Pilih Perusahaan",
            allowClear: true,
        });
        /*const response = await fetch("/Company/Gets", {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            if (result.status == 200) {
                let selectCompany = $('#employee_company');
                selectCompany.append('<option value="" disabled selected>Pilih Perusahaan</option>');

                result.data.forEach(function (d, i) {
                    var option = $('<option></option>')
                        .attr('value', d.code)
                        .text(d.companyName);
                    selectCompany.append(option);
                });
                
                selectCompany.select2({
                    placeholder: "Pilih Perusahaan",
                    allowClear: true,
                });
            } else {
                console.log("Invalid credentials.");
            }
        } else {
            *//*alert("Invalid credentials.");*//*
        console.log("Invalid credentials. response not ok");
        }*/
            //resolve();
        //})
    },
    fetchJabatan: async () => {
        console.log("fetch jabatan");
        /*let positionLevel = [{
            id: "DIR",
            label: "DIREKTUR"
        }, {
            id: "KTT/PJP",
            label: "KTT/PJO"
        }, {
            id: "SMGR",
            label: "Senior Manager"
        }, {
            id: "MGR",
            label: "Manager"
        }, {
            id: "SUP",
            label: "Superintendent"
        }, {
            id: "SPV",
            label: "Supervisor"
        }, {
            id: "OFC",
            label: "Officer / Foreman"
        }, {
            id: "OPR",
            label: "Operator"
        }, {
            id: "MECH",
            label: "Mekanik"
        }, {
            id: "HELP",
            label: "Non Staf / Helper"
        }];

        let selectLevel = $('#employee_level');
        selectLevel.append('<option value="" disabled selected>Pilih Jabatan</option>');
        *//*positionLevel.forEach(function (d, i) {
            var option = $('<option></option>')
                .attr('value', d.id)
                .text(d.label);
            selectLevel.append(option);
        });*//*
        selectLevel.select2({
            placeholder: "Pilih Jabatan",
            allowClear: true,
            // jika menggunakan object id dan text
            // data: positionLevel,
            data: positionLevel.map(function (position) {
                return {
                    id: position.id,   // Menyertakan 'id' sebagai value
                    text: position.label // Menyertakan 'label' sebagai teks yang ditampilkan
                };
            }),
            width: '100%'
        });*/
        $('#employee_level')
            .find('option')
            .remove()
            .end();
        let xx = minePermit.data.permit.companyId ?? $("#employee_company").val();
        // console.log("xx:", xx);
        const response = await fetch("/MinePermit/Level/ByCompany/" + xx, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            if (result.status == 200) {
                let selectLevel = $('#employee_level');
                selectLevel.append('<option value="" disabled selected>Choose level</option>');
                result.data.forEach(function (d, i) {
                    var option = $('<option></option>')
                        .attr('value', d.idLevel)
                        .text(d.namaLevel);
                    selectLevel.append(option);
                });

                selectLevel.select2({
                    placeholder: "Pilih Perusahaan",
                    allowClear: true,
                });
            } else {
                console.log("Invalid credentials.");
            }
        } else {
            alert("Invalid credentials.");
            console.log("Invalid credentials. response not ok");
        }
    },
    fetchLocation: async () => {
        const response = await fetch("/Location/Gets", {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            if (result.status == 200) {
                let location_type = $("#location_type");
                result.data.forEach(function (d, i) {
                    location_type.append(`<div class="d-flex align-items-center gap-10 fw-medium">
                        <div class="form-check style-check d-flex align-items-center">
                            <input class="form-check-input radius-4 border border-neutral-500" type="checkbox" name="checkAccess" id="${d.code}" value="${d.code}" required />
                        </div>
                        <label for="${d.code}" class="form-label fw-medium text-primary-light mb-0">${d.locationName}</label>
                    </div>`);
                });
            }
        }
    },
    onKeyupNik: async (element) => {
        let nik = $(element).val();
        if (nik.length < 4) {
            $('#autocomplete-results').empty(); // Clear results if the query is too short
            return;
        }

        let param = {
            StringFind: nik,
            CompanyId: $("#employee_company").val(),
            CompanyName: $("#employee_company option:selected").text().split("-")[0].trim(),
        }
        console.log("==>", param)
        const response = await fetch("/MinePermit/Employee/Find", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(param),
        });
        if (response.ok) {
            const result = await response.json();
            if (result.status == 200) {
                $('#autocomplete-results').empty();

                result.data.forEach(function (employee) {
                    const item = $('<div>').addClass('autocomplete-item')
                        .html(`<strong>${employee.employeeId}</strong> - ${employee.fullName}`)
                        .on('click',async function () {
                            $('#nik').val(employee.employeeId);
                            await minePermit.fetchEmployee(employee.personalId);
                            $('#autocomplete-results').empty();
                        });

                    $('#autocomplete-results').append(item);
                });
            }
        }

    },
    fetchEmployee: async (val) => {
        let param = {
            Id: val,
            Pengajuan: $("input[name='radioRequest']:checked").val(),
        }
        console.log(param)
        $("#btn_save").attr("disabled", false);
        const responseCheck = await fetch("/MinePermit/Check", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(param),
        });
        if (responseCheck.ok) {
            const result = await responseCheck.json();
            if (result.status == 302) {
                if (result.message != "") {
                    $("#btn_save").attr("disabled", true);
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: result.message,
                        //footer: '<a href="#">Why do I have this issue?</a>'
                    });
                } else {
                    $("#btn_save").attr("disabled", false);
                }
                
            } else {
                $("#btn_save").attr("disabled", false);
            }
        } else {
            $("#btn_save").attr("disabled", false);
        }

        const response = await fetch("/MinePermit/Employee/Gets/Id/" + val, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            console.log("result:", result);
            if (result.status == 200) {
                let employee = result.data[0];
                console.log("employee:", employee)
                $("#employee_name").val(employee.fullName);
                $("#employee_department").val(employee.departmentName);
                $("#employee_department").attr("data-id", employee.departmentId);
                //$("#employee_level").val(employee.level
                setTimeout(() => {
                    $("#employee_level").val(employee.levelId);
                    $('#employee_level').trigger('change');
                },1000);
                
                $("#employee_position").val(employee.positionName);
                $("#work_start_date").val(helper.format_yyyy_mm_dd(employee.activeDate));
                $("#employee_email").val(employee.emailPribadi);

                $("#nik_ktp").val(employee.ktp);
                $("#religion").val(employee.religionName);
                $("#last_education").val(employee.educationLevel);
                $("#birth_place").val(employee.birthPlace);
                $("#birth_date").val(helper.format_yyyy_mm_dd(employee.birthDate));
                $("#address").val(employee.addressName);
                $("#city").val(employee.cityName);
                $("#subdistrict").val(employee.districtName);
                $("#village").val(employee.vIllageName);
                $("#province").val(employee.provinceName)
                $("#phone_number").val(employee.provinceName);
                $("#province").val(employee.provinceName);
                helper.setRadiosChecked("radioGender", employee.gender);
                $("#marital_status").val(employee.maritalStatusName);
                $("#citizen").val(employee.citizenship);
                if (employee.citizenship == 'WNI') $("#country").val("INDONESIA")
                $("#phone_number").val(employee.phone1);
                $("#whatsapp").val(employee.phone2);
                $("#private_email").val(employee.privateEmail);
                $("#emergency_phone").val(employee.emergencyPhone);
                $("#emergency_name").val(employee.emergencyPhoneName ? employee.emergencyPhoneName.toUpperCase() : "");
                $("#emergency_relation").val(employee.emergencyRelation ? employee.emergencyRelation.toUpperCase() : "");

                if ($("input[name='radioRequest']:checked").val() == 'MINE_PERMIT_TEMPORARY' || $("input[name='radioRequest']:checked").val() == 'MINE_PERMIT_VISITOR') {
                    var next;
                    if ($("input[name='radioRequest']:checked").val() == 'MINE_PERMIT_TEMPORARY') {
                        const now = new Date();
                        const threeMonthsLater = new Date(now);
                        next = threeMonthsLater.setMonth(new Date(threeMonthsLater).getMonth() + 3);
                    } else if($("input[name='radioRequest']:checked").val() == 'MINE_PERMIT_VISITOR') {
                        const now = new Date();
                        const sevenDaysLatter = new Date(now);
                        next = sevenDaysLatter.setDate(new Date(sevenDaysLatter).getDate() + 7);
                        $("#work_start_date_label").text("Mulai Kunjungan");
                        $("#work_end_date_label").text("Berakhir Kunjungan");
                    }
                    
                    console.log(next);
                    $("#work_end_date").attr("min", helper.format_yyyy_mm_dd(employee.activeDate));
                    $("#work_end_date").attr("max", helper.format_yyyy_mm_dd(new Date(next)));
                    $("#work_end_date").val(helper.format_yyyy_mm_dd(new Date(next)));
                }
            }
        }
    },
    onFotoChange: (event) => {
        var file = event.target.files[0]; // Ambil file yang dipilih
        if (file) {
            var reader = new FileReader(); // Membaca file menggunakan FileReader

            // Ketika file telah dibaca
            reader.onload = function (e) {
                // Menampilkan gambar yang diunggah di preview
                $("#uploaded-img__preview").attr("src", e.target.result); // Atur src gambar
                $(".uploaded-img").removeClass("d-none"); // Tampilkan gambar yang diunggah
            };

            // Jika terjadi error saat membaca file
            reader.onerror = function (error) {
                console.error("Error membaca file:", error);
            };

            // Membaca file sebagai URL data
            reader.readAsDataURL(file);
        }
    },
    onValidateSave: () => {
        // Reset validasi sebelumnya
        minePermit.data.empty_element = [];
        $('#formCompany .form-control, #formCompany .form-select, #formCompany .form-check-input').removeClass('is-invalid');
        $('#formIdentity .form-control, #formIdentity .form-select, #formIdentity .form-check-input').removeClass('is-invalid');
        $('#formCompany .invalid-feedback').hide();
        $('#formIdentity .invalid-feedback').hide();

        var isValid = true;
        // Fungsi untuk memvalidasi format email menggunakan regex
        function validateEmail(email) {
            var re = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
            return re.test(String(email).toLowerCase());
        }

        // Iterasi seluruh elemen dalam form yang memiliki attribute "required"
        // $('#formCompany [required], #formIdentity [required], #attachmentDocument input[type="file"]').each(function () {
        $('#formCompany [required], #formIdentity [required]').each(function () {
            var $this = $(this);

            // Cek apakah elemen input kosong
            if ($this.is(':radio') || $this.is(':checkbox')) {
                // Jika radio atau checkbox, periksa apakah ada yang dipilih
                if ($('input[name="' + $this.attr('name') + '"]:checked').length === 0) {
                    $this.closest('.form-check-radio').find('.invalid-feedback').show();
                    $this.closest('.form-checkbox').find('.invalid-feedback').show();
                    $this.closest('.form-check').addClass('is-invalid');
                    isValid = false;
                    minePermit.data.empty_element.push($this.attr("name"));
                }
            }
            /*else if ($this.is(':file')) {
                var $label = $this.closest('label');
                if (this.files.length > 0) {
                    // Jika ada file yang dipilih, hapus kelas is-invalid
                    $label.removeClass('is-invalid-file');
                    $label.addClass('is-valid-file'); // Menambahkan kelas is-valid (opsional)

                    // Menampilkan nama file yang dipilih
                    $label.text("File: " + this.files[0].name);
                    $this.closest('.form-check-file').find('.invalid-feedback').hide();
                } else {
                    // Jika tidak ada file yang dipilih, tambahkan kelas is-invalid
                    $label.addClass('is-invalid-file');
                    $label.removeClass('is-valid-file'); // Menghapus kelas is-valid
                    $this.closest('.form-check-file').find('.invalid-feedback').show();
                    // Mengatur ulang teks label
                    //$label.text("Click to upload");
                }
            }*/
            else {
                // Untuk input selain radio dan checkbox, pastikan elemen tersebut ada nilai
                if ($this.val() === '' || $this.val() === null) {
                    $this.addClass('is-invalid');
                    $this.closest('.is-check').find('.invalid-feedback').show();
                    isValid = false;
                    minePermit.data.empty_element.push($this.attr("placeholder"));
                }

                // Validasi email
                if ($this.attr('type') === 'email' && !validateEmail($this.val())) {
                    $this.addClass('is-invalid');
                    $this.closest('.is-check').find('.invalid-feedback').text('Harus diisi dengan email yang valid.').show();
                    isValid = false;
                    //minePermit.data.empty_element.push($(this).attr("placeholder"));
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
    onValidateApproval: () => {
        // Reset validasi sebelumnya
        $('#formCompany .form-control, #formCompany .form-select, #formCompany .form-check-input').removeClass('is-invalid');
        $('#formIdentity .form-control, #formIdentity .form-select, #formIdentity .form-check-input').removeClass('is-invalid');
        $('#formCompany .invalid-feedback').hide();
        $('#formIdentity .invalid-feedback').hide();

        let isValid = true;
        // Fungsi untuk memvalidasi format email menggunakan regex
        function validateEmail(email) {
            var re = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
            return re.test(String(email).toLowerCase());
        }

        // Iterasi seluruh elemen dalam form yang memiliki attribute "required"
        $('#formCompany [required], #formIdentity [required], #attachmentDocument input[type="file"]').each(function () {
            var $this = $(this);

            // Cek apakah elemen input kosong
            if ($this.is(':radio') || $this.is(':checkbox')) {
                // Jika radio atau checkbox, periksa apakah ada yang dipilih
                if ($('input[name="' + $this.attr('name') + '"]:checked').length === 0) {
                    $this.closest('.form-check-radio').find('.invalid-feedback').show();
                    $this.closest('.form-checkbox').find('.invalid-feedback').show();
                    $this.closest('.form-check').addClass('is-invalid');
                    isValid = false;
                }
            } else if ($this.is(':file')) {
                var $label = $this.closest('label');
                var element = $this.closest('.form-check-file:not(.d-none)').find('button');  // mencari element class form-check-file tapi tidak ada d-none
                //if (this.files.length > 0) {
                if (!element.hasClass('d-none')) {  // cek element ini tidak ada class d-none
                    //console.log("ok:", element.attr("id"))
                    // Jika ada file yang dipilih, hapus kelas is-invalid
                    $label.removeClass('is-invalid-file');
                    $label.addClass('is-valid-file'); // Menambahkan kelas is-valid (opsional)

                    // Menampilkan nama file yang dipilih
                    //$label.text("File: " + this.files[0].name);
                    $this.closest('.form-check-file').find('.invalid-feedback').hide();
                } else {
                    //console.log("not ok:", element.attr("id"))
                    // Jika tidak ada file yang dipilih, tambahkan kelas is-invalid
                    $label.addClass('is-invalid-file');
                    $label.removeClass('is-valid-file'); // Menghapus kelas is-valid
                    $this.closest('.form-check-file').find('.invalid-feedback').show();
                    // Mengatur ulang teks label
                    //$label.text("Click to upload");
                    isValid = false;
                }
            } else {
                // Untuk input selain radio dan checkbox, pastikan elemen tersebut ada nilai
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
    onChangeWork: (el) => {
        $("#work_end_date").val("");
        if ($("input[name='radioRequest']:checked").val() == "MINE_PERMIT_TEMPORARY") {
            let max = helper.dateAddMonth(new Date($(el).val()), 3);
            $("#work_end_date").attr("max", helper.format_yyyy_mm_dd(new Date(max)));
        } else if ($("input[name='radioRequest']:checked").val() == "MINE_PERMIT_VISITOR") {
            let max = helper.dateAddDay(new Date($(el).val()), 7);
            $("#work_end_date").attr("max", helper.format_yyyy_mm_dd(new Date(max)));
        }        
    },
    onSave: async () => {
        $("#icon_save").addClass("d-none");
        $("#loading_save").removeClass("d-none");

        var accessArea = [];
        $('input[name="checkAccess"]:checked').each(function () {
            accessArea.push($(this).val());
        });

        // cek validasi
        let isValid = minePermit.onValidateSave();
        let empty_element_clean = minePermit.data.empty_element.filter(item => item !== "").filter(Boolean);
        //console.log("empty_element_clean:", empty_element_clean);
        empty_element_clean = [...new Set(empty_element_clean)];
        empty_element_clean = empty_element_clean.map(item => item === "checkAccess" ? "Akses Lokasi" : item);
        empty_element_clean = empty_element_clean.map(item => item === "radioMinePermit" ? "Jenis Mine Permit" : item);
        
        // Jika form valid
        if (isValid) {
            // Data yang akan dikirim
            let data = {
                Id: $("#permit_id").val() == "" ? 0 : $("#permit_id").val(),
                Nomor: $("#nomor").val(),
                reqId: $("#reqid").val(),
                Pengajuan: $("input[name='radioRequest']:checked").val(),
                TipePengajuan: $("input[name='radioMinePermit']:checked").val(),
                CompanyId: $("#employee_company").val(),
                IdPerusahaan: $("#employee_company").val(),
                Perusahaan: $('#employee_company option:selected').text(),
                Nik: $('#nik').val(),
                Nama: $('#employee_name').val(),
                IdDepartemen: $('#employee_department').attr("data-id"),
                Departemen: $('#employee_department').val(),
                IdJabatan: $('#employee_level').val(),
                Jabatan: $('#employee_level').find("option:selected").text(),
                Posisi: $('#employee_position').val(),
                Email: $('#employee_email').val(),
                EmailPribadi: $('#private_email').val(),
                MulaiKerja: $('#work_start_date').val() || null,
                AkhirKerja: $('#work_end_date').val() || null,

                Ktp: $('#nik_ktp').val(),
                Kelamin: $("input[name='radioGender']:checked").val(),
                TglLahir: $('#birth_date').val() || null,
                TmpLahir: $('#birth_place').val(),
                Agama: $('#religion').val(),
                Pernikahan: $('#marital_status').val(),
                Warganegara: $('#citizen').val(),
                Negara: $('#country').val(),
                Darah: $('#blood_type').val(),
                Pendidikan: $('#last_education').val(),
                Alamat: $('#address').val(),
                Kelurahan: $('#village').val(),
                Kecamatan: $('#subdistrict').val(),
                Kabupaten: $('#city').val(),
                Provinsi: $("#province").val(),
                NoHp: $('#phone_number').val(),
                NoWa: $('#whatsapp').val(),
                KontakDarurat: $('#emergency_phone').val(),
                KontakNama: $('#emergency_name').val(),
                KontakHubungan: $('#emergency_relation').val(),

                AksesLokasi: accessArea.join(","),
            };

            let url = '/MinePermit/Save';
            // Mengirimkan data menggunakan fetch
            fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(data)  // Mengirimkan data dalam format JSON
            })
            .then(response => {
                // Mengecek apakah status response ok (2xx)
                if (!response.ok) {
                    throw new Error(`HTTP error! Status: ${response.status}`);
                }
                return response.json();  // Mengkonversi response menjadi JSON jika status ok
            })
            .then(data => {
                // console.log('res data:', data);  // Menangani response yang berhasil
                $('#permit_id').val(data.data.id);
                $('#nomor').val(data.data.nomor);
                $('#reqid').val(data.data.reqId);
                $('#pills-attachment-tab').removeClass('disabled');
                if ($('#permit_id').val() != null || $('#permit_id').val() != "") {
                    $('#btn_send_request').removeClass('d-none');
                }
                if (data.status == 200) {
                    Swal.fire({
                        title: "Good job!",
                        text: "Data tersimpan silahkan melanjutkan mengunggah dokumen sebelum siap dikirim untuk pengajuan!!!",
                        icon: "success"
                    });
                    let inductionLink = `https://induksi.indexim.id/permit/${data.data.id}`;
                    $("#link_induksi").attr("href", inductionLink).text(inductionLink);
                } else {
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: data.message,
                        //footer: '<a href="#">Why do I have this issue?</a>'
                    });
                }
                $("#icon_save").removeClass("d-none");
                $("#loading_save").addClass("d-none");
                
            }).catch(error => {
                $("#icon_save").removeClass("d-none");
                $("#loading_save").addClass("d-none");
                console.error('Error:', error);  // Menangani error jika terjadi
            });
        } else {
            $("#icon_save").removeClass("d-none");
            $("#loading_save").addClass("d-none");
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: `Form ada ${empty_element_clean.length} yang belum diisi<br />${empty_element_clean.join(", ")}!!!`,
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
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
            /*console.log("file:", response);*/
            $("#documentModal").modal('show');
            const contentType = response.headers.get('Content-Type');
            const disposition = response.headers.get('Content-Disposition');
            let fileName = 'file';

            if (disposition) {
                fileName = disposition.split('filename=')[1].replace(/"/g, '');
            }

            // Jika file adalah gambar
            if (contentType && contentType.startsWith('image')) {
                const imgBlob = await response.blob();
                const imgUrl = URL.createObjectURL(imgBlob);
                $('#uploaded-img__preview').attr('src', imgUrl);
                $('.uploaded-img').removeClass('d-none');
                $("#file-container").addClass("d-none");
            }
            // Jika file adalah PDF
            else if (contentType === 'application/pdf') {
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
            const errorText = await response.text();
            console.log(errorText);
            if (response.status == 404) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: `File not found or failed to retrieve file, please contact developer !!!`,
                    //footer: '<a href="#">Why do I have this issue?</a>'
                });
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: `${errorText}, please contact developer !!!`,
                    //footer: '<a href="#">Why do I have this issue?</a>'
                });
            }
            // console.log("Failed to fetch file. Response not ok.");
        }
    },
    onShowOndb: async (el) => {
        $(el).find(".icon").addClass("d-none");
        $(el).find(".loader_file").removeClass("d-none");
        let filename = $(el).data("url").replaceAll("/", "~");
        const response = await fetch('/MinePermit/OneDb/ByFilename/' + filename, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            }
        });

        console.log(response)
        // Mengecek jika response OK
        if (response.ok) {
            $(el).find(".icon").removeClass("d-none");
            $(el).find(".loader_file").addClass("d-none");
            /*console.log("file:", response);*/
            $("#documentModal").modal('show');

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
            $(el).find(".icon").removeClass("d-none");
            $(el).find(".loader_file").addClass("d-none");
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "File Not Found.!!!",
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
        }
    },
    onUpload: async (element, docName) => {
        // Mendapatkan file yang dipilih dari input element
        var file = element.files[0];
        var responseMessageElement = $(element).closest('.form-check-file').find('.response-message');
        // console.log("docName:", docName)
        $(element).siblings('.spinner-border').removeClass('d-none');
        if (!file) {
            //alert("No file selected.");
            //return;
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "No file selected.!!!",
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
            return;
        } else {
            var data = {
                PermitId: $('#permit_id').val(),
                Nik: $('#nik').val(),
                DocumentName: docName,
            }
            var formData = new FormData();  // Membuat objek FormData baru

            // Menambahkan file dan data ke FormData
            formData.append('module', "PERMIT");
            formData.append('file', file);  // Menambahkan file
            formData.append('data', JSON.stringify(data));  // Menambahkan data JSON

            // Mengirim request menggunakan fetch
            fetch('/MinePermit/Upload', {
                method: 'POST',
                /*headers: {
                    'Authorization': 'Bearer ' + localStorage.getItem('Token')  // Token bisa diambil dari localStorage/sessionStorage
                },*/
                body: formData  // Kirim FormData sebagai body
            })
            .then(response => {
                if (!response.ok) {
                    throw new Error(`HTTP error! Status: ${response.status}`);
                }
                return response.json();
            })  // Mengubah response menjadi JSON
            .then(data => {
                responseMessageElement.removeClass('d-none').text(data.message);
                responseMessageElement.removeClass('text-danger').addClass('text-success');
                //console.log(docName);
                let filePath = data.data.filePath.replace(/\\/g, '~');
                $('#show_' + docName).attr('onclick', 'minePermit.onShowFile("' + filePath + '")').removeClass("d-none");
                if (docName == "FOTO") {
                    if (file) {
                        var reader = new FileReader(); // Membaca file menggunakan FileReader

                        // Ketika file telah dibaca
                        reader.onload = function (e) {
                            // Menampilkan gambar yang diunggah di preview
                            $("#uploaded-img__preview").attr("src", e.target.result); // Atur src gambar
                            $(".uploaded-img").removeClass("d-none"); // Tampilkan gambar yang diunggah
                        };

                        // Jika terjadi error saat membaca file
                        reader.onerror = function (error) {
                            console.error("Error membaca file:", error);
                        };

                        // Membaca file sebagai URL data
                        reader.readAsDataURL(file);
                    } else {
                        alert("failed show foto")
                    }
                }
                $(element).siblings('.spinner-border').addClass('d-none');
            })
            .catch(error => {
                console.log(error);
                responseMessageElement.removeClass('d-none').text(error);
                responseMessageElement.removeClass('text-success').addClass('text-danger');
                $(element).siblings('.spinner-border').addClass('d-none');
            });
        }
    },
    onSendRequest: async () => {
        // cek induksi
        if (minePermit.data.permit.nilaiInduksi == null) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Karyawan bersangkutan mengisi induksi dahulu dengan link yang telah tertera agar bisa melanjutkan pengajuan",
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
            return false;
        }
        if (parseInt(minePermit.data.permit.nilaiInduksi) < 75) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Nilai hasil induksi karyawan belum memenuhi syarat, harap mengulangi",
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
            return false;
        }
        // ---------------------
        let isValid = minePermit.onValidateApproval();

        if (isValid) {
            let id = $("#permit_id").val();
            let data = {
                Nomor: $("#nomor").val(),
                ReqId: $("#reqid").val(),
                EmployeeId: $("#nik").val(),
                Module: "PERMIT",
                RequestStatus: "COMPLETE",
            };
            fetch("/RequestApproval/Request/Create/"+id, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(data)  // Mengirimkan data dalam format JSON
            })
            .then(response => {
                // Mengecek apakah status response ok (2xx)
                if (!response.ok) {
                    throw new Error(`HTTP error! Status: ${response.status}`);
                }
                return response.json();  // Mengkonversi response menjadi JSON jika status ok
            })
            .then(async (data) => {
                console.log('Success send:', data);  // Menangani response yang berhasil
                if (data.status == 200) {
                    Swal.fire({
                        title: "Good job!",
                        text: "Pengajuan telah dikirim, terimakasih!!!",
                        icon: "success"
                    });
                } else {
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: `${data.message}.!!!`,
                        //footer: '<a href="#">Why do I have this issue?</a>'
                    });
                }
                    
                if (data.data.value.requestStatus == "WAITING") {
                    let el = statusColor.find(x => x.name == data.data.value.requestStatus);
                    $("#div_button_action").addClass("d-none");
                    $("#div_status_action").removeClass("d-none");
                    $("#div_status_action").text(helper.capitalizeWord(data.data.value.requestStatus) + " approval").addClass(el.class);
                }
                await minePermit.sendNotification(data.data.value.id, data.data.value.reqRoleId, data.data.value.module, data.data.value.reqId);
            })
            .catch(error => {
                console.error('Error:', error);  // Menangani error jika terjadi
            });
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Form ada yang belum diisi!!!",
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
        }
    },
    sendNotification: async (id, roleId, modul, ReqId) => {
        let param = {
            reqAppovalId: id,
            roleId: roleId,
            module: modul,
            ReqId: ReqId,
        }
        console.log("param notif: ", param);
        fetch("/Notification/Create", {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(param)
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error(`HTTP error! Status: ${response.status}`);
                }
                return response.json();
            })
            .then(data => {
                console.log('Success:', data);
                Swal.fire({
                    title: "Good job!",
                    text: "Terimakasih atas respon pengajuan yang telah dikirim!!!",
                    icon: "success"
                });
            })
            .catch(error => {
                console.error('Error:', error);
            });
    }
}

$(() => {
    minePermit.init();
});