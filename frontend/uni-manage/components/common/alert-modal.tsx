"use client";

import {
    CheckCircleIcon,
    InformationCircleIcon,
    XCircleIcon,
} from "@heroicons/react/24/outline";
import { useTranslations } from "next-intl";

import { Button } from "./button";
import { Modal } from "./modal";

interface AlertModalProps {
    isOpen: boolean;
    onClose: () => void;
    title?: string;
    message: string;
    buttonText?: string;
    type?: "success" | "error" | "info" | "warning";
}

export function AlertModal({
    isOpen,
    onClose,
    title,
    message,
    buttonText,
    type = "info",
}: Readonly<AlertModalProps>) {
    const t = useTranslations("common");

    const getIcon = () => {
        switch (type) {
            case "success":
                return <CheckCircleIcon className="text-success h-6 w-6" />;
            case "error":
                return <XCircleIcon className="text-danger h-6 w-6" />;
            case "warning":
                return (
                    <InformationCircleIcon className="text-warning h-6 w-6" />
                );
            case "info":
            default:
                return (
                    <InformationCircleIcon className="text-primary h-6 w-6" />
                );
        }
    };

    const getVariant = (): "primary" | "danger" | undefined => {
        switch (type) {
            case "error":
                return "danger";
            case "success":
            case "warning":
            case "info":
            default:
                return "primary";
        }
    };

    return (
        <Modal
            isOpen={isOpen}
            onClose={onClose}
            size="sm"
            title={
                <div className="flex items-center gap-2">
                    {getIcon()}
                    <span>{title || t("alert")}</span>
                </div>
            }
            footer={
                <Button variant={getVariant()} onPress={onClose} fullWidth>
                    {buttonText || t("ok")}
                </Button>
            }
        >
            <p className="text-center text-gray-600 dark:text-gray-300">
                {message}
            </p>
        </Modal>
    );
}
