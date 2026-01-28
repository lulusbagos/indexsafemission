let dashboard = {
    init: async () => {
        var sessionData = JSON.parse(document.getElementById('asidemenu').getAttribute("data-session"));
        console.log("sessionData:", app.profile.session)
        await dashboard.getCount();
        await dashboard.getsRequest();
        await dashboard.getsPrinted();
        await dashboard.getsRequestType();
        await dashboard.getsLatest();
    },
    getCount: async () => {
        let param = {
            CreatedCompanyId: app.profile.session.activeCompanyId,
            CreatedDepartmentId: app.profile.session.activeDepartmentId,
            RoleId: app.profile.session.activeRoleId,
        }
        const response = await fetch('/Dashboard/Permit/Count', {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(param),
        });

        // Mengecek jika response OK
        if (response.ok) {
            const result = await response.json();
            //console.log("result:", result);
            // $("#total_awaiting").html(result.data.totalWaiting);
            const el1 = document.getElementById("total_awaiting");
            helper.animateNumber(el1, result.data.totalWaiting);
            //$("#total_ready_to_print").html(result.data.totalReadyToPrint);
            const el2 = document.getElementById("total_ready_to_print");
            helper.animateNumber(el2, result.data.totalReadyToPrint);
            // $("#total_printed").html(result.data.totalPrinted);
            const el3 = document.getElementById("total_printed");
            helper.animateNumber(el3, result.data.totalPrinted);
            $("#total_draft").html(result.data.totalDraft);
            const el4 = document.getElementById("total_draft");
            helper.animateNumber(el4, result.data.totalDraft);
        }
    },
    getsRequest: async () => {
        const response = await fetch('/Dashboard/GetPermitSummaryRequest', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ Year: new Date().getFullYear() })
        });
        if (response.ok) {
            const result = await response.json();
            console.log(result);
            let { arr, jml } = { arr: [], jml: 0 };
            result.data.forEach((d) => {
                arr.push(d.jumlah)
                jml += d.jumlah;
            });
            const el = document.getElementById("total_request");
            helper.animateNumber(el, jml);
            dashboard.createChart(arr);
        }
    },
    createChart: (v) => {
        var options = {
            series: [{
                name: "This Year",
                data: v
            }],
            chart: {
                height: 264,
                type: 'line',
                toolbar: {
                    show: false
                },
                zoom: {
                    enabled: false
                },
                dropShadow: {
                    enabled: true,
                    top: 6,
                    left: 0,
                    blur: 4,
                    color: "#000",
                    opacity: 0.1,
                },
            },
            dataLabels: {
                enabled: false
            },
            stroke: {
                curve: 'smooth',
                colors: ['#487FFF'], // Specify the line color here
                width: 3
            },
            markers: {
                size: 0,
                strokeWidth: 3,
                hover: {
                    size: 8
                }
            },
            tooltip: {
                enabled: true,
                x: {
                    show: true,
                },
                y: {
                    show: false,
                },
                z: {
                    show: false,
                }
            },
            grid: {
                row: {
                    colors: ['transparent', 'transparent'], // takes an array which will be repeated on columns
                    opacity: 0.5
                },
                borderColor: '#D1D5DB',
                strokeDashArray: 3,
            },
            yaxis: {
                labels: {
                    formatter: function (value) {
                        // return "$" + value + "k";
                        return value;
                    },
                    style: {
                        fontSize: "14px"
                    }
                },
            },
            xaxis: {
                categories: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'],
                tooltip: {
                    enabled: false
                },
                labels: {
                    formatter: function (value) {
                        return value;
                    },
                    style: {
                        fontSize: "14px"
                    }
                },
                axisBorder: {
                    show: false
                },
                crosshairs: {
                    show: true,
                    width: 20,
                    stroke: {
                        width: 0
                    },
                    fill: {
                        type: 'solid',
                        color: '#487FFF40',
                        // gradient: {
                        //   colorFrom: '#D8E3F0',
                        //   // colorTo: '#BED1E6',
                        //   stops: [0, 100],
                        //   opacityFrom: 0.4,
                        //   opacityTo: 0.5,
                        // },
                    }
                }
            }
        };

        var chart = new ApexCharts(document.querySelector("#chart"), options);
        chart.render();
    },
    getsPrinted: async () => {
        const response = await fetch('/Dashboard/GetPermitSummaryPrinted', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ Year: new Date().getFullYear() })
        });
        if (response.ok) {
            const result = await response.json();
            console.log(result);
            let { arr, jml } = { arr: [], jml: 0 };
            let month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
            result.data.forEach((d, i) => {
                arr.push({
                    x: month[0],
                    y: d.jumlah
                })
                jml += d.jumlah;
            });
            const el = document.getElementById("total_printed_yearly");
            helper.animateNumber(el, jml);
            dashboard.createBarChart(arr, month);
        }
    },
    createBarChart: (data, axis) => {
        var options = {
            series: [{
                name: "Sales",
                data: data
                /*data: [{
                    x: 'Sun',
                    y: 15,
                }, {
                    x: 'Mon',
                    y: 12,
                }, {
                    x: 'Tue',
                    y: 18,
                }, {
                    x: 'Wed',
                    y: 20,
                }, {
                    x: 'Thu',
                    y: 13,
                }, {
                    x: 'Fri',
                    y: 16,
                }, {
                    x: 'Sat',
                    y: 6,
                }]*/
            }],
            chart: {
                type: 'bar',
                height: 235,
                toolbar: {
                    show: false
                },
            },
            plotOptions: {
                bar: {
                    borderRadius: 6,
                    horizontal: false,
                    columnWidth: 24,
                    columnWidth: '52%',
                    endingShape: 'rounded',
                }
            },
            dataLabels: {
                enabled: false
            },
            fill: {
                type: 'gradient',
                // colors: ['#dae5ff'], // Set the starting color (top color) here
                colors: ['#36b15b'], // Set the starting color (top color) here
                gradient: {
                    shade: 'light', // Gradient shading type
                    type: 'vertical',  // Gradient direction (vertical)
                    shadeIntensity: 0.5, // Intensity of the gradient shading
                    gradientToColors: ['#6cf695'], // Bottom gradient color (with transparency)
                    inverseColors: false, // Do not invert colors
                    opacityFrom: 1, // Starting opacity
                    opacityTo: 1,  // Ending opacity
                    stops: [0, 100],
                },
            },
            grid: {
                show: false,
                borderColor: '#D1D5DB',
                strokeDashArray: 4, // Use a number for dashed style
                position: 'back',
                padding: {
                    top: -10,
                    right: -10,
                    bottom: -10,
                    left: -10
                }
            },
            xaxis: {
                type: 'category',
                categories: axis
                // categories: ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat']
            },
            yaxis: {
                show: true,
            },
        };

        var chart = new ApexCharts(document.querySelector("#barChart"), options);
        chart.render();
    },
    getsRequestType: async () => {
        const response = await fetch('/Dashboard/GetPermitSummaryType', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ Year: new Date().getFullYear() })
        });
        if (response.ok) {
            const result = await response.json();
            console.log(result);
            let { p, t, v } = { p: 0, t: 0, v: 0 };
            let arrP = [], arrT = [], arrV = [];
            result.data.permanent.forEach((d) => {
                arrP.push(d.jumlah);
                p += d.jumlah;
            });
            result.data.temporary.forEach((d) => {
                arrT.push(d.jumlah);
                t += d.jumlah;
            });
            result.data.visitor.forEach((d) => {
                arrV.push(d.jumlah);
                v += d.jumlah;
            });

            const el1 = document.getElementById("total_permanent");
            helper.animateNumber(el1, p);
            const el2 = document.getElementById("total_temporary");
            helper.animateNumber(el2, t);
            const el3 = document.getElementById("total_visitor");
            helper.animateNumber(el3, v);

            dashboard.cerateDonutChart(p, t, v);

            let series = [
                {
                    name: "Permanent",
                    data: arrP
                }, {
                    name: "Temporary",
                    data: arrT
                }, {
                    name: "Visitor",
                    data: arrV
                }
            ];
            const el4 = document.getElementById("total_permanent_yearly");
            helper.animateNumber(el4, p);
            const el5 = document.getElementById("total_temporary_yearly");
            helper.animateNumber(el5, t);
            const el6 = document.getElementById("total_visitor_yearly");
            helper.animateNumber(el6, v);

            dashboard.createBarChartType(series);
            //await dashboard.xxx(series);
        }
    },
    cerateDonutChart: (p,t,v) => {
        var options = {
            series: [p, t, v],
            colors: ['#487FFF', '#e955d9', '#FF9F29'],
            labels: ['Pemanent', 'Temporary', 'Visitor'],
            legend: {
                show: false
            },
            chart: {
                type: 'donut',
                height: 270,
                sparkline: {
                    enabled: true // Remove whitespace
                },
                margin: {
                    top: 0,
                    right: 0,
                    bottom: 0,
                    left: 0
                },
                padding: {
                    top: 0,
                    right: 0,
                    bottom: 0,
                    left: 0
                }
            },
            stroke: {
                width: 0,
            },
            dataLabels: {
                enabled: false
            },
            responsive: [{
                breakpoint: 480,
                options: {
                    chart: {
                        width: 200
                    },
                    legend: {
                        position: 'bottom'
                    }
                }
            }],
        };

        var chart = new ApexCharts(document.querySelector("#userOverviewDonutChart"), options);
        chart.render();
    },
    createBarChartType: (series) => {
        var options = {
            /*series: [{
                name: 'Net Profit',
                data: [20000, 16000, 14000, 25000, 45000, 18000, 28000, 11000, 26000, 48000, 18000, 22000]
            }, {
                name: 'Revenue',
                data: [15000, 18000, 19000, 20000, 35000, 20000, 18000, 13000, 18000, 38000, 14000, 16000]
            }],*/
            series: series,
            colors: ['#487FFF', '#e955d9', '#FF9F29'],
            labels: ['Active', 'New', 'Total'],
            legend: {
                show: false
            },
            chart: {
                type: 'bar',
                height: 250,
                toolbar: {
                    show: false
                },
            },
            grid: {
                show: true,
                borderColor: '#D1D5DB',
                strokeDashArray: 4, // Use a number for dashed style
                position: 'back',
            },
            plotOptions: {
                bar: {
                    borderRadius: 4,
                    columnWidth: 10,
                },
            },
            dataLabels: {
                enabled: false
            },
            stroke: {
                show: true,
                width: 2,
                colors: ['transparent']
            },
            xaxis: {
                categories: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'],
            },
            yaxis: {
                categories: ['0', '5000', '10,000', '20,000', '30,000', '50,000', '60,000', '60,000', '70,000', '80,000', '90,000', '100,000'],
            },
            fill: {
                opacity: 1,
                width: 18,
            },
        };

        var chart = new ApexCharts(document.querySelector("#paymentStatusChart"), options);
        chart.render();
    },
    getsLatest: async () => {
        let param = {
            CreatedCompanyId: app.profile.session.activeCompanyId,
            CreatedDepartmentId: app.profile.session.activeDepartmentId,
            RoleId: app.profile.session.activeRoleId,
            Limit: 10,
            Year: new Date().getFullYear(),
        }
        const response = await fetch('/Dashboard/Permit/Latest', {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(param),
        });

        // Mengecek jika response OK
        if (response.ok) {
            const result = await response.json();
            console.log(result);
            await dashboard.createTableRequest(result.data.request);
            await dashboard.createTableReadyToPrint(result.data.readyToPrint);
        }
    },
    createTableRequest: async (data) => {
        /*if ($.fn.dataTable.isDataTable('#datatable_request')) {
            $('#datatable_request').DataTable().destroy();
        }*/

        const table = new DataTable('#datatable_request', {
            //scrollX: true,
            paging: false,
            scrollY: 460,
            deferRender: true,
            scroller: true,
            searching: false, // ⬅️ ini menonaktifkan kolom search
            info: true,
            "sort": false,
            "data": data,
            //"processing": true,  // Menampilkan indikator loading
            //"serverSide": true,  // Enable server-side processing
            "columns": [
                {
                    "data": "nama",
                    "render": function (data, type, row, meta) {
                        return `<div class="fw-bold">${data}</div>${row.nik}`;
                    }
                },
                {
                    "data": "tanggal",
                    render: function (data, type, row, meta) {
                        console.log("===>>>", data)
                        return `<div class="fw-bold">${helper.capitalizeWord(row.pengajuan.replaceAll("_", " "))}</div>
                        <div class="fw-bold mb-4 text-success-600">${row.nomor}</div>
                        <div>${helper.format_yyyy_mm_dd(data)}</div>
                        `;
                    }
                },
                {
                    "data": "perusahaan",
                    render: function (data, type, row, meta) {
                        return `<span class="fw-bold">${data ? data.toUpperCase() : "-"}</span><br />
                        <span class="fst-italic">${row.departemen ? helper.capitalizeWord(row.departemen) : "-"}</span>`;
                    }
                },
                {
                    data: "status",
                    render: function (data, type, row, meta) {
                        // console.log(data)
                        let el = statusColor.find(x => x.name == data);

                        return `<div class="${el ? el.class : ""}">
                                <div class="d-flex gap-10">
                                    <div>
                                        <div class="${el ? el.color : ""} mb-8">${data ? helper.capitalizeWord(data.replaceAll("_", " ")) : "-"} by</div>
                                        <div class="${el ? el.color : ""}">${row.roleName ? helper.capitalizeWord(row.roleName).replaceAll("Superintendent", "Supt") : "&nbsp;"}</div>
                                    </div>
                                </div>
                            </div>`;
                    }
                },
            ],
            columnDefs: [
                { className: 'text-center align-middle', targets: -1 }
            ]
        });
    },
    createTableReadyToPrint: async (data) => {
        /*if ($.fn.dataTable.isDataTable('#datatable_ready_to_print')) {
            $('#datatable_ready_to_print').DataTable().destroy();
        }*/

        const tableR = new DataTable('#datatable_ready_to_print', {
            //scrollX: true,
            paging: false,
            scrollY: 460,
            deferRender: true,
            scroller: true,
            searching: false, // ⬅️ ini menonaktifkan kolom search
            info: true,
            "sort": false,
            "data": data,
            //"processing": true,  // Menampilkan indikator loading
            //"serverSide": true,  // Enable server-side processing
            "columns": [
                {
                    "data": "nama",
                    "render": function (data, type, row, meta) {
                        return `<div class="fw-bold">${data}</div>${row.nik}`;
                    }
                },
                {
                    "data": "reqTime",
                    render: function (data, type, row, meta) {
                        return `<div class="fw-bold">${helper.capitalizeWord(row.pengajuan.replaceAll("_", " "))}</div>
                        <div class="fw-bold mb-4 text-success-600">${row.nomor}</div>
                        <div>${helper.format_yyyy_mm_dd(data)}</div>
                        `;
                    }
                },
                {
                    "data": "perusahaan",
                    render: function (data, type, row, meta) {
                        return `<span class="fw-bold">${data ? data.toUpperCase() : "-"}</span><br />
                        <span class="fst-italic">${row.departemen ? helper.capitalizeWord(row.departemen) : "-"}</span>`;
                    }
                },
                {
                    data: "status",
                    render: function (data, type, row, meta) {
                        // console.log(data)
                        let el = statusColor.find(x => x.name == data);

                        return `<div class="${el ? el.class : ""}">
                                <div class="d-flex gap-10">
                                    <div>
                                        <div class="${el ? el.color : ""} mb-8">${data ? helper.capitalizeWord(data.replaceAll("_", " ")) : "-"} by</div>
                                        <div class="${el ? el.color : ""}">${row.roleName ? helper.capitalizeWord(row.roleName).replaceAll("Superintendent", "Supt") : "&nbsp;"}</div>
                                    </div>
                                </div>
                            </div>`;
                    }
                },
            ],
            columnDefs: [
                { className: 'text-center align-middle', targets: -1 }
            ]
        });
    }

}

$(async () => {
    await dashboard.init();
});
