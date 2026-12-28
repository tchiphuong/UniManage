/* eslint-disable @typescript-eslint/no-explicit-any */
import type { ClassValue } from "clsx";
import clsx from "clsx";

import { getLocaleCookie } from "./cookies";

/**
 * Utility to merge Tailwind CSS classes
 */
export function cn(...inputs: ClassValue[]) {
    return clsx(inputs);
}

/**
 * Format Vietnamese currency
 */
export function formatCurrency(amount: number): string {
    return new Intl.NumberFormat("vi-VN", {
        style: "currency",
        currency: "VND",
    }).format(amount);
}

/**
 * Format date
 */
export function formatDate(
    date: string | Date,
    format: "short" | "long" = "short",
): string {
    const d = typeof date === "string" ? new Date(date) : date;

    if (format === "short") {
        return d.toLocaleDateString("vi-VN");
    }

    return d.toLocaleDateString("vi-VN", {
        year: "numeric",
        month: "long",
        day: "numeric",
    });
}

/**
 * Validate email
 */
export function isValidEmail(email: string): boolean {
    const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    return emailRegex.test(email);
}

/**
 * Validate Vietnamese phone number
 */
export function isValidPhoneNumber(phone: string): boolean {
    const phoneRegex = /^(0|\+84)[35789]\d{8}$/;
    return phoneRegex.test(phone.replace(/\s/g, ""));
}

/**
 * Debounce function
 */
export function debounce<T extends (...args: any[]) => any>(
    func: T,
    wait: number,
): (...args: Parameters<T>) => void {
    let timeout: NodeJS.Timeout;
    return (...args: Parameters<T>) => {
        clearTimeout(timeout);
        timeout = setTimeout(() => func(...args), wait);
    };
}

/**
 * Common utility to extract meaningful error messages from the backend API responses
 */
export function handleApiError(
    err: any,
    defaultMessage = "An error occurred",
): string {
    // Handle both Axios errors (err.response.data) and direct API responses (err)
    const responseData = err?.response?.data || err;

    if (responseData) {
        if (responseData.errors && responseData.errors.length > 0) {
            const firstError = responseData.errors[0];
            if (typeof firstError === "string") {
                return firstError;
            } else if (
                firstError &&
                typeof firstError === "object" &&
                "messages" in firstError &&
                firstError.messages.length > 0
            ) {
                return firstError.messages[0];
            }
        }
        if (responseData.message) {
            return responseData.message;
        }
    }

    return err?.message || defaultMessage;
}

/**
 * Decode JWT token and extract username
 * Shared utility for hooks that need user info from token
 */
export function getTokenUsername(
    token: string | null | undefined,
): string | null {
    try {
        if (!token) return null;
        const payload = JSON.parse(atob(token.split(".")[1]));
        return payload.sub || payload.username || null;
    } catch {
        return null;
    }
}

/**
 * Resolves any locale identifier (e.g. "vi", "en", "ja", "vi-VN") into a standard BCP-47 tag with region (e.g. "vi-VN", "en-US", "ja-JP").
 * Uses dynamic Intl.Locale resolution without hardcoding static language maps.
 */
export function resolveAcceptLanguage(rawLocale?: string | null): string {
    if (!rawLocale || typeof rawLocale !== "string") return "vi-VN";
    const clean = rawLocale.trim();
    if (!clean) return "vi-VN";

    // If already in tag-region format (e.g. vi-VN, en-US, zh-TW, pt-BR)
    if (clean.includes("-") || clean.includes("_")) {
        const parts = clean.replace("_", "-").split("-");
        if (parts.length >= 2) {
            return `${parts[0].toLowerCase()}-${parts[1].toUpperCase()}`;
        }
    }

    // Dynamic resolution via standard JavaScript Intl.Locale API (BCP-47 / Unicode CLDR)
    try {
        const maximized = new Intl.Locale(clean).maximize();
        if (maximized.region) {
            return `${maximized.language.toLowerCase()}-${maximized.region.toUpperCase()}`;
        }
        return maximized.language.toLowerCase();
    } catch {
        return clean;
    }
}

/**
 * Gets the current active locale from client runtime (Cookie -> HTML lang -> localStorage -> navigator -> fallback).
 */
export function getCurrentClientLocale(): string {
    if (typeof window === "undefined") {
        return "vi";
    }

    // 1. Check cookie "locale" set by LanguageSwitcher / middleware
    const cookieLocale = getLocaleCookie();
    if (cookieLocale) {
        return cookieLocale;
    }

    // 2. Check <html lang="..."> attribute set by RootLayout
    const docLang = document.documentElement.lang;
    if (docLang) {
        return docLang;
    }

    // 3. Check localStorage
    try {
        const localLocale = localStorage.getItem("locale");
        if (localLocale) return localLocale;
    } catch {
        // Ignore localStorage error if cookies/storage blocked
    }

    // 4. Fallback to navigator.language or default
    return navigator.language || "vi";
}

/**
 * Returns the resolved Accept-Language header value for API requests.
 */
export function getAcceptLanguageHeader(): string {
    const currentLocale = getCurrentClientLocale();
    return resolveAcceptLanguage(currentLocale);
}
