const commission_detail = {
    data: {
        session: {},
        commissioning: {},
        equipment: [],
        equipment_category: [
            { text: 'Light Vehicle', value: 'LIGHT VEHICLE' },
            { text: 'Light Truck', value: 'LIGHT TRUCK' },
            { text: 'Bus', value: 'BUS' },
            { text: 'Miscellaneous', value: 'MISCELLANEOUS' },
            { text: 'Heavy Equipment', value: 'HEAVY EQUIPMENT' },
            { text: 'Support', value: 'SUPPORT' },
        ],
    },
    init: async () => {
        //$("#form_rincian").css('visibility', 'hidden');
        $("#commissiong_date").val(helper.format_yyyy_mm_dd_date(new Date()));
        $("#equipment_no").select2();
        $('#equipment_no').on('select2:select', function (e) {
            var selected = e.params.data;
            //console.log(selected.data);
            commission_detail.fetchDataEquipment(selected.data);
        });

        await commission_detail.fetchCategory();
        await commission_detail.fetchListEquipment();

        var elementSession = document.getElementById('form_commissioning').getAttribute('data-session');
        if (elementSession) {
            var sessionData = JSON.parse(elementSession);
            console.log("sessionData:", sessionData);
            commission_detail.data.session = sessionData;
        }
        var elementData = document.getElementById('data_commissioning').getAttribute('data-commissioning');
        if (elementData) {
            var commissioningData = JSON.parse(elementData);
            console.log("commissioningData:", commissioningData);
            if (commissioningData) {
                commission_detail.data.commissioning = commissioningData;
                await commission_detail.fetchCommissioning(commissioningData);
                await commission_detail.fetchDocument(commissioningData);
                $("#btn_send_request").removeClass("d-none");
                if (commissioningData.status == "DRAFT") {
                    $("#div_button_action").removeClass("d-none");
                    $("#div_status_action").addClass("d-none");
                } else {
                    let el = statusColor.find(x => x.name == commissioningData.status);
                    $("#div_button_action").addClass("d-none");
                    $("#div_status_action").removeClass("d-none");
                    $("#div_status_action").text(helper.capitalizeWord(commissioningData.status) + " approval").addClass(el.class);
                }
            } else {
                $("#div_button_action").removeClass("d-none");
            }
        }

        await commission_detail.onEvent();
    },
    fetchListEquipment: async () => {
        let nomor = "all", list = [];
        $('#equipment_no').select2('destroy');
        const response = await fetch(`/Commissioning/Equipment/List/${nomor}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            if (result.status == 200) {
                console.log("equipment:", result);
                result.data.forEach(function (d) {
                    list.push({
                        id: d.eqpNumber,
                        text: `${d.eqpNumber} - ${d.eqpModel}`,
                        category: d.eqpCategory,
                        data: d
                    })
                });
            }
        }
        commission_detail.data.equipment = list;
        $('#equipment_no').select2({
            //data: list,
        });

    },
    fetchCommissioning: async (data) => {
        $('#pills-attachment-tab').removeClass('disabled');
        helper.setRadiosChecked("radioSubmitionType", data.submissionType);
        helper.setRadiosChecked("radioHeavyEquipment", data.isHeavyEquipment);
        helper.setRadiosChecked("radioAREA", data.commissioningAccess);
        if (data.submissionType == 'BARU') {
            $(".is_new_commissioning").removeClass("d-none");
            $(".is_new_commissioning .col-sm-6").addClass("form-check-file");
            $(".is_recommissioning .col-sm-6").removeClass("form-check-file");
        } else {
            $(".is_recommissioning").removeClass("d-none");
            $(".is_recommissioning .col-sm-6").addClass("form-check-file");
            $(".is_new_commissioning .col-sm-6").removeClass("form-check-file");
        }
        $("#commissioning_reqid").val(data.reqId);

        $("#equipment_no").val(data.equipmentNo);
        $('#equipment_no').trigger('change');
        $("#equipment_category").val(data.equipmentCategory);
        await commission_detail.onChangeCategory();
        $("#equipment_type").val(data.equipmentType);
        $("#equipment_merk").val(data.equipmentMerk);
        $("#equipment_model").val(data.equipmentModel);
        $("#equipment_plate").val(data.equipmentPlateNo);
        $("#equipment_chassis").val(data.equipmentChassis);
        $("#equipment_company").val(data.equipmentCompanyName);
        $("#equipment_year").val(data.equipmentProductYear);
        $("#equipment_age").val(data.equipmentAge);
    },
    fetchDocument: async (data) => {
        const response = await fetch("/Commissioning/Documents/" + data.id, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            if (result.status == 200) {
                result.data.forEach(function (d) {
                    if (d.documentName == "PA") {
                        $("#attachment_pa").removeClass("d-none");
                    }
                    let filePath = d.filePath.replace(/\\/g, '~');
                    $('#' + d.documentName).removeClass("d-none").addClass('text-success').text("File uploaded successfully.");
                    $('#show_' + d.documentName).attr('onclick', 'commission_detail.onShowFile("' + filePath + '")').removeClass("d-none");
                });
            }
        }
    },
    onchangeRadio: function () {
        // Dapatkan elemen radio yang dipilih
        const selectedRadio = document.querySelector('input[name="radioSubmitionType"]:checked');

        // Jika nilai radio yang dipilih adalah "BARU"
        if (selectedRadio && selectedRadio.value === 'BARU') {
            $(".is_new_commissioning").removeClass("d-none");
            $(".is_recommissioning").addClass("d-none");
            $(".is_new_commissioning .col-sm-6").addClass("form-check-file");
            $(".is_recommissioning .col-sm-6").removeClass("form-check-file");
        } else {
            $(".is_new_commissioning").addClass("d-none");
            $(".is_recommissioning").removeClass("d-none");
            $(".is_new_commissioning .col-sm-6").removeClass("form-check-file");
            $(".is_recommissioning .col-sm-6").addClass("form-check-file");
        }
    },
    fetchCategory: async () => {
        let selectEquipmentCategory = $('#equipment_category');
        selectEquipmentCategory.append('<option value="" disabled selected>Pilih Kategori</option>');
        /*commission_detail.data.equipment_category.forEach(function (d, i) {
            var option = $('<option></option>')
                .attr('value', d.value)  // Menetapkan atribut 'value' dengan d.code
                .text(d.text);    // Menetapkan teks dengan d.companyName
            selectEquipmentCategory.append(option); // Menambahkan opsi ke dalam <select>
        });*/
        const response = await fetch(`/Commissioning/Category/List`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            console.log("result:", result);
            if (result.status == 200) {
                //$('#equipment_category').empty();
                result.data.forEach(function (d) {
                    let code = d;
                    var option = $('<option></option>')
                        .attr('value', d)
                        .text(d);
                    selectEquipmentCategory.append(option);
                });
            }
        }
    },
    onKeyUpNomor: async (el) => {
        let nomor = $(el).val();
        if (nomor.length < 4) {
            $('#autocomplete-results').empty();
            return;
        }
        const response = await fetch(`/Commissioning/Equipment/List/${nomor}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            if (result.status == 200) {
                $('#autocomplete_equipment').empty();
                result.data.forEach(function (d) {
                    const item = $('<div>').addClass('autocomplete-item')
                        .html(`<strong>${d.eqpNumber}</strong> - ${d.eqpModel !== "" ? (d.eqpModel + " - " + d.eqpProduct) : d.eqpProduct}`)
                        .on('click', async function () {
                            $('#equipment_no').val(d.eqpNumber);
                            await commission_detail.fetchEquipment(d.id);
                            $('#autocomplete_equipment').empty();
                        });

                    $('#autocomplete_equipment').append(item);
                });
            }
        }
    },
    fetchEquipment: async (id) => {
        const response = await fetch(`/Commissioning/Equipment/Get/${id}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            if (result.status == 200) {
                let data = result.data;
                $("#equipment_category").val(data.eqpCategory);
                await commission_detail.onChangeCategory();
                $("#equipment_type").val(data.eqpType);
                $("#equipment_merk").val(data.eqpProduct);
                $("#equipment_model").val(data.eqpModel);
                $("#equipment_plate").val(data.plateNumber);
                $("#equipment_chassis").val(data.chassisNumber);
                $("#equipment_company").val(data.companyOwner);
                $("#equipment_year").val(data.yearProduction);
                if (data.yearProduction != '' && data.yearProduction != null) {
                    let yeardiff = new Date().getFullYear() - data.yearProduction;
                    $("#equipment_age").val(yeardiff);
                    if (yeardiff > 7) {
                        $("#attachment_pa").removeClass("d-none");
                        $("#attachment_pa").addClass("form-check-file");
                    } else {
                        $("#attachment_pa").addClass("d-none");
                        $("#attachment_pa").removeClass("form-check-file")
                    }
                } else {
                    $("#equipment_age").val("");                    
                }                
            }
        }
    },
    fetchDataEquipment: async (data) => {
        console.log("data:", data);
        $("#equipment_category").val(data.eqpCategory);
        await commission_detail.onChangeCategory();
        $("#equipment_type").val(data.eqpType);
        $("#equipment_merk").val(data.eqpProduct);
        $("#equipment_model").val(data.eqpModel);
        $("#equipment_plate").val(data.plateNumber);
        $("#equipment_chassis").val(data.chassisNumber);
        $("#equipment_company").val(data.companyOwner);
        $("#equipment_year").val(data.yearProduction);
        if (data.yearProduction != '' && data.yearProduction != null) {
            let yeardiff = new Date().getFullYear() - data.yearProduction;
            $("#equipment_age").val(yeardiff);
            if (yeardiff > 7) {
                $("#attachment_pa").removeClass("d-none");
                $("#attachment_pa").addClass("form-check-file");
            } else {
                $("#attachment_pa").addClass("d-none");
                $("#attachment_pa").removeClass("form-check-file")
            }
        } else {
            $("#equipment_age").val("");
        }      
    },
    onKeyUpCompany: async (element) => {
        let company = $(element).val();
        if (company.length == 0) {
            company = "all";
        }
        const response = await fetch(`/Commissioning/Company/List/${company}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            if (result.status == 200) {
                $('#autocomplete_equipment').empty();

                result.data.forEach(function (d) {
                    const item = $('<div>').addClass('autocomplete-item')
                        .html(`<strong>${d}</strong>`)
                        .on('click', async function () {
                            $('#equipment_company').val(d);
                            //await minePermit.fetchEmployee(employee.noNik);
                            $('#autocomplete_equipment').empty();
                        });

                    $('#autocomplete_equipment').append(item);
                });
            }
        }
    },
    onChangeCategory: async () => {
        console.log("category changed");
        const response = await fetch("/Commissioning/Category/" + $("#equipment_category").val(), {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            let selectEquipmentCategory = $('#equipment_type');
            selectEquipmentCategory.empty().append('<option value="" disabled selected>Pilih Kategori</option>');
            result.data.forEach(function (d, i) {
                let val = d !== '' ? d : '-';
                var option = $('<option></option>')
                    .attr('value', val)  // Menetapkan atribut 'value' dengan d.code
                    .text(val);    // Menetapkan teks dengan d.companyName
                selectEquipmentCategory.append(option); // Menambahkan opsi ke dalam <select>
            });
        }
    },
    onValidateSave: () => {
        // Reset validasi sebelumnya
        $('#formCommissioning .form-control, #formCommissioning .form-select, #formCommissioning .form-check-input').removeClass('is-invalid');
        $('#formCommissioning .invalid-feedback').hide();

        var isValid = true;
        function validateEmail(email) {
            var re = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
            return re.test(String(email).toLowerCase());
        }

        // Iterasi seluruh elemen dalam form yang memiliki attribute "required"
        $('#formCommissioning [required]').each(function () {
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
            }
            else if ($this.is(':file')) {
                var $label = $this.closest('label');
                var element = $this.closest('.form-check-file:not(.d-none)').find('button');  // mencari element class form-check-file tapi tidak ada d-none
                //if (this.files.length > 0) {
                if (!element.hasClass('d-none')) {  // cek element ini tidak ada class d-none
                    // Jika ada file yang dipilih, hapus kelas is-invalid
                    $label.removeClass('is-invalid-file');
                    $label.addClass('is-valid-file'); // Menambahkan kelas is-valid (opsional)

                    // Menampilkan nama file yang dipilih
                    $this.closest('.form-check-file').find('.invalid-feedback').hide();
                } else {
                    console.log("not ok:", $label.text())
                    // Jika tidak ada file yang dipilih, tambahkan kelas is-invalid
                    $label.addClass('is-invalid-file');
                    $label.removeClass('is-valid-file'); // Menghapus kelas is-valid
                    $this.closest('.form-check-file').find('.invalid-feedback').show();
                    isValid = false;
                }
            }
            else {
                // Untuk input selain radio dan checkbox, pastikan elemen tersebut ada nilai
                if ($this.val() === '' || $this.val() === null) {
                    $this.addClass('is-invalid');
                    $this.closest('.is-check').find('.invalid-feedback').show();
                    isValid = false;
                }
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
    onValidateApproval: () => {
        // Reset validasi sebelumnya
        $('#formCommissioning .form-control, #formCommissioning .form-select, #formCommissioning .form-check-input').removeClass('is-invalid');
        $('#attachmentDocument .form-control, #attachmentDocument .form-select, #attachmentDocument .form-check-input').removeClass('is-invalid');

        $('#formCommissioning .invalid-feedback').hide();
        $('#attachmentDocument .invalid-feedback').hide();

        var isValid = true;
        // Fungsi untuk memvalidasi format email menggunakan regex
        function validateEmail(email) {
            var re = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
            return re.test(String(email).toLowerCase());
        }

        // Iterasi seluruh elemen dalam form yang memiliki attribute "required"
        $('#formCommissioning [required], #formIdentity [required], #attachmentDocument input[type="file"]').each(function () {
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
            }
            else if ($this.is(':file')) {
                var $label = $this.closest('label');
                var element = $this.closest('.form-check-file:not(.d-none)').find('button');  // mencari element class form-check-file tapi tidak ada d-none
                //if (this.files.length > 0) {
                if (!element.hasClass('d-none')) {  // cek element ini tidak ada class d-none
                    // Jika ada file yang dipilih, hapus kelas is-invalid
                    $label.removeClass('is-invalid-file');
                    $label.addClass('is-valid-file'); // Menambahkan kelas is-valid (opsional)

                    // Menampilkan nama file yang dipilih
                    $this.closest('.form-check-file').find('.invalid-feedback').hide();
                } else {
                    console.log("not ok:", element.attr("id"))
                    // Jika tidak ada file yang dipilih, tambahkan kelas is-invalid
                    $label.addClass('is-invalid-file');
                    $label.removeClass('is-valid-file'); // Menghapus kelas is-valid
                    $this.closest('.form-check-file').find('.invalid-feedback').show();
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
    onUpload: async (element, docName) => {
        // Mendapatkan file yang dipilih dari input element
        var file = element.files[0];
        var responseMessageElement = $(element).closest('.form-check-file').find('.response-message');
        // console.log("docName:", docName)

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
                CommissioningId: $("#commissioning_id").val(),
                PermitId: $('#permit_id').val(),
                Nik: $('#nik').val(),
                EquipmentNo: $("#equipment_no").val(),
                DocumentName: docName,
                CreatedBy: commission_detail.data.session.users.employeeId
            }
            var formData = new FormData();  // Membuat objek FormData baru

            // Menambahkan file dan data ke FormData
            formData.append('module', "COMMISSIONING");
            formData.append('file', file);  // Menambahkan file
            formData.append('data', JSON.stringify(data));  // Menambahkan data JSON

            // Mengirim request menggunakan fetch
            fetch('/Commissioning/Upload', {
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
                $('#show_' + docName).attr('onclick', 'commission_detail.onShowFile("' + filePath + '")').removeClass("d-none");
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
            })
            .catch(error => {
                console.log(error);
                responseMessageElement.removeClass('d-none').text(error);
                responseMessageElement.removeClass('text-success').addClass('text-danger');

            });
        }
    },
    onSave: async () => {
        let isValid = commission_detail.onValidateSave();
        // Jika form valid
        if (isValid) {
            let data = {
                Id: $("#commissioning_id").val(),
                ReqId: $("#commissioning_reqid").val(),
                SubmissionType: $("input[name='radioSubmitionType']:checked").val(),
                SubmitionDate: $("#commissiong_date").val(),
                Status: "DRAFT",
                CommissioningAccess: $("input[name='radioAREA']:checked").val(),
                IsHeavyEquipment: $("input[name='radioHeavyEquipment']:checked").val(),
                EquipmentNo: $("#equipment_no").val(),
                EquipmentType: $("#equipment_type").val(),
                EquipmentCategory: $("#equipment_category").val(),
                EquipmentMerk: $("#equipment_merk").val(),
                EquipmentModel: $("#equipment_model").val(),
                EquipmentChassis: $("#equipment_chassis").val(),
                EquipmentPlateNo: $("#equipment_plate").val(),
                EquipmentCompanyName: $("#equipment_company").val(),
                EquipmentProductYear: $("#equipment_year").val(),
                EquipmentAge: $("#equipment_age").val(),
                RegNo: $("#reg_no").val(),
            };

            // Kirim data ke API menggunakan axios
            axios.post('/Commissioning/Save', JSON.stringify(data), {
                headers: {
                    'Content-Type': 'application/json'
                }
            })
            .then(async function (response) {
                // Menangani respons dari server
                const result = await response.data;
                console.log('Success:', result);
                if (result.status == 200) {
                    $("#pills-information-tab").removeClass("active");
                    $('#pills-attachment-tab').removeClass('disabled');
                    $('#btn_send_request').removeClass('d-none');
                    $("#commissioning_reqid").val(result.data.reqId);
                    Swal.fire({
                        title: "Good job!",
                        text: "Data tersimpan silahkan melanjutkan mengunggah dokumen sebelum siap dikirim untuk pengajuan!!!",
                        icon: "success"
                    });
                }
                else {
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "Failed Update.!!!",
                        //footer: '<a href="#">Why do I have this issue?</a>'
                    });
                }
            })
            .catch(function (error) {
                // Menangani error jika terjadi
                console.error('Error:', error);
                alert('Failed to send data.');
            });
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Form ada yang belum diisi!!!",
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
            console.log("Failed to fetch file. Response not ok.");
        }
    },
    onSendRequest: async () => {
        let isValid = commission_detail.onValidateApproval();

        if (isValid) {
            let id = $("#commissioning_id").val();
            let data = {
                DocIdString: id,
                ReqId: $("#commissioning_reqid").val(),
                EmployeeId: commission_detail.data.session.users.employeeId,
                Module: "COMMISSIONING",
                RequestStatus: "COMPLETE",
                Department: commission_detail.data.session.users.department,
                CompanyId: "1"
            };
            fetch("/RequestApproval/Request/Create/" + id, {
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
    generatepdf: async () => {
        fetch('/Commissioning/GeneratePDF')
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    document.getElementById('pdfFrame').src = data.path;
                    var myModal = new bootstrap.Modal(document.getElementById('pdfModal'));
                    myModal.show();
                }
            });
    },
    onEvent: async () => {
        $("input[name='radioHeavyEquipment']").on("change", function () {
            $("#form_rincian").css('visibility', 'visible');
            let categoryEquipment = $("input[name='radioHeavyEquipment']:checked").val();
            if (categoryEquipment == "HEAVY_EQUIPMENT") {
                $("#equipment_category").val("HEAVY EQUIPMENT");
                let listEqp = commission_detail.data.equipment;
                listEqp = listEqp.filter((x) => { return x.category === "HEAVY EQUIPMENT" });
                listEqp.unshift({ id: "", text: "Pilih Unit", eqpCategory: ""});
                $("#equipment_no").html('').select2({
                    data: listEqp
                });
            } else {
                $("#equipment_category").val("");
                let listEqp = commission_detail.data.equipment;
                listEqp = listEqp.filter((x) => { return x.category !== "HEAVY EQUIPMENT" });
                listEqp.unshift({ id: "", text: "Pilih Unit", eqpCategory: "" });
                $("#equipment_no").html('').select2({
                    data: listEqp
                });
            }
        });
    }
}

$(() => {
    commission_detail.init();
});