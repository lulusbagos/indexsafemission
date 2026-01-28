const reqAppDetail = {
    data: {
        module: "",
        orderListLoc: [{ code: "GNR" }, { code: "PIT" }, { code: "PORT" }, { code: "CPP33" }, { code: "GHND" }, { code: "BLAST" }, { code: "QRY" }],
        qrcode: null,
        textqrcode: "",
        qrcode2: null,
        textqrcode2: "",
        sign: {},
        status: "",
        actionBy: "",
        department: "",
        session: {},
        mcu: {},
        mcuRole: [3, 10],
        colorCard: "#209c29",
        isRoundedPhoto: false,
    },
    init: async () => {
        var requestData;
        var sessionData = JSON.parse(document.getElementById('data_request').getAttribute('data-session'));
        console.log("sessionData:", sessionData);
        if (sessionData) {
            reqAppDetail.data.session = sessionData;
        }

        reqAppDetail.data.ActionBy = sessionData.users.employeeId;
        reqAppDetail.dataRoleId = sessionData.activeRoleId;

        var elementData = document.getElementById('data_request').getAttribute('data-request');
        if (elementData) {
            requestData = JSON.parse(elementData);
            //reqAppDetail.data.commissioning = requestData;
            console.log("requestData:", requestData);
            reqAppDetail.data.module = requestData.request.module;
            if (requestData.request.module == "PERMIT") {
                await reqAppDetail.fetchLocation();
                await reqAppDetail.fetchPermit(requestData);
            } else if (requestData.request.module == "SIMPER") {

            } else if (requestData.request.module == "COMMISSIONING") {
                await reqAppDetail.fetchCommissioning(requestData);
            } else if (requestData.request.module == "SPECIAL_PERMIT") {
                await reqAppDetail.fetctSpecialPermit(requestData);
            }
            // print commissioning / permit
            if (requestData.request.status == "READY_TO_PRINT") {
                if (requestData.request.module == "PERMIT") {
                    //alert("print permit");
                } else if (requestData.request.module == "COMMISSIONING") {
                    //alert("print commissioning");
                    $("#print_reg").text(requestData.data.regNo);
                    $("#print_equipment").text(requestData.data.equipmentNo);
                    $("#print_start_date").text(helper.format_date_fullmonth_witout_time(new Date(requestData.data.submitionDate)));
                    $("#print_end_date").text(helper.format_date_fullmonth_witout_time(helper.dateAddYear(new Date(requestData.data.submitionDate), 1)));
                    if (requestData.others.length > 0) {
                        $("#print_recommissing_date").text(helper.format_date_fullmonth_witout_time(new Date(requestData.others.find((o) => { return o.positionTeam == "SAFETY" }).inspectionDate)));
                    }
                    /*$("#pitCheck").html('<iconify-icon icon="solar:stop-bold"></iconify-icon>');
                    $("#nonPitCheck").html('<iconify-icon icon="solar:stop-bold"></iconify-icon>');*/
                    if (requestData.data.commissioningAccess == "PIT_AREA") {
                        $("#pitCheck").html('&#10004;');
                    } else if (requestData.data.commissioningAccess == "NON_PIT_AREA") {
                        $("#nonPitCheck").html('&#10004;');

                    }
                }

            }
        }

        if (sessionData) {
            if (sessionData.activeRoleId == 3) {
                $("#div_attachment_mcu").removeClass("d-none");
                $("#upload_mcu").removeClass("d-none");
            }
            // console.log("sessionData:", sessionData.activeRoleId, sessionData.activeRoleName);
            if (sessionData.activeRoleName == "COMMISSIONER" || sessionData.activeRoleId == 11) {
                // if (sessionData.activeRoleName == "COMMISSIONER" || sessionData.activeRoleId == 11 || sessionData.activeRoleId == 1) {
                $("#commissioning_li").removeClass("d-none");
                $("#btn_complete").removeClass("d-none");
                $("#list_approval_process").addClass("d-none");
            } else {
                $("#commissioning_li").addClass("d-none");
                //$("#btn_complete").removeClass("d-none");
                // $("#list_approval_process").addClass("d-none");
                /*if (sessionData.activeRoleId == 1) {
                    $("#commissioning_li").addClass("d-none");
                    $("#btn_complete").removeClass("d-none");
                    $("#list_approval_process").addClass("d-none");
                }
                else {
                    $("#commissioning_li").removeClass("d-none");
                    $("#btn_complete").addClass("d-none");
                    $("#list_approval_process").removeClass("d-none");
                } */
                /*$("#commissioning_li").addClass("d-none");
                $("#btn_complete").addClass("d-none");
                $("#list_approval_process").removeClass("d-none");*/
            }

            // menampilkan hasil commissioning
            if (requestData.others && requestData.others.length > 0 && requestData.request.module == "COMMISSIONING") {
                $("#upload_commissioning").addClass("d-none");
                $("#commissioning_li").removeClass("d-none");
                var safety = requestData.others.find((x) => { return x.positionTeam == "SAFETY" });
                // console.log("safety:", safety);
                $("#safety_inspection_date").val(helper.format_yyyy_mm_dd(safety.inspectionDate)).attr("readonly", true);
                $("#safety_graduation_date").val(helper.format_yyyy_mm_dd(safety.graduationDate)).attr("readonly", true);
                $("#safety_nik").val(safety.nik).attr("readonly", true);
                $("#safety_name").val(safety.fullname).attr("readonly", true);
                $("#safety_company").val(safety.companyName).attr("readonly", true);
                $("#safety_department").val(safety.department).attr("readonly", true);
                $('input[name="radioSafetyIsPassed"][value="' + safety.equipmentStated + '"]').prop('checked', true);

                var trainer = requestData.others.find((x) => { return x.positionTeam == "TRAINER" });
                // console.log("trainer:", trainer);
                $("#trainer_inspection_date").val(helper.format_yyyy_mm_dd(trainer.inspectionDate)).attr("readonly", true);
                $("#trainer_graduation_date").val(helper.format_yyyy_mm_dd(trainer.graduationDate)).attr("readonly", true);
                $("#trainer_nik").val(trainer.nik).attr("readonly", true);
                $("#trainer_name").val(trainer.fullname).attr("readonly", true);
                $("#trainer_company").val(trainer.companyName).attr("readonly", true);
                $("#trainer_department").val(trainer.department).attr("readonly", true);
                $('input[name="radioTrainerIsPassed"][value="' + trainer.equipmentStated + '"]').prop('checked', true);

                var maintenance = requestData.others.find((x) => { return x.positionTeam == "MAINTENANCE" });
                // console.log("trainer:", maintenance);
                $("#maintenance_inspection_date").val(helper.format_yyyy_mm_dd(maintenance.inspectionDate)).attr("readonly", true);
                $("#maintenance_graduation_date").val(helper.format_yyyy_mm_dd(maintenance.graduationDate)).attr("readonly", true);
                $("#maintenance_nik").val(maintenance.nik).attr("readonly", true);
                $("#maintenance_name").val(maintenance.fullname).attr("readonly", true);
                $("#maintenance_company").val(maintenance.companyName).attr("readonly", true);
                $("#maintenance_department").val(maintenance.department).attr("readonly", true);
                $('input[name="radioMaintenanceIsPassed"][value="' + maintenance.equipmentStated + '"]').prop('checked', true);
            }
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
                //let list_location_access = $("#list_location_access");
                result.data.forEach(function (d, i) {
                    const listLoc = `<div class="col-sm-3 d-flex gap-10">
                        <div class="form-check style-check d-flex align-items-center">
                            <input class="form-check-input radius-4 border border-neutral-500" type="checkbox" name="checkAccess" id="${d.code}" value="${d.code}" disabled readonly />
                        </div>
                        <label for="${d.code}" class="form-label fw-medium text-primary-light mb-0">${d.locationName}</label>
                    </div>`
                    location_type.append(listLoc);
                    /*const listLocAccess = `
                        <li class="d-flex align-items-center justify-content-between mb-0">
                            <div class="d-flex align-items-center gap-4">
                                <span class="d-flex text-sm">${(i+1)}</span>
                            </div>

                        </li>`;
                    list_location_access.append(listLocAccess);*/
                });
            }
        }
    },
    fetchHistoryPermit: async (nik) => {
        const response = await fetch("/MinePermit/Gets/Ktp/" + nik, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const res = await response.json();
            if (res.status == 200) {
                res.data.forEach((item, i) => {
                    let expDate = helper.dateAddYear(new Date(item.mulaiKerja), 1);
                    listItem = `
                        <li class="list-group-item d-flex align-items-center justify-content-between border text-secondary-light p-16 bg-base border-bottom-0">
                            <div class="d-flex align-items-center gap-4">
                                <span class="d-flex text-primary text-xl">
                                    <iconify-icon icon="hugeicons:pdf-02" class="text-2xl"></iconify-icon>
                                </span>
                                <div>
                                    <div class="fw-semibold text-primary">${helper.capitalizeWord(item.perusahaan)}</div>
                                    <div class="mt-8 d-flex gap-10">
                                        <span class="text-sm text-secondary-600 py-2 fw-semibold">${item.departemen}</span> -
                                        <span class="text-sm text-secondary-600 py-2 fw-semibold">${item.posisi}</span>
                                    </div>
                                    <div class="mt-8">
                                        <span class="text-sm text-secondary-600 py-2 fw-semibold">${helper.format_yyyy_mm_dd(item.mulaiKerja)} s/d ${helper.format_yyyy_mm_dd(expDate)}</span> 
                                        <span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${item.status}</span>
                                    </div>
                                </div>
                            </div>
                        </li>
                    `;
                    $('#list_history').append(listItem);
                });
            }
        }
    },
    fetchHistoryCommissioning: async (eqpNo) => {
        const response = await fetch("/Commissioning/GetByEqupment/Number/" + eqpNo, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const res = await response.json();
            if (res.status == 200) {
                //console.log("history commissioning: ", res)
                res.data.forEach((item, i) => {
                    let expDate = helper.dateAddYear(new Date(item.mulaiKerja), 1);
                    listItem = `
                        <li class="list-group-item d-flex align-items-center justify-content-between border text-secondary-light p-16 bg-base border-bottom-1">
                            <div class="d-flex align-items-center gap-4">
                                <span class="d-flex text-primary text-xl">
                                    <iconify-icon icon="hugeicons:pdf-02" class="text-2xl"></iconify-icon>
                                </span>
                                <div>
                                    <div class="fw-semibold text-primary">${helper.capitalizeWord(item.equipmentCompanyName)}</div>
                                    <div class="mt-8 gap-10">
                                        <div class="text-sm text-secondary-600 py-2 fw-semibold">${item.equipmentNo} - ${item.equipmentCategory}</div>
                                        <div class="text-sm text-secondary-600 py-2 fw-semibold fst-italic">${item.equipmentMerk} - ${item.equipmentProductYear}</div>
                                    </div>
                                    <div class="mt-8">
                                        <span class="text-sm text-secondary-600 py-2 fw-semibold">Pengajuan: ${helper.format_yyyy_mm_dd(item.submitionDate)}</span> 
                                        <span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${item.status}</span>
                                    </div>
                                </div>
                            </div>
                        </li>
                    `;
                    $('#list_history').append(listItem);
                });
            }
        }
    },
    fetchPermit: async (req) => {
        console.log("===>>> permit:", req);
        let foto = req.attachment.find((x) => x.documentName == "FOTO");
        let el = statusColor.find(x => x.name == req.request.status);
        // console.log("el:", el)
        //let fullpath = foto.filePath.replace(/\\/g, '~');

        reqAppDetail.data.DocId = req.request.docId;
        reqAppDetail.data.Nomor = req.request.nomor;
        reqAppDetail.data.ReqId = req.request.reqId;
        reqAppDetail.data.EmployeeId = req.request.nik;
        reqAppDetail.data.Module = req.request.module;
        reqAppDetail.data.EmployeeName = req.request.nama;
        reqAppDetail.data.Pengajuan = req.request.pengajuan;
        if (req.request.photoPath) {
            let fullpath = req.request.photoPath.replace(/\\/g, '~');
            reqAppDetail.onShowImage(fullpath);
        } else {
            if (req.data.oneDbEmployee) {
                let fullpath = req.data.oneDbEmployee.photoFile.replaceAll("/", '~');
                reqAppDetail.showPhotoOneDB(fullpath);
            }
        }

        // console.log("req.request:", req.request);
        // jika status dokumen waiting maka buka action button
        if (req.request.requestStatus == "WAITING") {
            $("#div_button_action").removeClass("d-none");
            $("#div_status_action").addClass("d-none");

            /*if (req.request.requestStatus == "WAITING") {
                $("#btn_complete").attr("data-status", "COMPLETE");
            } else {
                $("#btn_complete").attr("data-status", "CLOSED");
            }*/
        } else {
            let el = statusColor.find(x => x.name == req.request.requestStatus);
            $("#div_button_action").addClass("d-none");
            $("#div_status_action").removeClass("d-none");
            if (req.request.status == "PRINTED") {
                $("#div_status_action").text(helper.capitalizeWord(req.request.status.replaceAll("_", " "))).addClass(el.class);
            } else {
                $("#div_status_action").text(helper.capitalizeWord(req.request.status.replaceAll("_", " ")) + " approval").addClass(el.class);
            }
        }
        $("#tanggal").text(`: ${helper.format_yyyy_mm_dd(req.request.tanggal)}`);
        $("#req_id").text(`: ${req.request.reqId}`);
        $("#nomor").text(`: ${req.request.nomor}`);
        $("#nama").text(`${req.request.nama}`);
        $("#perusahaan").text(`${req.request.perusahaan}`);
        $("#pengajuan").text(`: ${req.request.pengajuan.replace('MINE_PERMIT', 'PERMIT')}`);
        if (req.request.pengajuan == "MINE_PERMIT_TEMPORARY" || req.request.pengajuan == "MINE_PERMIT_VISITOR") {
            $("#tipe_pengajuan").parent().addClass("d-none");
        }  
        $("#tipe_pengajuan").text(`: ${req.request.tipePengajuan}`);
        $("#nik").text(`: ${req.request.nik}`);
        $("#departemen").text(`: ${req.request.departemen}`);
        $("#posisi").text(`: ${req.request.posisi}`);

        $("#print_nomor").text(`${req.request.nomor}`);
        $("#print_nama").text(`${helper.formatNama(req.request.nama)}`);
        $("#print_jabatan").text(`${req.request.jabatan}`);
        $("#print_nik").text(`: ${req.request.nik}`);
        $("#print_join_date").text(`: ${helper.format_date_fullmonth_witout_time(new Date(req.data.mulaiKerja))}`);
        
        $("#print_department").text(req.request.departemen);
        $("#print_posisi").text(req.request.posisi);
        $("#print_perusahaan").text(req.data.perusahaan.split("-")[0]);

        if (req.request.status == 'WAITING') {
            $("#status").html(`<span class="${el.class}">${req.request.status} action by ${req.request.roleName}</span>`);
        } else if (req.request.status == 'REJECTED') {
            reqAppDetail.data.status = req.request.status;
            reqAppDetail.data.actionBy = req.request.roleName;
            $("#status").html(`<span class="${el.class}">${req.request.status.replaceAll("_", " ")} by ${req.request.roleName}</span>`);
        } else if (req.request.status == 'REVISION') {
            $("#status").html(`<span class="${el.class}">Need ${req.request.status.replaceAll("_", " ")} from ${req.request.roleName}</span>`);
        }

        const response = await fetch("/MinePermit/GetId/" + req.request.docId, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const res = await response.json();
            if (res.success) {
                let accessLoc = res.permitData.aksesLokasi.split(",");
                $("#ktp").val(res.permitData.ktp);
                $("#jenis_kelamin").val(res.permitData.kelamin);
                $("#tempat_lahir").val(res.permitData.tmpLahir);
                $("#tanggal_lahir").val(helper.format_yyyy_mm_dd(res.permitData.tglLahir));
                $("#agama").val(res.permitData.agama);
                $("#status_nikah").val(res.permitData.pernikahan);
                $("#wn").val(res.permitData.warganegara);
                $("#negara").val(res.permitData.negara);
                $("#darah").val(res.permitData.darah);
                $("#pendidikan").val(res.permitData.pendidikan);
                reqAppDetail.data.textqrcode = req.data.qrCodeFront;
                reqAppDetail.data.textqrcode2 = req.data.qrCodeBack;
                helper.setCheckboxesChecked("checkAccess", accessLoc);
                reqAppDetail.data.orderListLoc.forEach((item, i) => {
                    if (accessLoc.indexOf(item.code) >= 0) {
                        item.isSelected = true;
                    } else {
                        item.isSelected = false;
                    }
                });

                //console.log("===>>", reqAppDetail.data.orderListLoc);
                let listLocAccess = ``;
                let list_location_access = $("#list_location_access");
                reqAppDetail.data.orderListLoc.forEach(function (item, i) {
                    if (item.isSelected) {
                        listLocAccess = `
                        <li class="d-flex align-items-center justify-content-between mb-0">
                            <div class="d-flex align-items-center gap-4">
                                <span class="d-flex text-sm text-success-900 fw-bold text-xl">&#10003;</span>
                            </div>
                        </li>`;
                    } else {
                        listLocAccess = `
                        <li class="d-flex align-items-center justify-content-between mb-0">
                            <div class="d-flex align-items-center gap-4">
                                <span class="d-flex text-sm text-danger-900 fw-bold">&#10005;</span>
                            </div>
                        </li>`;
                    }

                    list_location_access.append(listLocAccess);
                });
            }
        }

        // attachment list
        /*let arrAttachmnent = [];
        req.attachment.forEach((item, i) => {
            arrAttachmnent.push({
                documentName: item.documentName,
                fileType: item.fileType
            });
        });
        console.log("arrAttachmnent:", arrAttachmnent);*/
        
        let filepath = "", listItem = "", htmlMcu = ``;
        const typeAttachement = [
            {
                documentName: "KTP"
            },
            {
                documentName: "SURAT_DINAS"
            },
            {
                documentName: "MCU"
            },
            {
                documentName: "VAKSIN"
            },
            {
                documentName: "IJAZAH_PENDIDIKAN"
            },
            {
                documentName: "SERTIFIKAT_BAHAN_PELEDAK"
            },
            {
                documentName: "MINEPERMIT_LAMA"
            },
            {
                documentName: "IMTAS"
            },
            {
                documentName: "KITAS"
            },
            {
                documentName: "VISA"
            },
            {
                documentName: "PASSPORT"
            }];

        /*const mergeByName = (a1, a2) =>
            a1.map(itm => ({
                ...a2.find((item) => (item.documentName === itm.documentName) && item),
                ...itm
            }));
        let newArr = mergeByName(typeAttachement, arrAttachmnent)
        console.log("merge:", newArr);*/
        /*newArr.forEach(item => {
            console.log(item.fileType)
        });*/
        let arrWna = [];
        if (req.data.warganegara == "WNI") {
            arrWna = ["IMTAS", "KITAS", "VISA", "PASSPORT"];
        }
        typeAttachement.forEach((item, i) => {
            let dnone = "";
            let accept = "";
            if (item.documentName == 'KTP') {
                accept = ".pdf, .jpg, .jpeg, .png"
            } else {
                accept = ".pdf";
            }
            // console.log(item.documentName, arrWna.includes(item.documentName))
            if (arrWna.includes(item.documentName)) {
                dnone = "d-none"
            }
            listItem = `
                <li id="attachment_${item.documentName.toLowerCase()}" class="${dnone} list-group-item d-flex align-items-center justify-content-between border text-secondary-light p-16 bg-base border-bottom-0">
                    <div class="d-flex align-items-center gap-4">
                        <span class="d-flex text-primary text-xl">
                            <iconify-icon icon="hugeicons:pdf-02" class="text-2xl"></iconify-icon>
                        </span>
                        <div>
                            <div class="fw-semibold">${helper.capitalizeWord(item.documentName.replaceAll("_", " "))}</div>
                            <div class="mt-8"><span class="fileType text-sm bg-warning-100 text-warning-700 radius-4 px-10 py-2 fw-semibold">Tidak ada file diunggah</span></div>
                        </div>
                    </div>
                    <div class="d-grid gap-3 d-md-flex justify-content-md-end">
                        <button id="show_file_${item.documentName.toLowerCase()}" class="btn btn-sm rounded-pill btn-outline-primary-600 radius-8 px-20 py-11 d-flex align-items-center gap-2 show_file download_document d-none" data-path="" data-type="" onclick="reqAppDetail.onShowfile(this)">
                            <iconify-icon icon="hugeicons:file-search" class="text-lg"></iconify-icon> Unduh
                        </button>                        
                        <label for="file_${item.documentName.toLowerCase()}" class="btn btn-sm rounded-pill btn-outline-success-600 radius-8 px-20 py-11 d-flex align-items-center justify-content-center gap-2 upload_document d-none">
                            <iconify-icon icon="hugeicons:upload-01" class="text-xl icon_upload"></iconify-icon>
                            <div class="spinner-border spinner-border-sm text-success icon_loading d-none" role="status">
                                <span class="visually-hidden">Loading...</span>
                            </div>
                            Unggah
                            <input type="file" class="form-control w-auto mt-24 form-control-lg" id="file_${item.documentName.toLowerCase()}" accept="${accept}" onchange="reqAppDetail.onUpload(this, '${item.documentName}', '${reqAppDetail.data.module}')" hidden />
                        </label>
                    </div>
                </li>
            `;

            $('#list_attachment').append(listItem);
        });
        req.attachment.forEach((item, i) => {
            //console.log(item)
            /*if (item.documentName == "MCU") {
                $("#show_file_mcu").attr("data-path", item.filePath.replace(/\\/g, '~'));
                $("#show_file_mcu").attr("data-type", item.fileType);
            }*/
            let accept = "";
            if (item.documentName == 'KTP') {
                accept = ".pdf, .jpg, .jpeg, .png"
            } else {
                accept = ".pdf";
            }
            filepath = item.filePath.replace(/\\/g, '~');
            const div = $("#list_attachment").find(`#attachment_${item.documentName.toLowerCase()}`);
            // console.log(item.documentName.toLowerCase(), $(div).attr("id"))
            $(div).find(".fileType").removeClass("bg-warning-100 text-warning-700");
            $(div).find(".fileType").addClass("bg-success-100 text-primary-700").text(item.fileType);
            $(div).find(".download_document").removeClass("d-none");
            $(div).find(`#show_file_${item.documentName.toLowerCase()}`).attr("data-path", filepath);
            $(div).find(`#show_file_${item.documentName.toLowerCase()}`).attr("data-type", item.fileType);
            $(div).find(`#show_file_${item.documentName.toLowerCase()}`).attr("onclick", `reqAppDetail.onShowfile(this)`);
            $(div).find(`#file_${item.documentName.toLowerCase()}`).attr("accept", accept);
            $(div).find(`#file_${item.documentName.toLowerCase()}`).attr("onchange", `reqAppDetail.onUpload(this, '${item.documentName}', '${reqAppDetail.data.module}')`);
            
/*
            listItem = `
                <li class="list-group-item d-flex align-items-center justify-content-between border text-secondary-light p-16 bg-base border-bottom-0">
                    <div class="d-flex align-items-center gap-4">
                        <span class="d-flex text-primary text-xl">
                            <iconify-icon icon="hugeicons:pdf-02" class="text-2xl"></iconify-icon>
                        </span>
                        <div>
                            <div class="fw-semibold">${helper.capitalizeWord(item.documentName.replaceAll("_", " "))}</div>
                            <div class="mt-8"><span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${item.fileType}</span></div>
                        </div>
                    </div>
                    <div class="d-grid gap-3 d-md-flex justify-content-md-end">
                        <button id="show_file_${item.documentName.toLowerCase()}" class="btn btn-sm rounded-pill btn-outline-primary-600 radius-8 px-20 py-11 d-flex align-items-center gap-2 show_file" data-path="${filepath}" data-type="${item.fileType}" onclick="reqAppDetail.onShowfile(this)">
                            <iconify-icon icon="hugeicons:file-search" class="text-lg"></iconify-icon> Unduh
                        </button>                        
                        <label for="file_${item.documentName.toLowerCase()}" class="btn btn-sm rounded-pill btn-outline-success-600 radius-8 px-20 py-11 d-flex align-items-center justify-content-center gap-2 upload_document d-none">
                            <iconify-icon icon="hugeicons:upload-01" class="text-xl icon_upload"></iconify-icon>
                            <div class="spinner-border spinner-border-sm text-success icon_loading d-none" role="status">
                                <span class="visually-hidden">Loading...</span>
                            </div>
                            Upload
                            <input type="file" class="form-control w-auto mt-24 form-control-lg" id="file_${item.documentName.toLowerCase()}" accept="${accept}" onchange="reqAppDetail.onUpload(this, '${item.documentName}', '${reqAppDetail.data.module}')" hidden />
                        </label>
                    </div>
                </li>
            `;
*/
            // $('#list_attachment').append(listItem);
        });

        if (req.data.oneDbMcus && req.data.oneDbMcus.length > 0) {
            //alert("mcu")
            let html = ``;
            req.data.oneDbMcus.forEach((x) => {
                html = `<div id="attachment_mcu_${x.idMcu}" class="d-flex justify-content-between gap-20 border-bottom my-12">
                    <div class="col-sm-8">
                        <label for="logo" class="form-label fw-semibold text-primary-light text-sm mb-8">
                            <span>Tanggal Mcu: ${helper.format_date_fullmonth_witout_time(new Date(x.tglMcu))}</span> - <span class="fst-italic">${x.hasilMcu}</span>
                            <br />Keterangan: ${x.ketMcu}
                        </label >
                    </div>
                    <div class="mb-8 upload-container d-inline-flex align-items-center gap-3">
                        <button id="btn_${x.idMcu}" class="btn btn-sm btn-outline-success-600 radius-8 px-20 py-11 d-flex align-items-center gap-2" data-url="${x.urlFilePath}" onclick="reqAppDetail.onShowOndb(this)">
                            <iconify-icon icon="solar:download-outline" class="text-xl icon"></iconify-icon>
                            <iconify-icon icon="svg-spinners:blocks-shuffle-3" class="text-xl loader_file d-none"></iconify-icon> 
                            Unduh File
                        </button>
                    </div>
                </div>`
                $("#attachment_mcu").append(html);
            });
        }

        if (req.others) {
            let others = req.others
            $("#mcu_date").val(helper.format_yyyy_mm_dd(others.mcuDate));
            $("#mcu_result").val(others.mcuResult);
            $("#mcu_description").val(others.mcuDescription);
            $("#download_mcu").removeClass("d-none");
            $("#download_mcu").attr("data-path", others.mcuFile);
        }

        if (reqAppDetail.data.mcuRole.includes(reqAppDetail.data.session.activeRoleId)) { // cek apakah login sbg medik/klinik atau verivicator
            $("#mcu_date").removeAttr("readonly");
            $("#mcu_result").removeAttr("disabled");
            $("#mcu_description").removeAttr("readonly");
            $("#upload_mcu").removeClass("d-none");
        } else {
            $("#upload_mcu").addClass("d-none");
            $("#download_mcu").addClass("d-none");
        }

        await reqAppDetail.fetchHistoryPermit(req.request.nik);
        await reqAppDetail.fetchHistoryEmployee(req.data.ktp);
        await reqAppDetail.fetchWorkflow(req.request.reqId);
        
        if (req.request.requestStatus == "READY_TO_PRINT" || req.request.requestStatus == "PRINTED") {
            if (req.data.pengajuan == "MINE_PERMIT") {
                let expDate = new Date(helper.dateAddYear(new Date(req.request.tanggal), 1));
                $("#print_expired_date").text(`: ${helper.format_date_fullmonth_witout_time(new Date(expDate.getFullYear(), expDate.getMonth() + 1, 0))}`);
                $("#print_nama").removeClass("text-black text-center")
                reqAppDetail.data.isRoundedPhoto = false;
                /*if (req.data.createdCompanyId == 3) { // UDU
                    reqAppDetail.data.colorCard = "#eeaa1b";
                    $("#imageFront").attr("src", "/card/permit-UDU.jpg");
                } else if (req.data.createdCompanyId == 4) { // KPP
                    reqAppDetail.data.colorCard = "#024aae";
                    $("#imageFront").attr("src", "/card/permit-KPP.jpg");
                } else if (req.data.createdCompanyId == 5) {
                    reqAppDetail.data.colorCard = "#188da2";
                    $("#imageFront").attr("src", "/card/permit-MGE.jpg");
                } else if (req.data.createdCompanyId == 42) {
                    reqAppDetail.data.colorCard = "#742fb0";
                    $("#imageFront").attr("src", "/card/permit-GLJ.jpg");
                } else {
                    reqAppDetail.data.colorCard = "#209c29";
                }*/
                if (req.data.createdCompanyId != 1) { // UDU
                    reqAppDetail.data.colorCard = "#41469d";
                    $("#imageFront").attr("src", "/card/permit-UDU.jpg");
                } else {
                    reqAppDetail.data.colorCard = "#209c29";
                }
            } else if (req.data.pengajuan == "MINE_PERMIT_TEMPORARY") {
                let expDate = new Date(helper.dateAddMonth(new Date(req.request.tanggal), 3));
                $("#print_expired_date").text(`: ${helper.format_yyyy_mm_dd(new Date(expDate)) }`);
                $("#print_nama").addClass("text-black text-center");
                reqAppDetail.data.isRoundedPhoto = true;
                if (req.data.createdCompanyId == 1) {
                    reqAppDetail.data.colorCard = "#209c29";
                    $("#imageFront").attr("src", "/card/temporary-IC.jpg");
                } else if (req.data.createdCompanyId == 3) {
                    reqAppDetail.data.colorCard = "#eeaa1b";
                    $("#imageFront").attr("src", "/card/temporary-UDU.jpg")
                } else if (req.data.createdCompanyId == 4) {
                    reqAppDetail.data.colorCard = "#024aae";
                    $("#imageFront").attr("src", "/card/temporary-KPP.jpg");
                } else if (req.data.createdCompanyId == 5) {
                    reqAppDetail.data.colorCard = "#188da2";
                    $("#imageFront").attr("src", "/card/temporary-MGE.jpg");
                }
            } else if (req.data.pengajuan == "PERMIT_VISITOR") {  // PERMIT_VISITOR
                let expDate = new Date(helper.dateAddDay(new Date(req.request.tanggal), 7));
                $("#print_expired_date").text(`: ${helper.format_yyyy_mm_dd(new Date(expDate))}`);
                if (req.data.createdCompanyId == 1) {
                    reqAppDetail.data.colorCard = "#209c29";
                    $("#imageFront").attr("src", "/card/visitor-IC.jpg");
                } else if (req.data.createdCompanyId == 3) {
                    reqAppDetail.data.colorCard = "#eeaa1b";
                    $("#imageFront").attr("src", "/card/visitor-UDU.jpg")
                } else if (req.data.createdCompanyId == 4) {
                    reqAppDetail.data.colorCard = "#024aae";
                    $("#imageFront").attr("src", "/card/visitor-KPP.jpg");
                } else if (req.data.createdCompanyId == 5) {
                    reqAppDetail.data.colorCard = "#188da2";
                    $("#imageFront").attr("src", "/card/visitor-MGE.jpg");
                }

                $("#imageBack").attr("src", "/card/visitor-back.jpg")
            }
            
            $("#print_li").removeClass("d-none");
            //reqAppDetail.onShowPermitPrint();

            // mapping akses lokasi card
            $("#list_location_access").html('').empty();
            let html = ``;
            // let rowHtml = '<div class="row">';
            let rowHtml = '';
            reqAppDetail.data.orderListLoc.forEach(function (item, i) {
                // console.log(">>>> item:", item.code, item.isSelected);
                // Tentukan simbol yang akan digunakan
                let symbol = item.isSelected ? '&#10003;' : '&#10005;';
                let textClass = item.isSelected ? 'text-success fw-bold' : 'text-danger fw-bold';
                // Tentukan posisi elemen (left atau right)
                /*let positionClass = (i % 2 === 0) ? 'access-check-left' : 'access-check-right';

                // Tambahkan elemen ke dalam baris
                rowHtml += `<div class="col-sm-6 ${textClass} ${positionClass}">${symbol}</div>`;

                // Setelah dua elemen, tutup row dan reset rowHtml
                if ((i + 1) % 2 === 0) {
                    rowHtml += '</div>';
                    html += rowHtml;
                    rowHtml = '<div class="row">';  // Mulai row baru
                }*/
                html += `
                    <div class="row">
                        <div class="${textClass}">${symbol}</div>
                    </div>`;
            });
            $("#list_location_access").html(html);
        }
    },
    fetchSimper: async (req) => {
        // untuk simper
    },
    fetchCommissioning: async (req) => {
        console.log("commissioning req:", req);

        reqAppDetail.data.DocId = req.request.docId;
        reqAppDetail.data.DocIdString = req.request.docIdString;
        reqAppDetail.data.ReqId = req.request.reqId;
        reqAppDetail.data.EmployeeId = req.request.nik;
        reqAppDetail.data.Module = req.request.module;
        reqAppDetail.data.EmployeeName = req.request.nama;
        reqAppDetail.data.EquipmentNo = req.data.equipmentNo;
        if (req.request.requestStatus == "WAITING") {
            $("#div_button_action").removeClass("d-none");
            $("#div_status_action").addClass("d-none");

            /*if (req.request.requestStatus == "WAITING") {
                $("#btn_complete").attr("data-status", "COMPLETE");
            } else {
                $("#btn_complete").attr("data-status", "CLOSED");
            }*/
        } else {
            let el = statusColor.find(x => x.name == req.request.requestStatus);
            $("#div_button_action").addClass("d-none");
            $("#div_status_action").removeClass("d-none");
            $("#div_status_action").text(helper.capitalizeWord(req.request.status.replaceAll("_", " ")) + " approval").addClass(el.class);
        }

        let el = statusColor.find(x => x.name == req.request.status);
        $("#equipment_no_label").text(`${req.request.nama}`);
        $("#perusahaan").text(`${req.data.equipmentNo}`);

        $("#tanggal").text(`: ${helper.format_yyyy_mm_dd(new Date(req.request.tanggal))}`);
        $("#req_id").text(`: ${req.request.reqId}`);
        $("#pengajuan").text(`: ${req.request.pengajuan}`);
        $("#tipe_pengajuan").text(`: ${req.request.tipePengajuan}`);
        $("#nik").text(`: ${req.request.nama} [${req.request.nik}]`);
        $("#departemen").text(`: ${req.request.departemen}`);

        $("#equipment_no").val(req.data.equipmentNo);
        $("#equipment_category").val(req.data.equipmentCategory);
        $("#equipment_type").val(req.data.equipmentType);
        $("#equipment_merk").val(req.data.equipmentMerk);
        $("#equipment_model").val(req.data.equipmentModel);
        $("#equipment_plate").val(req.data.equipmentPlateNo);
        $("#equipment_chassis").val(req.data.equipmentChassis);
        $("#equipment_company").val(req.data.equipmentCompanyName);
        $("#equipment_year").val(req.data.equipmentProductYear);
        $("#equipment_age").val(`${req.data.equipmentAge} Tahun`);

        if (req.request.status == 'WAITING') {
            $("#status").html(`<span class="${el.class}">${req.request.status} action by ${req.request.roleName}</span>`);
        } else if (req.request.status == 'REJECTED') {
            reqAppDetail.data.status = req.request.status;
            reqAppDetail.data.actionBy = req.request.roleName;
            $("#status").html(`<span class="${el.class}">${req.request.status.replaceAll("_", " ")} by ${req.request.roleName}</span>`);
        } else if (req.request.status == 'REVISION') {
            $("#status").html(`<span class="${el.class}">Need ${req.request.status.replaceAll("_", " ")} from ${req.request.roleName}</span>`);
        }

        /// attachment list
        let filepath = "", listItem = "";
        req.attachment.forEach((item, i) => {
            // console.log("===>>> ", item, i);
            filepath = item.filePath.replace(/\\/g, '~');
            let accept = "";
            if (item.documentName == 'KTP') {
                accept = ".pdf, .jpg, .jpeg, .png"
            } else {
                accept = ".pdf";
            }
            listItem = `
                <li class="list-group-item d-flex align-items-center justify-content-between border text-secondary-light p-16 bg-base border-bottom-0">
                    <div class="d-flex align-items-center gap-4">
                        <span class="d-flex text-primary text-xl">
                            <iconify-icon icon="hugeicons:pdf-02" class="text-2xl"></iconify-icon>
                        </span>
                        <div>
                            <div class="fw-semibold">${helper.capitalizeWord(item.documentName.replaceAll("_", " "))}</div>
                            <div class="mt-8"><span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${item.fileType}</span></div>
                        </div>
                    </div>
                    <div class="d-grid gap-3 d-md-flex justify-content-md-end">
                        <button id="show_file_${item.documentName.toLowerCase()}" class="btn btn-sm rounded-pill btn-outline-primary-600 radius-8 px-20 py-11 d-flex align-items-center gap-2 show_file" data-path="${filepath}" data-type="${item.fileType}" onclick="reqAppDetail.onShowfile(this)">
                            <iconify-icon icon="hugeicons:file-search" class="text-lg"></iconify-icon> show
                        </button>                        
                        <label for="file_${item.documentName.toLowerCase()}" class="btn btn-sm rounded-pill btn-outline-success-600 radius-8 px-20 py-11 d-flex align-items-center justify-content-center gap-2 upload_document d-none">
                            <iconify-icon icon="hugeicons:upload-01" class="text-xl"></iconify-icon>
                            Upload
                            <input type="file" class="form-control w-auto mt-24 form-control-lg" id="file_${item.documentName.toLowerCase()}" accept="${accept}" onchange="reqAppDetail.onUpload(this, '${item.documentName}', '${reqAppDetail.data.module}')" hidden />
                        </label>
                    </div>
                </li>
            `;
            $('#list_attachment').append(listItem);
        });

        await reqAppDetail.fetchHistoryCommissioning(req.data.equipmentNo);
        await reqAppDetail.fetchWorkflow(req.request.reqId);

        // show tab print
        if (req.request.requestStatus == "READY_TO_PRINT") {
            $("#print_li").removeClass("d-none");
        }
    },
    fetctSpecialPermit: async (req) => {
        console.log("special permit:", req);
        reqAppDetail.data.DocId = req.request.docId;
        reqAppDetail.data.DocIdString = req.request.docIdString;
        reqAppDetail.data.ReqId = req.request.reqId;
        reqAppDetail.data.EmployeeId = req.request.nik;
        reqAppDetail.data.Module = req.request.module;
        reqAppDetail.data.EmployeeName = req.request.nama;
        reqAppDetail.data.EquipmentNo = req.data.equipmentNo;

        if (req.request.requestStatus == "WAITING") {
            $("#div_button_action").removeClass("d-none");
            $("#div_status_action").addClass("d-none");

            /*if (req.request.requestStatus == "WAITING") {
                $("#btn_complete").attr("data-status", "COMPLETE");
            } else {
                $("#btn_complete").attr("data-status", "CLOSED");
            }*/
        } else {
            let el = statusColor.find(x => x.name == req.request.requestStatus);
            $("#div_button_action").addClass("d-none");
            $("#div_status_action").removeClass("d-none");
            $("#div_status_action").text(helper.capitalizeWord(req.request.status.replaceAll("_", " ")) + " approval").addClass(el.class);
        }

        $("#perusahaan").text(req.request.perusahaan);
        $("#departemen").text(req.request.departemen);
        $("#req_id").text(req.request.reqId);
        $("#tanggal").text(helper.format_date_fullmonth_witout_time(new Date(req.request.tanggal)));
        $("#pengajuan").text(helper.capitalizeWord(req.request.pengajuan.replaceAll("_", " ")));
        $("#tipe_pengajuan").text(req.request.tipePengajuan.replaceAll("_", " "));
        $("#pengawas").text(req.data.inspectorName);
        $("#pjo").text(req.data.pjoName);
        $("#mulai_akhir").text(helper.format_date_full(new Date(req.data.startDate)));

        $("#lokasi_kerja").val(req.data.workLocation);
        $("#deskripsi").val(req.data.jobDescription);
        $("#orang_diijin").val(req.data.nameWhoAllowed);
        $("#peralatan_khusus").val(req.data.specialEquipment);
        $("#bahaya_utama").val(req.data.workRelatedHazard);

        let listItem = "";
        if (req.others) {
            if (req.data.activityType !== "BEKERJA_DIDEKAT_HANTARAN_LISTRIK") {
                /*let questions = req.others.questions;
                questions.sort((a, b) => a.id - b.id);
                let answers = req.others.answers;
                let subQuestion = questions.filter(o => o.refId != null);

                req.others.questions.forEach((item, i) => {
                    console.log(item.id, "refId:", item.refId)
                    let answer = answers.find(o => o.questionId === item.id);
                    if (item.refId == null) {
                        // console.log(item.id, "sub q:", item.refId)
                        *//*let subQuestion = questions.findAll(o => o.refId === item.refId)
                console.log("subQuestion:", subQuestion)*//*
                listItem = `
                <li class="list-group-item d-flex align-items-center justify-content-between border text-secondary-light p-16 bg-base border-bottom-0">
                    <div class="d-flex align-items-center gap-4">
                        <span class="d-flex text-primary text-xl">
                            ${item.nomor}
                        </span>
                        <div>
                            <div class="fw-semibold">${item.itemChecked}</div>
                            <div class="mt-8">
                                <span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${answer.multipleChoiceAnswer ?? "-"}</span>
                                <span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${answer.textAnswer != '' ? answer.textAnswer : '-'}</span>
                            </div>
                        </div>
                    </div>
                </li>`;
            } else {
                return;
            }
                                
            $('#list_requirment').append(listItem);
        });*/

                let newQuestions = [];
                let questions = req.others.questions;
                questions.sort((a, b) => a.id - b.id);
                let answers = req.others.answers;

                // Buat Map dari id ke item untuk akses cepat
                let questionMap = new Map();

                // Tambahkan properti `children` ke setiap item, lalu masukkan ke map
                questions.forEach(q => {
                    q.children = [];
                    questionMap.set(q.id, q);
                });

                // Hubungkan anak ke parent berdasarkan refId
                questions.forEach(q => {
                    if (q.itemType === "child" && q.refId) {
                        let parent = questionMap.get(q.refId);
                        if (parent) {
                            parent.children.push(q);
                        }
                    }
                });

                // Masukkan hanya item utama (main) ke tree
                newQuestions = questions.filter(q => q.itemType === "main");
                console.log("newQuestions:", newQuestions);
                newQuestions.forEach((item, i) => {
                    let answer = answers.find(o => o.questionId === item.id);
                    let subQuestion = item.id;
                    if (item.children) {
                        item.children.forEach((x, ix) => {
                            console.log("sub:", ix, x.refId, x.id)
                            subQuestion = `<div class="d-flex align-items-center gap-4">
                                <span class="d-flex text-primary text-xl">
                                    ${x.nomor}
                                </span>
                                <div>
                                    <div class="fw-semibold">${x.itemChecked}</div>
                                    <div class="mt-8">
                                        <span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${answer.multipleChoiceAnswer ?? "-"}</span>
                                        <span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${answer.textAnswer != '' ? answer.textAnswer : '-'}</span>
                                    </div>
                                </div>
                            </div>`
                        });
                    }
                    console.log("subQuestion:", subQuestion)
                    listItem = `
                        <li class="list-group-item border text-secondary-light p-16 bg-base border-bottom-0">
                            <div class="d-flex align-items-center gap-4">
                                <span class="d-flex text-primary text-xl">
                                    ${item.nomor}
                                </span>
                                <div>
                                    <div class="fw-semibold">${item.itemChecked}</div>
                                    <div class="mt-8">
                                        <span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${answer.multipleChoiceAnswer ?? "-"}</span>
                                        <span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${answer.textAnswer != '' ? answer.textAnswer : '-'}</span>
                                    </div>
                                </div>                                
                            </div>
                        </li>`;

                    $('#list_requirment').append(listItem);
                });
            }
        }

        let filepath = "";
        if (req.attachment) {
            req.attachment.forEach((item, i) => {
                filepath = item.filePath.replace(/\\/g, '~');
                let accept = "";
                if (item.documentName == 'KTP') {
                    accept = ".pdf, .jpg, .jpeg, .png"
                } else {
                    accept = ".pdf";
                }
                listItem = `
                <li class="list-group-item d-flex align-items-center justify-content-between border text-secondary-light p-16 bg-base border-bottom-0">
                    <div class="d-flex align-items-center gap-4">
                        <span class="d-flex text-primary text-xl">
                            <iconify-icon icon="hugeicons:pdf-02" class="text-2xl"></iconify-icon>
                        </span>
                        <div>
                            <div class="fw-semibold">${helper.capitalizeWord(item.documentName.replaceAll("_", " "))}</div>
                            <div class="mt-8"><span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${item.fileType}</span></div>
                        </div>
                    </div>
                    <div class="d-grid gap-3 d-md-flex justify-content-md-end">
                        <button id="show_file_${item.documentName.toLowerCase()}" class="btn btn-sm rounded-pill btn-outline-primary-600 radius-8 px-20 py-11 d-flex align-items-center gap-2 show_file" data-path="${filepath}" data-type="${item.fileType}" onclick="reqAppDetail.onShowfile(this)">
                            <iconify-icon icon="hugeicons:file-search" class="text-lg"></iconify-icon> show
                        </button>                        
                        <label for="file_${item.documentName.toLowerCase()}" class="btn btn-sm rounded-pill btn-outline-success-600 radius-8 px-20 py-11 d-flex align-items-center justify-content-center gap-2 upload_document d-none">
                            <iconify-icon icon="hugeicons:upload-01" class="text-xl"></iconify-icon>
                            Upload
                            <input type="file" class="form-control w-auto mt-24 form-control-lg" id="file_${item.documentName.toLowerCase()}" accept="${accept}" onchange="reqAppDetail.onUpload(this, '${item.documentName}', '${reqAppDetail.data.module}')" hidden />
                        </label>
                    </div>
                </li>
            `;
                $('#list_attachment').append(listItem);
            });
        }

        await reqAppDetail.fetchWorkflow(req.request.reqId);
    },
    fetchWorkflow: async (reqId) => {
        const response = await fetch("/RequestApproval/Gets/ByReq/" + reqId, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const res = await response.json();
            $("#loading_icon").css("visibility", "hidden");
            if (res.status == 200) {
                let beforeApproval = res.data[res.data.length - 2];
                //console.log("beforeApproval:", beforeApproval);
                if (beforeApproval && beforeApproval.requestStatus == 'REVISION') {
                    $("#list-notes").removeClass("d-none");
                    $("#action_before").html(`${beforeApproval.requestStatus} action before by ${beforeApproval.roleName} [${beforeApproval.actionByName}]`)
                    $("#reason_notes").val(beforeApproval.notes);

                    $("#btn_complete").removeClass("d-none");
                    $("#list_approval_process").addClass("d-none");

                    $(".upload_document").removeClass("d-none");
                } else if (beforeApproval && beforeApproval.requestStatus == 'REJECTED') {
                    $("#list-notes").removeClass("d-none");
                    $("#action_before").html(`${beforeApproval.requestStatus} action before by ${beforeApproval.roleName} [${beforeApproval.actionByName}]`)
                    $("#reason_notes").val(beforeApproval.notes);

                    $("#btn_complete").removeClass("d-none");
                    $("#list_approval_process").addClass("d-none");
                    $("#btn_complete").text("Closed").addClass("text-danger, btn-outline-danger-600");

                    $(".upload_document").removeClass("d-none");

                    let el = statusColor.find(x => x.name == reqAppDetail.data.status);
                    $("#status").html(`<span class="${el.class}">${reqAppDetail.data.status} action by ${reqAppDetail.data.actionBy} for Closed Confirm</span>`);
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
                reqAppDetail.data.sign = approved;
            }
        }
    },
    fetchHistoryEmployee: async (ktp) => {
        fetch("/Employee/History/KTP/" + ktp, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json'
            },
            //body: JSON.stringify(param)
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error(`HTTP error! Status: ${response.status}`);
                }
                return response.json();
            })
            .then(res => {
                let listItem = "";
                if (res.historyWork) {
                    res.historyWork.forEach((item, i) => {
                        let expDate = helper.dateAddYear(new Date(item.activeDate), 1);
                        listItem = `
                    <li class="list-group-item d-flex align-items-center justify-content-between border text-secondary-light p-16 bg-base border-bottom-0">
                        <div class="d-flex align-items-center gap-4">
                            <span class="d-flex text-primary text-xl">
                                <iconify-icon icon="hugeicons:pdf-02" class="text-2xl"></iconify-icon>
                            </span>
                            <div>
                                <div class="fw-semibold text-primary">${helper.capitalizeWord(item.companyName)}</div>
                                <div class="mt-8">
                                    <span class="text-sm text-secondary-600 py-2 fw-semibold">${helper.format_yyyy_mm_dd(item.activeDate)} s/d ${helper.format_yyyy_mm_dd(item.nonActivDate) == "1970-01-01" ? "-" : helper.format_yyyy_mm_dd(item.nonActivDate)}</span> 
                                    <span class="text-sm bg-success-100 text-primary-600 radius-4 px-10 py-2 fw-semibold">${item.nonActiveReason == "" ? "Active" : item.nonActiveReason}</span>
                                </div>
                            </div>
                        </div>
                    </li>
                `;
                        $('#list_history_work').append(listItem);
                    });
                }
            });
    },
    onUpload: async (element, docName, module) => {
        // Mendapatkan file yang dipilih dari input element
        // console.log("==>>", docName, module, app.profile.session.activeRoleId);
        if (app.profile.session.activeRoleId == 3) {
            if (docName == "MCU" && module == "PERMIT") {
                if ($("#mcu_date").val() == "" || $("#mcu_result").val() == "" || $("#mcu_description").val() == "") {
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "Upload MCU file must fill MCU Date, Result MCU, MCU Description.!!!",
                        //footer: '<a href="#">Why do I have this issue?</a>'
                    });
                    return;
                }
            }
        }

        var file = element.files[0];

        if (!file) {
            //alert("No file selected.");
            //return;
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "No file selected.!!!",
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
        } else {
            let data = {
                PermitId: reqAppDetail.data.DocId,
                CommissioningId: reqAppDetail.data.DocIdString,
                Nik: reqAppDetail.data.EmployeeId,
                DocumentName: docName,
                IsClinic: true,
            }

            let url = "";
            let formData = new FormData();  // Membuat objek FormData baru
            // Menambahkan file dan data ke FormData
            if (module == "PERMIT") {
                url = '/MinePermit/Upload';
                formData.append('module', "PERMIT");
            } else if (module == "COMMISSIONING") {
                url = '/Commissioning/Upload';
                formData.append('module', "COMMISSIONING");
                data.EquipmentNo = $("#equipment_no").val();
            }
            formData.append('file', file);  // Menambahkan file
            formData.append('data', JSON.stringify(data));  // Menambahkan data JSON

            //$(".icon_loading").removeClass("d-none");
            $(element).closest('label').find('.icon_loading').removeClass('d-none');
            $(element).closest('label').find('.icon_upload').addClass('d-none');
            // Mengirim request menggunakan fetch
            fetch(url, {
                method: 'POST',
                body: formData  // Kirim FormData sebagai body
            })
                .then(response => {
                    console.log("response:", response);
                    if (!response.ok) {
                        throw new Error(`HTTP error! Status: ${response.status}`);
                    }
                    return response.json();
                })  // Mengubah response menjadi JSON
                .then(async data => {
                    console.log("success uploaded:", data);
                    reqAppDetail.data.mcu = {
                        mcuDate: $("#mcu_date").val(),
                        mcuResult: $("#mcu_result").val(),
                        mcuDescription: $("#mcu_description").val(),
                        filePath: data.data.filePath
                    };
                    //console.log("upload element", element);
                    let filePath = data.data.filePath.replace(/\\/g, '~');
                    $(element).closest('label').prev('.show_file').attr('data-path', filePath);
                    $(element).closest('label').prev('.show_file').attr("type", data.data.fileType);
                    if (data.data.documentName == "HASIL_COMMISSIONING") {
                        $('#show_' + docName).attr("data-path", filePath).attr("data-type", filePath).removeClass("d-none");
                        $('#show_HASIL_COMMISSIONING').on('click', function () {
                            reqAppDetail.onShowfile(this);
                        });
                    }

                    if (docName == "MCU" && module == "PERMIT") {
                        let paramMcu = {
                            PermitId: reqAppDetail.data.DocId,
                            EmployeeId: reqAppDetail.data.EmployeeId,
                            McuDate: $("#mcu_date").val(),
                            McuResult: $("#mcu_result").val(),
                            McuDescription: $("#mcu_description").val(),
                            McuFile: data.data.filePath,
                        }
                        console.log("mcu:", paramMcu)
                        const response = await fetch(`/Employee/Mcu/Save`, {
                            method: "POST",
                            headers: {
                                "Content-Type": "application/json"
                            },
                            body: JSON.stringify(paramMcu),
                        });
                        if (response.ok) {
                            const result = await response.json();
                            console.log("res mcu:", result);
                            $("#download_mcu").removeClass("d-none");
                            $("#download_mcu").attr("data-path", helper.replaceChar(data.data.filePath));
                        }
                    }

                    Swal.fire({
                        title: "Good job!",
                        text: "File has been uploaded, thanks..!!!",
                        icon: "success"
                    });
                    $(element).closest('label').find('.icon_loading').addClass('d-none');
                    $(element).closest('label').find('.icon_upload').removeClass('d-none');
                    console.log("+++>", docName);
                    $('#show_file_' + docName.toLowerCase()).removeClass("d-none");
                })
                .catch(error => {
                    console.log("upload error", error);
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: `${error} !!!`,
                        //footer: '<a href="#">Why do I have this issue?</a>'
                    });
                    $(element).closest('label').find('.icon_loading').addClass('d-none');
                    $(element).closest('label').find('.icon_upload').removeClass('d-none');
                });
        }
    },
    onShowImage: (filepath) => {
        $.ajax({
            // url: '/MinePermit/File/ById/' + d.id, // Endpoint yang mengembalikan file
            url: '/Attachment/File/ByFilename/' + filepath,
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
                    $('#user_foto').attr('src', imgUrl); // Menampilkan gambar
                    $('#card_foto').attr('src', imgUrl); // Menampilkan gambar
                    $('#file_image').attr('src', imgUrl).removeClass("d-none"); // Menampilkan gambar
                    $('#file-container').addClass('d-none');
                }
            },
            error: function (xhr, status, error) {
                console.error("AJAX Error Code:", xhr.status, status, error);
                let foto = "";
                // Jika status error 404, beri informasi bahwa file tidak ditemukan
                if (xhr.status === 404) {
                    if (foto != "") {
                        Swal.fire({
                            icon: "error",
                            title: "Oops...",
                            text: "File not found. Please check the filename of " + foto.filename,
                            //footer: '<a href="#">Why do I have this issue?</a>'
                        });
                    }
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
    },
    onShowfile: async (el) => {
        // console.log("==>>file path: ", $(el).attr("data-path"));
        let filepath = $(el).attr("data-path");
        let filetype = $(el).attr("data-type");
        if (filetype.startsWith("image")) {
            await reqAppDetail.onShowImage(filepath);
            await $("#documentModal").modal('show');
            return false;
        }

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
            const errorText = await response.text();
            //const errorText = `Server returned an error: ${response.status} ${response.statusText}`;
            console.error(errorText);
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: `${errorText}, please contact developer !!!`,
            });
            console.log("Failed to fetch file. Response not ok.");
        }
    },
    onChangeStatus: async (event) => {
        if ($(event.target).hasClass('dropdown-item')) {
            statusSelected = $(event.target).data('status');
            //console.log("==>>", statusSelected);
            $('#btn_status').text($(event.target).text()); // Menyesuaikan teks dengan item yang dipilih
            $('#btn_status').attr("data-status", statusSelected);

            if (statusSelected == 'REJECTED') {
                $('#btn_status').removeClass("btn-outline-lilac-600");
                $('#btn_status').removeClass("btn-outline-warning-600");
                $('#btn_status').removeClass("btn-outline-success-600");
                $('#btn_status').addClass("btn-outline-danger-600");
            } else if (statusSelected == 'REVISION') {
                $("#btn_status").removeClass("btn-outline-lilac-600");
                $('#btn_status').removeClass("btn-outline-danger-600");
                $('#btn_status').removeClass("btn-outline-success-600");
                $('#btn_status').addClass("btn-outline-warning-600");
            } else if (statusSelected == 'APPROVED') {
                $("#btn_status").removeClass("btn-outline-lilac-600");
                $('#btn_status').removeClass("btn-outline-warning-600");
                $('#btn_status').removeClass("btn-outline-danger-600");
                $('#btn_status').addClass("btn-outline-success-600");
            }
        }
    },
    onChangeNik: async (el) => {
        var nik = $(el).val();
        var nameId = $(el).data('name');
        var company = $(el).data('company');
        var dept = $(el).data('dept');

        const response = await fetch(`/Employee/Nik/${nik}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            if (result.status == 200) {
                console.log(result);
                if (result.data) {
                    $('#' + nameId).val(result.data.namaLengkap);
                    $('#' + company).val(result.data.namaPerusahaan);
                    $('#' + dept).val(result.data.depart);
                } else {
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "NIK invalid, not in list employee..!!!",
                        //footer: '<a href="#">Why do I have this issue?</a>'
                    });
                    $('#' + nameId).val("");
                }

            }
        }
    },
    onValidation: async () => {
        // validasi form commissioning
        $('#formCommissioning .form-control, #formCommissioning .form-select, #formCommissioning .form-check-input').removeClass('is-invalid');
        $('#formCommissioning .invalid-feedback').hide();
        let isValid = true;

        $('#formCommissioning [required], #formCommissioning [required], #formCommissioning input[type="file"]').each(function () {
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
                    // Jika ada file yang dipilih, hapus kelas is-invalid
                    $label.removeClass('is-invalid-file');
                    $label.addClass('is-valid-file'); // Menambahkan kelas is-valid (opsional)

                    // Menampilkan nama file yang dipilih
                    //$label.text("File: " + this.files[0].name);
                    $this.closest('.form-check-file').find('.invalid-feedback').hide();
                } else {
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
    onSendAction: async () => {
        let reqStatus = $("#btn_status").attr("data-status");
        reqAppDetail.data.RequestStatus = $('#btn_status').attr("data-status");
        //console.log("send: ", reqAppDetail.data);
        if (reqStatus) {
            if (reqStatus == 'REJECTED' || reqStatus == 'REVISION') {
                $("#send_label").text(`Send ${reqStatus.toLocaleLowerCase()}`);
                await $("#rejectedModal").modal('show');
                if (reqStatus == 'REVISION') {
                    $("#field_revision_only").removeClass("d-none");
                } else {
                    $("#field_revision_only").addClass("d-none");
                }
            } else {
                await reqAppDetail.onSendRequest();
            }
        } else {
            if ($('#btn_complete').hasClass('d-none')) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: "Please change status approve!!!",
                    //footer: '<a href="#">Why do I have this issue?</a>'
                });
            } else {
                let isValid = false;
                if (reqAppDetail.data.module == "COMMISSIONING" && reqAppDetail.data.session.activeRoleId == 11) {
                    isValid = await reqAppDetail.onValidation();
                    if (isValid) {
                        reqAppDetail.data.RequestStatus = $("#btn_complete").attr("data-status");
                        // simpan inspektor commissioning
                        console.log("save result commissioning")
                        await reqAppDetail.onSendResult();

                        console.log("send request");
                        // approve or reject
                        await reqAppDetail.onSendRequest();
                    } else {
                        Swal.fire({
                            icon: "error",
                            title: "Oops...",
                            text: "Please fill all field commissioning..!!!",
                            //footer: '<a href="#">Why do I have this issue?</a>'
                        });
                    }
                } else {
                    reqAppDetail.data.RequestStatus = $("#btn_complete").attr("data-status");
                    await reqAppDetail.onSendRequest();
                }
            }
        }
    },
    // send request if reject
    onSendReject: async () => {
        if ($("#revision_to").val() == "0") {
            Swal.fire({
                icon: "warning",
                title: "Opps...!!!",
                text: `Pilih revisi yang akan ditugaskan..!!!`,
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
            return false;
        }
        if ($("#notes").val().length < 5) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: `Silahkan isi alasan / note, minimal 5 huruf !!!`,
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
            return false;
        }
        Swal.fire({
            title: `Are you sure?`,
            text: "You will make a rejection or revision of this document!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "Yes, do it!"
        }).then(async (result) => {
            if (result.isConfirmed) {
                let reqStatus = $("#btn_status").attr("data-status");
                reqAppDetail.data.RequestStatus = $('#btn_status').attr("data-status");
                reqAppDetail.data.Notes = $("#notes").val();
                await reqAppDetail.onSendRequest();
            }
        });
    },
    onSendResult: async () => {
        let param = [{
            CommissioningId: reqAppDetail.data.DocIdString,
            InspectionDate: $("#safety_inspection_date").val(),
            GraduationDate: $("#safety_graduation_date").val(),
            PositionTeam: "SAFETY",
            Nik: $("#safety_nik").val(),
            Fullname: $("#safety_name").val(),
            Department: $("#safety_department").val(),
            CompanyName: $("#safety_company").val(),
            EquipmentStated: $("input[name='radioSafetyIsPassed']:checked").val()
        }, {
            CommissioningId: reqAppDetail.data.DocIdString,
            InspectionDate: $("#trainer_inspection_date").val(),
            GraduationDate: $("#trainer_graduation_date").val(),
            PositionTeam: "TRAINER",
            Nik: $("#trainer_nik").val(),
            Fullname: $("#trainer_name").val(),
            Department: $("#trainer_department").val(),
            CompanyName: $("#trainer_company").val(),
            EquipmentStated: $("input[name='radioTrainerIsPassed']:checked").val()
        }, {
            CommissioningId: reqAppDetail.data.DocIdString,
            InspectionDate: $("#maintenance_inspection_date").val(),
            GraduationDate: $("#maintenance_graduation_date").val(),
            PositionTeam: "MAINTENANCE",
            Nik: $("#maintenance_nik").val(),
            Fullname: $("#maintenance_name").val(),
            Department: $("#maintenance_department").val(),
            CompanyName: $("#maintenance_company").val(),
            EquipmentStated: $("input[name='radioMaintenanceIsPassed']:checked").val()
        }];

        param.forEach(async (item) => {
            await reqAppDetail.saveResult(item);
        });

    },
    saveResult: async (param) => {
        const response = await fetch(`/Commissioning/Inspector/Save`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(param),
        });
        if (response.ok) {
            const result = await response.json();
            console.log("res:", result);
        }
    },
    // send request if approved
    onSendRequest: async () => {
        $("#confirm_icon").addClass("d-none");
        $("#loader_approver").removeClass("d-none");
        $("#btn_send_request").addClass("disabled");
        console.log("param request:", reqAppDetail.data);

        reqAppDetail.data.PermitId = reqAppDetail.data.DocId;
        reqAppDetail.data.McuDate = $("#mcu_date").val();
        reqAppDetail.data.McuResult = $("#mcu_date").val();
        reqAppDetail.data.McuDescription = $("#mcu_description").val();
        reqAppDetail.data.McuFile = reqAppDetail.data.McuFile;
        reqAppDetail.data.RevisionToRoleId = $("#revision_to").val();

        fetch("/RequestApproval/Request/Create/" + (reqAppDetail.data.DocId ? reqAppDetail.data.DocId : 0), {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(reqAppDetail.data)
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error(`HTTP error! Status: ${response.status}`);
                }
                return response.json();
            })
            .then(async data => {
                console.log('Success send request:', data);
                if (data.status == 200 || data.status == 201) {
                    let el = statusColor.find(x => x.name == reqAppDetail.data.RequestStatus);
                    $("#status").html(`<span class="${el.class}">${reqAppDetail.data.RequestStatus} has been send</span>`);
                    if (data.data.value) {
                        await reqAppDetail.sendNotification(data.data.value.id, data.data.value.reqRoleId, data.data.value.module);
                        let el = statusColor.find(x => x.name == data.data.value.requestStatus);
                        $("#div_status_action").text(helper.capitalizeWord(data.data.value.requestStatus.replaceAll("_", " ")) + " ").addClass(el.class);
                    } else {
                        await reqAppDetail.sendNotification(data.data.id, data.data.reqRoleId, data.data.module);
                        let el = statusColor.find(x => x.name == data.data.requestStatus);
                        $("#div_status_action").text(helper.capitalizeWord(data.data.requestStatus.replaceAll("_", " ")) + " ").addClass(el.class);
                    }
                } else {
                    Swal.fire({
                        icon: "error",
                        title: "Failed...!",
                        text: `${data.message}..!!!`,
                        //footer: '<a href="#">Why do I have this issue?</a>'
                    });
                }
                $("#confirm_icon").removeClass("d-none");
                $("#loader_approver").addClass("d-none");
                $("#btn_send_request").removeClass("disabled");
                /*Swal.fire({
                    title: "Good job!",
                    text: "Terimakasih atas respon pengajuan yang telah dikirim!!!",
                    icon: "success"
                });*/

                $("#div_button_action").addClass("d-none");
                $("#div_status_action").removeClass("d-none");

                $("#rejectedModal").modal('hide');
            })
            .catch(error => {
                console.error('Error:', error);
            });
    },
    // send
    sendNotification: async (id, roleId, modul) => {
        let param = {
            reqAppovalId: id,
            roleId: roleId,
            module: modul,
            DocId: reqAppDetail.data.DocId,
            ReqId: reqAppDetail.data.ReqId,
            DocName: reqAppDetail.data.EmployeeName,
            CreatedCompanyId: reqAppDetail.data.session.activeCompanyId,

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
    },
    /*onShowPermitPrintx: async () => {
        // membuat QR
        if (!reqAppDetail.data.qrcode) {
            reqAppDetail.data.qrcode = new QRCode(document.getElementById("qrcode"), {
                //text: "54250054",
                width: 256,
                height: 256,
                colorDark: "#000000",
                colorLight: "#ffffff",
                correctLevel: QRCode.CorrectLevel.H
            });
        }        
        reqAppDetail.data.qrcode.makeCode(reqAppDetail.data.textqrcode);

        // membuat QR Sign
        if (!reqAppDetail.data.qrcode2) {
            reqAppDetail.data.qrcode2 = new QRCode(document.getElementById("qrcode_sign"), {
                //text: "54250054",
                width: 256,
                height: 256,
                colorDark: "#000000",
                colorLight: "#ffffff",
                correctLevel: QRCode.CorrectLevel.H
            });
        }
        //let textSign = `${reqAppDetail.data.textqrcode}`;
        //console.log(textSign)
        reqAppDetail.data.qrcode2.makeCode(reqAppDetail.data.textqrcode2);

        // Mengambil elemen-elemen HTML
        const imageFront = document.getElementById('imageFront');
        const imageBack = document.getElementById('imageBack');
        const htmlElementFront = document.getElementById('htmlElementFront');
        const htmlElementBack = document.getElementById('htmlElementBack');
        const canvas = document.getElementById('canvas');
        const canvas2 = document.getElementById('canvas2');
        const ctx = canvas.getContext('2d');
        const ctx2 = canvas2.getContext('2d');

        const img = new Image();
        img.src = imageFront.src;

        // depan
        img.onload = function () {
            // Set ukuran canvas sesuai gambar
            canvas.width = img.width;
            canvas.height = img.height;

            // Gambar gambar ke canvas
            ctx.drawImage(img, 0, 0);

            // Menggunakan html2canvas untuk mengubah elemen HTML menjadi gambar
            // Menggunakan html2canvas untuk mengubah elemen HTML menjadi gambar
            html2canvas(htmlElementFront, {
                onrendered: function (renderedCanvas) {
                    // Gambar elemen HTML di dalam canvas pada posisi yang diinginkan
                    ctx.drawImage(renderedCanvas, 20, 115); // Sesuaikan posisi elemen HTML
                }
            });

            // Menambahkan gambar card_foto ke canvas
            const cardFoto = document.getElementById('card_foto');
            ctx.drawImage(cardFoto, 105, 164, 150, 150); // Sesuaikan posisi dan ukuran
        };

        img.onerror = function () {
            console.error("Gambar gagal dimuat.");
        };

        // belakang
        const img2 = new Image();
        img2.src = imageBack.src;

        img2.onload = function () {
            // Set ukuran canvas sesuai gambar
            canvas2.width = img2.width;
            canvas2.height = img2.height;

            // Gambar gambar ke canvas
            ctx2.drawImage(img2, 0, 0);

            // Menggunakan html2canvas untuk mengubah elemen HTML menjadi gambar
            html2canvas(htmlElementBack, {
                onrendered: function (renderedCanvas) {
                    // Gambar elemen HTML di dalam canvas pada posisi yang diinginkan
                    ctx2.drawImage(renderedCanvas, 272, 105); // Sesuaikan posisi elemen HTML
                }
            });
        };

        img2.onerror = function () {
            console.error("Gambar gagal dimuat.");
        };
        
    },*/
    /*onDownloadPermit: async () => {
        const link = document.createElement('a');
        link.download = 'permit_depan.png';
        link.href = canvas.toDataURL('image/png');
        link.click();

        link.download = 'permit_belakang.png';
        link.href = canvas2.toDataURL('image/png');
        link.click();


    },*/
    showPDFPengajuan: async () => {
        let id = reqAppDetail.data.DocIdString;
        $("#loader_" + id).removeClass("d-none");
        $("#pdf_" + id).addClass("d-none");
        const response = await fetch(`/Commissioning/Submission/PDF/${id}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            }
        });
        if (response.ok) {
            const contentType = response.headers.get('Content-Type');
            if (contentType === 'application/pdf') {
                const pdfBlob = await response.blob();
                const pdfUrl = URL.createObjectURL(pdfBlob);
                const pdfViewer = $('<object>')
                    .attr('data', pdfUrl)
                    .attr('type', contentType)
                    .css('width', '100%')
                    .css('height', '100%');
                $('#file-pdf').empty().append(pdfViewer);
                $("#pdfModal").modal('show');
            } else {
                alert('Unsupported file type.');
            }
        }
    },
    showUploadPhoto: async () => {
        $('#modalUploadPhoto').modal('show');
        $("#cropped_image_result2").attr("data-nik", $("#nik").text().replaceAll(":", "").trim());
        $("#cropped_image_result2").attr("data-nama", $("#nama").text().trim());

        let nik = reqAppDetail.data.EmployeeId;
        const response = await fetch("/RequestApproval/Card/" + nik, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            console.log("result card:", result);
            if (result.data && result.data.idCardPhoto) {
                let pathPermit = result.data.idCardPhoto.replace(/\\/g, '~');
                reqAppDetail.showPhoto(pathPermit, 'permit');
            }
        }
    },
    showPhoto: (fullpath, jenis) => {
        $.ajax({
            url: '/Attachment/File/ByFilename/' + fullpath,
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

                    if (jenis == 'scan') {
                        $('#cropped_image_result img').attr('src', imgUrl); // Menampilkan gambar
                        var croppedImageResult = document.getElementById('cropped_image_result').getElementsByTagName('img')[0];
                        croppedImageResult.classList.add(
                            'border',
                            'br-white',
                            'border-width-2-px',
                            'rounded-circle',
                            'object-fit-cover',
                            'bg-dark-dark-gradient'
                        );
                    } else if (jenis == 'permit') {
                        //$('#display_image_data').attr('src', imgUrl); // Menampilkan gambar
                        $('#card_foto').attr('src', imgUrl); // Menampilkan gambar
                        $('#cropped_image_result2 img').attr('src', imgUrl); // Menampilkan gambar

                        // Membuat objek gambar untuk mendapatkan dimensi
                        var img = new Image();
                        img.onload = function () {
                            // Ketika gambar dimuat, kita bisa mendapatkan dimensi
                            var width = img.width;
                            var height = img.height;
                            console.log("Dimensi gambar:", width, "x", height);
                        };
                        img.src = imgUrl;

                        var croppedImageResult = document.getElementById('cropped_image_result2').getElementsByTagName('img')[0];
                        croppedImageResult.classList.add(
                            'border-1',
                            'br-white',
                            'border-width-2-px',
                            'object-fit-cover',
                            'bg-dark-dark-gradient'
                        );
                    }
                }
            },
            error: function (xhr, status, error) {
                console.error("AJAX Error Code:", xhr.status);

                // Jika status error 404, beri informasi bahwa file tidak ditemukan
                if (xhr.status === 404) {
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "File not found. Please check the filename",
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
    },
    showPhotoOneDB: async (fullpath) => {
        if (fullpath == 'NOT_FOUND') {
            return false;
        }
        const response = await fetch('/MinePermit/OneDb/ByFilename/' + fullpath, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            }
        });
        if (response.ok) {
            const contentType = response.headers.get('Content-Type');
            const disposition = response.headers.get('Content-Disposition');
            let fileName = 'file';

            if (disposition) {
                fileName = disposition.split('filename=')[1].replace(/"/g, '');
            }
            // Ambil Blob dari response
            const blob = await response.blob();

            // Buat URL sementara dari Blob
            const imageUrl = URL.createObjectURL(blob);

            // Tampilkan di elemen img dengan id #user_foto
            $('#user_foto').attr('src', imageUrl);
            $('#card_foto').attr('src', imageUrl);
        } else {
            console.error("Gagal mengambil gambar:", response.status);
        }
    },
    onChangePhoto: async (e) => {
        $("#loading_photo_card").removeClass("d-none");
        $("#icon_photo_card").addClass("d-none");

        var files = e.target.files;
        if (!files || files.length === 0) {
            $("#loading_photo_card").addClass("d-none");
            $("#icon_photo_card").removeClass("d-none");
            alert("Tidak ada file yang dipilih!");
            return;
        }

        const filex = files[0]; // Ambil file pertama

        const formData = new FormData();
        formData.append('image', filex);
        let url = "https://cropimage.indexim.id/remove-bg";
        fetch(url, {
            method: 'POST',
            body: formData
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error("Gagal upload");
                }
                return response.blob(); // Menerima file image/png
            })
            .then(async blob => {
                const imageUrl = URL.createObjectURL(blob);
                //const img = document.getElementById('resultImage');
                //const downloadLink = document.getElementById('downloadLink');

                //img.src = imageUrl;
                //img.style.display = 'block';

                //downloadLink.href = imageUrl;
                //downloadLink.style.display = 'inline-block';
                console.log("imageUrl:", imageUrl);
                await reqAppDetail.cropImage(imageUrl);
                $("#loading_photo_card").addClass("d-none");
                $("#icon_photo_card").removeClass("d-none");
            })
            .catch(error => {
                console.error(error);
                // alert("Gagal menghapus background!");
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: "Failed to remove background..!!!",
                    //footer: '<a href="#">Why do I have this issue?</a>'
                });
                $("#loading_photo_card").addClass("d-none");
                $("#icon_photo_card").removeClass("d-none");
            });
    },
    cropImage: async (url) => {
        const done = (imageUrl) => {
            //console.log("===>>", imageUrl);
            $('#display_image_div2').html('');
            $("#display_image_div2").html('<img name="display_image_data2" id="display_image_data2" src="' + imageUrl + '" alt="Uploaded Picture">');
        };

        // Tampilkan gambar ke dalam div
        done(url);

        // Tunggu sampai gambar berhasil dimasukkan dan di-load
        const waitForImageLoad = () => {
            return new Promise((resolve, reject) => {
                const img = document.getElementById('display_image_data2');
                if (!img) return reject("Image element not found");

                if (img.complete) {
                    resolve(img);
                } else {
                    img.onload = () => resolve(img);
                    img.onerror = reject;
                }
            });
        };

        try {
            const image = await waitForImageLoad();
            const button = document.getElementById('crop_button2');
            let croppable = false;

            const cropper2 = new Cropper(image, {
                aspectRatio: 1,
                viewMode: 1,
                ready: function () {
                    croppable = true;
                    const cropperViewBox = document.getElementById('display_image_div2').querySelector('.cropper-view-box');
                    const cropperFace = document.getElementById('display_image_div2').querySelector('.cropper-face');
                    if (cropperViewBox && cropperFace) {
                        if (reqAppDetail.data.isRoundedPhoto == false) {
                            cropperViewBox.style.borderRadius = '0';
                            cropperFace.style.borderRadius = '0';
                        } else {
                            cropperViewBox.style.borderRadius = 'none';
                            cropperFace.style.borderRadius = '50%';
                            cropperFace.style.border = '1px solid #999';
                        }
                    }
                },
            });

            button.onclick = function () {
                if (!croppable) return;

                const croppedCanvas = cropper2.getCroppedCanvas({
                    width: 520,
                    height: 520,
                });

                if (reqAppDetail.data.isRoundedPhoto == false) {
                    croppedCanvas.toBlob(function (blob) {
                        const url = URL.createObjectURL(blob);
                        const reader = new FileReader();

                        reader.readAsDataURL(blob);
                        reader.onloadend = function () {
                            const croppedImageResult = document.getElementById('cropped_image_result2').getElementsByTagName('img')[0];
                            if (croppedImageResult) {
                                croppedImageResult.src = url;
                                croppedImageResult.classList.add(
                                    'border-1',
                                    'br-white',
                                    'border-width-2-px',
                                    'object-fit-cover',
                                    'bg-dark-dark-gradient'
                                );
                            }
                            document.getElementById('cropped_image_data2').value = url;
                            document.getElementById("card_foto").src = url;
                            document.getElementById("user_foto").src = url;
                        };
                    });
                } else {
                    // Round
                    roundedCanvas = reqAppDetail.getRoundedCanvas(croppedCanvas);
                    roundedCanvas.toBlob(function (blob) {
                        const url = URL.createObjectURL(blob);
                        const reader = new FileReader();

                        reader.readAsDataURL(blob);
                        reader.onloadend = function () {
                            const croppedImageResult = document.getElementById('cropped_image_result2').getElementsByTagName('img')[0];
                            if (croppedImageResult) {
                                croppedImageResult.src = url;
                                croppedImageResult.classList.add(
                                    'border-1',
                                    'br-white',
                                    'border-width-2-px',
                                    'object-fit-cover',
                                    'bg-dark-dark-gradient',
                                    'rounded-circle',
                                );
                            }
                            document.getElementById('cropped_image_data2').value = url;
                            document.getElementById("card_foto").src = url;
                            document.getElementById("user_foto").src = url;
                        };
                    });
                }
            };

        } catch (err) {
            console.error("Gagal memuat gambar:", err);
        }
    },
    cropImage_ori: async (url) => {
        var cropper2, reader, file;
        var done = function (url) {
            console.log("===>>", url)
            $('#display_image_div2').html('');
            $("#display_image_div2").html('<img name="display_image_data2" id="display_image_data2" src="' + url + '" alt="Uploaded Picture">');
        };
        if (files && files.length > 0) {
            file = files[0];
            if (URL) {
                done(URL.createObjectURL(file));
            } else if (FileReader) {
                reader = new FileReader();
                reader.onload = function (e) {
                    done(reader.result);
                };
                reader.readAsDataURL(file);
            }
        }
        var image = document.getElementById('display_image_data2');

        var button = document.getElementById('crop_button2');
        var croppable = false;
        var cropper2 = new Cropper(image, {
            aspectRatio: 1,
            viewMode: 1,
            ready: function () {
                croppable = true;
                var cropperViewBox = document.getElementById('display_image_div2').querySelector('.cropper-view-box');
                var cropperFace = document.getElementById('display_image_div2').querySelector('.cropper-face');
                cropperViewBox.style.borderRadius = '0';
                cropperFace.style.borderRadius = '0';
            },
        });
        button.onclick = function () {

            var croppedCanvas;
            if (!croppable) {
                return;
            }
            // Crop
            croppedCanvas = cropper2.getCroppedCanvas({
                /*width: 210,
                height: 280,*/
                width: 840,
                height: 1120,
            });

            croppedCanvas.toBlob(function (blob) {
                var url = URL.createObjectURL(blob);
                var reader = new FileReader();

                reader.readAsDataURL(blob);
                reader.onloadend = function () {
                    // Menampilkan hasil crop pada elemen img dengan id cropped_image_result2
                    var croppedImageResult = document.getElementById('cropped_image_result2').getElementsByTagName('img')[0];
                    croppedImageResult.src = url;  // Menetapkan src pada elemen img
                    croppedImageResult.classList.add(
                        'border-1',
                        'br-white',
                        'border-width-2-px',
                        'object-fit-cover',
                        'bg-dark-dark-gradient'
                    );
                    document.getElementById('cropped_image_data2').value = url;
                    document.getElementById("card_foto").src = url;
                    document.getElementById("user_foto").src = url;
                };
            });
        };
    },
    getRoundedCanvas: (sourceCanvas) => {
        var canvas = document.createElement('canvas');
        var context = canvas.getContext('2d');
        var width = sourceCanvas.width;
        var height = sourceCanvas.height;
        canvas.width = width;
        canvas.height = height;
        context.imageSmoothingEnabled = true;
        context.drawImage(sourceCanvas, 0, 0, width, height);
        context.globalCompositeOperation = 'destination-in';
        context.beginPath();
        context.arc(width / 2, height / 2, Math.min(width, height) / 2, 0, 2 * Math.PI, true);
        context.fill();
        return canvas;
    },
    uploadPhoto: (jenis) => {
        var imgUrl;
        // Siapkan data tambahan untuk upload
        let data = {}
        if (jenis == 'SCAN_PHOTO') {
            data = {
                NoNik: $("#cropped_image_result").attr("data-nik"),
                NamaLengkap: $("#cropped_image_result").attr("data-nama")
            };
            imgUrl = document.getElementById('cropped_image_data').value;
        } else if (jenis == 'IDCARD_PHOTO') {
            data = {
                NoNik: $("#cropped_image_result2").attr("data-nik"),
                NamaLengkap: $("#cropped_image_result2").attr("data-nama")
            };
            imgUrl = document.getElementById('cropped_image_data2').value;
        }

        if (!imgUrl) {
            alert('No image to upload.');
            return;
        }

        // Mengambil file Blob dari URL
        fetch(imgUrl)
            .then(response => {
                if (!response.ok) {
                    throw new Error('Network response was not ok');
                }
                return response.blob();
            })
            .then(blob => {
                // Buat FormData untuk upload
                var formData = new FormData();
                formData.append('FileFor', jenis);
                formData.append('Data', JSON.stringify(data));  // Menambahkan data tambahan dalam format JSON
                formData.append('File', blob, 'cropped_image2.png');  // Menambahkan Blob ke FormData

                // Mengirimkan AJAX request untuk meng-upload file dan data
                $.ajax({
                    url: '/Employee/Upload',  // Ganti dengan URL endpoint server Anda
                    type: 'POST',
                    data: formData,
                    processData: false,  // Jangan ubah data menjadi query string
                    contentType: false,  // Biarkan browser mengatur content-type untuk file
                    success: function (response) {
                        console.log('Upload successful:', response);
                        //alert('Upload successful!');
                        Swal.fire({
                            title: "Good job!",
                            text: "File has been uploaded, thanks bro..!!!",
                            icon: "success"
                        });
                    },
                    error: function (xhr, status, error) {
                        console.error('Upload failed:', error);
                        alert('Upload failed!');
                    }
                });
            })
            .catch(error => {
                console.error('Error fetching Blob:', error);
                alert('Error fetching Blob.');
            });
    },
    downloadPhoto: (jenis) => {
        var linkSource, fileName;
        if (jenis == 'SCAN_PHOTO') {
            linkSource = $('#cropped_image_result img').attr('src');
            fileName = 'download-forscan.png';
        } else if (jenis == 'IDCARD_PHOTO') {
            linkSource = $('#cropped_image_result2 img').attr('src');
            fileName = 'download-foridcard.png';
        }
        const downloadLink = document.createElement("a");
        downloadLink.href = linkSource;
        downloadLink.download = fileName;
        downloadLink.click();
    },
    onDownloadPermit: async () => {
        const link = document.createElement('a');
        link.download = `${reqAppDetail.data.EmployeeId}-${reqAppDetail.data.EmployeeName}-Permit-Depan,png`;
        link.href = canvas.toDataURL('image/png');
        link.click();

        link.download = `${reqAppDetail.data.EmployeeId}-${reqAppDetail.data.EmployeeName}-Permit-belakang.png`;
        link.href = canvas2.toDataURL('image/png');
        link.click();

        let docId = reqAppDetail.data.DocId;
        const response = await fetch(`/RequestApproval/UpdatePrinted/${docId}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
            //body: JSON.stringify(param),
        });
        if (response.ok) {
            const result = await response.json();
            console.log("res:", result);
            if (result.status == 200) {
                $("#div_status_action").text("Printed")
            }
        }
    },
    onPrintCanvas: async () => {
        const canvas1 = document.getElementById('canvas');
        const canvas2 = document.getElementById('canvas2');

        if (!canvas1 || !canvas2) {
            alert("Canvas tidak ditemukan!");
            return;
        }

        const image1 = canvas1.toDataURL('image/png');
        const image2 = canvas2.toDataURL('image/png');

        const printWindow = window.open('', '_blank');
        printWindow.document.write(`
        <html>
            <head>
                <title>Print 2 Halaman</title>
                <style>
                    @page {
                        size: A4;
                        margin: 0; /* Hilangkan margin */
                    }
                    html, body {
                        margin: 0;
                        padding: 0;
                        height: 100%;
                    }
                    .page {
                        page-break-after: always;
                        width: 210mm;  /* Lebar A4 */
                        height: 297mm; /* Tinggi A4 */
                        display: flex;
                        justify-content: center;
                        align-items: center;
                    }
                    img {
                        width: 100%;
                        height: 100%;
                        object-fit: cover; /* Penuhi seluruh halaman */
                    }
                </style>
            </head>
            <body>
                <div class="page">
                    <img id="img1" src="${image1}">
                </div>
                <div class="page">
                    <img id="img2" src="${image2}">
                </div>
            </body>
        </html>
    `);

        printWindow.document.close();

        // Tunggu gambar load sebelum cetak
        printWindow.onload = () => {
            printWindow.focus();
            printWindow.print();
        };
    },
    onPrintFront: async () => {
        await reqAppDetail.onPrintCustomSize('canvas', 10, 25);

        let docId = reqAppDetail.data.DocId;
        const response = await fetch(`/RequestApproval/UpdatePrinted/${docId}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
            //body: JSON.stringify(param),
        });
        if (response.ok) {
            const result = await response.json();
            console.log("res:", result);
            if (result.status == 200) {
                $("#div_status_action").text("Printed")
            }
        }
    },
    onPrintBack: async () => {
        await reqAppDetail.onPrintCustomSize('canvas2', 10, 25);
    },
    onPrintCustomSize: async(canvasId, widthCm, heightCm) => {
        const canvas = document.getElementById(canvasId);
        if (!canvas) {
            alert("Canvas tidak ditemukan!");
            return;
        }

        const imageDataUrl = canvas.toDataURL('image/png');

        const printWindow = window.open('', '_blank');
        printWindow.document.write(`
        <html>
            <head>
                <title>Print Custom Size</title>
                <style>
                    <style>
                    @page {
                        size: A4;
                        margin: 0; /* Hilangkan margin */
                    }
                    html, body {
                        margin: 0;
                        padding: 0;
                        height: 100%;
                    }
                    .page {
                        page-break-after: always;
                        width: 210mm;  /* Lebar A4 */
                        height: 297mm; /* Tinggi A4 */
                        display: flex;
                        justify-content: center;
                        align-items: center;
                    }
                    img {
                        width: 100%;
                        height: 100%;
                        object-fit: cover; /* Penuhi seluruh halaman */
                    }
                </style>
                </style>
            </head>
            <body onload="window.print(); window.close();">
                <img src="${imageDataUrl}" alt="Canvas Image">
            </body>
        </html>
    `);
        printWindow.document.close();
    },
    /*onPrintCanvas: async () => {
        const canvas = document.getElementById('canvas');
        if (!canvas) {
            alert("Canvas tidak ditemukan!");
            return;
        }

        const imageDataUrl = canvas.toDataURL('image/png');

        const printWindow = window.open('', '_blank');
        printWindow.document.write(`
                <html>
                    <head>
                        <title>Print Gambar dari Canvas</title>
                        <style>
                            body { text-align: center; margin: 0; padding: 0; }
                            img { max-width: 100%; height: auto; }
                            @page {
                                size: A4 portrait;
                                margin: 20mm;
                            }
                        </style>
                    </head>
                    <body onload="window.print(); window.close();">
                        <img src="${imageDataUrl}" alt="Canvas Image">
                    </body>
                </html>
            `);
        printWindow.document.close();

        // Tunggu hingga gambar benar-benar dimuat sebelum print
        *//*printWindow.onload = function () {
            const image = printWindow.document.getElementById('print-image');
            image.onload = function () {
                printWindow.focus(); // penting di beberapa browser
                printWindow.print();
                printWindow.close();
            };
        };*//*
    },*/
    onPrintCanvasPages: async() =>{
        const canvas1 = document.getElementById('canvas');
        const canvas2 = document.getElementById('canvas2');

        if (!canvas1 || !canvas2) {
            alert("Canvas tidak ditemukan!");
            return;
        }

        const image1 = canvas1.toDataURL('image/png');
        const image2 = canvas2.toDataURL('image/png');

        const printWindow = window.open('', '_blank');
        printWindow.document.write(`
                <html>
                    <head>
                        <title>Print 2 Halaman</title>
                        <style>
                            @page {
                                size: A4;
                                margin: 20mm;
                            }
                            body {
                                margin: 0;
                                padding: 0;
                                text-align: center;
                            }
                            .page {
                                page-break-after: always;
                                height: 100%;
                                display: flex;
                                justify-content: center;
                                align-items: center;
                            }
                            img {
                                max-width: 100%;
                                height: auto;
                            }
                        </style>
                    </head>
                    <body>
                        <div class="page">
                            <img id="img1" src="${image1}">
                        </div>
                        <div class="page">
                            <img id="img2" src="${image2}">
                        </div>
                    </body>
                </html>
            `);

        printWindow.document.close();

        // Tunggu semua gambar selesai load
        /*printWindow.onload = () => {
            const img1 = printWindow.document.getElementById('img1');
            const img2 = printWindow.document.getElementById('img2');

            let loaded = 0;
            const checkAndPrint = () => {
                loaded++;
                if (loaded === 2) {
                    printWindow.focus();
                    printWindow.print();
                    printWindow.close();
                }
            };

            img1.onload = checkAndPrint;
            img2.onload = checkAndPrint;
        };*/
    },

    onShowPermitPrint: async () => {
        //console.log("==>>>",employee.data)
        $("#card_foto").removeClass("d-none");
        $("#el").removeClass("d-none");
        // membuat QR Card
        if (!reqAppDetail.data.qrcode) {
            reqAppDetail.data.qrcode = new QRCode(document.getElementById("qrcode"), {
                //text: "54250054",
                width: 110,
                height: 110,
                colorDark: reqAppDetail.data.colorCard,//"#FF6600",
                colorLight: "#ffffff",
                correctLevel: QRCode.CorrectLevel.H
            });
        }
        reqAppDetail.data.qrcode.makeCode(reqAppDetail.data.textqrcode ?? "-");

        // membuat QR Sign
        if (!reqAppDetail.data.qrcode2) {
            reqAppDetail.data.qrcode2 = new QRCode(document.getElementById("qrcode_sign"), {
                //text: "54250054",
                width: 160,
                height: 160,
                colorDark: "#000000",
                colorLight: "#ffffff",
                correctLevel: QRCode.CorrectLevel.H
            });
        }
        //let textSign = `${employee.data.textqrcode}`;
        //console.log(textSign)
        if (reqAppDetail.data.textqrcode2) {
            reqAppDetail.data.qrcode2.makeCode(reqAppDetail.data.textqrcode2 ?? "-");
        }

        // Mengambil elemen-elemen HTML
        const imageFront = document.getElementById('imageFront');
        const imageBack = document.getElementById('imageBack');
        const htmlElementFront = document.getElementById('htmlElementFront');
        const htmlElementBack = document.getElementById('htmlElementBack');
        const qrSign = $("#qrcode_sign img"); //document.getElementById('htmlElementBack');
        const canvas = document.getElementById('canvas');
        const canvas2 = document.getElementById('canvas2');
        const ctx = canvas.getContext('2d');
        const ctx2 = canvas2.getContext('2d');

        const img = new Image();
        img.src = imageFront.src;

        if (reqAppDetail.data.Pengajuan == "MINE_PERMIT") {
            // depan
            img.onload = function () {
                // Set ukuran canvas sesuai gambar
                canvas.width = img.width;
                canvas.height = img.height;

                // console.log("canvas:", canvas.width, canvas.height);
                // Gambar gambar ke canvas
                ctx.drawImage(img, 0, 0);

                // Menggunakan html2canvas untuk mengubah elemen HTML menjadi gambar
                html2canvas(htmlElementFront, {
                    onrendered: function (renderedCanvas) {
                        // console.log("html2canvas width:", renderedCanvas.width, "height:", renderedCanvas.height);
                        // Gambar elemen HTML di dalam canvas pada posisi yang diinginkan
                        ctx.drawImage(renderedCanvas, 20, -20); // Sesuaikan posisi elemen HTML

                        // Setelah htmlElementBack selesai dirender, tambahkan QR Code
                        const qrImg = document.querySelector('#qrcode img');
                        if (qrImg) {
                            if (qrImg.complete) {
                                // Langsung gambar jika sudah complete
                                ctx.drawImage(qrImg, 260, 490, 115, 115); // gunakan width/height sesuai QR
                            } else {
                                // Tunggu sampai QR image ter-load dulu
                                qrImg.onload = function () {
                                    ctx.drawImage(qrImg, 260, 490, 115, 115); // posisi & ukuran sesuai konfigurasi QRCode
                                };
                            }
                        } else {
                            console.warn("QR code belum tersedia.");
                        }

                        // Menambahkan gambar card_foto ke canvas
                        const cardFoto = document.getElementById('card_foto');
                        if (cardFoto) {
                            ctx.drawImage(cardFoto, 115, 88, 315, 315);
                        }

                        // Render text header
                        const printNama = document.getElementById('print_nama');
                        if (printNama) {
                            html2canvas(printNama, {
                                onrendered: function (headerCanvas) {
                                    /*const x = (canvas.width - headerCanvas.width) / 2;
                                    ctx.drawImage(headerCanvas, x-50, 410);*/
                                    const maxWidth = 360; // lebar maksimum yang diizinkan
                                    let drawWidth = headerCanvas.width;
                                    let drawHeight = headerCanvas.height;

                                    // kalau terlalu lebar → scale down
                                    if (drawWidth > maxWidth) {
                                        const scale = maxWidth / drawWidth;
                                        drawWidth = drawWidth * scale;
                                        drawHeight = drawHeight * scale;
                                        //console.log("proses skala:", drawWidth);
                                    }
                                    // console.log("headerCanvas:", headerCanvas);
                                    // console.log("drawWidth:", drawWidth, headerCanvas.width);
                                    const x = (canvas.width - drawWidth) / 2;
                                    ctx.drawImage(headerCanvas, x - 10, 410, drawWidth, drawHeight);
                                }
                            });
                        }

                        const printJabatan = document.getElementById('print_jabatan');
                        if (printJabatan) {
                            html2canvas(printJabatan, {
                                onrendered: function (headerCanvas) {
                                    /*const x = (canvas.width - headerCanvas.width) / 2;
                                    ctx.drawImage(headerCanvas, x-50, 450);*/
                                    const maxWidth = 380; // lebar maksimum yang diizinkan
                                    let drawWidth = headerCanvas.width;
                                    let drawHeight = headerCanvas.height;

                                    // kalau terlalu lebar → scale down
                                    if (drawWidth > maxWidth) {
                                        const scale = maxWidth / drawWidth;
                                        drawWidth = drawWidth * scale;
                                        drawHeight = drawHeight * scale;
                                    }
                                    const x = (canvas.width - drawWidth) / 2;
                                    ctx.drawImage(headerCanvas, x - 55, 448, drawWidth, drawHeight);
                                }
                            });
                        }

                        const print_label_nik = document.getElementById('print_label_nik');
                        if (print_label_nik) {
                            html2canvas(print_label_nik, {
                                onrendered: function (headerCanvas) {
                                    const x = (canvas.width - headerCanvas.width) / 2;
                                    ctx.drawImage(headerCanvas, x - 55, 490);
                                }
                            });
                        }

                        const print_nik = document.getElementById('print_nik');
                        if (print_nik) {
                            html2canvas(print_nik, {
                                onrendered: function (headerCanvas) {
                                    const x = (canvas.width - headerCanvas.width) / 2;
                                    ctx.drawImage(headerCanvas, x - 30, 490);
                                }
                            });
                        }
                        const print_label_join_date = document.getElementById('print_label_join_date');
                        if (print_label_join_date) {
                            html2canvas(print_label_join_date, {
                                onrendered: function (headerCanvas) {
                                    const x = (canvas.width - headerCanvas.width) / 2;
                                    ctx.drawImage(headerCanvas, x - 55, 515);
                                }
                            });
                        }
                        const print_join_date = document.getElementById('print_join_date');
                        if (print_join_date) {
                            html2canvas(print_join_date, {
                                onrendered: function (headerCanvas) {
                                    const x = (canvas.width - headerCanvas.width) / 2;
                                    ctx.drawImage(headerCanvas, x - 30, 515);
                                }
                            });
                        }

                        const xxx = document.getElementById('xxx');
                        if (xxx) {
                            html2canvas(xxx, {
                                onrendered: function (headerCanvas) {
                                    const x = (canvas.width - headerCanvas.width) / 2;
                                    ctx.drawImage(headerCanvas, x - 55, 540);
                                }
                            });
                        }
                        const print_expired_date = document.getElementById('print_expired_date');
                        if (print_expired_date) {
                            html2canvas(print_expired_date, {
                                onrendered: function (headerCanvas) {
                                    const x = (canvas.width - headerCanvas.width) / 2;
                                    ctx.drawImage(headerCanvas, x - 30, 540);
                                }
                            });
                        }

                        const print_perusahaan = document.getElementById('print_perusahaan');
                        if (print_perusahaan) {
                            html2canvas(print_perusahaan, {
                                onrendered: function (headerCanvas) {
                                    const x = (canvas.width - headerCanvas.width) / 2;
                                    ctx.drawImage(headerCanvas, x - 55, 565);
                                }
                            });
                        }
                    }
                });
            };
        }
        else if (reqAppDetail.data.Pengajuan == "MINE_PERMIT_TEMPORARY") {
            img.onload = function () {
                // Set ukuran canvas sesuai gambar
                canvas.width = img.width;
                canvas.height = img.height;

                // console.log("canvas:", canvas.width, canvas.height);
                // Gambar gambar ke canvas
                ctx.drawImage(img, 0, 0);
            }

            // Menggunakan html2canvas untuk mengubah elemen HTML menjadi gambar
            html2canvas(htmlElementFront, {
                onrendered: function (renderedCanvas) {
                    // console.log("html2canvas width:", renderedCanvas.width, "height:", renderedCanvas.height);
                    // Gambar elemen HTML di dalam canvas pada posisi yang diinginkan
                    ctx.drawImage(renderedCanvas, 20, -20); // Sesuaikan posisi elemen HTML

                    // Menambahkan gambar card_foto ke canvas
                    const cardFotoTemporary = document.getElementById('card_foto');
                    if (cardFotoTemporary) {
                        ctx.drawImage(cardFotoTemporary, 100, 110, 210, 210);
                    }

                    setTimeout(() => {
                        // Setelah htmlElementBack selesai dirender, tambahkan QR Code
                        const qrImgTemporary = document.querySelector('#qrcode img');
                        if (qrImgTemporary) {
                            if (qrImgTemporary.complete) {
                                // Langsung gambar jika sudah complete
                                ctx.drawImage(qrImgTemporary, 280, 440, 100, 100); // gunakan width/height sesuai QR
                            } else {
                                // Tunggu sampai QR image ter-load dulu
                                qrImg.onload = function () {
                                    ctx.drawImage(qrImgTemporary, 280, 440, 100, 100); // posisi & ukuran sesuai konfigurasi QRCode
                                };
                            }
                        } else {
                            console.warn("QR code belum tersedia.");
                        }
                    }, 300);


                    // Render text header
                    const printNama = document.getElementById('print_nama');
                    if (printNama) {
                        html2canvas(printNama, {
                            onrendered: function (headerCanvas) {
                                /*const x = (canvas.width - headerCanvas.width) / 2;
                                ctx.drawImage(headerCanvas, x-50, 410);*/
                                const maxWidth = 430; // lebar maksimum yang diizinkan
                                let drawWidth = headerCanvas.width;
                                let drawHeight = headerCanvas.height;

                                // kalau terlalu lebar → scale down
                                if (drawWidth > maxWidth) {
                                    const scale = maxWidth / drawWidth;
                                    drawWidth = drawWidth * scale;
                                    drawHeight = drawHeight * scale;
                                }

                                const x = (canvas.width - drawWidth) / 2;
                                ctx.drawImage(headerCanvas, x + 5, 330, drawWidth, drawHeight);
                            }
                        });
                    }

                    const print_label_nik = document.getElementById('print_label_nik');
                    if (print_label_nik) {
                        html2canvas(print_label_nik, {
                            onrendered: function (headerCanvas) {
                                const x = (canvas.width - headerCanvas.width) / 2;
                                ctx.drawImage(headerCanvas, x + 90, 360);
                            }
                        });
                    }

                    const print_nik = document.getElementById('print_nik');
                    if (print_nik) {
                        html2canvas(print_nik, {
                            onrendered: function (headerCanvas) {
                                const x = (canvas.width - headerCanvas.width) / 2;
                                ctx.drawImage(headerCanvas, x + 60, 360);
                            }
                        });
                    }

                    const xxx = document.getElementById('xxx');
                    if (xxx) {
                        html2canvas(xxx, {
                            onrendered: function (headerCanvas) {
                                const x = (canvas.width - headerCanvas.width) / 2;
                                ctx.drawImage(headerCanvas, x + 20, 390);
                            }
                        });
                    }
                    const print_expired_date = document.getElementById('print_expired_date');
                    if (print_expired_date) {
                        html2canvas(print_expired_date, {
                            onrendered: function (headerCanvas) {
                                const x = (canvas.width - headerCanvas.width) / 2;
                                ctx.drawImage(headerCanvas, x + 60, 390);
                            }
                        });
                    }
                }
            });
        } else if (reqAppDetail.data.Pengajuan == "PERMIT_VISITOR") {
            img.onload = function () {
                // Set ukuran canvas sesuai gambar
                canvas.width = img.width;
                canvas.height = img.height;

                // console.log("canvas:", canvas.width, canvas.height);
                // Gambar gambar ke canvas
                ctx.drawImage(img, 0, 0);
            }

            html2canvas(htmlElementFront, {
                onrendered: function (renderedCanvas) {
                    // console.log("html2canvas width:", renderedCanvas.width, "height:", renderedCanvas.height);
                    // Gambar elemen HTML di dalam canvas pada posisi yang diinginkan
                    ctx.drawImage(renderedCanvas, 20, -20); // Sesuaikan posisi elemen HTML

                    // Setelah htmlElementBack selesai dirender, tambahkan QR Code
                    const qrImgTemporary = document.querySelector('#qrcode img');
                    if (qrImgTemporary) {
                        if (qrImgTemporary.complete) {
                            // Langsung gambar jika sudah complete
                            ctx.drawImage(qrImgTemporary, 260, 430, 95, 95); // gunakan width/height sesuai QR
                        } else {
                            // Tunggu sampai QR image ter-load dulu
                            qrImg.onload = function () {
                                ctx.drawImage(qrImgTemporary, 260, 440, 95, 95); // posisi & ukuran sesuai konfigurasi QRCode
                            };
                        }
                    } else {
                        console.warn("QR code belum tersedia.");
                    }
                }
            });
        }
        
        canvas.classList.remove("rotate-3d"); // reset kalau sudah pernah animasi
        void canvas.offsetWidth; // reflow trick biar animasi bisa diulang
        canvas.classList.add("rotate-3d");

        img.onerror = function () {
            console.error("Gambar gagal dimuat.");
        };

        // belakang
        const img2 = new Image();
        img2.src = imageBack.src;

        img2.onload = function () {
            // Set ukuran canvas sesuai gambar
            canvas2.width = img2.width;
            canvas2.height = img2.height;

            // Gambar gambar ke canvas
            ctx2.drawImage(img2, 0, 0);

            // Menggunakan html2canvas untuk mengubah elemen HTML menjadi gambar
            html2canvas(htmlElementBack, {
                onrendered: function (renderedCanvas) {
                    // Gambar elemen HTML di dalam canvas pada posisi yang diinginkan
                    ctx2.drawImage(renderedCanvas, 303, 127); // Sesuaikan posisi elemen HTML

                    let posX = 160, posY = 492;
                    if (reqAppDetail.data.Pengajuan == "PERMIT_VISITOR") {
                        posX = 160;
                        posY = 505;
                    }
                    // Setelah htmlElementBack selesai dirender, tambahkan QR Code
                    const qrImg2 = document.querySelector('#qrcode_sign img');
                    if (qrImg2) {
                        if (qrImg2.complete) {
                            // Langsung gambar jika sudah complete
                            ctx2.drawImage(qrImg2, posX, posY, 70, 70); // gunakan width/height sesuai QR
                        } else {
                            // Tunggu sampai QR image ter-load dulu
                            qrImg.onload = function () {
                                ctx2.drawImage(qrImg2, posX, posY, 70, 70); // posisi & ukuran sesuai konfigurasi QRCode
                            };
                        }
                    } else {
                        console.warn("QR code belum tersedia.");
                    }
                }
            });
        };

        /*img2.onload = function () {
            canvas2.width = img2.width;
            canvas2.height = img2.height;

            ctx2.drawImage(img2, 0, 0);

            // Render elemen HTML
            html2canvas(htmlElementBack, {
                onrendered: function (renderedCanvas) {
                    ctx2.drawImage(renderedCanvas, 12, 110); // Atur posisi elemen HTML

                    // Setelah htmlElementBack selesai dirender, tambahkan QR Code
                    const qrImg = document.querySelector('#qrcode_sign img');
                    if (qrImg && qrImg.complete) {
                        ctx2.drawImage(qrImg, 20, 420, 100, 100); // Atur posisi dan ukuran QR
                    } else if (qrImg) {
                        qrImg.onload = function () {
                            ctx2.drawImage(qrImg, 380, 420, 100, 100);
                        };
                    }
                }
            });
        };*/

        img2.onerror = function () {
            console.error("Gambar gagal dimuat.");
        };

    },
    onShowOndb: async (el) => {
        $(el).find(".icon").addClass("d-none");
        $(el).find(".loader_file").removeClass("d-none");
        $("#file_image").addClass("d-none");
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
            /*console.log("file:", response);*/
            $(el).find(".icon").removeClass("d-none");
            $(el).find(".loader_file").addClass("d-none");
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
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "File Not Found.!!!",
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
            $(el).find(".icon").removeClass("d-none");
            $(el).find(".loader_file").addClass("d-none");
        }
    },
    generateStickerCommissioning: async () => {
        var element = document.getElementById("sticker");
        html2canvas(element, {
            onrendered: function (canvas) {
                var image = canvas.toDataURL("image/png");
                var link = document.createElement('a');
                link.href = image;
                link.download = `${reqAppDetail.data.EquipmentNo}_sticker.png`;
                link.click();
            }
        });
    },
    generateCertificate: async () => {
        let id = reqAppDetail.data.DocIdString;
        const response = await fetch(`/Commissioning/Certificate/${id}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            }
        });
        if (response.ok) {
            const contentType = response.headers.get('Content-Type');
            if (contentType === 'application/pdf') {
                const pdfBlob = await response.blob();
                const pdfUrl = URL.createObjectURL(pdfBlob);
                const pdfViewer = $('<object>')
                    .attr('data', pdfUrl)
                    .attr('type', contentType)
                    .css('width', '100%')
                    .css('height', '100%');
                $('#file-pdf').empty().append(pdfViewer);
                $("#pdfModal").modal('show');
            } else {
                alert('Unsupported file type.');
            }
        }
    },
}

$(() => {
    reqAppDetail.init();

    $("#browse_image2").on("change", function (el) {
        reqAppDetail.onChangePhoto(el);
    });
});