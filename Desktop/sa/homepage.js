// Check dark mode status from localStorage
let darkmode = localStorage.getItem('darkmode');
const themeToggle = document.querySelector('.theme-toggle');

const enableDarkMode = () => {  
    document.body.classList.add('darkmode');
    localStorage.setItem('darkmode', 'active');
    themeToggle.querySelector('i').classList.replace('fa-moon', 'fa-sun');
};

const disableDarkMode = () => {
    document.body.classList.remove('darkmode');
    localStorage.setItem('darkmode', null);
    themeToggle.querySelector('i').classList.replace('fa-sun', 'fa-moon');
}


if (darkmode === 'active') {
    enableDarkMode();
}


themeToggle.addEventListener('click', () => {
    darkmode = localStorage.getItem('darkmode');
    darkmode !== 'active' ? enableDarkMode() : disableDarkMode();
});