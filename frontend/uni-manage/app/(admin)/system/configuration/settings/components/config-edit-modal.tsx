"use client";

import { useTranslations } from "next-intl";
import { useEffect, useState } from "react";

import {
    Button,
    Chip,
    Input,
    Label,
    Modal,
    Switch,
    TextField,
    Textarea,
    useAppToast,
} from "@/components/common";
import { useApiHandler } from "@/hooks/use-api-handler";
import { configService } from "@/services/system/config.service";
import { SystemConfigModel } from "@/types/system";

interface ConfigEditModalProps {
    isOpen: boolean;
    onOpenChange: (isOpen: boolean) => void;
    config: SystemConfigModel | null;
    onSuccess: () => void;
}

/**
 * Modal for editing a system configuration parameter value.
 * Automatically renders the appropriate input control based on the parameter dataType.
 */
export function ConfigEditModal({
    isOpen,
    onOpenChange,
    config,
    onSuccess,
}: Readonly<ConfigEditModalProps>) {
    const tCommon = useTranslations("common.global.lbl");
    const tSettings = useTranslations("system.settings");
    const toast = useAppToast();
    const { handleResponse, handleError } = useApiHandler();

    const [value, setValue] = useState("");
    const [boolValue, setBoolValue] = useState(false);
    const [validationError, setValidationError] = useState<string | undefined>(
        undefined,
    );
    const [isSaving, setIsSaving] = useState(false);

    const dataType = config?.dataType?.toUpperCase() ?? "STRING";
    const isBool = dataType === "BOOL" || dataType === "BOOLEAN";
    const isInt = dataType === "INT" || dataType === "INTEGER";
    const isJson = dataType === "JSON";

    useEffect(() => {
        if (config) {
            const raw = config.configValue ?? "";
            setValue(raw);
            setBoolValue(raw.toLowerCase() === "true");
            setValidationError(undefined);
        }
    }, [config, isOpen]);

    const handleSubmit = async () => {
        if (!config) return;
        setValidationError(undefined);

        let payloadValue: string | null = value;

        if (isBool) {
            payloadValue = boolValue ? "true" : "false";
        } else if (isInt) {
            const trimmed = value.trim();
            if (trimmed !== "" && !/^-?\d+$/.test(trimmed)) {
                setValidationError(tSettings("msg.invalidNumber"));
                return;
            }
            payloadValue = trimmed === "" ? null : trimmed;
        } else if (isJson) {
            const trimmed = value.trim();
            if (trimmed !== "") {
                try {
                    JSON.parse(trimmed);
                } catch {
                    setValidationError(tSettings("msg.invalidJson"));
                    return;
                }
            }
            payloadValue = trimmed === "" ? null : trimmed;
        }

        setIsSaving(true);
        try {
            const res = await configService.updateConfig(config.uuid, {
                configValue: payloadValue,
            });
            handleResponse(
                res,
                () => {
                    toast.success(
                        tCommon("success"),
                        tSettings("msg.updateSuccess"),
                    );
                    onOpenChange(false);
                    onSuccess();
                },
                undefined,
                undefined,
                true,
                false,
            );
        } catch (error) {
            handleError(error);
        } finally {
            setIsSaving(false);
        }
    };

    const renderValueControl = () => {
        if (isBool) {
            return (
                <div className="flex items-center justify-between rounded-lg border border-zinc-200 p-3 dark:border-zinc-700">
                    <span className="text-sm font-medium">
                        {tSettings("fields.configValue")}
                    </span>
                    <Switch
                        isSelected={boolValue}
                        onChange={setBoolValue}
                        label={
                            boolValue
                                ? tSettings("lbl.boolEnabled")
                                : tSettings("lbl.boolDisabled")
                        }
                    />
                </div>
            );
        }

        if (isInt) {
            return (
                <Input
                    type="number"
                    label={tSettings("fields.configValue")}
                    placeholder={tSettings("ph.configValue")}
                    value={value}
                    onValueChange={(val) => {
                        setValue(val);
                        setValidationError(undefined);
                    }}
                    isInvalid={Boolean(validationError)}
                    errorMessage={validationError}
                />
            );
        }

        if (isJson || value.length > 80 || value.includes("\n")) {
            return (
                <TextField isInvalid={Boolean(validationError)}>
                    <Label>{tSettings("fields.configValue")}</Label>
                    <Textarea
                        placeholder={tSettings("ph.configValue")}
                        value={value}
                        onChange={(e) => {
                            setValue(e.target.value);
                            setValidationError(undefined);
                        }}
                        rows={6}
                    />
                    {validationError && (
                        <span className="text-danger text-xs">
                            {validationError}
                        </span>
                    )}
                </TextField>
            );
        }

        return (
            <Input
                label={tSettings("fields.configValue")}
                placeholder={tSettings("ph.configValue")}
                value={value}
                onValueChange={(val) => {
                    setValue(val);
                    setValidationError(undefined);
                }}
                isInvalid={Boolean(validationError)}
                errorMessage={validationError}
            />
        );
    };

    return (
        <Modal
            isOpen={isOpen}
            onClose={() => onOpenChange(false)}
            title={tSettings("lbl.editModalTitle")}
            size="md"
            footer={
                <div className="flex w-full justify-end gap-2">
                    <Button
                        variant="ghost"
                        onPress={() => onOpenChange(false)}
                        isDisabled={isSaving}
                    >
                        {tSettings("btn.cancel")}
                    </Button>
                    <Button
                        variant="primary"
                        onPress={handleSubmit}
                        isLoading={isSaving}
                    >
                        {tSettings("btn.save")}
                    </Button>
                </div>
            }
        >
            {config && (
                <div className="flex flex-col gap-4 py-2">
                    <div className="flex flex-col gap-2 rounded-lg bg-zinc-50 p-3 dark:bg-zinc-900">
                        <div className="flex items-center justify-between gap-2">
                            <span className="font-mono text-sm font-semibold">
                                {config.configCode}
                            </span>
                            <Chip size="sm" variant="soft" color="accent">
                                {dataType}
                            </Chip>
                        </div>
                        <span className="text-sm text-foreground">
                            {config.configName}
                        </span>
                        {config.description && (
                            <p className="text-default-500 text-xs">
                                {config.description}
                            </p>
                        )}
                    </div>

                    {renderValueControl()}
                </div>
            )}
        </Modal>
    );
}
