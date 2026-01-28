const app = {
    init: async () => {
        let date = new Date();
        if ([1,2].includes(date.getDay())) {
            $("#asidemenu").removeClass("side-menu-dashboard");
            $("#asidemenu").removeClass("side-menu-wednesday");
            $("#asidemenu").removeClass("side-menu-friday");
            $("#asidemenu").addClass("side-menu-monday");
        } else if ([5,6].includes(date.getDay())) {
            $("#asidemenu").removeClass("side-menu-wednesday");
            $("#asidemenu").removeClass("side-menu-dashboard");
            $("#asidemenu").removeClass("side-menu-monday");
            $("#asidemenu").addClass("side-menu-friday");            
        } else if ([3,4].includes(date.getDay())) {
            $("#asidemenu").removeClass("side-menu-dashboard");
            $("#asidemenu").removeClass("side-menu-friday");
            $("#asidemenu").removeClass("side-menu-monday");
            $("#asidemenu").addClass("side-menu-wednesday");
        } else {
            $("#asidemenu").removeClass("side-menu-monday");
            $("#asidemenu").removeClass("side-menu-wednesday");
            $("#asidemenu").removeClass("side-menu-friday");
            $("#asidemenu").addClass("side-menu-dashboard");
        }
        const isFirstLogin = localStorage.getItem("isFirstLogin");
        var sessionData = JSON.parse(document.getElementById('asidemenu').getAttribute("data-session"));
        console.log("app:", sessionData);
        if (isFirstLogin == 'true') {
            /*const responseCheck = await fetch("/Auth/Check", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(param),
            });
            if (responseCheck.ok) {
                const result = await responseCheck.json();
            }*/
            
            if (sessionData) {
                if (sessionData.users.isDefault) {
                    await $("#changePasswordModal").modal('show');
                }
            }
        }
        if (sessionData) {
            app.profile.session = sessionData;
            app.profile.showAvatar();
            if (sessionData.activeCompanyId == 1) {
                $("#app-icon").attr("src", "/images/logo/IC-logo.png");
            } else if (sessionData.activeCompanyId == 3) {
                $("#app-icon").attr("src", "/images/logo/UDU-logo.png");
            } else if (sessionData.activeCompanyId == 4) {
                $("#app-icon").attr("src", "/images/logo/KPP-logo.png");
            } else if (sessionData.activeCompanyId == 5) {
                $("#app-icon").attr("src", "/images/logo/MGE-logo.png");
            } else if (sessionData.activeCompanyId == 42) {
                $("#app-icon").attr("src", "/images/logo/GLJ-logo.png");
            }
            //console.log("sessionData: ", sessionData);
            if (sessionData.users.companyId == 1 || sessionData.activeCompanyId == 1) {
                $("#menu_scan").removeClass("d-none");
            }

            if (sessionData.users.employeeId == "24051940986") {
                $("#menu_simper, #menu_commissioning, #menu_sp").removeClass("d-none");
            }
        }
    },
    profile: {
        session: {},
        file: null,
        showModal: async () => {
            $("#profile_username").val(app.profile.session.users.username ?? app.profile.session.users.employeeId);
            $("#profile_email").val(app.profile.session.users.email);
            await $("#changeProfileModal").modal('show');
        },
        chooseFile: (e) => {
            const files = e.target.files[0];
            if (files) {
                const fileReader = new FileReader();
                fileReader.readAsDataURL(files);
                fileReader.addEventListener("load", function () {
                    const imgPreview = document.getElementById("img-preview");
                    // imgPreview.style.display = "block";
                    imgPreview.src = this.result;
                    app.profile.file = files;
                });
            }
        },
        removeBg: function () {

            const wrapper = document.getElementById("img-wrapper");
            const preview = document.getElementById("img-preview");

            wrapper.classList.add("img-progress"); // kasih shimmer

            const formData = new FormData();
            formData.append('image', app.profile.file);

            let url = "https://cropimage.indexim.id/remove-bg";

            fetch(url, {
                method: 'POST',
                body: formData
            })
                .then(response => {
                    if (!response.ok) {
                        throw new Error("Gagal upload");
                    }
                    return response.blob(); // hasil image/png
                })
                .then(blob => {
                    const imageUrl = URL.createObjectURL(blob);
                    preview.src = imageUrl; // tampilkan hasil
                    app.profile.file = blob;
                    wrapper.classList.remove("img-progress"); // stop shimmer'
                    $("#download_profile").removeClass("d-none");
                })
                .catch(error => {
                    console.error(error);
                    wrapper.classList.remove("img-progress"); // stop shimmer walau gagal
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "Failed to remove background..!!!"
                    });
                });
        },
        download: () => {
            var linkSource, fileName;
            linkSource = $('#img-preview').attr('src');
            fileName = 'download-profile.png';
            const downloadLink = document.createElement("a");
            downloadLink.href = linkSource;
            downloadLink.download = fileName;
            downloadLink.click();
        },
        save: async () => {
            let param = {
                Id: app.profile.session.users.id,
                EmployeeId: app.profile.session.users.employeeId
            };
            console.log("==> ", param);
            const formData = new FormData();
            formData.append('File', app.profile.file);
            formData.append('Data', JSON.stringify(app.profile.session.users));

            const response = await fetch(`/Users/Profile/Change`, {
                method: "POST",
                body: formData,
            });
            if (response.ok) {
                const result = await response.json();
                console.log("profile:", result);
                $("#profile_avatar").attr("src", $('#img-preview').attr('src'));
                Swal.fire({
                    title: "Good job!",
                    text: "Photo profile has been change, thanks..!!!",
                    icon: "success"
                });
            } else {
                const errorText = await response.text();
                console.error("profile error:", errorText);
            }
        },
        showAvatar: async () => {
            if (app.profile.session.users.profilePhoto == null) {
                return false;
            }
            let filepath = app.profile.session.users.profilePhoto.replace(/\\/g, '~');
            const response = await fetch('/Attachment/File/ByFilename/' + encodeURIComponent(filepath), {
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
                    $('#profile_avatar').attr('src', imgUrl);  // Menampilkan gambar di elemen
                }
                // Jika file adalah PDF
                else if (contentType === 'application/pdf') {
                    /*const pdfBlob = await response.blob();  // Mendapatkan file PDF sebagai Blob
                    const pdfUrl = URL.createObjectURL(pdfBlob);  // Membuat URL object untuk PDF
                    const pdfViewer = $('<object>')
                        .attr('data', pdfUrl)
                        .attr('type', contentType)
                        .css('width', '100%')
                        .css('height', '100%');
                    $('#file-container').empty().append(pdfViewer);  // Menampilkan PDF
                    $('#file-container').removeClass('d-none');  // Menampilkan elemen PDF
                    $('#profile_avatar').addClass('d-none');*/
                } else {
                    alert('Unsupported file type.');
                }
            } else {
                // Menangani jika respons bukan OK (misalnya 404 atau 500)
                const errorText = await response.text();
                //const errorText = `Server returned an error: ${response.status} ${response.statusText}`;
                console.error(errorText);
                /*Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: `${errorText}, please contact developer !!!`,
                });*/
            }
        }
    },
    password: {
        showModal: async () => {
            await $("#changePasswordModal").modal('show');
        },
        onSave: async () => {
            if ($("#new_password").val() == "" || $("#old_password").val() == "") {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: "Old and new passwords must be filled in.!!!",
                });
                return false;
            }

            let data = {
                NewPassword: $("#new_password").val(),
                OldPassword: $("#old_password").val()
            }
            // Kirim data ke API menggunakan axios
            axios.post('/Auth/ChangePassword', JSON.stringify(data), {
                headers: {
                    'Content-Type': 'application/json'
                }
            })
            .then(async function (response) {
                // Menangani respons dari server
                const result = await response.data;
                console.log('Success:', result);
                if (result.status == 200) {
                    Swal.fire({
                        title: "Good job!",
                        text: result.message,
                        icon: "success"
                    });
                    await $("#changePasswordModal").modal('hide');
                    localStorage.setItem("isFirstLogin", false);
                } else {
                    Swal.fire({
                        icon: "error",
                        title: "Oops...",
                        text: "Failed change password.!!!",
                    });
                }
            })
            .catch(function (error) {
                // Menangani error jika terjadi
                console.error('Error:', error);
                // alert('Failed to send data.' + error);
            });
        }
    }
}

$(async () => {
    await app.init();
});
