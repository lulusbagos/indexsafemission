function docReady(fn) {
    // see if DOM is already available
    if (document.readyState === "complete"
        || document.readyState === "interactive") {
        // call on next available tick
        setTimeout(fn, 3);
    } else {
        fetchLocation();
        document.addEventListener("DOMContentLoaded", fn);
    }
}

docReady(function () {
    var resultContainer = document.getElementById('qr-reader-results');
    var lastResult, countResults = 0;
    function onScanSuccess(decodedText, decodedResult) {
        //if (decodedText !== lastResult) {
            ++countResults;
            lastResult = decodedText;

            $("#qr-reader-results").text("Scan: " + decodedResult.decodedText);
            // $("#text_qr").val(decodedResult.decodedText);

            // Panggil fungsi fetchData untuk memproses hasil scan
            fetchData(decodedResult.decodedText);

            // Menampilkan modal
            $('#modalProfile').modal('show');
        //}
    }

    function onScanError(errorMessage) {
        // handle on error condition, with error message
        alert("error on scan: " + errorMessage);
    }

    var html5QrcodeScanner = new Html5QrcodeScanner(
        "qr-reader", { fps: 10, qrbox: 250 });
    html5QrcodeScanner.render(onScanSuccess);
});

function fetchData() {
    $('input[name="checkAccess"]').prop('checked', false);
    $("#btn_show").addClass("d-none");
    $("#btn_loading").removeClass("d-none");

    $("#perusahaan, #nik, #nama, #departemen, #posisi, #join_date, #expired_date, #any_simper, #violation_safety").addClass("d-none");
    $(".shimmer-box").removeClass("d-none");

    $("#avatar-loading").removeClass('d-none');
    $("#photoScan").addClass('d-none');

    let param = { code: $("#qr-reader-results").text().replaceAll("Scan: ", "") };
    fetch("/MinePermit/scan", {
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
        $("#perusahaan, #nik, #nama, #departemen, #posisi, #join_date, #expired_date, #any_simper, #violation_safety").removeClass("d-none");
        $(".shimmer-box").addClass("d-none");
        //alert("success");
        console.log('Success:', data);
        if (!data.isError) {
            console.log("==>", data.data[0]);
            let karyawan = data.data[0].karyawan;
            $("#perusahaan").html(karyawan.namaPerusahaan);
            $("#nik").html(karyawan.noNik);
            $("#nama").html(karyawan.namaLengkap);
            $("#departemen").html(karyawan.depart);
            $("#posisi").html(karyawan.posisi);
            $("#join_date").html(helper.format_date_fullmonth_witout_time(new Date(karyawan.tglAktif)));
            $("#btn_show").removeClass("d-none");
            $("#btn_loading").addClass("d-none");

            let permit = data.data[0].permit;
            console.log("==>>", permit);
            if (permit) {
                let accessLoc = permit.aksesLokasi.split(",");
                helper.setCheckboxesChecked("checkAccess", accessLoc);             
                let expDate = helper.dateAddYear(new Date(permit.tanggal), 1);
                $("#expired_date").html(helper.format_date_fullmonth_witout_time(new Date(expDate)));
            }
            
            let anySimper = "TIDAK ADA";
            let simper = data.data[0].simper;
            if (simper) {

            }
            $("#any_simper").html(anySimper);

            console.log("data:", data.data[0])
            if (data.data[0].employeeCard) {
                let pathScan = data.data[0].employeeCard.idCardPhoto.replace(/\\/g, '~');
                showPhoto(pathScan);
            }
            
        } else {
            $("#btn_show").removeClass("d-none");
            $("#btn_loading").addClass("d-none");
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Data Not Found",
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
            $(".shimmer-box").addClass("d-none");
        }        
    })
    .catch(error => {
        $(".shimmer-box").addClass("d-none");
        console.error('Error:', error);
        $("#btn_show").removeClass("d-none");
        $("#btn_loading").addClass("d-none");
    });
}

async function fetchLocation() {
    const response = await fetch("/Location/Gets", {
        method: "GET",
        headers: {
            "Content-Type": "application/json"
        },
    });
    if (response.ok) {
        const result = await response.json();
        if (result.status == 200) {
            let access_area = $("#access_area");
            //let list_location_access = $("#list_location_access");
            result.data.forEach(function (d, i) {
                const listLoc = `
                    <div class="row mb-16">
                        <div class="col-sm-12 d-flex gap-10">
                            <div class="form-check style-check d-flex align-items-center">
                                <input class="form-check-input radius-4 border border-neutral-500" type="checkbox" name="checkAccess" id="${d.code}" value="${d.code}" disabled readonly />
                            </div>
                            <label for="${d.code}" class="form-label fw-bold mb-0">${d.locationName}</label>
                        </div>
                    </div>`
                access_area.append(listLoc);
            });
        }
    }
}

async function showPhoto(fullpath) {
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
                $('#photoScan').attr('src', imgUrl).removeClass('d-none');
                $("#avatar-loading").addClass('d-none');
            }
        },
        error: function (xhr, status, error) {
            console.error("AJAX Error Code:", xhr.status);

            // Jika status error 404, beri informasi bahwa file tidak ditemukan
            if (xhr.status === 404) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: "File not found. Please check the filename of " + foto.filename,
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