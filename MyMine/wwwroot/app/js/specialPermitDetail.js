const lz = {
    data: {
        uploadId: 1,
        session: {},
        model: {},
        questions: [],
        answers: [],
        docs: [],
    },
    init: async () => {
        //$("#tanggal_terbit").flatpickr();
        /*$("#jam_terbit").flatpickr({
            enableTime: true,
            noCalendar: true,
            dateFormat: "H:i",
            time_24hr: true
        });*/
        let sessionData = JSON.parse(document.getElementById('data_special_permit').getAttribute('data-session'));
        console.log("sessionData:", sessionData);
        if (sessionData) {
            lz.data.session = sessionData;
        }
        var modelData = JSON.parse(document.getElementById('data_special_permit').getAttribute('data-model'));
        console.log("modelData:", modelData);
        if (modelData.id) {
            lz.data.model = modelData;
            await lz.fetchSpecialPermit();
        }
        let answers = JSON.parse(document.getElementById('data_special_permit').getAttribute('data-answers'));
        console.log("answers:", answers);
        if (answers) {
            lz.data.answers = answers;
        }
        let docs = JSON.parse(document.getElementById('data_special_permit').getAttribute('data-docs'));
        console.log("docs:", docs);
        if (answers) {
            lz.data.docs = docs;
            await lz.fetchDocs(docs);
        }
        
        await lz.eventElement();
        await lz.fetchPersyaratan();
    },
    eventElement: async () => {
        $('input[name="radioRequest"], input[name="radioMinePermit"]').on('change', function () {
        });

        $("#jenis_kegiaatan").on("change", async function () {
            console.log($(this).val());
            if ($("#jenis_kegiaatan").val() == "BEKERJA_DIDEKAT_HANTARAN_LISTRIK") {
                $(".non_hantaran_listrik").addClass("d-none");
                $(".hantaran_listrik").removeClass("d-none");
            } else {
                $(".non_hantaran_listrik").removeClass("d-none");
                $(".hantaran_listrik").addClass("d-none");
            }
            await lz.fetchPersyaratan();
        });
    },
    fetchPersyaratan: async () => {
        let status = $("#jenis_kegiaatan").val();
        if ($.fn.dataTable.isDataTable('#persayaratan_pekerjaan')) {
            $('#persayaratan_pekerjaan').DataTable().destroy();
        }

        const table = new DataTable('#persayaratan_pekerjaan', {
            responsive: true,
            ajax: {
                url: '/SpecialPermit/Question/Gets', // Ganti dengan endpoint kamu
                type: 'GET',
                data: function (d) {
                    return {
                        Search: status,
                    };
                },
                dataSrc: function (json) {
                    return json; // Data harus dalam format { data: [...] }
                },
                error: function (xhr, error, thrown) {
                    console.error("Error fetching data:", thrown);
                }
            },
            //data: lz.data.questions,
            columns: [
                {
                    data: 'nomor'
                },
                {
                    data: 'itemChecked',
                    width: 580,
                    render: function (data, type, row, meta) {
                        if (row.subItemChecked.length == 0) {
                            return `${data}`;
                        }

                        let child = "";
                        let x = "2";
                        row.subItemChecked.forEach((x) => {
                            const matches = [...x.itemChecked.matchAll(/\[unit:([^\]]+)\]/g)];
                            const units = matches.map(match => match[1]);
                            let str = `
                                ${x.itemChecked.replaceAll("[input_1]", '<input type="text" class="form-control value_subitem" data-unit="' + units[0] + '" style="width: 80px; height: fit-content; padding: 4px;">')
                                    .replaceAll("[input_2]", '<input type="text" class="form-control duration_subitem" data-unit="menit" style="width: 80px; height: fit-content; padding: 4px;">')
                                    .replaceAll("~", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;")
                                    .replaceAll("unit:", "")
                                }`;
                            child = child + `<div id="sub_${x.id}" class="my-24 d-flex gap-2 sub-item" data-id="${x.id}">${x.nomor}. ${str}</div>`;
                        });
                        return `<div>${data}</div>
                        <div class="text-md">${child}</div>`;
                    }
                },
                {
                    data: null,
                    width: 120,
                    render: function (data, type, row, meta) {
                        if (row.subItemChecked.length == 0) {
                            return `<div class="form-check checked-success d-flex align-items-center justify-content-center gap-2">
                                <input class="form-check-input multiple_choice" type="radio" name="radioAnswer_${row.id}" id="YES_${row.id}" value="YES" required>
                            </div>`;
                        }
                        let child = "";
                        row.subItemChecked.forEach((x) => {
                            child = child + `<div class="form-check checked-success d-flex align-items-center justify-content-center gap-2 py-20">
                                <input class="form-check-input multiple_choice" type="radio" name="radioAnswer_${x.id}" id="YES_${x.id}" value="YES" required>
                            </div>`;
                        });
                        return `
                            <div class="form-check checked-success d-flex align-items-center justify-content-center gap-2">
                                    <input class="form-check-input multiple_choice" type="radio" name="radioAnswer_${row.id}" id="YES_${row.id}" value="YES" required>
                                </div>
                            <div class="position-absolute start-0 w-100 mb-40" style="bottom: 0;">${child}</div>`;
                    },
                    createdCell: function (td, cellData, rowData, row, col) {
                        $(td).addClass('position-relative');
                    }
                },
                {
                    data: null,
                    width: 120,
                    render: function (data, type, row, meta) {
                        if (row.subItemChecked.length == 0) {
                            return `<div class="form-check checked-danger d-flex align-items-center justify-content-center gap-2">
                                <input class="form-check-input multiple_choice" type="radio" name="radioAnswer_${row.id}" id="NO_${row.id}" value="NO" required>
                            </div>`;
                        }
                        let child = "";
                        row.subItemChecked.forEach((x) => {
                            child = child + `<div class="form-check checked-danger d-flex align-items-center justify-content-center gap-2 py-20">
                                <input class="form-check-input multiple_choice" type="radio" name="radioAnswer_${x.id}" id="NO_${x.id}" value="NO" required>
                            </div>`;
                        });
                        return `
                            <div class="form-check checked-danger d-flex align-items-center justify-content-center gap-2">
                                    <input class="form-check-input multiple_choice" type="radio" name="radioAnswer_${row.id}" id="NO_${row.id}" value="NO" required>
                                </div>
                            <div class="position-absolute start-0 w-100 mb-40" style="bottom: 0;">${child}</div>`;
                    },
                    createdCell: function (td, cellData, rowData, row, col) {
                        $(td).addClass('position-relative');
                    }
                },
                {
                    data: null,
                    render: function (data, type, row, meta) {
                        //return `<input type="text" name="note_${row.id}" class="form-control text-input text_answer" />`;
                        if (row.subItemChecked.length == 0) {
                            return `<input type="text" id="note_${row.id}" name="note_${row.id}" class="form-control text-input text_answer" />`;
                        }
                        let child = `<input type="text" id="note_${row.id}" name="note_${row.id}" class="form-control text-input text_answer mb-24" />`;
                        row.subItemChecked.forEach((x) => {
                            child = child + `<input type="text" id="note_${x.id}" name="note_${x.id}" class="form-control text-input text_answer mb-20" />`;
                        });
                        return child;
                    },                    
                }
            ],
            createdRow: function (row, data, dataIndex) {
                $(row).attr('id', `questionId_${data.id}`);
                $(row).attr('data-id', `${data.id}`);
            },
            paging: false,
            searching: false,
            ordering: false,
            info: false
        });

        table.on('draw', function () {
            // your code here
            lz.fetchAnswer();
        });
    },
    fetchSpecialPermit: async () => {
        let dara = lz.data.model;

        if (dara) {
            $("#btn_send_request").removeClass("d-none");
        } else {
            $("#btn_send_request").addClass("d-none");
        }

        if (dara.status == "DRAFT") {
            $("#div_button_action").removeClass("d-none");
            $("#div_status_action").addClass("d-none");
        } else {
            let el = statusColor.find(x => x.name == dara.status);
            $("#div_button_action").addClass("d-none");
            $("#div_status_action").removeClass("d-none");
            $("#div_status_action").text(helper.capitalizeWord(dara.status) + " approval").addClass(el.class);
        }

        $("#id").val(dara.id);
        $("#jenis_kegiaatan").val(dara.activityType);
        $("#departemen").val(dara.department);
        $("#pengawas").val(dara.inspectorName);
        $("#kontraktor").val(dara.implementingContractor);
        $("#pjo").val(dara.pjoName);
        $("#tanggal_terbit").val(helper.format_yyyy_mm_dd(dara.issueDate));
        $("#jam_terbit").val(dara.issueTime);
        $("#mulai").val(dara.startDate);
        $("#selesai").val(dara.endDate);
        $("#lokasi").val(dara.workLocation);
        $("#deskripsi").val(dara.jobDescription);
        $("#nama_izin").val(dara.nameWhoAllowed);
        $("#peralatan").val(dara.specialEquipment);
        $("#bahaya").val(dara.workRelatedHazard);
        $("#req_id").val(dara.reqId);
        $("#status").val(dara.status);        
    },
    fetchAnswer: async () => {
        let gadis = lz.data.answers;
        gadis.map((d, i) => {
            //$("input[name='radioAnswer_" + d.questionId + "']:checked").val(d.multipleChoiceAnswer);
            $(`input[name="radioAnswer_${d.questionId}"][value="${d.multipleChoiceAnswer}"]`).prop("checked", true);
            $(`#note_${d.questionId}`).val(d.textAnswer);
            $(`#sub_${d.questionId}`).find(".value_subitem").val(d.valueSubitem);
            $(`#sub_${d.questionId}`).find(".duration_subitem").val(d.durationSubitem);
        })
    },
    fetchDocs: async (list) => {
        let attachments = $("#uploadList").empty();
        list.map((d, i) => {
            const listAttachment = `<div class="row mb-2 upload-row" id="row_upload_${i}">
                    <div class="col-md-3">
                        <label class="form-label">Pengendalian</label>
                        <input type="text" class="form-control pengendalian" name="pengendalian[]" placeholder="Pengendalian" value="${d.documentName}">
                    </div>
                    <div class="col-md-4">
                        <label class="form-label">Keterangan</label>
                        <input type="text" class="form-control keterangan" name="keterangan[]" placeholder="Keterangan" value="${d.description}">
                    </div>
                    <div class="col-md-3">
                        <div class="col-sm-12 form-check-file">
                            <div>
                                <label class="form-label fw-semibold text-primary-light text-md mb-8">File Pendukung [pdf] <span class="text-danger-600">*</span></label>
                            </div>
                            <div class="mb-8 upload-container d-inline-flex align-items-center gap-3">
                                <label for="upload_${i}" class="upload-label border border-neutral-600 fw-medium text-secondary-light px-16 py-12 radius-12 d-inline-flex align-items-center gap-2 bg-hover-neutral-200">
                                    <iconify-icon icon="solar:upload-linear" class="text-xl"></iconify-icon>
                                    <span class="spinner-border spinner-border-sm text-info d-none" role="status">
                                        <span class="visually-hidden">Loading...</span>
                                    </span>
                                    Click to upload
                                    <input id="upload_${i}" type="file" class="form-control w-auto mt-24 form-control-lg upload-input" accept=".pdf" onchange="lz.onUpload(this)" hidden />
                                </label>
                                <button class="btn btn-outline-info-600 radius-8 p-20 w-60-px h-50-px d-flex align-items-center justify-content-center gap-2 show_file" data-path="${d.filePath}" onclick="lz.showPDF(this)">
                                    <iconify-icon icon="solar:eye-scan-bold" class=""></iconify-icon>
                                </button>
                            </div>
                        </div>
                    </div>
                    
                    <div class="col-md-2 d-flex align-items-center justify-content-center">
                        <button type="button" class="btn btn-success btn-add me-2 me-12" onclick="lz.addFile(this)">
                            <iconify-icon icon="hugeicons:add-02" class="menu-icon"></iconify-icon>
                        </button>
                        <button type="button" class="btn btn-danger btn-remove" onclick="lz.deleteFile(this)">
                            <iconify-icon icon="hugeicons:delete-02" class="menu-icon"></iconify-icon>
                        </button>
                    </div>
                </div>`;
            attachments.append(listAttachment);
        });
    },
    addFile: (e) => {
        let id = lz.data.uploadId + 1;
        let row = $(e).closest('.upload-row').clone();
        row.find('input').val(''); // kosongkan nilai input
        row.find('.upload-label').attr('for', `upload_${id}`);
        row.find('.upload-input').attr('id', `upload_${id}`);
        row.attr('id', `row_upload_${id}`);
        $('#uploadList').append(row);
        lz.data.uploadId = id;
    },
    deleteFile: (e) => {
        if($('#uploadList .upload-row').length > 1) {
            $(e).closest('.upload-row').remove();
        }
    },
    onUpload: async (e) => {
        // Cari elemen div.row terdekat dari input file
        const row = e.closest('.upload-row');

        // Ambil nilai dari input pengendalian dan keterangan dalam baris ini
        const pengendalian = row.querySelector('.pengendalian')?.value || '';
        const keterangan = row.querySelector('.keterangan')?.value || '';

        if (pengendalian == '') {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Please fill field of 'Pengendalian'",
            });
            return;
        }
        var file = e.files[0];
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
                SpecialPermitId: $('#id').val(),
                DocumentName: pengendalian,
                Description: keterangan,
            }
            var formData = new FormData();  // Membuat objek FormData baru

            // Menambahkan file dan data ke FormData
            formData.append('module', "SPECIAL_PERMIT");
            formData.append('file', file);  // Menambahkan file
            formData.append('data', JSON.stringify(data));  // Menambahkan data JSON

            console.log("param:", data);
            fetch('/SpecialPermit/Upload', {
                method: 'POST',
                body: formData  // Kirim FormData sebagai body
            })
            .then(response => {
                if (!response.ok) {
                    throw new Error(`HTTP error! Status: ${response.status}`);
                }
                return response.json();
            })  // Mengubah response menjadi JSON
            .then(res => {
                console.log("res:", res);
                Swal.fire({
                    title: "Good job!",
                    text: "File has been uploaded, thanks..!!!",
                    icon: "success"
                });
            })
            .catch(error => {
                console.log(error);
                responseMessageElement.removeClass('d-none').text(error);
                responseMessageElement.removeClass('text-success').addClass('text-danger');
                $(element).siblings('.spinner-border').addClass('d-none');
            });
        }
    },
    onSave: async () => {
        $("#icon_save").addClass("d-none");
        $("#loading_save").removeClass("d-none");

        lz.data.model = {
            IsNew: ($("#is_new").val().toLowerCase() == "true"),
            Id: $("#id").val(),
            ActivityType: $("#jenis_kegiaatan").val().toUpperCase(),
            ApplicantNik: $("#nama_pemohon").attr("data-nik"),
            ApplicantName: $("#nama_pemohon").val().toUpperCase(),
            Department: $("#jenis_kegiaatan").val() == "BEKERJA_DIDEKAT_HANTARAN_LISTRIK" ? $("#departemen").val().toUpperCase() : $("#departemen").val().toUpperCase(),
            EmployeeId: lz.data.model.employeeId,
            //inspector_nik: $("").val(),
            InspectorName: $("#pengawas").val().toUpperCase(),
            ImplementingContractor: $("#kontraktor").val().toUpperCase(),
            PjoName: $("#pjo").val().toUpperCase(),
            IssueDate: new Date($("#tanggal_terbit").val()),
            /*IssueTime: (() => {
                const timeVal = $("#jam_terbit").val(); // contoh: "09:30"
                if (!timeVal) return null;
                const [hh, mm] = timeVal.split(":");
                return `PT${hh}H${mm || "00"}M`; // ex: "PT09H30M"
            })(),*/
            IssueTime: (() => {
                let timeVal = $("#jam_terbit").val(); // contoh: "09:15"
                timeVal = timeVal.length > 5 ? timeVal.substr(0, 5) : timeVal;
                return timeVal ? `${timeVal}:00` : null; // jadi "09:15:00"
            })(),
            StartDate: new Date($("#mulai").val()),
            EndDate: new Date($("#selesai").val()),
            WorkLocation: $("#lokasi").val().toUpperCase(),
            JobDescription: $("#deskripsi").val().toUpperCase(),
            NameWhoAllowed: $("#nama_izin").val().toUpperCase(),
            SpecialEquipment: $("#peralatan").val().toUpperCase(),
            WorkRelatedHazard: $("#bahaya").val().toUpperCase(),
            ReqId: $("#req_id").val(),
            Status: $("#status").val(),
        }

        let param = {
            SpecialPermit: lz.data.model,
            Answers: []
        };
            

        console.log("param:", param);
        let answers = [];

        $("#persayaratan_pekerjaan tbody tr").map((x, e) => {
            let attr = $(e).find(".multiple_choice").attr("name");
            answers.push({
                SpecialPermitId: param.Id,
                QuestionId: $(e).data("id"),
                EmployeeId: param.EmployeeId,
                MultipleChoiceAnswer: $("input[name='"+attr+"']:checked").val() ?? null,
                TextAnswer: $(e).find(".text_answer").val() ?? "",
            });
        });

        $("#persayaratan_pekerjaan .sub-item").map((x, e) => {
            let dataId = $(e).data("id");
            let attr = `radioAnswer_${dataId}`;
            let textId = `#note_${dataId}`;
            answers.push({
                SpecialPermitId: param.Id,
                QuestionId: dataId,
                EmployeeId: param.EmployeeId,
                MultipleChoiceAnswer: $("input[name='" + attr + "']:checked").val() ?? null,
                ValueSubitem: $(e).find(".value_subitem").val() ?? null,
                UnitSubitem: $(e).find(".value_subitem").data("unit") ?? null,
                DurationSubitem: $(e).find(".duration_subitem").val() ?? null,
                TextAnswer: $(textId).val() ?? "",
            });
        });

        lz.data.answers = answers;
        console.log(answers);
        param.Answers = answers;

        // console.log(JSON.stringify(lz.data.model, null, 2));
        // return false;
        let url = "/SpecialPermit/Save";
        const response = await fetch(`/SpecialPermit/Save`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(param),
        });
        if (response.ok) {
            const result = await response.json();
            console.log("result:", result);
            if (result.status == 200) {
                $("#req_id").val(result.data.specialPermit.reqId);
                $("#status").val(result.data.specialPermit.status);
                $("#btn_send_request").removeClass("d-none");
                Swal.fire({
                    title: "Good job!",
                    text: "Data tersimpan silahkan melanjutkan mengunggah dokumen sebelum siap dikirim untuk pengajuan!!!",
                    icon: "success"
                });
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: result.message,
                });
            }
            $("#icon_save").removeClass("d-none");
            $("#loading_save").addClass("d-none");
        }

        /*fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(data),  // Mengirimkan data dalam format JSON
        }).then(response => {
            // Mengecek apakah status response ok (2xx)
            if (!response.ok) {
                throw new Error(`HTTP error! Status: ${response.status}`);
            }
            return response.json();  // Mengkonversi response menjadi JSON jika status ok
        }).then(data => {
            console.log('res data:', data);

        });*/
    }, 
    showPDF: async (el) => {
        /*$("#loader_" + id).removeClass("d-none");
        $("#pdf_" + id).addClass("d-none");*/
        let filepath = $(el).attr("data-path");
        /*if (filetype.startsWith("image")) {
            await reqAppDetail.onShowImage(filepath);
            await $("#documentModal").modal('show');
            return false;
        }*/

        const response = await fetch('/Attachment/File/ByFilename/' + filepath, {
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
                const imgBlob = await response.blob();  // Mendapatkan file gambar sebagai Blob
                const imgUrl = URL.createObjectURL(imgBlob);  // Membuat URL object untuk gambar
                $('#file_image').attr('src', imgUrl);  // Menampilkan gambar di elemen
            }
            // Jika file adalah PDF
            else if (contentType === 'application/pdf') {
                const pdfBlob = await response.blob();  // Mendapatkan file PDF sebagai Blob
                const pdfUrl = URL.createObjectURL(pdfBlob);  // Membuat URL object untuk PDF
                const pdfViewer = $('<object>')
                    .attr('data', pdfUrl)
                    .attr('type', contentType)
                    .css('width', '100%')
                    .css('height', '100%');
                $('#file-container').empty().append(pdfViewer);  // Menampilkan PDF
                $('#file-container').removeClass('d-none');  // Menampilkan elemen PDF
                $('#file_image').addClass('d-none');
            } else {
                alert('Unsupported file type.');
            }
        } else {
            // Menangani jika respons bukan OK (misalnya 404 atau 500)
            const errorText = `Server returned an error: ${response.status} ${response.statusText}`;
            console.error(errorText);
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: errorText,
            });
            console.log("Failed to fetch file. Response not ok.");
        }
    },
    onSendRequest: async () => {
        $("#icon_send").addClass("d-none");
        $("#loading_send").removeClass("d-none");

        let id = $("#id").val();
        let data = {
            DocIdString: id,
            ReqId: $("#req_id").val(),
            EmployeeId: "",
            Module: "SPECIAL_PERMIT",
            RequestStatus: "COMPLETE",
            Department: lz.data.session.users.department,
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
                $("#icon_send").removeClass("d-none");
                $("#loading_send").addClass("d-none");
            })
            .catch(error => {
                $("#icon_send").removeClass("d-none");
                $("#loading_send").addClass("d-none");
                console.error('Error:', error);  // Menangani error jika terjadi
            });
    }
}

$(() => {
    lz.init();
});