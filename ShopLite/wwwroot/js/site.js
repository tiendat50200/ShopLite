// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
const SL = {
    openSearch() { document.getElementById('searchOverlay').style.display = 'block'; },
    closeSearch() { document.getElementById('searchOverlay').style.display = 'none'; },
    toggleHeaderMore() { /* placeholder */ }
};


// Mega menu hover
(function () {
    const items = document.querySelectorAll('.sl-navitem');
    const megas = document.querySelectorAll('.sl-mega');
    function hideAll() { megas.forEach(m => m.style.display = 'none'); }
    items.forEach(it => {
        const id = it.getAttribute('data-mega');
        const el = document.getElementById(id);
        if (!el) return;
        it.addEventListener('mouseenter', () => { hideAll(); el.style.display = 'block'; });
        el.addEventListener('mouseleave', hideAll);
    });
    document.addEventListener('scroll', hideAll);
})();


// Fake cart badge fetch (hook real count via endpoint if có)
(function () {
    const el = document.getElementById('cartBadge');
    if (!el) return; // set from session via Layout if cần
})();