$(document).ready(function () {
    simper.init();
});

const simper = {
    init: function () {
        this.setTodayDate(true);
        $('#nik').on('change', () => this.nik());
    },

    resetPersonalDataForm: function () {
        document.getElementById('personalDataForm').reset();
        document.getElementById('nik-status').className = 'status-icon';
    },

    nik: async function () {
        let nik = $("#nik").val();
        const statusIcon = document.getElementById('nik-status');
        statusIcon.className = 'status-icon loading';

        if (!nik) {
            return simper.showError("Silakan isi NIK terlebih dahulu.", statusIcon);
        }

        try {
            const response = await fetch(`Get/Nik/${nik}`, {
                method: "GET",
                headers: { "Content-Type": "application/json" },
            });

            if (!response.ok) {
                return simper.showError("Terjadi kesalahan saat memuat data. Silakan coba lagi.", statusIcon);
            }

            const result = await response.json();

            if (result.status === 200 && result.data) {
                console.log("Data berhasil diterima:", result.data);
                simper.populateData(result.data);
                statusIcon.className = 'status-icon success';
            } else {
                simper.showError("xxxxx Data tidak ditemukan atau pastikan Status Mine Permit sudah COMPLETE!", statusIcon);
                simper.resetPersonalDataForm();
            }
        } catch (error) {
            console.error("Error:", error);
            simper.showError("Terjadi kesalahan koneksi. Silakan coba lagi.", statusIcon);
        }
    },

    populateData: function (data) {
        console.log("Populating data...", data); 
        document.getElementById('nama').value = data.nama || "";
        document.getElementById('perusahaan').value = data.perusahaan || "";
        document.getElementById('departemen').value = data.departemen || "";
        document.getElementById('jabatan').value = data.jabatan || "";
        document.getElementById('email').value = data.email || "";
        document.getElementById('permit_id').value = data.id || "";
        document.getElementById('employee_id').value = data.nik || "";
        //document.getElementById('id').value = data.id || "";
        document.getElementById('nomor').value = data.nomor|| "";
        simper.setMinePermitDate(data.tanggal);
        document.getElementById('tanggal_pengajuan').value = data.tanggal_pengajuan
            ? data.tanggal_pengajuan.split('T')[0]
            : simper.setTodayDate(true);
    },

    setMinePermitDate: function (tanggal) {
        let tanggalMinePermit = tanggal ? new Date(tanggal) : null;

        if (tanggalMinePermit) {
            let newDate = new Date(tanggalMinePermit);
            newDate.setFullYear(newDate.getFullYear() + 1);

            let formattedDate = newDate.toISOString().split('T')[0];
            document.getElementById('tanggal').value = formattedDate;

            let diffDays = Math.ceil((newDate - new Date()) / (1000 * 60 * 60 * 24));
            document.getElementById('masa_aktif').value = diffDays > 0 ? `${diffDays} hari` : "Masa aktif telah habis";
        } else {
            document.getElementById('tanggal').value = "";
            document.getElementById('masa_aktif').value = "Tanggal tidak tersedia";
        }
    },

    showError: function (message, statusIcon) {
        alertify.set('notifier', 'position', 'top-center');
        alertify.error(message);
        statusIcon.className = 'status-icon error';
    },

    setTodayDate: function (forceUpdate = false) {
        const today = new Date();
        const formattedDate = today.toISOString().split('T')[0];
        const tanggalPengajuanInput = document.getElementById('tanggal_pengajuan');

        if (tanggalPengajuanInput && (forceUpdate || !tanggalPengajuanInput.value)) {
            tanggalPengajuanInput.value = formattedDate;
        }
        return formattedDate;
    },
};
