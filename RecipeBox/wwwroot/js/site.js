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
})();
