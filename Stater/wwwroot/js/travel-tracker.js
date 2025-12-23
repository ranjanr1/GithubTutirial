// Travel Tracker JavaScript

// Load all travel entries
async function loadEntries() {
    try {
        const response = await fetch('/api/travel');
        const entries = await response.json();
        
        const tbody = document.getElementById('travelTableBody');
        if (entries.length === 0) {
            tbody.innerHTML = '<tr><td colspan="8" class="text-center">No entries found. Add your first travel entry!</td></tr>';
            return;
        }

        tbody.innerHTML = entries.map(entry => `
            <tr>
                <td>${entry.no || '-'}</td>
                <td>${entry.visaType}</td>
                <td>${formatDate(entry.entryDate)}</td>
                <td>${formatDate(entry.exitDate)}</td>
                <td><span class="badge bg-success">${entry.daysInsideUSA} days</span></td>
                <td>${entry.passportNumber || '-'}</td>
                <td>${entry.i94Number || '-'}</td>
                <td>
                    <button class="btn btn-sm btn-danger" onclick="deleteEntry(${entry.id})">
                        <i class="bi bi-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
        
    } catch (error) {
        console.error('Error loading entries:', error);
        document.getElementById('travelTableBody').innerHTML = 
            '<tr><td colspan="8" class="text-center text-danger">Error loading data</td></tr>';
    }
}

// Load summary statistics
async function loadSummary() {
    try {
        const response = await fetch('/api/travel/summary');
        const summary = await response.json();
        
        document.getElementById('totalTrips').textContent = summary.totalTrips;
        document.getElementById('totalDays').textContent = summary.totalDaysInUSA;
        document.getElementById('firstEntry').textContent = summary.firstEntryDate ? 
            formatDate(summary.firstEntryDate) : '-';
        document.getElementById('lastExit').textContent = summary.lastExitDate ? 
            formatDate(summary.lastExitDate) : '-';
        
    } catch (error) {
        console.error('Error loading summary:', error);
    }
}

// Add new travel entry
async function addEntry() {
    const entry = {
        visaType: document.getElementById('visaType').value,
        entryDate: document.getElementById('entryDate').value,
        exitDate: document.getElementById('exitDate').value,
        passportNumber: document.getElementById('passportNumber').value,
        i94Number: document.getElementById('i94Number').value,
        i797Number: document.getElementById('i797Number').value
    };

    try {
        const response = await fetch('/api/travel', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(entry)
        });

        if (response.ok) {
            // Close modal
            const modal = bootstrap.Modal.getInstance(document.getElementById('addEntryModal'));
            modal.hide();
            
            // Reset form
            document.getElementById('addEntryForm').reset();
            
            // Reload data
            await loadEntries();
            await loadSummary();
            
            showNotification('Entry added successfully!', 'success');
        } else {
            showNotification('Error adding entry', 'danger');
        }
    } catch (error) {
        console.error('Error adding entry:', error);
        showNotification('Error adding entry', 'danger');
    }
}

// Delete travel entry
async function deleteEntry(id) {
    if (!confirm('Are you sure you want to delete this entry?')) {
        return;
    }

    try {
        const response = await fetch(`/api/travel/${id}`, {
            method: 'DELETE'
        });

        if (response.ok) {
            await loadEntries();
            await loadSummary();
            showNotification('Entry deleted successfully!', 'success');
        } else {
            showNotification('Error deleting entry', 'danger');
        }
    } catch (error) {
        console.error('Error deleting entry:', error);
        showNotification('Error deleting entry', 'danger');
    }
}

// Import from Excel
async function importExcel() {
    const fileInput = document.getElementById('excelFile');
    const file = fileInput.files[0];
    
    if (!file) {
        showNotification('Please select a file', 'warning');
        return;
    }

    const formData = new FormData();
    formData.append('file', file);

    // Show progress
    document.getElementById('importProgress').classList.remove('d-none');
    document.getElementById('importBtn').disabled = true;

    try {
        const response = await fetch('/api/travel/import', {
            method: 'POST',
            body: formData
        });

        const result = await response.json();
        
        // Hide progress
        document.getElementById('importProgress').classList.add('d-none');
        document.getElementById('importBtn').disabled = false;

        // Show result
        const resultDiv = document.getElementById('importResult');
        resultDiv.classList.remove('d-none');
        resultDiv.className = result.success ? 'alert alert-success' : 'alert alert-danger';
        resultDiv.textContent = result.message;

        if (result.success) {
            // Reset file input
            fileInput.value = '';
            
            // Reload data
            setTimeout(async () => {
                await loadEntries();
                await loadSummary();
                
                // Close modal after 2 seconds
                setTimeout(() => {
                    const modal = bootstrap.Modal.getInstance(document.getElementById('importModal'));
                    modal.hide();
                    resultDiv.classList.add('d-none');
                }, 2000);
            }, 1000);
        }
    } catch (error) {
        console.error('Error importing file:', error);
        document.getElementById('importProgress').classList.add('d-none');
        document.getElementById('importBtn').disabled = false;
        showNotification('Error importing file', 'danger');
    }
}

// Helper function to format dates
function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', { 
        year: 'numeric', 
        month: 'short', 
        day: 'numeric' 
    });
}

// Show notification
function showNotification(message, type) {
    const notification = document.createElement('div');
    notification.className = `alert alert-${type} alert-dismissible fade show position-fixed top-0 start-50 translate-middle-x mt-3`;
    notification.style.zIndex = '9999';
    notification.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    
    document.body.appendChild(notification);
    
    setTimeout(() => {
        notification.remove();
    }, 3000);
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', function() {
    loadEntries();
    loadSummary();
});
