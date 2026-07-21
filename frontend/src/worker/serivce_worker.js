const CACHE_NAME = "offline_cache";
const ASSETS = ["/", "/index.html"];

self.addEventListener("install", (event) => {
  console.log("Installing the worker");

  event.waitUntil(
    caches
      .open(CACHE_NAME)
      .then((cache) => cache.addAll(ASSETS))
      .then(() => self.skipWaiting()),
  );
});

self.addEventListener("activate", (event) => {
  event.waitUntil(self.clients.claim());
});

self.addEventListener("fetch", (event) => {
  // if (event.request.method !== "GET") {
  //   return;
  // }
  console.log("service worker called");

  event.respondWith(
    fetch(event.request)
      .then((response) => {
        const responseClone = response.clone();
        caches.open(CACHE_NAME).then((cache) => {
          cache.put(event.request, responseClone);
        });
        return response;
      })
      .catch(() =>
        caches
          .match(event.request)
          .then(
            (cachedResponse) => cachedResponse || caches.match("/index.html"),
          ),
      ),
  );
});
