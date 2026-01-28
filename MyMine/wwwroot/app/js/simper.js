$(document).ready(function () {
    simper.init();
});

const simper = {
    lastSearchResults: [],
    init: function () {
        this.setTodayDate(true);
        const nikInput = $('#nik');
        const namaInput = $('#nama');
        nikInput.on('change', () => this.handleNikSelection());
        nikInput.on('input', this.debounce(() => this.searchEmployees(), 350));
        nikInput.on('input', () => console.log(`Typing NIK search term: "${nikInput.val()?.trim() ?? ''}"`));
        namaInput.on('input', () => console.log(`Typing Nama search term: "${namaInput.val()?.trim() ?? ''}"`));
    },

    populateData: function (data) {
        console.log("Populating data...", data);
        const setFieldValue = (id, value) => {
            const element = document.getElementById(id);
            if (element) {
                element.value = value || "";
            }
        };

        setFieldValue('nama', data.nama);
        setFieldValue('perusahaan', data.perusahaan);
        setFieldValue('departemen', data.departemen);
        setFieldValue('permit_id', data.id);
        setFieldValue('employee_id', data.nik);
        setFieldValue('nomor', data.nomor);
        this.setMinePermitDate(data.tanggal);
        const tanggalPengajuanInput = document.getElementById('tanggal_pengajuan');
        if (tanggalPengajuanInput) {
            tanggalPengajuanInput.value = data.tanggal_pengajuan
                ? data.tanggal_pengajuan.split('T')[0]
                : this.setTodayDate(true);
        }
    },

    setMinePermitDate: function (tanggal) {
        const tanggalInput = document.getElementById('tanggal');
        const masaAktifInput = document.getElementById('masa_aktif');
        const masaAktifDisplay = document.getElementById('masa_aktif_display');
        const masaAktifRemaining = document.getElementById('masa_aktif_remaining');

        let tanggalMinePermit = tanggal ? new Date(tanggal) : null;

        if (tanggalMinePermit && !isNaN(tanggalMinePermit.valueOf())) {
            let newDate = new Date(tanggalMinePermit);
            newDate.setFullYear(newDate.getFullYear() + 1);

            let formattedDate = newDate.toISOString().split('T')[0];
            if (tanggalInput) {
                tanggalInput.value = formattedDate;
            }

            let diffDays = Math.ceil((newDate - new Date()) / (1000 * 60 * 60 * 24));
            const remainingDays = Math.max(diffDays, 0);
            const remainingText = `${remainingDays} hari tersisa`;

            if (masaAktifInput) {
                masaAktifInput.value = formattedDate;
            }
            if (masaAktifDisplay) {
                masaAktifDisplay.value = formattedDate;
            }
            if (masaAktifRemaining) {
                masaAktifRemaining.textContent = remainingText;
            }
        } else {
            if (tanggalInput) {
                tanggalInput.value = "";
            }
            const defaultMessage = "Belum ada tanggal MinePermit";
            if (masaAktifInput) {
                masaAktifInput.value = "";
            }
            if (masaAktifDisplay) {
                masaAktifDisplay.value = "-";
            }
            if (masaAktifRemaining) {
                masaAktifRemaining.textContent = "- hari tersisa";
            }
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

    handleNikSelection: function () {
        const value = $('#nik').val()?.trim() ?? '';
        const statusIcon = document.getElementById('nik-status');
        if (!statusIcon) {
            return;
        }

        if (!value) {
            statusIcon.className = 'status-icon';
            return;
        }

        const match = this.lastSearchResults.find(emp => emp.nik === value);
        if (match) {
            this.populateData(match);
            statusIcon.className = 'status-icon success';
        } else {
            this.showError("Data tidak ditemukan atau pastikan Status Mine Permit sudah COMPLETE!", statusIcon);
        }
    },

    searchEmployees: async function () {
        const query = $('#nik').val()?.trim() ?? '';
        const statusIcon = document.getElementById('nik-status');

        if (query.length < 3) {
            if (statusIcon) {
                statusIcon.className = 'status-icon';
            }
            this.lastSearchResults = [];
            this.refreshDatalist([]);
            return;
        }

        if (statusIcon) {
            statusIcon.className = 'status-icon loading';
        }

        try {
            const response = await fetch(`/Simper/FindEmployees?q=${encodeURIComponent(query)}`, {
                method: 'GET',
                headers: { 'Content-Type': 'application/json' }
            });

            if (!response.ok) {
                throw new Error('Gagal memuat data karyawan.');
            }

            const result = await response.json();
            const employees = result?.data ?? [];
            this.lastSearchResults = employees;
            this.refreshDatalist(employees);
            if (statusIcon) {
                statusIcon.className = 'status-icon';
            }

            if (employees.length === 1 && employees[0].nik?.toLowerCase() === query.toLowerCase()) {
                this.populateData(employees[0]);
                if (statusIcon) {
                    statusIcon.className = 'status-icon success';
                }
            }
        } catch (error) {
            console.error('Search error:', error);
            if (statusIcon) {
                statusIcon.className = 'status-icon error';
            }
        }
    },

    refreshDatalist: function (employees) {
        const datalist = $('#nikList');
        datalist.empty();
        employees.forEach(emp => {
            if (emp.nik) {
                datalist.append(`<option value="${emp.nik}">${emp.nama ?? ''}</option>`);
            }
        });
    },

    debounce: function (fn, wait = 400) {
        let timeout;
        return function (...args) {
            clearTimeout(timeout);
            timeout = setTimeout(() => fn.apply(simper, args), wait);
        };
    }
};

window.simper = simper;
document.dispatchEvent(new Event('simperReady'));
