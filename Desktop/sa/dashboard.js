// Theme toggle functionality
const themeToggle = document.querySelector('.theme-toggle');
const themeIcon = themeToggle.querySelector('i');

function updateThemeIcon(isDark) {
    themeIcon.className = isDark ? 'fas fa-sun' : 'fas fa-moon';
}

const isDarkMode = document.body.classList.contains('darkmode');
updateThemeIcon(isDarkMode);

themeToggle.addEventListener('click', () => {
    document.body.classList.toggle('darkmode');
    const isDarkMode = document.body.classList.contains('darkmode');
    localStorage.setItem('darkmode', isDarkMode ? 'active' : 'inactive');
    updateThemeIcon(isDarkMode);
});

// Check if this is the first visit today
function isFirstVisitToday() {
    const lastVisit = localStorage.getItem('lastDashboardVisit');
    const today = new Date().toDateString();
    
    if (!lastVisit || lastVisit !== today) {
        localStorage.setItem('lastDashboardVisit', today);
        return true;
    }
    return false;
}

// Show expense reminder notification
function showExpenseReminder() {
    const notification = document.createElement('div');
    notification.className = 'expense-notification';
    notification.innerHTML = `
        <div class="notification-content">
            <div class="notification-icon">
                <i class="fas fa-bell"></i>
            </div>
            <div class="notification-text">
                <h4>Don't forget to track your expenses today!</h4>
                <p>Keeping your spending records up to date helps you stay on budget.</p>
            </div>
            <button class="notification-action">Add Expense</button>
            <button class="notification-close"><i class="fas fa-times"></i></button>
        </div>
    `;
    
    document.body.appendChild(notification);
    
    // Add event listeners
    notification.querySelector('.notification-action').addEventListener('click', function() {
        notification.classList.add('notification-hiding');
        setTimeout(() => {
            notification.remove();
            showExpenseForm();
        }, 300);
    });
    
    notification.querySelector('.notification-close').addEventListener('click', function() {
        notification.classList.add('notification-hiding');
        setTimeout(() => notification.remove(), 300);
    });
    
    // Auto-hide after 10 seconds
    setTimeout(() => {
        if (document.body.contains(notification)) {
            notification.classList.add('notification-hiding');
            setTimeout(() => notification.remove(), 300);
        }
    }, 10000);
    
    // Animate in
    setTimeout(() => notification.classList.add('notification-visible'), 100);
}

// Get category icon
function getCategoryIcon(category) {
    const icons = {
        'Food & Dining': '<i class="fas fa-utensils"></i>',
        'Food': '<i class="fas fa-utensils"></i>',
        'Transportation': '<i class="fas fa-bus"></i>',
        'Transport': '<i class="fas fa-bus"></i>',
        'Education': '<i class="fas fa-graduation-cap"></i>',
        'Shopping': '<i class="fas fa-shopping-bag"></i>',
        'Housing': '<i class="fas fa-home"></i>',
        'Healthcare': '<i class="fas fa-heartbeat"></i>',
        'Entertainment': '<i class="fas fa-gamepad"></i>',
        'Other': '<i class="fas fa-plus-circle"></i>'
    };
    return icons[category] || '<i class="fas fa-money-bill"></i>';
}

// Get category color
function getCategoryColor(category) {
    const colorMap = {
        'Food & Dining': '#FF9F40',
        'Food': '#FF9F40',
        'Transportation': '#36A2EB',
        'Transport': '#36A2EB',
        'Education': '#9966FF',
        'Shopping': '#FF6384',
        'Housing': '#4BC0C0',
        'Healthcare': '#FFCE56',
        'Entertainment': '#C9CBCF',
        'Other': '#4D5360',
        'Net Salary': '#2ecc71'
    };
    
    return colorMap[category] || '#4D5360';
}

// Display daily expenses
function displayDailyExpenses() {
    const dailyExpenses = JSON.parse(localStorage.getItem('dailyExpenses')) || [];
    const expensesList = document.getElementById('daily-expenses-list');
    const currencySymbol = planData.currencySymbol || '$';
    
    // Clear the list
    expensesList.innerHTML = '';
    
    // Create calendar view
    const calendarView = document.createElement('div');
    calendarView.className = 'calendar-view';
    
    // Get current date for calendar
    const currentDate = new Date();
    const currentMonth = currentDate.getMonth();
    const currentYear = currentDate.getFullYear();
    
    // Create calendar header
    const calendarHeader = document.createElement('div');
    calendarHeader.className = 'calendar-header';
    calendarHeader.innerHTML = `
        <div class="calendar-title">${new Date(currentYear, currentMonth).toLocaleString('default', { month: 'long' })} ${currentYear}</div>
    `;
    calendarView.appendChild(calendarHeader);
    
    // Create days of week header
    const calendarDays = document.createElement('div');
    calendarDays.className = 'calendar-days';
    const daysOfWeek = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];
    daysOfWeek.forEach(day => {
        const dayElement = document.createElement('div');
        dayElement.className = 'calendar-day';
        dayElement.textContent = day;
        calendarDays.appendChild(dayElement);
    });
    calendarView.appendChild(calendarDays);
    
    // Create calendar dates
    const calendarDates = document.createElement('div');
    calendarDates.className = 'calendar-dates';
    
    // Get first day of month and total days
    const firstDay = new Date(currentYear, currentMonth, 1).getDay();
    const lastDate = new Date(currentYear, currentMonth + 1, 0).getDate();
    
    // Get previous month's last date for filling in the first row
    const prevMonthLastDate = new Date(currentYear, currentMonth, 0).getDate();
    
    // Group expenses by date for quick lookup
    const expensesByDate = {};
    dailyExpenses.forEach(expense => {
        const expenseDate = new Date(expense.date);
        const dateKey = `${expenseDate.getFullYear()}-${expenseDate.getMonth()}-${expenseDate.getDate()}`;
        if (!expensesByDate[dateKey]) {
            expensesByDate[dateKey] = [];
        }
        expensesByDate[dateKey].push(expense);
    });
    
    // Create previous month's dates
    for (let i = firstDay - 1; i >= 0; i--) {
        const dateCell = document.createElement('div');
        dateCell.className = 'date-cell other-month';
        const dateNum = prevMonthLastDate - i;
        
        const dateKey = `${currentYear}-${currentMonth - 1}-${dateNum}`;
        const hasExpense = expensesByDate[dateKey] && expensesByDate[dateKey].length > 0;
        
        if (hasExpense) {
            dateCell.classList.add('has-expense');
        }
        
        dateCell.innerHTML = `
            <div class="date-content" data-year="${currentYear}" data-month="${currentMonth - 1}" data-date="${dateNum}">
                <span class="date-number">${dateNum}</span>
                ${hasExpense ? `<span class="expense-indicator"></span>` : ''}
            </div>
        `;
        calendarDates.appendChild(dateCell);
    }
    
    // Create current month's dates
    for (let i = 1; i <= lastDate; i++) {
        const dateCell = document.createElement('div');
        dateCell.className = 'date-cell';
        
        // Check if this is today
        const isToday = i === currentDate.getDate() && 
                        currentMonth === currentDate.getMonth() && 
                        currentYear === currentDate.getFullYear();
        
        if (isToday) {
            dateCell.classList.add('today');
        }
        
        const dateKey = `${currentYear}-${currentMonth}-${i}`;
        const hasExpense = expensesByDate[dateKey] && expensesByDate[dateKey].length > 0;
        
        if (hasExpense) {
            dateCell.classList.add('has-expense');
            
            // Calculate total expense for this date
            const totalExpense = expensesByDate[dateKey].reduce((sum, expense) => sum + expense.amount, 0);
            
            dateCell.innerHTML = `
                <div class="date-content" data-year="${currentYear}" data-month="${currentMonth}" data-date="${i}">
                    <span class="date-number">${i}</span>
                    <span class="date-expense">${currencySymbol}${totalExpense.toFixed(0)}</span>
                </div>
            `;
        } else {
            dateCell.innerHTML = `
                <div class="date-content" data-year="${currentYear}" data-month="${currentMonth}" data-date="${i}">
                    <span class="date-number">${i}</span>
                </div>
            `;
        }
        
        calendarDates.appendChild(dateCell);
    }
    
    // Fill in the remaining cells with next month's dates
    const totalCells = 42; // 6 rows of 7 days
    const remainingCells = totalCells - (firstDay + lastDate);
    
    for (let i = 1; i <= remainingCells; i++) {
        const dateCell = document.createElement('div');
        dateCell.className = 'date-cell other-month';
        
        const dateKey = `${currentYear}-${currentMonth + 1}-${i}`;
        const hasExpense = expensesByDate[dateKey] && expensesByDate[dateKey].length > 0;
        
        if (hasExpense) {
            dateCell.classList.add('has-expense');
        }
        
        dateCell.innerHTML = `
            <div class="date-content" data-year="${currentYear}" data-month="${currentMonth + 1}" data-date="${i}">
                <span class="date-number">${i}</span>
                ${hasExpense ? `<span class="expense-indicator"></span>` : ''}
            </div>
        `;
        calendarDates.appendChild(dateCell);
    }
    
    calendarView.appendChild(calendarDates);
    expensesList.appendChild(calendarView);
    
    // Create container for daily expenses
    const dailyExpensesContainer = document.createElement('div');
    dailyExpensesContainer.id = 'daily-expenses-container';
    expensesList.appendChild(dailyExpensesContainer);
    
    // Show today's expenses by default
    showExpensesForDate(currentYear, currentMonth, currentDate.getDate());
    
    // Add event listeners to date cells
    document.querySelectorAll('.date-content').forEach(dateContent => {
        dateContent.addEventListener('click', function() {
            // Remove selected class from all dates
            document.querySelectorAll('.date-cell').forEach(cell => {
                cell.classList.remove('selected');
            });
            
            // Add selected class to clicked date
            this.parentElement.classList.add('selected');
            
            // Show expenses for selected date
            const year = parseInt(this.getAttribute('data-year'));
            const month = parseInt(this.getAttribute('data-month'));
            const date = parseInt(this.getAttribute('data-date'));
            
            showExpensesForDate(year, month, date);
        });
    });
    
    // Remove these event listeners since the buttons are gone
    // document.getElementById('prev-month').addEventListener('click', function() {
    //     // Implement previous month navigation
    //     // This would require rebuilding the calendar with the new month
    //     // For simplicity, we'll just reload the page for now
    //     alert('Previous month navigation would be implemented here');
    // });
    
    // document.getElementById('next-month').addEventListener('click', function() {
    //     // Implement next month navigation
    //     alert('Next month navigation would be implemented here');
    // });
}

// Show expenses for a specific date
// In the showExpensesForDate function, update the date filtering logic:

function showExpensesForDate(year, month, date) {
    const dailyExpenses = JSON.parse(localStorage.getItem('dailyExpenses')) || [];
    const container = document.getElementById('daily-expenses-container');
    const currencySymbol = planData.currencySymbol || '$';
    
    // Clear container
    container.innerHTML = '';
    
    // Format date for display
    const displayDate = new Date(year, month, date);
    const today = new Date();
    
    let dateLabel;
    if (displayDate.toDateString() === today.toDateString()) {
        dateLabel = 'Today';
    } else if (displayDate.toDateString() === new Date(today.setDate(today.getDate() - 1)).toDateString()) {
        dateLabel = 'Yesterday';
    } else {
        dateLabel = displayDate.toLocaleDateString('en-US', { weekday: 'long', month: 'short', day: 'numeric' });
    }
    
    // Create header
    const header = document.createElement('div');
    header.className = 'daily-expenses-header';
    header.innerHTML = `
        <div class="daily-expenses-date">${dateLabel}</div>
    `;
    container.appendChild(header);
    
    // Create expenses container
    const expensesContainer = document.createElement('div');
    expensesContainer.className = 'daily-expenses-container';
    
    // Filter expenses for selected date - FIXED DATE COMPARISON
    const selectedDateStart = new Date(year, month, date);
    selectedDateStart.setHours(0, 0, 0, 0);
    
    const selectedDateEnd = new Date(year, month, date);
    selectedDateEnd.setHours(23, 59, 59, 999);
    
    const filteredExpenses = dailyExpenses.filter(expense => {
        const expenseDate = new Date(expense.date);
        // Ensure we're comparing the actual dates properly
        return expenseDate.getFullYear() === year && 
               expenseDate.getMonth() === month && 
               expenseDate.getDate() === date;
    });
    
    if (filteredExpenses.length === 0) {
        expensesContainer.innerHTML = `
            <div class="empty-expenses">
                <i class="fas fa-receipt"></i>
                <p>No expenses logged for this date</p>
            </div>
        `;
    } else {
        let dailyTotal = 0;
        
        filteredExpenses.forEach(expense => {
            dailyTotal += expense.amount;
            
            const expenseItem = document.createElement('div');
            expenseItem.className = 'expense-item';
            expenseItem.innerHTML = `
                <div class="expense-category">
                    <div class="expense-icon" style="background-color: ${getCategoryColor(expense.category)};">
                        ${getCategoryIcon(expense.category)}
                    </div>
                    <span>${expense.category}</span>
                </div>
                <div class="expense-details">
                    <div class="expense-amount">${currencySymbol}${expense.amount.toFixed(2)}</div>
                    <div class="expense-time">${new Date(expense.date).toLocaleTimeString([], {hour: '2-digit', minute:'2-digit'})}</div>
                </div>
                <button class="delete-expense" data-id="${expense.id}">
                    <i class="fas fa-trash"></i>
                </button>
            `;
            expensesContainer.appendChild(expenseItem);
        });
        
        // Add daily total
        const totalItem = document.createElement('div');
        totalItem.className = 'daily-total';
        totalItem.innerHTML = `
            <span>Total</span>
            <span>${currencySymbol}${dailyTotal.toFixed(2)}</span>
        `;
        expensesContainer.appendChild(totalItem);
    }
    
    container.appendChild(expensesContainer);
    
    // Add event listeners to delete buttons
    document.querySelectorAll('.delete-expense').forEach(button => {
        button.addEventListener('click', function() {
            const id = this.getAttribute('data-id');
            deleteExpense(id);
        });
    });
}

// Show expense form
function showExpenseForm() {
    // Create modal for adding expense
    const modal = document.createElement('div');
    modal.className = 'expense-modal';
    
    // Get categories from plan data
    const categories = Object.keys(planData.categories);
    
    // Create category options
    let categoryOptions = '';
    categories.forEach(category => {
        categoryOptions += `<option value="${category}">${category}</option>`;
    });
    
    modal.innerHTML = `
        <div class="expense-form">
            <h3>Add Today's Expense</h3>
            <div class="form-group">
                <label for="expense-category">Category</label>
                <select id="expense-category">
                    ${categoryOptions}
                    <option value="other">Other (New Category)</option>
                </select>
            </div>
            <div id="new-category-group" class="form-group" style="display: none;">
                <label for="new-category">New Category Name</label>
                <input type="text" id="new-category" placeholder="Enter new category">
            </div>
            <div class="form-group">
                <label for="expense-amount">Amount</label>
                <div class="amount-input-wrapper">
                    <span>${planData.currencySymbol}</span>
                    <input type="number" id="expense-amount" placeholder="0.00" step="0.01" min="0">
                </div>
            </div>
            <div class="form-group">
                <label for="expense-note">Note (Optional)</label>
                <input type="text" id="expense-note" placeholder="What did you spend on?">
            </div>
            <div class="form-actions">
                <button id="cancel-expense" class="cancel-btn">Cancel</button>
                <button id="save-expense" class="save-btn">Save Expense</button>
            </div>
        </div>
    `;
    
    document.body.appendChild(modal);
    
    // Show/hide new category input based on selection
    document.getElementById('expense-category').addEventListener('change', function() {
        const newCategoryGroup = document.getElementById('new-category-group');
        if (this.value === 'other') {
            newCategoryGroup.style.display = 'block';
        } else {
            newCategoryGroup.style.display = 'none';
        }
    });
    
    // Handle cancel button
    document.getElementById('cancel-expense').addEventListener('click', function() {
        modal.remove();
    });
    
    // Handle save button
    document.getElementById('save-expense').addEventListener('click', function() {
        const categorySelect = document.getElementById('expense-category');
        let category = categorySelect.value;
        
        if (category === 'other') {
            const newCategory = document.getElementById('new-category').value.trim();
            if (!newCategory) {
                alert('Please enter a category name');
                return;
            }
            category = newCategory;
        }
        
        const amount = parseFloat(document.getElementById('expense-amount').value);
        if (isNaN(amount) || amount <= 0) {
            alert('Please enter a valid amount');
            return;
        }
        
        const note = document.getElementById('expense-note').value.trim();
        
        // Save the expense
        saveExpense(category, amount, note);
        
        // Close the modal
        modal.remove();
    });
}

// Save expense
function saveExpense(category, amount, note) {
    // Get existing expenses
    const dailyExpenses = JSON.parse(localStorage.getItem('dailyExpenses')) || [];
    
    // Create new expense object with proper date handling
    const expense = {
        id: Date.now().toString(),
        category: category,
        amount: amount,
        note: note,
        date: new Date().toISOString() // Store as ISO string for consistency
    };
    
    // Add to expenses array
    dailyExpenses.push(expense);
    
    // Save to localStorage
    localStorage.setItem('dailyExpenses', JSON.stringify(dailyExpenses));
    
    // Update the display
    displayDailyExpenses();
    
    // Update the chart and stats
    updateDashboardWithExpense(category, amount);
}

// Delete expense
function deleteExpense(id) {
    let dailyExpenses = JSON.parse(localStorage.getItem('dailyExpenses')) || [];
    
    // Find the expense to be deleted
    const expenseToDelete = dailyExpenses.find(expense => expense.id === id);
    
    if (!expenseToDelete) return;
    
    // Filter out the expense
    dailyExpenses = dailyExpenses.filter(expense => expense.id !== id);
    
    // Save updated array
    localStorage.setItem('dailyExpenses', JSON.stringify(dailyExpenses));
    
    // Update the display
    displayDailyExpenses();
    
    // Update the dashboard (subtract the expense)
    updateDashboardWithExpense(expenseToDelete.category, -expenseToDelete.amount);
}

// Update dashboard with expense
function updateDashboardWithExpense(category, amount) {
    // Update plan data with the new expense
    if (!planData.actualSpending) {
        planData.actualSpending = {};
    }
    
    if (!planData.actualSpending[category]) {
        planData.actualSpending[category] = 0;
    }
    
    planData.actualSpending[category] += amount;
    
    // Ensure spending doesn't go below zero for any category
    if (planData.actualSpending[category] < 0) {
        planData.actualSpending[category] = 0;
    }
    
    // Save updated plan data
    localStorage.setItem('firstPlan', JSON.stringify(planData));
    
    // Check if this is a new plan
    const isNewPlan = localStorage.getItem('isNewPlan');
    
    if (isNewPlan === 'true') {
        // Reset actual spending for new plan
        planData.actualSpending = {};
        localStorage.setItem('firstPlan', JSON.stringify(planData));
        // Reset the new plan flag
        localStorage.setItem('isNewPlan', 'false');
    }
    
    // Refresh the dashboard
    location.reload();
}

// Initialize the dashboard
const planData = JSON.parse(localStorage.getItem('firstPlan'));
if (planData) {
    // Show expense reminder if first visit today
    if (isFirstVisitToday()) {
        setTimeout(showExpenseReminder, 1500);
    }
    
    const currencySymbol = planData.currencySymbol || '$';
    
    document.querySelector('.header h1').textContent = planData.name || 'FIRST PLAN';

    // Calculate income, expenses and net salary
    const totalIncome = planData.income || 0;
    const totalExpenses = planData.total || 0;
    const netSalary = totalIncome - totalExpenses;

    // Create daily spending tracker
    const dailyTracker = document.createElement('div');
    dailyTracker.className = 'daily-spending-tracker';
    dailyTracker.innerHTML = `
        <div class="tracker-header">
            <h3><i class="fas fa-calendar-day"></i> Daily Spending Tracker</h3>
            <button id="add-expense-btn" class="add-expense-btn">
                <i class="fas fa-plus"></i> Add Today's Expense
            </button>
        </div>
        <div id="daily-expenses-list" class="daily-expenses-list">
            <div class="empty-expenses">
                <i class="fas fa-receipt"></i>
                <p>No expenses logged today</p>
            </div>
        </div>
    `;
    
    // Insert the daily tracker before the stats container
    const rightColumn = document.querySelector('.right-column');
    rightColumn.insertBefore(dailyTracker, document.getElementById('stats-container'));

    // Add event listener to add expense button
    document.getElementById('add-expense-btn').addEventListener('click', showExpenseForm);
    
    // Display daily expenses
    displayDailyExpenses();
    
    // Create stats container
    const statsContainer = document.getElementById('stats-container');
    
    // Create budget overview card
    const budgetOverview = document.createElement('div');
    budgetOverview.className = 'stats-card';
    budgetOverview.innerHTML = `
        <h3><i class="fas fa-wallet"></i> Budget Overview</h3>
        <div class="stat-item">
            <div class="stat-label">Total Income</div>
            <div class="stat-value">${currencySymbol}${totalIncome.toFixed(2)}</div>
        </div>
        <div class="stat-item">
            <div class="stat-label">Planned Expenses</div>
            <div class="stat-value">${currencySymbol}${totalExpenses.toFixed(2)}</div>
        </div>
        <div class="stat-item highlight">
            <div class="stat-label">Net Salary</div>
            <div class="stat-value">${currencySymbol}${netSalary.toFixed(2)}</div>
        </div>
    `;
    statsContainer.appendChild(budgetOverview);
    
    // Calculate actual spending
    const actualSpending = planData.actualSpending || {};
    let totalActualSpending = 0;
    
    for (const category in actualSpending) {
        totalActualSpending += actualSpending[category];
    }
    
    // Create spending progress card
    const spendingProgress = document.createElement('div');
    spendingProgress.className = 'stats-card';
    spendingProgress.innerHTML = `
        <h3><i class="fas fa-chart-pie"></i> Spending Progress</h3>
        <div class="stat-item">
            <div class="stat-label">Total Budget</div>
            <div class="stat-value">${currencySymbol}${totalExpenses.toFixed(2)}</div>
        </div>
        <div class="stat-item">
            <div class="stat-label">Actual Spending</div>
            <div class="stat-value">${currencySymbol}${totalActualSpending.toFixed(2)}</div>
        </div>
        <div class="stat-item highlight">
            <div class="stat-label">Remaining</div>
            <div class="stat-value">${currencySymbol}${(totalExpenses - totalActualSpending).toFixed(2)}</div>
        </div>
        <div class="progress-container">
            <div class="progress-bar" style="width: ${Math.min(100, (totalActualSpending / totalExpenses) * 100)}%"></div>
        </div>
        <div class="progress-label">${Math.round((totalActualSpending / totalExpenses) * 100)}% of budget used</div>
    `;
    statsContainer.appendChild(spendingProgress);
    
    // Create category spending card and add it to the left column instead of stats container
    const categorySpending = document.createElement('div');
    categorySpending.className = 'stats-card';
    categorySpending.innerHTML = `
        <h3><i class="fas fa-tags"></i> Category Spending</h3>
        <div class="category-list" id="category-spending-list"></div>
    `;
    
    // Add to left column after budget tips
    const leftColumn = document.querySelector('.left-column');
    leftColumn.appendChild(categorySpending);
    
    // Populate category spending list
    const categoryList = document.getElementById('category-spending-list');
    
    for (const category in planData.categories) {
        const budgeted = planData.categories[category];
        const spent = actualSpending[category] || 0;
        const percentage = budgeted > 0 ? (spent / budgeted) * 100 : 0;
        
        const categoryItem = document.createElement('div');
        categoryItem.className = 'category-item';
        
        // Determine status class based on spending percentage
        let statusClass = 'normal';
        if (percentage > 100) {
            statusClass = 'over';
        } else if (percentage > 80) {
            statusClass = 'warning';
        }
        
        categoryItem.innerHTML = `
            <div class="category-header">
                <div class="category-name">
                    <div class="category-icon" style="background-color: ${getCategoryColor(category)}">
                        ${getCategoryIcon(category)}
                    </div>
                    <span>${category}</span>
                </div>
                <div class="category-amount ${statusClass}">
                    ${currencySymbol}${spent.toFixed(2)} / ${currencySymbol}${budgeted.toFixed(2)}
                </div>
            </div>
            <div class="category-progress">
                <div class="progress-bar ${statusClass}" style="width: ${Math.min(100, percentage)}%"></div>
            </div>
        `;
        
        categoryList.appendChild(categoryItem);
    }
    
    // Create and render the chart
    const ctx = document.getElementById('budgetChart').getContext('2d');
    
    // Prepare data for chart
    const categories = Object.keys(planData.categories);
    const budgetData = categories.map(category => planData.categories[category]);
    const spendingData = categories.map(category => actualSpending[category] || 0);
    
    const budgetChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: categories,
            datasets: [
                {
                    label: 'Budget',
                    data: budgetData,
                    backgroundColor: 'rgba(54, 162, 235, 0.5)',
                    borderColor: 'rgba(54, 162, 235, 1)',
                    borderWidth: 1
                },
                {
                    label: 'Actual Spending',
                    data: spendingData,
                    backgroundColor: 'rgba(255, 99, 132, 0.5)',
                    borderColor: 'rgba(255, 99, 132, 1)',
                    borderWidth: 1
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        callback: function(value) {
                            return currencySymbol + value;
                        }
                    }
                }
            },
            plugins: {
                legend: {
                    position: 'top',
                },
                tooltip: {
                    callbacks: {
                        label: function(context) {
                            return context.dataset.label + ': ' + currencySymbol + context.raw.toFixed(2);
                        }
                    }
                }
            }
        }
    });
}

// After creating the calendar view in your dashboard.js
function createCalendarView() {
    // Your existing calendar creation code
    // ...
    
    return calendarView;
}

// Update where you insert the calendar
document.addEventListener('DOMContentLoaded', function() {
    // Your existing code
    
    // Create and insert calendar into the dedicated container
    const calendarView = createCalendarView();
    const calendarContainer = document.getElementById('calendar-container');
    if (calendarContainer) {
        calendarContainer.appendChild(calendarView);
    }
    
    // Rest of your initialization code
});
