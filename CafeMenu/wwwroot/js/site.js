// ===========================
// Noir Café — Menu Interactions
// ===========================

document.addEventListener('DOMContentLoaded', () => {

    // ---- Category Tab Switching ----
    const tabs = document.querySelectorAll('.cat-tab');
    const sections = document.querySelectorAll('.menu-category');

    tabs.forEach(tab => {
        tab.addEventListener('click', () => {
            const target = tab.dataset.target;

            // Update tabs
            tabs.forEach(t => t.classList.remove('active'));
            tab.classList.add('active');

            // Update sections with fade
            sections.forEach(sec => {
                sec.classList.remove('active');
                sec.style.opacity = '0';
            });

            const targetSec = document.getElementById('cat-' + target);
            if (targetSec) {
                targetSec.classList.add('active');
                requestAnimationFrame(() => {
                    targetSec.style.transition = 'opacity 0.4s ease';
                    targetSec.style.opacity = '1';
                });
            }
        });
    });

    // Initialize first section opacity
    const firstSection = document.querySelector('.menu-category.active');
    if (firstSection) firstSection.style.opacity = '1';

    // ---- Add to Order Button ----
    document.querySelectorAll('.add-btn').forEach(btn => {
        btn.addEventListener('click', function () {
            this.innerHTML = '<i class="fas fa-check"></i>';
            this.style.background = 'var(--gold)';
            this.style.borderColor = 'var(--gold)';
            this.style.color = 'var(--bg-deep)';

            setTimeout(() => {
                this.innerHTML = '<i class="fas fa-plus"></i>';
                this.style.background = '';
                this.style.borderColor = '';
                this.style.color = '';
            }, 1200);
        });
    });

    // ---- Scroll-triggered card animations ----
    const observer = new IntersectionObserver(
        (entries) => {
            entries.forEach((entry, i) => {
                if (entry.isIntersecting) {
                    setTimeout(() => {
                        entry.target.style.opacity = '1';
                        entry.target.style.transform = 'translateY(0)';
                    }, i * 60);
                    observer.unobserve(entry.target);
                }
            });
        },
        { threshold: 0.1 }
    );

    document.querySelectorAll('.menu-card').forEach(card => {
        card.style.opacity = '0';
        card.style.transform = 'translateY(24px)';
        card.style.transition = 'opacity 0.5s ease, transform 0.5s ease, border-color 0.35s, box-shadow 0.35s, background 0.35s';
        observer.observe(card);
    });

    // ---- Sticky category nav on scroll ----
    const nav = document.getElementById('categoryNav');
    if (nav) {
        const navOffset = nav.getBoundingClientRect().top + window.scrollY - 16;
        window.addEventListener('scroll', () => {
            if (window.scrollY > navOffset) {
                nav.classList.add('sticky-nav');
            } else {
                nav.classList.remove('sticky-nav');
            }
        }, { passive: true });
    }
});
