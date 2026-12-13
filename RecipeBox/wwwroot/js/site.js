// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

(function () {
    "use strict";

    function updateLikeButtons(recipeId, isLiked, likesCount) {
        const buttons = document.querySelectorAll(
            `.js-recipe-like-btn[data-recipe-id="${CSS.escape(String(recipeId))}"]`
        );

        const likeWord = likesCount === 1 ? "like" : "likes";

        buttons.forEach(function (btn) {
            btn.classList.toggle("btn-danger", isLiked);
            btn.classList.toggle("is-liked", isLiked);
            btn.classList.toggle("btn-outline-danger", !isLiked);
            btn.setAttribute("aria-pressed", isLiked ? "true" : "false");

            const title = btn.dataset.recipeTitle || "recipe";
            const actionLabel = isLiked ? "Unlike" : "Like";
            btn.setAttribute("aria-label", `${actionLabel} ${title} (${likesCount} ${likeWord})`);
            btn.setAttribute("title", isLiked ? "Unlike recipe" : "Like recipe");

            const countEl = btn.querySelector(".js-like-count");
            if (countEl) {
                countEl.textContent = String(likesCount);
            }

            const heartPath = btn.querySelector(".js-like-heart-path");
            if (heartPath) {
                heartPath.setAttribute("fill", isLiked ? "currentColor" : "none");
            }
        });
    }

    document.addEventListener("submit", async function (event) {
        const form = event.target.closest(".js-recipe-like-form");
        if (!form) {
            return;
        }

        const button = form.querySelector(".js-recipe-like-btn");
        if (!button) {
            return;
        }

        event.preventDefault();

        if (button.disabled) {
            return;
        }

        button.disabled = true;

        try {
            const response = await fetch(form.action, {
                method: "POST",
                body: new FormData(form),
                headers: {
                    "X-Requested-With": "XMLHttpRequest",
                    "Accept": "application/json"
                },
                credentials: "same-origin"
            });

            if (response.redirected) {
                const currentReturnUrl = encodeURIComponent(window.location.pathname + window.location.search);
                window.location.href = `/Identity/Account/Login?ReturnUrl=${currentReturnUrl}`;
                return;
            }

            if (!response.ok) {
                if (response.status === 401) {
                    const currentReturnUrl = encodeURIComponent(window.location.pathname + window.location.search);
                    window.location.href = `/Identity/Account/Login?ReturnUrl=${currentReturnUrl}`;
                }
                return;
            }

            const contentType = response.headers.get("content-type") || "";
            if (!contentType.includes("application/json")) {
                return;
            }

            const data = await response.json();
            if (typeof data.recipeId !== "undefined") {
                updateLikeButtons(data.recipeId, Boolean(data.isLiked), Number(data.likesCount) || 0);
            }
        } catch (err) {
            console.error("Failed to toggle recipe like:", err);
        } finally {
            button.disabled = false;
        }
    });

    function syncSavedCollectionsToggleAll(container) {
        if (!container) {
            return;
        }

        const toggleAllBtn = container.querySelector(".js-saved-collections-toggle-all");
        if (!toggleAllBtn) {
            return;
        }

        const toggles = Array.from(container.querySelectorAll(".js-saved-collection-toggle"));
        const allExpanded = toggles.length > 0 && toggles.every(function (btn) {
            return btn.getAttribute("aria-expanded") === "true";
        });

        toggleAllBtn.textContent = allExpanded ? "Collapse all" : "Expand all";
        toggleAllBtn.setAttribute("aria-expanded", allExpanded ? "true" : "false");
    }

    document.addEventListener("click", function (event) {
        const toggleAllBtn = event.target.closest(".js-saved-collections-toggle-all");
        if (!toggleAllBtn || !window.bootstrap || !window.bootstrap.Collapse) {
            return;
        }

        const container = toggleAllBtn.closest(".js-saved-collections-container");
        if (!container) {
            return;
        }

        const toggles = Array.from(container.querySelectorAll(".js-saved-collection-toggle"));
        const allExpanded = toggles.length > 0 && toggles.every(function (btn) {
            return btn.getAttribute("aria-expanded") === "true";
        });

        const panels = container.querySelectorAll(".js-saved-collection-collapse");
        panels.forEach(function (panel) {
            const instance = window.bootstrap.Collapse.getOrCreateInstance(panel, { toggle: false });
            if (allExpanded) {
                instance.hide();
            } else {
                instance.show();
            }
        });

        syncSavedCollectionsToggleAll(container);
    });

    ["show.bs.collapse", "hide.bs.collapse", "shown.bs.collapse", "hidden.bs.collapse"].forEach(function (eventName) {
        document.addEventListener(eventName, function (event) {
            const panel = event.target;
            if (!panel || !panel.classList || !panel.classList.contains("js-saved-collection-collapse")) {
                return;
            }

            const container = panel.closest(".js-saved-collections-container");
            if (!container) {
                return;
            }

            if (eventName === "show.bs.collapse" || eventName === "hide.bs.collapse") {
                queueMicrotask(function () {
                    syncSavedCollectionsToggleAll(container);
                });
            } else {
                syncSavedCollectionsToggleAll(container);
            }
        });
    });
})();
