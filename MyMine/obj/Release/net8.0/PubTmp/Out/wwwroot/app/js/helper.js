const helper = {
    generateGuid: function () {
        return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
            var r = Math.random() * 16 | 0,
                v = c === 'x' ? r : (r & 0x3 | 0x8);
            return v.toString(16);
        });
    },
    format_yyyy_mm_dd: function (val) {
        if (!val) return "-"; // kalau null/undefined/kosong

        var date = new Date(val);
        if (isNaN(date.getTime())) return "-"; // invalid date
        var date = new Date(val);
        // Get year, month, and day part from the date
        var year = date.toLocaleString("default", { year: "numeric" });
        var month = date.toLocaleString("default", { month: "2-digit" });
        var day = date.toLocaleString("default", { day: "2-digit" });

        // Generate yyyy-mm-dd date string
        var formattedDate = [year, month, day].join('-');
        return formattedDate;
    },
    format_yyyy_mm_dd_date: function (date) {
        if (!(date instanceof Date) || isNaN(date)) return "-";
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0'); // Menambahkan leading zero jika bulan kurang dari 10
        const day = String(date.getDate()).padStart(2, '0'); // Menambahkan leading zero jika hari kurang dari 10

        return `${year}-${month}-${day}`;
},
    format_date_full: (date) => {
        if (!(date instanceof Date) || isNaN(date)) return "-";
        // Days of the week and months for formatting
        const daysOfWeek = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];
        const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

        // Get the components of the date
        const day = String(date.getDate()).padStart(2, '0');  // Adds leading zero if needed
        const month = months[date.getMonth()];  // Get month abbreviation
        const year = date.getFullYear();

        const hours = String(date.getHours()).padStart(2, '0');  // Hours (00-23)
        const minutes = String(date.getMinutes()).padStart(2, '0');  // Minutes (00-59)
        const seconds = String(date.getSeconds()).padStart(2, '0');  // Seconds (00-59)

        // Format the date string
        const formattedDate = `${day} ${month} ${year}, ${hours}:${minutes}:${seconds}`;

        return formattedDate;
    },
    format_date_fullmonth_witout_time: (date) => {
        if (!(date instanceof Date) || isNaN(date)) return "-";
        // Days of the week and months for formatting
        const daysOfWeek = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];
        const months = ["Januari", "Februari", "Marer", "April", "Mei", "Juni", "Juli", "Agustus", "September", "Oktober", "November", "Desember"];

        // Get the components of the date
        const day = String(date.getDate()).padStart(2, '0');  // Adds leading zero if needed
        const month = months[date.getMonth()];  // Get month abbreviation
        const year = date.getFullYear();

        const hours = String(date.getHours()).padStart(2, '0');  // Hours (00-23)
        const minutes = String(date.getMinutes()).padStart(2, '0');  // Minutes (00-59)
        const seconds = String(date.getSeconds()).padStart(2, '0');  // Seconds (00-59)

        // Format the date string
        const formattedDate = `${day} ${month} ${year}`;

        return formattedDate;
    },
    capitalizeWord: function (val) {
        let words = val.toLowerCase().split(" ");

        for (let i = 0; i < words.length; i++) {
            // hanya capitalize kalau ada huruf pertama
            if (words[i].length > 0 && /[a-zA-Z]/.test(words[i][0])) {
                words[i] = words[i][0].toUpperCase() + words[i].substr(1);
            }
        }

        return words.join(" ");
    },
    setRadiosChecked: function (name, value) {
        $("input[name='"+name+"']").each(function () {
            $(this).prop('checked', $(this).val() === value);
        });
    },
    setCheckboxesChecked: function (name, values) {
        //console.log("set check name:", name);
        $('input[name="' + name + '"]').prop('checked', false);
        values.forEach(function (value) {
            // Menggunakan jQuery untuk memilih checkbox dengan value yang sesuai
            $('input[name="'+name+'"][value="' + value + '"]').prop('checked', true);
        });

        values.forEach(function (value) {
            //const checkbox = document.querySelector('input[name="' + name + '"][value="' + value + '"]');
            const checkbox = document.querySelector('input[name="checkAccess"][value="' + value + '"]');
            if (checkbox) {
                checkbox.checked = true;  // Tandai sebagai checked
            } else {
                checkbox.checked = false;  // Tandai sebagai unchecked
            }
        });
    },
    getParameterFromPath: function () {
        // Ambil URL saat ini
        const path = window.location.pathname; // Misalnya "/permit/12"
        const segments = path.split('/'); // Pisahkan berdasarkan '/'
        const id = segments[segments.length - 1]; // Ambil elemen terakhir (ID)

        return id;
    },
    dateAddYear: (date, n) => {
        date.setFullYear(date.getFullYear() + n);
        return date;
    },
    dateAddDay: (date, n) => {
        date.setDate(date.getDate() + n);
        return date;
    },
    dateAddMonth: (date, n) => {
        date.setMonth(date.getMonth() + n);
        return date;
    },
    timeAgo: (createdAt) => {
        const now = new Date();
        const createdDate = new Date(createdAt);

        // Menghitung selisih waktu dalam milidetik
        const timeDiff = now - createdDate;

        // Menghitung dalam berbagai satuan waktu
        const seconds = Math.floor(timeDiff / 1000);
        const minutes = Math.floor(seconds / 60);
        const hours = Math.floor(minutes / 60);
        const days = Math.floor(hours / 24);

        // Menentukan format output
        if (days > 0) {
            return `${days} hari lalu`;
        } else if (hours > 0) {
            return `${hours} jam lalu`;
        } else if (minutes > 0) {
            return `${minutes} menit lalu`;
        } else {
            return `${seconds} detik lalu`;
        }
    },
    lastDayOfMonth: (y, m) => {
        // Create a new Date object representing the last day of the specified month
        // By passing m + 1 as the month parameter and 0 as the day parameter, it represents the last day of the specified month
        return new Date(y, m + 1, 0);
    },
    getCheckedValues: (className ='row-check') => {
        return $(`.${className}:checked`).map(function () {
            return this.value;
        }).get();
    },
    replaceChar: (str) => {
        let strs = str.split("\\");

        // Ganti semua kecuali index ke-3 (karena "202507" tidak ingin diganti)
        for (let i = 0; i < strs.length; i++) {
            if (i !== 3) {
                strs[i] = strs[i] + "~";  // tambahkan ~ setelah elemen
            }
        }

        // Gabungkan ulang
        return strs.join("\\").replace(/~\\/g, "~").replace(/\\/g, '~').substring(0, str.length);  // rapikan duplikat \
    },
    formatNama: (nama, maxLength = 33, maxWords = 4) => {
        if (!nama) return "";

        let words = nama.trim().split(/\s+/);

        // Kalau jumlah kata lebih dari maxWords, ambil sampai maxWords
        if (words.length > maxWords) {
            return words.slice(0, maxWords).join(" ");
        }

        // Kalau panjang nama melebihi maxLength, potong di spasi terakhir
        if (nama.length > maxLength) {
            let potongan = nama.substring(0, maxLength);
            let lastSpace = potongan.lastIndexOf(" ");
            if (lastSpace > -1) {
                potongan = potongan.substring(0, lastSpace);
            }
            return potongan;
        }

        return nama;
    },
    animateNumber: (element, targetValue, duration = 3000) => {
        const startValue = 0;
        const startTime = performance.now();

        function update(currentTime) {
            const elapsed = currentTime - startTime;
            const progress = Math.min(elapsed / duration, 1); // max 1
            const currentValue = Math.floor(progress * targetValue);
            //console.log("==>>", element, currentValue);
            element.textContent = currentValue.toLocaleString(); // tambahkan pemisah ribuan
            if (progress < 1) {
                requestAnimationFrame(update);
            }
        }

        requestAnimationFrame(update);
    }
}