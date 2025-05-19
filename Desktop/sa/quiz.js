document.addEventListener('DOMContentLoaded', () => {
    // Theme toggle functionality
    const themeToggle = document.querySelector('.theme-toggle');
    const themeIcon = themeToggle.querySelector('i');

    function updateThemeIcon(isDark) {
        themeIcon.className = isDark ? 'fas fa-sun' : 'fas fa-moon';
    }

    updateThemeIcon(document.body.classList.contains('darkmode'));

    themeToggle.addEventListener('click', () => {
        document.body.classList.toggle('darkmode');
        const isDarkMode = document.body.classList.contains('darkmode');
        localStorage.setItem('darkMode', isDarkMode);
        updateThemeIcon(isDarkMode);
    });
    
    // Quiz levels data
    const levels = [
        {
            id: 1,
            title: "Financial Basics",
            description: "Learn the fundamentals of personal finance",
            status: "available", // available, locked, completed
            progress: 0,
            passingScore: 70,
            questions: [
                {
                    question: "What is a budget?",
                    options: [
                        "A limit on how much you can spend on luxury items",
                        "A plan for how to spend and save money based on expected income and expenses",
                        "A type of investment strategy",
                        "A government tax program"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "What is the difference between a debit card and a credit card?",
                    options: [
                        "There is no difference",
                        "A debit card draws from your bank account while a credit card borrows money that must be repaid",
                        "A credit card can only be used online, while a debit card is for in-store purchases",
                        "A debit card earns rewards points, while a credit card doesn't"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "What is an emergency fund?",
                    options: [
                        "Money set aside for vacation expenses",
                        "A government program for disaster relief",
                        "Savings designated for unexpected expenses or financial hardships",
                        "A fund for investing in emerging markets"
                    ],
                    correctAnswer: 2
                },
                {
                    question: "What does 'saving' mean in personal finance?",
                    options: [
                        "Getting discounts when shopping",
                        "Setting aside money for future use",
                        "Investing in the stock market",
                        "Paying off debt quickly"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "Which of these is NOT a common banking service?",
                    options: [
                        "Checking accounts",
                        "Savings accounts",
                        "Stock trading advice",
                        "ATM access"
                    ],
                    correctAnswer: 2
                }
            ]
        },
        {
            id: 2,
            title: "Budgeting & Saving",
            description: "Master the art of budgeting and saving money",
            status: "locked",
            progress: 0,
            passingScore: 70,
            questions: [
                {
                    question: "What is the 50/30/20 rule in budgeting?",
                    options: [
                        "Spend 50% on needs, 30% on wants, and save 20% of income",
                        "Save 50%, invest 30%, and spend 20% of income",
                        "Pay 50% of debt, save 30%, and spend 20% of income",
                        "Allocate 50% to housing, 30% to transportation, and 20% to food"
                    ],
                    correctAnswer: 0
                },
                {
                    question: "What is compound interest?",
                    options: [
                        "Interest calculated only on the initial principal",
                        "Interest calculated on both the initial principal and the accumulated interest",
                        "A fixed interest rate that never changes",
                        "Interest paid only at the end of a loan term"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "Which of these is a good saving strategy?",
                    options: [
                        "Waiting until the end of the month to see if you have money left to save",
                        "Saving only when you have large windfalls like tax refunds",
                        "Paying yourself first by automatically transferring money to savings when you get paid",
                        "Keeping all your savings in cash at home"
                    ],
                    correctAnswer: 2
                },
                {
                    question: "How much should an emergency fund ideally cover?",
                    options: [
                        "1 week of expenses",
                        "1 month of expenses",
                        "3-6 months of expenses",
                        "1 year of expenses"
                    ],
                    correctAnswer: 2
                },
                {
                    question: "What is a zero-based budget?",
                    options: [
                        "A budget where you spend zero money",
                        "A budget where you assign every dollar of income to a specific purpose",
                        "A budget where you save zero money",
                        "A budget where you have zero debt"
                    ],
                    correctAnswer: 1
                }
            ]
        },
        {
            id: 3,
            title: "Credit & Debt",
            description: "Understand credit scores and debt management",
            status: "locked",
            progress: 0,
            passingScore: 70,
            questions: [
                {
                    question: "What is a credit score primarily used for?",
                    options: [
                        "To determine your tax bracket",
                        "To evaluate your creditworthiness for loans and credit cards",
                        "To calculate your net worth",
                        "To determine your retirement benefits"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "What is the debt snowball method?",
                    options: [
                        "Paying off debts from highest interest rate to lowest",
                        "Paying off debts from lowest balance to highest",
                        "Paying the minimum on all debts",
                        "Consolidating all debts into one loan"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "What factor has the biggest impact on your credit score?",
                    options: [
                        "Your income level",
                        "Your education level",
                        "Your payment history",
                        "The number of credit cards you have"
                    ],
                    correctAnswer: 2
                },
                {
                    question: "What is a good credit utilization ratio?",
                    options: [
                        "Below 30% of available credit",
                        "Exactly 50% of available credit",
                        "As close to 100% as possible",
                        "Credit utilization doesn't matter for credit scores"
                    ],
                    correctAnswer: 0
                },
                {
                    question: "What is the difference between a secured and unsecured loan?",
                    options: [
                        "Secured loans have higher interest rates",
                        "Unsecured loans require collateral",
                        "Secured loans require collateral",
                        "There is no difference"
                    ],
                    correctAnswer: 2
                }
            ]
        },
        {
            id: 4,
            title: "Investing Basics",
            description: "Learn the fundamentals of investing",
            status: "locked",
            progress: 0,
            passingScore: 70,
            questions: [
                {
                    question: "What is diversification in investing?",
                    options: [
                        "Investing all your money in one promising stock",
                        "Spreading investments across various assets to reduce risk",
                        "Changing your investment strategy frequently",
                        "Investing only in government bonds"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "What is the difference between stocks and bonds?",
                    options: [
                        "Stocks are safer than bonds",
                        "Bonds represent ownership in a company, stocks are loans",
                        "Stocks represent ownership in a company, bonds are loans",
                        "There is no difference"
                    ],
                    correctAnswer: 2
                },
                {
                    question: "What is a mutual fund?",
                    options: [
                        "A government program to help people save for retirement",
                        "A type of bank account with high interest rates",
                        "A pool of money from many investors used to purchase a diversified portfolio of investments",
                        "A type of insurance policy"
                    ],
                    correctAnswer: 2
                },
                {
                    question: "What is the rule of 72 in finance?",
                    options: [
                        "A tax rule requiring 72% of income to be reported",
                        "A formula to estimate how long it takes for an investment to double given a fixed annual rate of return",
                        "A banking regulation requiring 72 hours for large transfers",
                        "A retirement planning rule suggesting saving 72 times your final salary"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "Which of these is generally considered the most risky investment?",
                    options: [
                        "Government bonds",
                        "Certificate of deposit (CD)",
                        "Blue-chip stocks",
                        "Cryptocurrency"
                    ],
                    correctAnswer: 3
                }
            ]
        },
        {
            id: 5,
            title: "Retirement Planning",
            description: "Prepare for a secure financial future",
            status: "locked",
            progress: 0,
            passingScore: 70,
            questions: [
                {
                    question: "What is a 401(k)?",
                    options: [
                        "A type of health insurance plan",
                        "A tax form",
                        "A retirement savings plan sponsored by an employer",
                        "A type of mortgage"
                    ],
                    correctAnswer: 2
                },
                {
                    question: "What is the difference between a traditional IRA and a Roth IRA?",
                    options: [
                        "There is no difference",
                        "Traditional IRA contributions are tax-deductible now but taxed at withdrawal, while Roth IRA contributions are taxed now but tax-free at withdrawal",
                        "Traditional IRAs are for employees, while Roth IRAs are for self-employed individuals",
                        "Traditional IRAs allow higher contribution limits than Roth IRAs"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "What is the 4% rule in retirement planning?",
                    options: [
                        "You should save 4% of your income for retirement",
                        "You can safely withdraw 4% of your retirement portfolio annually",
                        "Your retirement account should grow by at least 4% annually",
                        "You should allocate 4% of your portfolio to high-risk investments"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "What is a pension?",
                    options: [
                        "A government benefit for all retirees",
                        "A retirement plan where an employer promises a specified payment amount in retirement",
                        "A personal savings account for retirement",
                        "A type of life insurance policy"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "At what age can you start taking penalty-free withdrawals from most retirement accounts?",
                    options: [
                        "55",
                        "59½",
                        "62",
                        "65"
                    ],
                    correctAnswer: 1
                }
            ]
        },
        {
            id: 6,
            title: "Advanced Financial Concepts",
            description: "Master complex financial strategies",
            status: "locked",
            progress: 0,
            passingScore: 80,
            questions: [
                {
                    question: "What is a bear market?",
                    options: [
                        "A market where stock prices are rising",
                        "A market where stock prices are falling",
                        "A market dominated by aggressive investors",
                        "A market with high trading volume"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "What is a bond yield?",
                    options: [
                        "The total amount you receive when a bond matures",
                        "The annual interest rate paid by the bond issuer",
                        "The price of the bond when first issued",
                        "The relationship between a bond's price and its interest payment"
                    ],
                    correctAnswer: 3
                },
                {
                    question: "What is dollar-cost averaging?",
                    options: [
                        "Converting all investments to US dollars",
                        "Investing a fixed dollar amount at regular intervals regardless of share price",
                        "Adjusting investment values for inflation",
                        "Calculating the average cost of all your investments"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "What is an ETF (Exchange-Traded Fund)?",
                    options: [
                        "A type of retirement account",
                        "A fund that trades on an exchange and typically tracks an index, sector, commodity, or asset",
                        "A government bond with tax advantages",
                        "A high-interest savings account"
                    ],
                    correctAnswer: 1
                },
                {
                    question: "What is tax-loss harvesting?",
                    options: [
                        "Avoiding paying taxes by hiding income",
                        "Selling investments at a loss to offset capital gains tax liability",
                        "Investing only in tax-free municipal bonds",
                        "Claiming the maximum deductions on your tax return"
                    ],
                    correctAnswer: 1
                }
            ]
        }
    ];
    
    // Initialize user progress from localStorage or set defaults
    let userProgress = JSON.parse(localStorage.getItem('quizProgress')) || {
        currentLevel: 1,
        completedLevels: [],
        levelScores: {}
    };
    
    // DOM elements
    const levelsContainer = document.getElementById('levels-container');
    const levelsGrid = document.getElementById('levels-grid');
    const quizSection = document.getElementById('quiz-section');
    const quizLevelTitle = document.getElementById('quiz-level-title');
    const quizLevelDescription = document.getElementById('quiz-level-description');
    const questionContainer = document.getElementById('question-container');
    const nextBtn = document.getElementById('next-btn');
    const prevBtn = document.getElementById('prev-btn');
    const resultContainer = document.getElementById('result-container');
    const resultTitle = document.getElementById('result-title');
    const scoreElement = document.getElementById('score');
    const resultMessage = document.getElementById('result-message');
    const restartBtn = document.getElementById('restart-btn');
    const nextLevelBtn = document.getElementById('next-level-btn');
    const progressBar = document.getElementById('quiz-progress');
    
    // Current quiz state
    let currentLevel = null;
    let currentQuestions = [];
    let currentQuestionIndex = 0;
    let userAnswers = [];
    
    // Render level cards
    function renderLevels() {
        levelsGrid.innerHTML = '';
        
        levels.forEach(level => {
            // Update level status based on user progress
            if (userProgress.completedLevels.includes(level.id)) {
                level.status = 'completed';
                level.progress = 100;
            } else if (level.id === 1 || userProgress.completedLevels.includes(level.id - 1)) {
                level.status = 'available';
            } else {
                level.status = 'locked';
            }
            
            // Create level card
            const levelCard = document.createElement('div');
            levelCard.className = `level-card ${level.status === 'locked' ? 'locked' : ''}`;
            levelCard.setAttribute('data-level', level.id);
            
            let statusLabel = '';
            if (level.status === 'completed') {
                statusLabel = '<span class="level-status status-completed">Completed</span>';
            } else if (level.status === 'available') {
                statusLabel = '<span class="level-status status-available">Available</span>';
            } else {
                statusLabel = '<span class="level-status status-locked">Locked</span>';
            }
            
            // Add lock icon for locked levels
            let lockIcon = '';
            if (level.status === 'locked') {
                lockIcon = '<i class="fas fa-lock lock-icon"></i>';
            }
            
            levelCard.innerHTML = `
                ${lockIcon}
                <div class="level-number">Level ${level.id}</div>
                <div class="level-title">${level.title}</div>
                <div class="level-description">${level.description}</div>
                ${statusLabel}
                <div class="level-progress">
                    <div class="level-progress-bar">
                        <div class="level-progress-fill" style="width: ${level.progress}%"></div>
                    </div>
                    <div class="level-progress-text">${level.progress}%</div>
                </div>
            `;
            
            // Add click event for available levels
            if (level.status !== 'locked') {
                levelCard.addEventListener('click', () => startLevel(level.id));
            }
            
            levelsGrid.appendChild(levelCard);
        });
    }
    
    // Start a quiz level
    function startLevel(levelId) {
        currentLevel = levels.find(level => level.id === levelId);
        currentQuestions = currentLevel.questions;
        currentQuestionIndex = 0;
        userAnswers = new Array(currentQuestions.length).fill(null);
        
        // Update quiz header
        quizLevelTitle.textContent = `Level ${currentLevel.id}: ${currentLevel.title}`;
        quizLevelDescription.textContent = currentLevel.description;
        
        // Hide levels grid and show quiz
        levelsContainer.style.display = 'none';
        quizSection.style.display = 'block';
        resultContainer.style.display = 'none';
        
        // Show first question
        showQuestion(0);
    }
    
    // Display a question
    function showQuestion(index) {
        const question = currentQuestions[index];
        
        let optionsHTML = '';
        question.options.forEach((option, i) => {
            const isSelected = userAnswers[index] === i;
            optionsHTML += `
                <div class="option ${isSelected ? 'selected' : ''}" data-index="${i}">
                    <input type="radio" name="q${index}" id="q${index}o${i}" ${isSelected ? 'checked' : ''}>
                    <label for="q${index}o${i}">${option}</label>
                </div>
            `;
        });
        
        questionContainer.innerHTML = `
            <div class="question-container">
                <div class="question">Question ${index + 1}: ${question.question}</div>
                <div class="options">
                    ${optionsHTML}
                </div>
            </div>
        `;
        
        // Update progress bar
        progressBar.style.width = `${((index + 1) / currentQuestions.length) * 100}%`;
        
        // Add event listeners to options
        document.querySelectorAll('.option').forEach(option => {
            option.addEventListener('click', () => {
                const optionIndex = parseInt(option.getAttribute('data-index'));
                userAnswers[currentQuestionIndex] = optionIndex;
                
                // Update UI to show selected option
                document.querySelectorAll('.option').forEach(opt => {
                    opt.classList.remove('selected');
                });
                option.classList.add('selected');
                
                // Enable next button
                nextBtn.disabled = false;
            });
        });
        
        // Update button states
        prevBtn.disabled = index === 0;
        nextBtn.disabled = userAnswers[index] === null;
        
        if (currentQuestionIndex === currentQuestions.length - 1) {
            nextBtn.textContent = 'Finish';
        } else {
            nextBtn.textContent = 'Next';
        }
    }
    
    // Calculate quiz score
    function calculateScore() {
        let score = 0;
        userAnswers.forEach((answer, index) => {
            if (answer === currentQuestions[index].correctAnswer) {
                score++;
            }
        });
        return score;
    }
    
    // Show quiz results
    function showResults() {
        const score = calculateScore();
        const totalQuestions = currentQuestions.length;
        const percentage = Math.round((score / totalQuestions) * 100);
        const passingScore = currentLevel.passingScore;
        
        // Hide quiz and show results
        quizSection.style.display = 'none';
        resultContainer.style.display = 'block';
        
        // Update score display
        scoreElement.textContent = `${score}/${totalQuestions} (${percentage}%)`;
        
        // Check if user passed the level
        const passed = percentage >= passingScore;
        
        if (passed) {
            resultTitle.textContent = 'Level Complete!';
            
            // Update user progress
            if (!userProgress.completedLevels.includes(currentLevel.id)) {
                userProgress.completedLevels.push(currentLevel.id);
            }
            
            // Store score
            userProgress.levelScores[currentLevel.id] = percentage;
            
            // Save progress to localStorage
            localStorage.setItem('quizProgress', JSON.stringify(userProgress));
            
            // Show next level button if there's a next level
            if (currentLevel.id < levels.length) {
                nextLevelBtn.style.display = 'inline-block';
            } else {
                nextLevelBtn.style.display = 'none';
            }
            
            // Customize message based on score
            if (percentage === 100) {
                resultMessage.textContent = 'Perfect score! You\'ve mastered this level completely!';
            } else if (percentage >= 80) {
                resultMessage.textContent = 'Excellent work! You have a strong understanding of these financial concepts.';
            } else {
                resultMessage.textContent = 'Good job! You\'ve passed this level and can move on to the next challenge.';
            }
        } else {
            resultTitle.textContent = 'Try Again';
            resultMessage.textContent = `You need ${passingScore}% to pass this level. Keep learning and try again!`;
            nextLevelBtn.style.display = 'none';
        }
    }
    
    // Event listeners for navigation buttons
    nextBtn.addEventListener('click', () => {
        if (currentQuestionIndex < currentQuestions.length - 1) {
            currentQuestionIndex++;
            showQuestion(currentQuestionIndex);
        } else {
            showResults();
        }
    });
    
    prevBtn.addEventListener('click', () => {
        if (currentQuestionIndex > 0) {
            currentQuestionIndex--;
            showQuestion(currentQuestionIndex);
        }
    });
    
    // Event listener for restart button
    restartBtn.addEventListener('click', () => {
        startLevel(currentLevel.id);
    });
    
    // Event listener for next level button
    nextLevelBtn.addEventListener('click', () => {
        if (currentLevel.id < levels.length) {
            startLevel(currentLevel.id + 1);
        }
    });
    
    // Back to levels button
    document.getElementById('back-to-levels').addEventListener('click', () => {
        quizSection.style.display = 'none';
        resultContainer.style.display = 'none';
        levelsContainer.style.display = 'block';
        renderLevels(); // Refresh levels to show updated progress
    });
    
    // Initialize the quiz
    renderLevels();
    
    // Fix for dark mode localStorage key
    // Check if we need to migrate from 'darkMode' to 'darkmode'
    if (localStorage.getItem('darkMode') !== null && localStorage.getItem('darkmode') === null) {
        const isDarkMode = localStorage.getItem('darkMode') === 'true';
        localStorage.setItem('darkmode', isDarkMode ? 'active' : 'inactive');
        localStorage.removeItem('darkMode');
        
        if (isDarkMode) {
            document.body.classList.add('darkmode');
            updateThemeIcon(true);
        }
    }
    
    // Update theme toggle to use the same localStorage key as other pages
    themeToggle.addEventListener('click', () => {
        document.body.classList.toggle('darkmode');
        const isDarkMode = document.body.classList.contains('darkmode');
        localStorage.setItem('darkmode', isDarkMode ? 'active' : 'inactive');
        updateThemeIcon(isDarkMode);
    });
    
    // Apply dark mode on load if needed
    if (localStorage.getItem('darkmode') === 'active') {
        document.body.classList.add('darkmode');
        updateThemeIcon(true);
    }
});