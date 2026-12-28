import { useLocale } from "next-intl";
import { useCallback } from "react";

import { resolveAcceptLanguage } from "@/lib/utils";

const DEFAULT_DATE_FORMAT_OPTIONS: Intl.DateTimeFormatOptions = {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit",
};

/**
 * Formats dates automatically using the active next-intl locale (BCP-47).
 * Uses standard date-time format options by default to avoid repetitive overrides.
 */
export const useDateFormatter = () => {
    const locale = useLocale();

    const formatDate = useCallback(
        (dateString?: string, options?: Intl.DateTimeFormatOptions) => {
            if (!dateString) return "";

            try {
                const date = new Date(dateString);
                if (isNaN(date.getTime())) return dateString;

                const bcp47Locale = resolveAcceptLanguage(locale);
                const formatOptions = options
                    ? { ...DEFAULT_DATE_FORMAT_OPTIONS, ...options }
                    : DEFAULT_DATE_FORMAT_OPTIONS;

                return new Intl.DateTimeFormat(bcp47Locale, formatOptions).format(date);
            } catch {
                return dateString;
            }
        },
        [locale],
    );

    return { formatDate };
};
