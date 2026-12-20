(function () {
    const originalFetch = window.fetch;

    window.fetch = async function (...args) {
        const response = await originalFetch.apply(this, args);

        try {
            const url = (typeof args[0] === "string" ? args[0] : args[0]?.url || "").toLowerCase();

            // Automatically apply the JWT after Login, Register, or Refresh succeeds
            if (
                response.ok &&
                (url.includes("/api/auth/login") ||
                    url.includes("/api/auth/register") ||
                    url.includes("/api/auth/refresh"))
            ) {
                const data = await response.clone().json();
                if (data && data.token && window.ui) {
                    window.ui.preauthorizeApiKey("Bearer", data.token);
                    console.log("[Swagger Auto-Auth] Bearer token applied.");
                }
            }

            // Automatically clear the token after Logout succeeds
            if (response.ok && url.includes("/api/auth/logout") && window.ui) {
                window.ui.authActions.logout(["Bearer"]);
                console.log("[Swagger Auto-Auth] Bearer token cleared.");
            }
        } catch (err) {
            // Never break normal Swagger requests if something unexpected happens
            console.warn("[Swagger Auto-Auth] Skipped:", err);
        }

        return response;
    };
})();