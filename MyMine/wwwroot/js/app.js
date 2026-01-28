(function ($) {
  'use strict';

  // sidebar submenu collapsible js
  $(".sidebar-menu .dropdown").on("click", function(){
    var item = $(this);
    item.siblings(".dropdown").children(".sidebar-submenu").slideUp();

    item.siblings(".dropdown").removeClass("dropdown-open");

    item.siblings(".dropdown").removeClass("open");

    item.children(".sidebar-submenu").slideToggle();

    item.toggleClass("dropdown-open");
  });

  $(".sidebar-toggle").on("click", function(){
    $(this).toggleClass("active");
    $(".sidebar").toggleClass("active");
    $(".dashboard-main").toggleClass("active");
  });

  $(".sidebar-mobile-toggle").on("click", function(){
    $(".sidebar").addClass("sidebar-open");
    $("body").addClass("overlay-active");
  });

  $(".sidebar-close-btn").on("click", function(){
    $(".sidebar").removeClass("sidebar-open");
    $("body").removeClass("overlay-active");
  });

  //to keep the current page active
  $(function () {
    for (
      var nk = window.location,
        o = $("ul#sidebar-menu a")
          .filter(function () {
            return this.href == nk;
          })
          .addClass("active-page") // anchor
          .parent()
          .addClass("active-page");
      ;

    ) {
      // li
      if (!o.is("li")) break;
      o = o.parent().addClass("show").parent().addClass("open");
    }
  });

/**
* Utility function to calculate the current theme setting based on localStorage.
*/
function calculateSettingAsThemeString({ localStorageTheme }) {
  if (localStorageTheme !== null) {
    return localStorageTheme;
  }
  return "light"; // default to light theme if nothing is stored
}

/**
* Utility function to update the button text and aria-label.
*/
function updateButton({ buttonEl, isDark }) {
  const newCta = isDark ? "dark" : "light";
  buttonEl.setAttribute("aria-label", newCta);
  buttonEl.innerText = newCta;
}

/**
* Utility function to update the theme setting on the html tag.
*/
function updateThemeOnHtmlEl({ theme }) {
  document.querySelector("html").setAttribute("data-theme", theme);
}

/**
* 1. Grab what we need from the DOM and system settings on page load.
*/
const button = document.querySelector("[data-theme-toggle]");
const localStorageTheme = localStorage.getItem("theme");

/**
* 2. Work out the current site settings.
*/
let currentThemeSetting = calculateSettingAsThemeString({ localStorageTheme });

/**
* 3. If the button exists, update the theme setting and button text according to current settings.
*/
if (button) {
  updateButton({ buttonEl: button, isDark: currentThemeSetting === "dark" });
  updateThemeOnHtmlEl({ theme: currentThemeSetting });

  /**
  * 4. Add an event listener to toggle the theme.
  */
  button.addEventListener("click", (event) => {
    const newTheme = currentThemeSetting === "dark" ? "light" : "dark";

    localStorage.setItem("theme", newTheme);
    updateButton({ buttonEl: button, isDark: newTheme === "dark" });
    updateThemeOnHtmlEl({ theme: newTheme });

    currentThemeSetting = newTheme;
  });
} else {
  // If no button is found, just apply the current theme to the page
  updateThemeOnHtmlEl({ theme: currentThemeSetting });
}


// =========================== Table Header Checkbox checked all js Start ================================
$('#selectAll').on('change', function () {
  $('.form-check .form-check-input').prop('checked', $(this).prop('checked')); 
}); 

  // Remove Table Tr when click on remove btn start
  $('.remove-btn').on('click', function () {
    $(this).closest('tr').remove(); 

    // Check if the table has no rows left
    if ($('.table tbody tr').length === 0) {
      $('.table').addClass('bg-danger');

      // Show notification
      $('.no-items-found').show();
    }
  });
    // Remove Table Tr when click on remove btn end
})(jQuery);

$(document).ready(function () {
    initApp();
});

async function initApp() {
    let endpoint = window.location.pathname;
    //console.log("endpoint:", endpoint);
    if (endpoint.trim() !== "/Auth/Login") {
        // await fetchNotification();
        //await fetchRequestApproval();
        await getRequestApproval();
    }
}

async function fetchNotification() {
    $("#count_notification").text(0);
    const response = await fetch("/Notification/Gets/Take/5", {
        method: "GET",
        headers: {
            "Content-Type": "application/json"
        },
    });
    if (response.ok) {
        const res = await response.json();
        if (res.status == 200) {
            // console.log("res notif:", res);
            $("#count_notification").text(res.total)
            let listNotification = "";
            res.data.forEach((d, i) => {
                /*listNotification = `
                    <a href="javascript:void(0)" class="px-24 py-12 d-flex align-items-start gap-3 mb-2 justify-content-between bg-neutral-50">
                        <div class="text-black hover-bg-transparent hover-text-primary d-flex align-items-center gap-3">
                            <span class="w-44-px h-44-px bg-success-subtle text-success-main rounded-circle d-flex justify-content-center align-items-center flex-shrink-0">
                                <img src="/images/notification/avatar.png" alt="">
                            </span>
                            <div>
                                <h6 class="text-md fw-semibold mb-4">${d.createdName}</h6>
                                <p class="mb-0 text-sm text-secondary-light text-w-200-px">${d.title}</p>
                            </div>
                        </div>
                        <span class="text-sm text-secondary-light flex-shrink-0">${helper.timeAgo(d.createdAt)}</span>
                    </a>
                    `;*/
                let bg = (d.isRead) ? "bg-neutral-0" : "bg-neutral-200";
                let url = "";
                if (d.module == 'PERMIT') {
                    url = `/RequestApproval/Detail/${d.reqAppovalId}`
                } else if (d.module == 'COMMISSIONING') {
                    url = `/RequestApproval/DetailCommissioning/${d.reqAppovalId}`
                }
                listNotification = `
                    <a href="${url}" class="px-24 py-12 d-flex align-items-start gap-3 mb-2 justify-content-between ${bg}">
                        <div class="text-black hover-bg-transparent hover-text-primary d-flex align-items-center gap-3">
                            <span class="w-44-px h-44-px bg-success-subtle text-success-main rounded-circle d-flex justify-content-center align-items-center flex-shrink-0">
                                <img src="/images/notification/avatar.png" alt="">
                            </span>
                            <div>
                                <div class="d-flex align-items-start justify-content-between">
                                    <h6 class="text-md fw-semibold mb-4">${d.createdName}</h6>
                                    <span class="text-sm text-secondary-light flex-shrink-0">${helper.timeAgo(d.createdAt)}</span>
                                </div>
                                <p class="mb-0 text-sm text-secondary-light text-w-300-px">${d.title}</p>
                            </div>
                        </div>
                    </a>
                    `;
                $('#list_notification').append(listNotification);
            });
        }
    }
}

async function fetchRequestApproval() {
    $("#count_notification").text(0);
    const params = {
        PageNumber: 1,
        PageSize: 5,
        Search: "",
        RoleId: 14,
        EmployeeId: "",
        Status: true
    };

    // konversi object jadi query string
    const query = new URLSearchParams(params).toString();
    const response = await fetch(`/RequestApproval/Gets/Page?${query}`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json"
        },
    });
    if (response.ok) {
        const res = await response.json();
        if (res.status == 200) {
            let listNotification = "";
            res.data.forEach((d, i) => {
                console.log(d)
                /*listNotification = `
                    <a href="${url}" class="px-24 py-12 d-flex align-items-start gap-3 mb-2 justify-content-between">
                        <div class="text-black hover-bg-transparent hover-text-primary d-flex align-items-center gap-3">
                            <span class="w-44-px h-44-px bg-success-subtle text-success-main rounded-circle d-flex justify-content-center align-items-center flex-shrink-0">
                                <img src="/images/notification/avatar.png" alt="">
                            </span>
                            <div>
                                <div class="d-flex align-items-start justify-content-between">
                                    <h6 class="text-md fw-semibold mb-4">${d.module}</h6>
                                    <span class="text-sm text-secondary-light flex-shrink-0">${helper.timeAgo(d.reqTime)}</span>
                                </div>
                                <p class="mb-0 text-sm text-secondary-light text-w-300-px">${d.module}</p>
                            </div>
                        </div>
                    </a>
                    `;*/
                listNotification = `<div>${d.module}</div>`;
                $('#list_notification').append(listNotification);
            });
        }
    }
}

async function getRequestApproval() {
    const url = "/RequestApproval/Gets/Page";
    // const url = "/RequestApproval/Gets/ByRole";
    const response = await fetch(url, {
        method: "GET",
        headers: {
            "Content-Type": "application/json"
        },
    });
    if (response.ok) {
        const res = await response.json();
        // console.log("request:", res);
        if (res.isError == false) {
            if (res.recordsTotal > 0) {
                $("#badge_ra").removeClass("d-none");
                $("#badge_ra").html(res.recordsTotal);
                $("#count_notification").text(res.recordsTotal)
            }
            let listNotification = "";
            let max = 4;
            let shouldSkip = false;
            res.data.forEach((d, i) => {
                // console.log(d);
                /*if (shouldSkip) {
                    return;
                }*/
                let url = "";
                if (d.module == 'PERMIT') {
                    url = `/RequestApproval/Detail/${d.requestApprovalId}`
                } else if (d.module == 'COMMISSIONING') {
                    url = `/RequestApproval/DetailCommissioning/${d.requestApprovalId}`
                }
                listNotification = `
                        <a href="${url}" class="px-24 py-12 d-flex align-items-start gap-3 mb-2 justify-content-between">
                            <div class="text-black hover-bg-transparent hover-text-primary d-flex align-items-center gap-3">
                                <span class="w-44-px h-44-px bg-success-subtle text-success-main rounded-circle d-flex justify-content-center align-items-center flex-shrink-0">
                                    <img src="/images/notification/avatar.png" alt="">
                                </span>
                                <div>
                                    <div class="d-flex align-items-start justify-content-between gap-6">
                                        <h6 class="text-md fw-semibold mb-4">${d.module}</h6>
                                        <span class="text-sm text-secondary-light flex-shrink-0 ml-10">${d.nama}</span>
                                    </div>
                                    <div class="fw-bold">${d.perusahaan}</div>
                                    <p class="mb-0 text-sm text-secondary-light text-w-300-px">${helper.timeAgo(d.reqTime)}</p>
                                </div>
                            </div>
                        </a>
                        `;
                $('#list_notification').append(listNotification);
                /*if (i == max) {
                    shouldSkip = true;
                    return;
                }*/
            });
        }
    }
}