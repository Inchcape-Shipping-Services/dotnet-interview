// Custom Swagger UI script: capture login responses and pre-authorize the UI with the returned JWT
(function () {
  // Wrap fetch to detect login responses
  const originalFetch = window.fetch;
  window.fetch = function (input, init) {
    return originalFetch(input, init).then(async resp => {
      try {
        const url = (typeof input === 'string') ? input : (input && input.url) || '';
        if (url && url.toLowerCase().endsWith('/api/authentication/login') && resp.ok) {
          const cloned = resp.clone();
          const data = await cloned.json().catch(() => null);
          const token = data && (data.token || data?.Token);
          if (token) {
            // try to set authorization in Swagger UI
            const setAuth = () => {
              try {
                if (window.ui && window.ui.authActions && typeof window.ui.authActions.authorize === 'function') {
                  window.ui.authActions.authorize({
                    Bearer: { name: 'Authorization', schema: { type: 'apiKey', in: 'header', name: 'Authorization' }, value: 'Bearer ' + token }
                  });
                } else if (window.ui && typeof window.ui.preauthorizeApiKey === 'function') {
                  window.ui.preauthorizeApiKey('Bearer', 'Bearer ' + token);
                } else {
                  // fallback: store in local storage so users can paste into Authorize
                  localStorage.setItem('swagger_bearer_token', 'Bearer ' + token);
                }
              } catch (e) {
                // ignore
              }
            };

            // attempt immediately and a little later to ensure UI is ready
            setAuth();
            setTimeout(setAuth, 1000);
          }
        }
      } catch (e) {
        // swallow
      }
      return resp;
    });
  };

  // If a token is present in localStorage (set by this script), prefill the authorize input on load
  window.addEventListener('load', function () {
    const stored = localStorage.getItem('swagger_bearer_token');
    if (stored && window.ui && typeof window.ui.preauthorizeApiKey === 'function') {
      try { window.ui.preauthorizeApiKey('Bearer', stored); } catch (e) { }
    }
  });
})();
