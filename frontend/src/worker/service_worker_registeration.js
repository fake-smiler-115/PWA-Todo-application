export const registerServiceWorker = async () => {
  if ("serviceWorker" in navigator) {
    try {
      const registration = await navigator.serviceWorker.register(
        "/service-worker.js",
        { scope: "/" },
      );
      console.log("Service worker registered", registration.scope);
    } catch (e) {
      console.error("Service worker registration failed", e);
    }
  }
};
