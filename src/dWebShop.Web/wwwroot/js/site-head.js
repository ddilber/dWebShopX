// Loaded synchronously in <head> (before any layout/paint). Kept as an
// external file so the Content-Security-Policy can forbid inline scripts.

// Disable browser scroll restoration as early as possible.
if ('scrollRestoration' in history) history.scrollRestoration = 'manual';

// Image fallbacks (replaces inline onerror="" handlers, which CSP blocks).
// `error` does not bubble, so listen in the capture phase. Registered here in
// <head> so it is in place before any <img> in the body can fail.
//   data-img-fallback="hide"         -> hide the broken image
//   data-img-fallback-bg="<css bg>"  -> drop the src and show the background
document.addEventListener('error', function (e) {
    var el = e.target;
    if (!el || el.tagName !== 'IMG') return;
    var bg = el.getAttribute('data-img-fallback-bg');
    if (bg) {
        el.style.background = bg;
        el.style.display = 'block';
        el.removeAttribute('src');
    } else if (el.getAttribute('data-img-fallback') === 'hide') {
        el.style.display = 'none';
    }
}, true);
