document.addEventListener('DOMContentLoaded', function () {
    const navbar = document.querySelector('.luxury-navbar');
    if (!navbar) return;

    // If the page doesn't have a dark hero at the top, make navbar solid immediately
    const hasHero = document.querySelector('.hero, .hero-inner');
    if (!hasHero) {
        navbar.classList.add('scrolled');
    }

    const updateNavbar = () => {
        if (!hasHero || window.scrollY > 50) {
            navbar.classList.add('scrolled');
        } else {
            navbar.classList.remove('scrolled');
        }
    };

    updateNavbar();
    window.addEventListener('scroll', updateNavbar, { passive: true });
});