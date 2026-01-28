const employee = {
    data: {
        orderListLoc: [{ code: "GNR" }, { code: "PORT" }, { code: "PIT" }, { code: "CPP33" }, { code: "GHND" }, { code: "BLAST" }],
        qrcode: null,
        textqrcode: "",
        qrcode2: null,
        textqrcode2: "",
    },
    init: () => {
        var sessionData = JSON.parse(document.getElementById('data_request').getAttribute('data-session'));
        console.log("session:", sessionData);
        const table = new DataTable('#dataTable', {
            // "scrollX": true,
            "sort": false,
            "processing": true,  // Menampilkan indikator loading
            "serverSide": true,  // Enable server-side processing
            "ajax": {
                "url": "Employee/Gets/Page",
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
                /*{                             // Kolom kesembilan untuk action
                    "targets": 0,
                    "data": "employeeId",
                    "render": function (data, type, row, meta) {
                        return `<div class="d-flex align-items-center justify-content-center flex-wrap gap-16">
                        <a href="javascript:void(0)" class="w-32-px h-32-px bg-primary-light text-primary-600 rounded-circle d-inline-flex align-items-center justify-content-center" onclick="employee.onShowQR('${data}', '${row.fullName}')"">
                            <iconify-icon icon="hugeicons:qr-code"></iconify-icon>
                        </a>
                        <a href="javascript:void(0)" class="w-32-px h-32-px bg-success-focus text-success-main rounded-circle d-inline-flex align-items-center justify-content-center" onclick="employee.onShowPrint('${data}', '${row.fullName}')">
                            <iconify-icon icon="lucide:edit"></iconify-icon>
                        </a>
                        </div>`;
                    }
                },*/
                {
                    "data": "employeeId",
                    render: function (data, type, row, meta) {
                        return `<div class="fw-semibold">${row.fullName.toUpperCase()}</div>
                            <div class="fw-semibold">${data.toUpperCase()}</div>`;
                    }
                },
                /*{
                    "data": "fullName",
                    render: function (data, type, row, meta) {
                        //return `<bold>${helper.capitalizeWord(row.pengajuan.replaceAll("_", " "))}</bold><br />${helper.format_yyyy_mm_dd(data)}`;
                        return `<div class="fw-semibold">${data.toUpperCase()}</div>`;
                    }
                },*/
                {
                    "data": "companyName",
                    render: function (data, type, row, meta) {
                        return `<div class="fw-semibold">${data.toUpperCase() }</div>`;
                    }
                },
                {
                    "data": "departmentName",
                    render: function (data, type, row, meta) {
                        let html = `<div class="fw-semibold">${data.toUpperCase() }</div>
                            <div class="fst-italic">${row.positionName}</div>`;
                        return html;
                    }
                },
                {
                    data: "activeDate",
                    render: function (data, type, row, meta) {
                        let html = `<div>${helper.format_yyyy_mm_dd(data)}</div>
                            <div>${row.nonActiveDate ? helper.format_yyyy_mm_dd(row.nonActiveDate) : "-" }</div >`;
                        return html;
                    }
                },                
            ],
            createdRow: function (row, data, dataIndex) {
                $(row).attr('employee_id', `${data.employeeId}`);
                if (data.nonActiveDate) {
                    $(row).find('td div').css('color', 'red');
                }                
            },
            "pageLength": 10,          // Menentukan panjang halaman default
            //"pagingType": "simple_numbers", // Tipe pagination
            "lengthMenu": [10, 25, 50, 100], // Menu untuk memilih jumlah data per halaman
            "language": {
                "search": "Cari:"  // Menambahkan label kustom untuk search box
            },
        });
    },
    onShowQR: async (nik, nama) => {
        const response = await fetch(`Employee/Get/QR/${nik}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            console.log("qr:", result);
            $("#printQR").html("");
            $('#modalQR').modal('show');
            $("#printQR").attr("data-nik", nik);
            $("#printQR").attr("data-nama", nama);
            //if (document.getElementById("printQR").children.length === 0) {
                var qr = new QRCode(document.getElementById("printQR"), {
                    //text: "54250054",
                    width: 256,
                    height: 256,
                    colorDark: "#000000",
                    colorLight: "#ffffff",
                    correctLevel: QRCode.CorrectLevel.H
                });
                qr.makeCode(result.qrCodeFront);
            //}
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Something error, call developer",
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
        }
    },
    downloadQR: async () => {
        // Cek apakah QR code dalam bentuk <img> atau <canvas>
        const qrElement = document.getElementById("printQR").querySelector("img") || document.getElementById("printQR").querySelector("canvas");

        if (!qrElement) {
            alert("QR belum digenerate!");
            return;
        }

        let dataURL;
        if (qrElement.tagName.toLowerCase() === "img") {
            dataURL = qrElement.src;
        } else {
            dataURL = qrElement.toDataURL("image/png");
        }

        // Buat elemen <a> untuk download
        const a = document.createElement("a");
        a.href = dataURL;
        a.download = `${$("#printQR").attr("data-nik")}-${$("#printQR").attr("data-nama")}-qrcode.png`;
        a.click();
    },
    onShowPrint: async (id, nama) => {
        $('#modalPrint').modal('show');
        $("#cropped_image_result").attr("data-nik", id);
        $("#cropped_image_result").attr("data-nama", nama);
        $("#cropped_image_result2").attr("data-nik", id);
        $("#cropped_image_result2").attr("data-nama", nama);
        $("#card_foto").addClass("d-none");
        
        const response = await fetch("/Employee/Get/Card/"+id, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        if (response.ok) {
            const result = await response.json();
            console.log("result ==>:", result.data.karyawan.karyawan);
            if (result.data.employeeCard != null) {
                if (result.data.employeeCard.idCardPhotoScan) {
                    let pathScan = result.data.employeeCard.idCardPhotoScan.replace(/\\/g, '~');
                    employee.showPhoto(pathScan, 'scan');
                }
                if (result.data.employeeCard.idCardPhoto) {
                    let pathPermit = result.data.employeeCard.idCardPhoto.replace(/\\/g, '~');
                    employee.showPhoto(pathPermit, 'permit');
                }

                employee.data.textqrcode = result.data.karyawan.karyawan.qrCodeFront;
                employee.data.textqrcode2 = result.data.karyawan.karyawan.qrCodeBack;

                let expDate = helper.dateAddYear(new Date(result.data.karyawan.karyawan.tglAktif), 1);

                $("#print_nama").text(`${result.data.karyawan.karyawan.namaLengkap}`);
                $("#print_nik").text(`: ${result.data.karyawan.karyawan.noNik}`);
                $("#print_join_date").text(`: ${helper.format_date_fullmonth_witout_time(new Date(result.data.karyawan.karyawan.tglAktif))}`);
                $("#print_expired_date").text(`: ${helper.format_date_fullmonth_witout_time(new Date(expDate))}`);
                if (result.data.approval) {
                    $("#print_approved_name").text(result.data.approval.actionByName);
                }                

                let accessLoc = result.data.permit.aksesLokasi.split(",");
                employee.data.orderListLoc.forEach((item, i) => {
                    if (accessLoc.indexOf(item.code) >= 0) {
                        item.isSelected = true;
                    } else {
                        item.isSelected = false;
                    }
                });

                // mapping akses lokasi card
                $("#list_location_access").html('');
                let html = ``;
                let rowHtml = '<div class="row">';
                employee.data.orderListLoc.forEach(function (item, i) {
                    console.log(">>>> item:", item.code, item.isSelected);
                    // Tentukan simbol yang akan digunakan
                    let symbol = item.isSelected ? '&#10003;' : '&#10005;';
                    let textClass = item.isSelected ? 'text-success' : 'text-danger';
                    // Tentukan posisi elemen (left atau right)
                    let positionClass = (i % 2 === 0) ? 'access-check-left' : 'access-check-right';

                    // Tambahkan elemen ke dalam baris
                    rowHtml += `<div class="col-sm-6 ${textClass} ${positionClass}">${symbol}</div>`;

                    // Setelah dua elemen, tutup row dan reset rowHtml
                    if ((i + 1) % 2 === 0) {
                        rowHtml += '</div>';
                        html += rowHtml;
                        rowHtml = '<div class="row">';  // Mulai row baru
                    }
                });
                $("#list_location_access").html(html);
            } else {
                $('#cropped_image_result img').attr('src', '/images/dummy-image.png');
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
    onChangeScan: (e) => {
        var files = e.target.files;
        var done = function (url) {
            $('#display_image_div').html('');
            $("#display_image_div").html('<img name="display_image_data" id="display_image_data" src="' + url + '" alt="Uploaded Picture">');
        };
        
        // jika langsung upload gambar
        /*if (files && files.length > 0) {
            var file = files[0];
            if (URL) {
                let data = {
                    NoNik: $("#cropped_image_result").attr("data-nik"),
                    NamaLengkap: $("#cropped_image_result").attr("data-nama")
                };

                // Buat FormData untuk upload
                var formData = new FormData();
                formData.append('FileFor', "IDCARD_PHOTO");
                formData.append('data', JSON.stringify(data));  // Menambahkan data tambahan dalam format JSON
                formData.append('file', file);  // Menambahkan Blob ke FormData

                // Mengirimkan AJAX request untuk meng-upload file dan data
                $.ajax({
                    url: '/Employee/Upload',  // Ganti dengan URL endpoint server Anda
                    type: 'POST',
                    data: formData,
                    processData: false,  // Jangan ubah data menjadi query string
                    contentType: false,  // Biarkan browser mengatur content-type untuk file
                    success: function (response) {
                        //console.log('Upload successful:', response);
                        alert('Upload Foto ID Card successful!');
                    },
                    error: function (xhr, status, error) {
                        console.error('Upload failed:', error);
                        alert('Upload failed!');
                    }
                });
                done(URL.createObjectURL(file)); // Gunakan URL.createObjectURL() untuk menampilkan gambar tanpa base64
            } else if (FileReader) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    done(reader.result);
                };
                reader.readAsDataURL(file); // Anda dapat menggunakan ini jika ingin menggunakan Data URL (base64)
            }
        }*/
        // ===================================== //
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
        var image = document.getElementById('display_image_data');
        var button = document.getElementById('crop_button');
        var result = document.getElementById('cropped_image_result');
        var croppable = false;
        var cropper = new Cropper(image, {
            aspectRatio: 1,
            viewMode: 1,
            ready: function () {
                croppable = true;
                var cropperViewBox = document.getElementById('display_image_div').querySelector('.cropper-view-box');
                var cropperFace = document.getElementById('display_image_div').querySelector('.cropper-face');
                cropperViewBox.style.borderRadius = '50%';
                cropperFace.style.borderRadius = '50%';
            },
        });
        button.onclick = function () {
            var croppedCanvas;
            var roundedCanvas;
            var roundedImage;
            if (!croppable) {
                return;
            }
            // Crop
            croppedCanvas = cropper.getCroppedCanvas();
            // Round
            roundedCanvas = employee.getRoundedCanvas(croppedCanvas);

            // Mengubah canvas menjadi Blob
            roundedCanvas.toBlob(function (blob) {
                // Menggunakan Blob di sini, misalnya untuk ditampilkan atau diupload
                var url = URL.createObjectURL(blob); // Membuat URL untuk Blob
                var imgElement = document.createElement('img');
                imgElement.src = url; // Menampilkan gambar dari Blob URL
                imgElement.classList.add(
                    'border',
                    'br-white',
                    'border-width-2-px',
                    'rounded-circle',
                    'object-fit-cover',
                    'bg-dark-dark-gradient'
                );
                result.innerHTML = '';
                result.appendChild(imgElement);  // Menambahkan gambar ke result

                document.getElementById('cropped_image_data').value = url;
            }, 'image/png');  // Jenis MIME image/png (bisa disesuaikan)
        };
    },
    onChangePhoto: (e) => {
        var cropper2, reader, file;
        var files = e.target.files;

        var done = function (url) {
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
                width: 210,
                height: 280,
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
    download: (jenis) =>{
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
    upload: (jenis) => {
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
                        alert('Upload successful!');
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
    onShowPermitPrint: async () => {
        //console.log("==>>>",employee.data)
        $("#card_foto").removeClass("d-none");
        // membuat QR
        if (!employee.data.qrcode) {
            employee.data.qrcode = new QRCode(document.getElementById("qrcode"), {
                //text: "54250054",
                width: 110,
                height: 110,
                colorDark: "#1d3878",
                colorLight: "#ffffff",
                correctLevel: QRCode.CorrectLevel.H
            });
        }
        employee.data.qrcode.makeCode(employee.data.textqrcode);

        // membuat QR Sign
        if (!employee.data.qrcode2) {
            employee.data.qrcode2 = new QRCode(document.getElementById("qrcode_sign"), {
                //text: "54250054",
                width: 100,
                height: 100,
                colorDark: "#000000",
                colorLight: "#ffffff",
                correctLevel: QRCode.CorrectLevel.H
            });
        }
        //let textSign = `${employee.data.textqrcode}`;
        //console.log(textSign)
        if (employee.data.textqrcode2) {
            employee.data.qrcode2.makeCode(employee.data.textqrcode2);
        }        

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
                    console.log("html2canvas width:", renderedCanvas.width, "height:", renderedCanvas.height);
                    // Gambar elemen HTML di dalam canvas pada posisi yang diinginkan
                    ctx.drawImage(renderedCanvas, 20, 147); // Sesuaikan posisi elemen HTML
                }
            });

            // Menambahkan gambar card_foto ke canvas
            const cardFoto = document.getElementById('card_foto');
            ctx.drawImage(cardFoto, 115, 85, 320, 320); // Sesuaikan posisi dan ukuran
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
                    ctx2.drawImage(renderedCanvas, 4, 108); // Sesuaikan posisi elemen HTML
                }
            });
        };

        img2.onerror = function () {
            console.error("Gambar gagal dimuat.");
        };

    },
    onDownloadPermit: async () => {
        const link = document.createElement('a');
        link.download = 'permit_depan.png';
        link.href = canvas.toDataURL('image/png');
        link.click();

        link.download = 'permit_belakang.png';
        link.href = canvas2.toDataURL('image/png');
        link.click();
    }
}

$(document).ready(function () {
    employee.init()
});