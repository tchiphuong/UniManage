"use client";

import { Breadcrumbs } from "@heroui/react";

export interface BreadcrumbItem {
    label: string;
    href?: string;
}

export interface BreadcrumbProps {
    items: BreadcrumbItem[];
}

/**
 * Breadcrumb wrapper built on HeroUI v3 Breadcrumbs compound component.
 */
export function Breadcrumb({ items }: Readonly<BreadcrumbProps>) {
    return (
        <Breadcrumbs aria-label="Breadcrumb">
            {items.map((item, index) => (
                <Breadcrumbs.Item
                    key={`${item.label}-${index}`}
                    href={index < items.length - 1 ? item.href : undefined}
                >
                    {item.label}
                </Breadcrumbs.Item>
            ))}
        </Breadcrumbs>
    );
}
