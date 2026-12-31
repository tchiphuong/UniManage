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
    isInvalid?: boolean;
    variant?: "primary" | "secondary";
    name?: string;
    value?: string;
    className?: string;
}

/**
 * Base Checkbox wrapper supporting both simplified props (label) and HeroUI v3 compound children.
 */
function CheckboxBase({
    isSelected,
    defaultSelected,
    onChange,
    label,
    children,
    description,
    isDisabled = false,
    isReadOnly = false,
    isInvalid = false,
    variant = "primary",
    name,
    value,
    className = "",
}: Readonly<CheckboxProps>) {
    const hasCompoundChildren = React.Children.toArray(children).some(
        (child) =>
            React.isValidElement(child) &&
            (child.type === HeroCheckbox.Content ||
                child.type === HeroCheckbox.Control),
    );

    const content = children ?? label;

    return (
        <HeroCheckbox
            isSelected={isSelected}
            defaultSelected={defaultSelected}
            onChange={onChange}
            isDisabled={isDisabled}
            isReadOnly={isReadOnly}
            isInvalid={isInvalid}
            variant={variant}
            name={name}
            value={value}
            className={className}
        >
            {hasCompoundChildren ? (
                children
            ) : (
                <>
                    <HeroCheckbox.Content>
                        <HeroCheckbox.Control>
                            <HeroCheckbox.Indicator />
                        </HeroCheckbox.Control>
                        {content}
                    </HeroCheckbox.Content>
                    {description && <Description>{description}</Description>}
                </>
            )}
        </HeroCheckbox>
    );
}

/**
 * Standardized Checkbox wrapper with HeroUI v3 compound sub-components attached.
 */
export const Checkbox = Object.assign(CheckboxBase, {
    Content: HeroCheckbox.Content,
    Control: HeroCheckbox.Control,
    Indicator: HeroCheckbox.Indicator,
});

export { HeroCheckbox };
