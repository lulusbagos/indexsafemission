// Simper Debug Helper
console.log('[SIMPER DEBUG] Script loaded');

// Monitor AJAX requests
$(document).ajaxSend(function(event, jqxhr, settings) {
    console.log(`[AJAX SEND] ${settings.type} ${settings.url}`, settings.data);
});

$(document).ajaxSuccess(function(event, jqxhr, settings, data) {
    console.log(`[AJAX SUCCESS] ${settings.type} ${settings.url}`, data);
});

$(document).ajaxError(function(event, jqxhr, settings, thrownError) {
    console.error(`[AJAX ERROR] ${settings.type} ${settings.url}`, {
        status: jqxhr.status,
        statusText: jqxhr.statusText,
        responseText: jqxhr.responseText,
        error: thrownError
    });
});

// Test search functionality
window.testSearch = function(query) {
    console.log('[TEST SEARCH] Testing with query:', query);
    $.ajax({
        url: '/Simper/FindEmployees',
        method: 'GET',
        data: { q: query },
        dataType: 'json',
        success: function(result) {
            console.log('[TEST SEARCH] Success:', result);
        },
        error: function(xhr, status, error) {
            console.error('[TEST SEARCH] Error:', { xhr, status, error });
        }
    });
};

console.log('[SIMPER DEBUG] To test search, use: testSearch("your query")');
