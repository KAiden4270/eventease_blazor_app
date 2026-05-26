// EventEase JavaScript Enhancements

(function () {
    'use strict';

    // ── Smooth Scroll ──────────────────────────────────────────────
    document.addEventListener('click', function (e) {
        const link = e.target.closest('a[href^="#"]');
        if (!link) return;
        const target = document.querySelector(link.getAttribute('href'));
        if (target) {
            e.preventDefault();
            target.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    });

    // ── Dark Mode Persistence ──────────────────────────────────────
    window.EventEase = {
        saveDarkMode: function (isDark) {
            localStorage.setItem('eventease-dark-mode', isDark ? '1' : '0');
        },
        getDarkMode: function () {
            return localStorage.getItem('eventease-dark-mode') === '1';
        },
        applyDarkMode: function (isDark) {
            document.documentElement.setAttribute('data-theme', isDark ? 'dark' : 'light');
        },

        // ── Clipboard ─────────────────────────────────────────────
        copyToClipboard: function (text) {
            if (navigator.clipboard && window.isSecureContext) {
                return navigator.clipboard.writeText(text);
            }
            const el = document.createElement('textarea');
            el.value = text;
            el.style.position = 'absolute';
            el.style.left = '-9999px';
            document.body.appendChild(el);
            el.select();
            document.execCommand('copy');
            document.body.removeChild(el);
            return Promise.resolve();
        },

        // ── Toast Notification (native JS fallback) ───────────────
        showToast: function (message, type = 'info', durationMs = 4000) {
            const container = getOrCreateToastContainer();
            const toast = document.createElement('div');
            const icons = { success: '✅', error: '❌', info: 'ℹ️', warning: '⚠️' };
            toast.className = `toast-item toast-${type}`;
            toast.innerHTML = `
                <span class="toast-icon">${icons[type] || icons.info}</span>
                <span class="toast-message">${escapeHtml(message)}</span>
                <button class="toast-close" onclick="this.parentElement.remove()">×</button>
            `;
            container.appendChild(toast);
            requestAnimationFrame(() => {
                toast.classList.add('toast-visible');
            });
            setTimeout(() => {
                toast.classList.remove('toast-visible');
                toast.classList.add('toast-hidden');
                setTimeout(() => toast.remove(), 300);
            }, durationMs);
        },

        // ── Modal ──────────────────────────────────────────────────
        openModal: function (modalId) {
            const modal = document.getElementById(modalId);
            if (modal) {
                modal.style.display = 'flex';
                modal.setAttribute('aria-hidden', 'false');
                document.body.style.overflow = 'hidden';
            }
        },
        closeModal: function (modalId) {
            const modal = document.getElementById(modalId);
            if (modal) {
                modal.style.display = 'none';
                modal.setAttribute('aria-hidden', 'true');
                document.body.style.overflow = '';
            }
        },

        // ── Scroll to Top ──────────────────────────────────────────
        scrollToTop: function () {
            window.scrollTo({ top: 0, behavior: 'smooth' });
        },

        // ── Animate Number Counter ────────────────────────────────
        animateCounter: function (elementId, target, duration = 1000) {
            const el = document.getElementById(elementId);
            if (!el) return;
            const start = parseInt(el.textContent) || 0;
            const range = target - start;
            const increment = range / (duration / 16);
            let current = start;
            const timer = setInterval(() => {
                current += increment;
                if ((increment > 0 && current >= target) || (increment < 0 && current <= target)) {
                    el.textContent = target;
                    clearInterval(timer);
                } else {
                    el.textContent = Math.round(current);
                }
            }, 16);
        },

        // ── Focus Trap for Modals ─────────────────────────────────
        trapFocus: function (element) {
            const focusable = element.querySelectorAll('button, [href], input, select, textarea, [tabindex]:not([tabindex="-1"])');
            const first = focusable[0];
            const last = focusable[focusable.length - 1];
            element.addEventListener('keydown', function (e) {
                if (e.key !== 'Tab') return;
                if (e.shiftKey) {
                    if (document.activeElement === first) { last.focus(); e.preventDefault(); }
                } else {
                    if (document.activeElement === last) { first.focus(); e.preventDefault(); }
                }
            });
        }
    };

    // ── Scroll-to-Top Button ───────────────────────────────────────
    function initScrollToTop() {
        const btn = document.createElement('button');
        btn.id = 'scroll-top-btn';
        btn.innerHTML = '↑';
        btn.title = 'Scroll to top';
        btn.style.cssText = `
            position: fixed; bottom: 1.5rem; right: 5rem;
            width: 42px; height: 42px;
            background: var(--primary, #6366f1);
            color: #fff; border: none;
            border-radius: 50%; font-size: 1.1rem;
            cursor: pointer; opacity: 0; transition: opacity .3s, transform .3s;
            z-index: 999; display: flex; align-items: center; justify-content: center;
            box-shadow: 0 4px 12px rgba(0,0,0,.2);
        `;
        btn.onclick = () => window.scrollTo({ top: 0, behavior: 'smooth' });
        document.body.appendChild(btn);

        window.addEventListener('scroll', function () {
            btn.style.opacity = window.scrollY > 400 ? '1' : '0';
            btn.style.transform = window.scrollY > 400 ? 'translateY(0)' : 'translateY(10px)';
        });
    }

    // ── Page Transition ────────────────────────────────────────────
    function initPageTransitions() {
        document.addEventListener('blazor:navigating', function () {
            document.body.style.opacity = '0.7';
            document.body.style.transition = 'opacity .15s';
        });
        document.addEventListener('blazor:navigated', function () {
            document.body.style.opacity = '1';
        });
    }

    // ── Escape HTML helper ─────────────────────────────────────────
    function escapeHtml(text) {
        const div = document.createElement('div');
        div.appendChild(document.createTextNode(text));
        return div.innerHTML;
    }

    function getOrCreateToastContainer() {
        let container = document.getElementById('js-toast-container');
        if (!container) {
            container = document.createElement('div');
            container.id = 'js-toast-container';
            container.className = 'toast-container';
            document.body.appendChild(container);
        }
        return container;
    }

    // ── Close modal on backdrop click ─────────────────────────────
    document.addEventListener('click', function (e) {
        if (e.target.classList.contains('modal-backdrop')) {
            e.target.style.display = 'none';
            document.body.style.overflow = '';
        }
    });

    // ── Escape key closes modals ──────────────────────────────────
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') {
            document.querySelectorAll('.modal-backdrop[style*="flex"]').forEach(m => {
                m.style.display = 'none';
                document.body.style.overflow = '';
            });
        }
    });

    // ── Init ───────────────────────────────────────────────────────
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', function () {
            initScrollToTop();
            initPageTransitions();
        });
    } else {
        initScrollToTop();
        initPageTransitions();
    }
})();
