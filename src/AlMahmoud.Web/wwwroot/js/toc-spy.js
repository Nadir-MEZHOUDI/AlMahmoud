// تمييز الفصل الحالي في الفهرس الجانبي أثناء التمرير (scroll-spy).
// يعمل مع التصيير الساكن (SSR) والتنقّل المحسَّن في Blazor — بلا JS interop.
(function () {
  let handler = null;

  function dispose() {
    if (handler) {
      window.removeEventListener('scroll', handler);
      window.removeEventListener('resize', handler);
      handler = null;
    }
  }

  function init() {
    dispose();

    const links = Array.from(document.querySelectorAll('.toc-list .toc-link'))
      .filter(l => l.hash);
    if (links.length === 0) return;

    const linkFor = new Map();
    for (const link of links) {
      const id = decodeURIComponent(link.hash.slice(1));
      linkFor.set(id, link);
    }

    const sections = Array.from(document.querySelectorAll('.section-card[id]'))
      .filter(s => linkFor.has(s.id));
    if (sections.length === 0) return;

    let ticking = false;
    const update = () => {
      ticking = false;
      const line = window.innerHeight * 0.28;
      let current = sections[0];
      for (const s of sections) {
        if (s.getBoundingClientRect().top - line <= 0) current = s;
        else break;
      }
      for (const l of links) l.classList.remove('toc-link-active');
      linkFor.get(current.id)?.classList.add('toc-link-active');
    };

    handler = () => {
      if (!ticking) {
        ticking = true;
        requestAnimationFrame(update);
      }
    };

    window.addEventListener('scroll', handler, { passive: true });
    window.addEventListener('resize', handler, { passive: true });
    update();
  }

  // تمرير داخل الصفحة عند النقر على رابط الفهرس — تفويض على المستند في طور
  // الالتقاط ليصمد أمام إعادة بناء Blazor للـ DOM (الترطيب) ويسبق معالجه،
  // فلا يُعامَل الرابط كتنقّل (التوجيه التفاعلي + FocusOnNavigate يقفز للأعلى).
  document.addEventListener('click', (e) => {
    const link = e.target.closest?.('.toc-list .toc-link');
    if (!link || !link.hash) return;
    const id = decodeURIComponent(link.hash.slice(1));
    const target = document.getElementById(id);
    if (!target) return;
    e.preventDefault();
    e.stopImmediatePropagation();
    target.scrollIntoView({ behavior: 'smooth', block: 'start' });
    history.replaceState(null, '', '#' + encodeURIComponent(id));
  }, true);

  // رابط مباشر إلى سند مطويّ (/asaneed#bukhari): افتحه وانتقل إليه.
  function openTarget() {
    const target = document.getElementById(decodeURIComponent(location.hash.slice(1)));
    if (target?.matches('details.isnad') && !target.open) {
      target.open = true;
      target.scrollIntoView({ block: 'start' });
    }
  }
  window.addEventListener('hashchange', openTarget);

  // التحميل الأول (السكربت في نهاية الصفحة، فالـ DOM جاهز).
  init();
  openTarget();
  // إعادة التهيئة بعد كل تنقّل محسَّن في Blazor.
  window.Blazor?.addEventListener('enhancedload', () => { init(); openTarget(); });
})();
