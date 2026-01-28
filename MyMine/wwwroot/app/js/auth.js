// =======================================================
// === 1. Password Show/Hide Initialization (jQuery) ===
// =======================================================

// Fungsi untuk menginisialisasi toggle password (membutuhkan jQuery)
function initializePasswordToggle(toggleSelector) {
    // Memastikan jQuery ($) tersedia sebelum dijalankan
    if (typeof $ === 'undefined') {
        console.error('jQuery is not loaded. Password toggle will not work.');
        return;
    }
    
    $(toggleSelector).on('click', function () {
        // Asumsi menggunakan Rime Icons (ri-eye)
        $(this).toggleClass('ri-eye ri-eye-off-line'); 
        
        var input = $($(this).attr('data-toggle'));
        if (input.attr('type') === 'password') {
            input.attr('type', 'text');
        } else {
            input.attr('type', 'password');
        }
    });
}
// Panggilan Fungsi
initializePasswordToggle('.toggle-password');


// =======================================================
// === 2. Secure Authentication Logic (Vanilla JS) ===
// =======================================================

document.addEventListener("DOMContentLoaded", function () {
    const loginForm = document.getElementById("loginForm");
    const loginCard = document.getElementById("login-card");
    const loadingState = document.getElementById("loading-state");
    const emailInput = document.getElementById("email");
    const passwordInput = document.getElementById("password");
    
    // Fungsi untuk menampilkan status loading
    function showLoading() {
        loginCard.classList.add('fade-out');
        setTimeout(() => {
            loginCard.classList.add('hidden');
            loadingState.classList.remove('hidden');
        }, 500); // Sesuaikan dengan durasi animasi fade-out di CSS
    }

    // Fungsi untuk menyembunyikan status loading dan menampilkan form
    function hideLoading() {
        loadingState.classList.add('hidden');
        loginCard.classList.remove('hidden');
        loginCard.classList.remove('fade-out');
    }

    // Event Listener untuk Form Submission
    loginForm.addEventListener("submit", async function (event) {
        event.preventDefault();

        const employeeId = emailInput.value;
        const password = passwordInput.value;
        
        // 1. Tampilkan Loading State
        showLoading();

        try {
            // 2. Lakukan Panggilan API
            const response = await fetch("/Auth/Go", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({ email: employeeId, password: password })
            });

            // 3. Cek Status HTTP (misalnya 200-299)
            if (response.ok) {
                const result = await response.json();
                
                // 4. Cek Status Logika Aplikasi (result.status == 200)
                if (result.status === 200) {
                    console.log("Authentication Success: Access Granted.");
                    // Redirect ke halaman yang dituju
                    window.location.href = "/Employee"; 
                    
                } else {
                    // Penanganan kegagalan autentikasi (Username/Password salah)
                    hideLoading();
                    Swal.fire({
                        icon: "error",
                        title: "Login Failed",
                        text: "Access Denied. Please verify your Employee ID and Secure Password.",
                    });
                }
            } else {
                // Penanganan Error Server (5xx) atau Bad Request (4xx)
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "System Error",
                    text: `Connection failed or server returned status ${response.status}. Please try again later.`,
                });
            }
        } catch (error) {
            // Penanganan Error Koneksi Jaringan
            hideLoading();
            console.error('Network Error during login:', error);
            Swal.fire({
                icon: "error",
                title: "Connection Lost",
                text: "Unable to reach the authentication server. Please check your network connection.",
            });
        }
    });

    // =======================================================
    // === 3. Initial Setup Logic (Vanilla JS equivalent of $(() => {})) ===
    // =======================================================

    const isFirstLoginKey = "isFirstLogin";
    const isFirstLogin = localStorage.getItem(isFirstLoginKey);

    // Jika isFirstLogin belum pernah di-set atau bernilai selain 'false', set ke 'true'
    if (isFirstLogin !== 'false' && isFirstLogin === null) {
        console.log("First time initialization detected.");
        localStorage.setItem(isFirstLoginKey, 'true');
    }
    
    // Catatan: Jika Anda ingin menggunakan 'isFirstLogin' di tempat lain, 
    // pastikan Anda menghandle logika kapan ia diubah menjadi 'false'.
});