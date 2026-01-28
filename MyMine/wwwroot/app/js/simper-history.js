(() => {
    const sessionElement = document.getElementById('simper-history-session');
    const tableBody = document.querySelector('#simper-history-table tbody');
    const timelinePanel = document.getElementById('timeline-steps');
    const remarkField = document.getElementById('timeline-remark');
    const summaryTotal = document.getElementById('summary-total');
    const summaryPending = document.getElementById('summary-pending');
    const summaryApproved = document.getElementById('summary-approved');
    const summaryRejected = document.getElementById('summary-rejected');

    if (!tableBody || !timelinePanel || !sessionElement) return;

    const sessionPayload = sessionElement.dataset.session
        ? JSON.parse(sessionElement.dataset.session)
        : null;

    const params = new URLSearchParams();
    if (sessionPayload) {
        params.set('session', encodeURIComponent(JSON.stringify(sessionPayload)));
        if (sessionPayload.activeCompanyId) {
            params.set('createdCompanyId', sessionPayload.activeCompanyId);
        }
        if (sessionPayload.activeDepartmentId) {
            params.set('createdDepartmentId', sessionPayload.activeDepartmentId);
        }
    }

    async function loadData() {
        const response = await fetch(`/api/Simper/pengajuan?${params.toString()}`);
        if (!response.ok) {
            return;
        }
        const payload = await response.json();
        renderSummary(payload.summary);
        populateTable(payload.data || []);
        if (payload.data && payload.data.length > 0) {
            selectRow(payload.data[0]);
        }
    }

    function renderSummary(summary) {
        summaryTotal.textContent = summary?.total ?? '0';
        summaryPending.textContent = summary?.pending ?? '0';
        summaryApproved.textContent = summary?.approved ?? '0';
        summaryRejected.textContent = summary?.rejected ?? '0';
    }

    function populateTable(data) {
        tableBody.innerHTML = '';
        data.forEach(item => {
            const tr = document.createElement('tr');
            tr.dataset.reqId = item.reqId ?? '';
            tr.innerHTML = `
                <td>${item.nomor ?? '-'}</td>
                <td>${item.jenisSimper ?? '-'}</td>
                <td>${item.tanggal ? new Date(item.tanggal).toLocaleDateString() : '-'}</td>
                <td>${item.departemen ?? '-'}</td>
                <td>${renderStatusBadge(item)}</td>
            `;
            tr.addEventListener('click', () => selectRow(item, tr));
            tableBody.appendChild(tr);
        });
    }

    function renderStatusBadge(item) {
        const status = (item.currentStatus ?? 'pending').toUpperCase();
        const colorStyle = {
            APPROVED: 'badge bg-success',
            REJECTED: 'badge bg-danger',
            PENDING: 'badge bg-warning text-dark'
        }[status] ?? 'badge bg-secondary';
        return `<span class="${colorStyle}">${status}</span>`;
    }

    function selectRow(data, rowElement) {
        document.querySelectorAll('#simper-history-table tr').forEach(r => r.classList.remove('table-active'));
        if (rowElement) {
            rowElement.classList.add('table-active');
        } else {
            const match = document.querySelector(`#simper-history-table tr[data-req-id='${data.reqId ?? ''}']`);
            if (match) match.classList.add('table-active');
        }
        renderTimeline(data.timeline || []);
        remarkField.textContent = data.lastActionNotes || data.notificationDescription || 'Tidak ada remark.';
    }

    function renderTimeline(items) {
        timelinePanel.innerHTML = '';
        if (!items.length) {
            timelinePanel.innerHTML = '<div class="text-muted small">Timeline masih kosong.</div>';
            return;
        }
        items.forEach(step => {
            const stepDiv = document.createElement('div');
            const status = (step.status ?? 'pending').toUpperCase();
            const color = status === 'REJECTED' ? 'text-danger' : status === 'APPROVED' ? 'text-success' : 'text-warning';
            stepDiv.innerHTML = `
                <div class="d-flex justify-content-between align-items-center mb-1">
                    <div>
                        <strong class="${color}">Level ${step.level ?? '-'}</strong>
                        <p class="mb-0 small">${step.workflowName ?? ''}</p>
                    </div>
                    <span class="small text-muted">${step.actionTime ? new Date(step.actionTime).toLocaleString() : '-'}</span>
                </div>
                <p class="mb-1 small">${step.notes ?? 'Tidak ada catatan.'}</p>
                <hr class="my-2" />
            `;
            timelinePanel.appendChild(stepDiv);
        });
    }

    loadData().catch(console.error);
})();
