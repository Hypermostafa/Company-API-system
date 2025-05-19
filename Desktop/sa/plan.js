// Add event listener to the form
document.addEventListener('DOMContentLoaded', function() {
    const planForm = document.getElementById('plan-form');
    if (planForm) {
        planForm.addEventListener('submit', function(e) {
            e.preventDefault();
            savePlan();
        });
    }
});

function savePlan() {
    // Get form values
    const planName = document.getElementById('plan-name').value;
    const income = parseFloat(document.getElementById('income').value);
    const currency = document.getElementById('currency').value;
    
    // Get all category inputs
    const categoryInputs = document.querySelectorAll('.category-input');
    const categories = {};
    
    // Calculate total planned expenses
    let total = 0;
    
    // Process each category
    categoryInputs.forEach(input => {
        const category = input.getAttribute('data-category');
        const amount = parseFloat(input.value) || 0;
        categories[category] = amount;
        total += amount;
    });
    
    // Create plan object
    const plan = {
        name: planName,
        income: income,
        categories: categories,
        total: total,
        currencySymbol: getCurrencySymbol(currency),
        actualSpending: {} // Initialize with empty spending data
    };
    
    // Determine plan ID (firstPlan or next available)
    let planId = 'firstPlan';
    if (localStorage.getItem('firstPlan')) {
        // Find next available plan number
        for (let i = 2; i <= 10; i++) {
            const nextId = `plan${i}`;
            if (!localStorage.getItem(nextId)) {
                planId = nextId;
                break;
            }
        }
    }
    
    // Save plan to localStorage
    localStorage.setItem(planId, JSON.stringify(plan));
    
    // Set as active plan
    localStorage.setItem('activePlan', planId);
    
    // Redirect to dashboard
    window.location.href = 'dashboard.html';
}