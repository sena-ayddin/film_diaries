
const profileBtn = document.querySelector('nav .profile');
const profilePopup = document.getElementById('profilePopup');

profileBtn.addEventListener('click', (e) => {
    if (e.target.closest('.profile-popup')) return;
    profilePopup.classList.toggle('active');
});

document.addEventListener('click', (e) => {
    if (!profileBtn.contains(e.target)) {
        profilePopup.classList.remove('active');
    }
});

// Sayfa kaydırıldıkça elemanların yukarı kaymasını sağlayan script
document.addEventListener("DOMContentLoaded", () => {
    // Yukarı kaymasını istediğimiz alanları otomatik seçiyoruz
    const animTargets = document.querySelectorAll(
        '.sponsor, main p, main h6, .wrapper, .sections, .the-team, .faq-section, .contact-form, .team-cards, .character'
    );

    // Hepsine başlangıç sınıfını veriyoruz
    animTargets.forEach(el => el.classList.add('scroll-reveal'));

    const observer = new IntersectionObserver((entries, obs) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('active');
                obs.unobserve(entry.target); // Bir defa yukarı kaydıktan sonra sabit kalır
            }
        });
    }, {
        threshold: 0.1, // Elemanın %10'u ekrana girdiği an kayarak belirir
        rootMargin: "0px 0px -40px 0px"
    });

    animTargets.forEach(el => observer.observe(el));
});
// .wrapper satırlarında mouse wheel ile yatay kaydırma ve odak/dikey oynama düzeni
document.addEventListener("DOMContentLoaded", () => {
    const scrollSpeed = 2; // Kaydırma hızını ayarlamak için çarpan

    document.querySelectorAll(".wrapper").forEach((row) => {
        row.addEventListener(
            "wheel",
            (e) => {
                if (Math.abs(e.deltaY) > Math.abs(e.deltaX)) {
                    const atStart = row.scrollLeft <= 0 && e.deltaY < 0;
                    const atEnd =
                        Math.ceil(row.scrollLeft + row.clientWidth) >= row.scrollWidth &&
                        e.deltaY > 0;

                    if (!atStart && !atEnd) {
                        e.preventDefault();
                        row.scrollLeft += e.deltaY;
                    }
                }
            },
            { passive: false }
        );

        row.addEventListener("mousedown", (e) => {
            // Doğrudan bir link/buton/kart tıklanmıyorsa odaklanmayı satırda tutma
            if (!e.target.closest("a, button, .wrapper-item")) {
                e.preventDefault();
                if (document.activeElement && document.activeElement !== document.body) {
                    document.activeElement.blur();
                }
            }
        });
    });
});