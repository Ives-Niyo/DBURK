document.addEventListener("DOMContentLoaded", () => {

    // 1. PROMO CAROUSEL
    document.querySelectorAll(".promo-carousel").forEach(carousel => {
        const slides = carousel.querySelectorAll(".promo-slide");
        const dots = carousel.querySelectorAll(".promo-dot");
        const previousButton = carousel.querySelector(".promo-prev");
        const nextButton = carousel.querySelector(".promo-next");

        if (slides.length === 0) return;

        let currentIndex = 0;
        let autoSlide;

        function showSlide(index) {
            currentIndex = (index + slides.length) % slides.length;

            slides.forEach((slide, i) => {
                slide.classList.toggle("active", i === currentIndex);
            });

            dots.forEach((dot, i) => {
                dot.classList.toggle("active", i === currentIndex);
            });
        }

        function startAutoSlide() {
            clearInterval(autoSlide);
            autoSlide = setInterval(() => {
                showSlide(currentIndex + 1);
            }, 4000);
        }

        if (previousButton) {
            previousButton.addEventListener("click", () => {
                showSlide(currentIndex - 1);
                startAutoSlide();
            });
        }

        if (nextButton) {
            nextButton.addEventListener("click", () => {
                showSlide(currentIndex + 1);
                startAutoSlide();
            });
        }

        dots.forEach((dot, index) => {
            dot.addEventListener("click", () => {
                showSlide(index);
                startAutoSlide();
            });
        });

        showSlide(0);
        startAutoSlide();
    });

    // 2. RIGHT SIDEBAR TOGGLE
    const appShell = document.querySelector("#appShell");
    const rightSidebar = document.querySelector("#rightSidebar");
    const panelToggle = document.querySelector("#toggleRegistrationPanel");
    const hidePanelButton = document.querySelector("#hideRegistrationPanel");

    function setSidebarExpanded(expanded) {
        if (!appShell || !rightSidebar || !panelToggle) return;
        appShell.classList.toggle("sidebar-expanded-state", expanded);
        panelToggle.setAttribute("aria-expanded", String(expanded));
        panelToggle.textContent = expanded ? "›" : "‹";
        rightSidebar.setAttribute(
            "aria-label",
            expanded ? "Registration panel expanded" : "Registration toolbar collapsed"
        );
    }

    if (appShell && rightSidebar && panelToggle) {
        panelToggle.addEventListener("click", () => {
            const isExpanded = appShell.classList.contains("sidebar-expanded-state");
            setSidebarExpanded(!isExpanded);
        });

        if (hidePanelButton) {
            hidePanelButton.addEventListener("click", () => {
                setSidebarExpanded(false);
            });
        }

        setSidebarExpanded(false);
    }
});
