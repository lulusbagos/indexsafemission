// ================== Password Show Hide Js Start ==========
function initializePasswordToggle(toggleSelector) {
    $(toggleSelector).on('click', function () {
        $(this).toggleClass('ri-eye-off-line');
        var input = $($(this).attr('data-toggle'));
        if (input.attr('type') === 'password') {
            input.attr('type', 'text');
        } else {
            input.attr('type', 'password');
        }
    });
}
// Call the function
initializePasswordToggle('.toggle-password');
// ========================= Password Show Hide Js End ===========================

document.getElementById("loginForm").addEventListener("submit", async function (event) {
    event.preventDefault();

    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;

    const response = await fetch("/Auth/Go", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({ email, password })
    }).catch(error => {
        console.error('Error:', error);
    });;

    if (response.ok) {
        const result = await response.json();
        console.log(result)
        if (result.status == 200) {
            // localStorage.setItem("auth_token", result.token);
            window.location.href = "/Employee";
            // window.location.href = "/Dashboard";
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Authentication is incorrect, please enter your correct account.",
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
        }        
    } else {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "Authentication is incorrect, please enter your correct account.",
            //footer: '<a href="#">Why do I have this issue?</a>'
        });
    }
});

$(() => {
    const isFirstLogin = localStorage.getItem("isFirstLogin");
    //console.log(isFirstLogin)
    if (isFirstLogin != 'false') {
        //alert(isFirstLogin)
        localStorage.setItem("isFirstLogin", true);
    }
});