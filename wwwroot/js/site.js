(function () {
  const THEME_KEY = 'freeaihub-theme';
  const BYOP_KEY = 'freeaihub-pollinations-key';

  function applyTheme(theme) {
    document.documentElement.setAttribute('data-bs-theme', theme);
    const icon = document.getElementById('theme-toggle-icon');
    if (icon) {
      icon.className = theme === 'dark' ? 'bi bi-sun-fill' : 'bi bi-moon-stars-fill';
    }
  }

  const savedTheme = localStorage.getItem(THEME_KEY) ||
    (window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');
  applyTheme(savedTheme);

  document.addEventListener('DOMContentLoaded', () => {
    applyTheme(document.documentElement.getAttribute('data-bs-theme') || 'light');

    const toggleBtn = document.getElementById('theme-toggle-btn');
    if (toggleBtn) {
      toggleBtn.addEventListener('click', () => {
        const current = document.documentElement.getAttribute('data-bs-theme') || 'light';
        const next = current === 'dark' ? 'light' : 'dark';
        localStorage.setItem(THEME_KEY, next);
        applyTheme(next);
      });
    }

    // BYOP key indicator
    const byopInput = document.getElementById('byop-key-input');
    const byopStatus = document.getElementById('byop-status-badge');
    const saveByopBtn = document.getElementById('byop-save-btn');
    const clearByopBtn = document.getElementById('byop-clear-btn');

    function refreshByopBadge() {
      const k = localStorage.getItem(BYOP_KEY);
      if (byopStatus) {
        if (k) {
          byopStatus.textContent = 'BYOP Key Connected';
          byopStatus.className = 'badge bg-success-subtle text-success';
        } else {
          byopStatus.textContent = 'Server / Free Tier';
          byopStatus.className = 'badge bg-secondary-subtle text-secondary';
        }
      }
    }

    if (byopInput) {
      byopInput.value = localStorage.getItem(BYOP_KEY) || '';
    }
    refreshByopBadge();

    if (saveByopBtn && byopInput) {
      saveByopBtn.addEventListener('click', () => {
        const val = byopInput.value.trim();
        if (val) {
          localStorage.setItem(BYOP_KEY, val);
        } else {
          localStorage.removeItem(BYOP_KEY);
        }
        refreshByopBadge();
      });
    }

    if (clearByopBtn && byopInput) {
      clearByopBtn.addEventListener('click', () => {
        byopInput.value = '';
        localStorage.removeItem(BYOP_KEY);
        refreshByopBadge();
      });
    }
  });

  window.FreeAIHub = {
    getAntiForgeryToken: function () {
      const el = document.querySelector('input[name="__RequestVerificationToken"]');
      return el ? el.value : '';
    },
    getHeaders: function () {
      const headers = {
        'Content-Type': 'application/json',
        'RequestVerificationToken': this.getAntiForgeryToken()
      };
      const byop = localStorage.getItem(BYOP_KEY);
      if (byop) {
        headers['X-Pollinations-Key'] = byop;
      }
      return headers;
    },
    copyText: async function (text, buttonEl) {
      if (!text) return;
      try {
        await navigator.clipboard.writeText(text);
        if (buttonEl) {
          const orig = buttonEl.innerHTML;
          buttonEl.innerHTML = '<i class="bi bi-check2 me-1"></i>Copied!';
          setTimeout(() => { buttonEl.innerHTML = orig; }, 1600);
        }
      } catch {
        alert('Unable to copy automatically. Please select and copy manually.');
      }
    },
    downloadText: function (filename, text) {
      const blob = new Blob([text], { type: 'text/plain;charset=utf-8' });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = filename;
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      setTimeout(() => URL.revokeObjectURL(url), 1000);
    },
    downloadPdfFromText: function (filename, title, text) {
      if (!window.jspdf || !window.jspdf.jsPDF) {
        alert('PDF library is still loading. Please try again in a moment.');
        return;
      }
      const { jsPDF } = window.jspdf;
      const doc = new jsPDF({ unit: 'pt', format: 'a4' });
      const margin = 44;
      const maxWidth = doc.internal.pageSize.getWidth() - margin * 2;
      const pageHeight = doc.internal.pageSize.getHeight();
      let y = margin;

      doc.setFont('helvetica', 'bold');
      doc.setFontSize(15);
      doc.text(title || 'FreeAIHub Script', margin, y);
      y += 24;

      doc.setFont('helvetica', 'normal');
      doc.setFontSize(11);
      const lines = doc.splitTextToSize(text, maxWidth);
      for (const line of lines) {
        if (y + 16 > pageHeight - margin) {
          doc.addPage();
          y = margin;
        }
        doc.text(line, margin, y);
        y += 16;
      }
      doc.save(filename);
    }
  };
})();
