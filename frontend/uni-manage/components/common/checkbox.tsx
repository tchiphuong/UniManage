"use client";

import { Checkbox as HeroCheckbox, Description } from "@heroui/react";
import React from "react";

export interface CheckboxProps {
    isSelected?: boolean;
    defaultSelected?: boolean;
    onChange?: (isSelected: boolean) => void;
    label?: React.ReactNode;
    children?: React.ReactNode;
    description?: string;
    isDisabled?: boolean;
    isReadOnly?: boolean;
    variant?: "primary" | "secondary";
    name?: string;
    value?: string;
    className?: string;
}

/**
 * Checkbox Component chuẩn hóa cho dự án UniManage
 * Wrapper HeroUI v3 Checkbox với compound pattern và layout levels (primary, secondary)
 */
export function Checkbox({
    isSelected,
    defaultSelected,
    onChange,
    label,
    children,
    description,
    isDisabled = false,
    isReadOnly = false,
    variant = "primary",
    name,
    value,
    className = "",
}: Readonly<CheckboxProps>) {
    const content = children ?? label;

    return (
        <HeroCheckbox
            isSelected={isSelected}
            defaultSelected={defaultSelected}
            onChange={onChange}
            isDisabled={isDisabled}
            isReadOnly={isReadOnly}
            variant={variant}
            name={name}
            value={value}
            className={className}
        >
            <HeroCheckbox.Content>
                <HeroCheckbox.Control>
                    <HeroCheckbox.Indicator />
                </HeroCheckbox.Control>
                {content}
            </HeroCheckbox.Content>
            {description && <Description>{description}</Description>}
        </HeroCheckbox>
    );
}

export { HeroCheckbox };
