"use client";

import { useTranslations } from "next-intl";
import { useEffect, useMemo, useState } from "react";

import {
    Button,
    Input,
    Modal,
    Select,
    SelectItem,
    useAppToast,
} from "@/components/common";
import { useApiHandler } from "@/hooks/use-api-handler";
import { numberingRuleService } from "@/services/system/numbering-rule.service";
import { NumberingRuleModel } from "@/types/system";

const DATE_FORMAT_OPTIONS = [
    { id: "NONE", labelKey: "dateFormats.none", value: "" },
    { id: "yyyy", labelKey: "dateFormats.yyyy", value: "yyyy" },
    { id: "yyyyMM", labelKey: "dateFormats.yyyyMM", value: "yyyyMM" },
    { id: "yyyyMMdd", labelKey: "dateFormats.yyyyMMdd", value: "yyyyMMdd" },
    { id: "yyMM", labelKey: "dateFormats.yyMM", value: "yyMM" },
    { id: "yyMMdd", labelKey: "dateFormats.yyMMdd", value: "yyMMdd" },
] as const;

const RESET_POLICY_OPTIONS = ["none", "daily", "monthly", "yearly"] as const;

const MIN_SEQUENCE_LENGTH = 1;
const MAX_SEQUENCE_LENGTH = 12;

interface PreviewParams {
    prefix: string;
    dateFormat: string;
    separator: string;
    sequenceLength: number;
    sequenceValue: number;
}

/**
 * Formats a date using supported numbering rule date tokens.
 */
function formatDateToken(date: Date, dateFormat: string): string {
    if (!dateFormat) return "";
    const fullYear = String(date.getFullYear());
    const shortYear = fullYear.slice(-2);
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");

    return dateFormat
        .replaceAll("yyyy", fullYear)
        .replaceAll("yy", shortYear)
        .replaceAll("MM", month)
        .replaceAll("dd", day);
}

/**
 * Builds a live sample document code from the current form values.
 */
function buildSampleCode({
    prefix,
    dateFormat,
    separator,
    sequenceLength,
    sequenceValue,
}: PreviewParams): string {
    const safeLength = Math.min(
        Math.max(Number.isFinite(sequenceLength) ? sequenceLength : 4, MIN_SEQUENCE_LENGTH),
        MAX_SEQUENCE_LENGTH,
    );
    const parts: string[] = [];

    const trimmedPrefix = prefix.trim();
    if (trimmedPrefix) {
        parts.push(trimmedPrefix);
    }

    const formattedDate = formatDateToken(new Date(), dateFormat);
    if (formattedDate) {
        parts.push(formattedDate);
    }

    parts.push(String(Math.max(1, sequenceValue)).padStart(safeLength, "0"));

    return parts.join(separator);
}

interface NumberingRuleFormModalProps {
    isOpen: boolean;
    onOpenChange: (isOpen: boolean) => void;
    rule?: NumberingRuleModel | null;
    onSuccess: () => void;
}

/**
 * Modal form for creating and editing document numbering rules with live sample code preview.
 */
export function NumberingRuleFormModal({
    isOpen,
    onOpenChange,
    rule,
    onSuccess,
}: Readonly<NumberingRuleFormModalProps>) {
    const tGlobal = useTranslations("common.global.lbl");
    const tStatus = useTranslations("common.status");
    const tSys = useTranslations("system.numberingRules");
    const toast = useAppToast();
    const { handleResponse, handleError } = useApiHandler();

    const [isSaving, setIsSaving] = useState(false);
    const [ruleCode, setRuleCode] = useState("");
    const [nameVi, setNameVi] = useState("");
    const [nameEn, setNameEn] = useState("");
    const [prefix, setPrefix] = useState("");
    const [dateFormatKey, setDateFormatKey] = useState("yyyyMM");
    const [separator, setSeparator] = useState("-");
    const [sequenceLength, setSequenceLength] = useState("4");
    const [resetPolicy, setResetPolicy] = useState("monthly");
    const [status, setStatus] = useState("active");

    const isEdit = Boolean(rule);

    useEffect(() => {
        if (!isOpen) return;

        if (rule) {
            setRuleCode(rule.ruleCode);
            setNameVi(rule.nameVi);
            setNameEn(rule.nameEn ?? "");
            setPrefix(rule.prefix);
            setDateFormatKey(rule.dateFormat ? rule.dateFormat : "NONE");
            setSeparator(rule.separator);
            setSequenceLength(String(rule.sequenceLength));
            setResetPolicy(rule.resetPolicy);
            setStatus(rule.status);
        } else {
            setRuleCode("");
            setNameVi("");
            setNameEn("");
            setPrefix("");
            setDateFormatKey("yyyyMM");
            setSeparator("-");
            setSequenceLength("4");
            setResetPolicy("monthly");
            setStatus("active");
        }
    }, [rule, isOpen]);

    const resolvedDateFormat = useMemo(() => {
        const matched = DATE_FORMAT_OPTIONS.find(
            (opt) => opt.id === dateFormatKey,
        );
        return matched ? matched.value : "";
    }, [dateFormatKey]);

    const liveSampleCode = useMemo(() => {
        const parsedLength = Number.parseInt(sequenceLength, 10);
        const nextSequence = rule ? rule.currentValue + 1 : 1;

        return buildSampleCode({
            prefix,
            dateFormat: resolvedDateFormat,
            separator,
            sequenceLength: Number.isNaN(parsedLength) ? 4 : parsedLength,
            sequenceValue: nextSequence,
        });
    }, [prefix, resolvedDateFormat, separator, sequenceLength, rule]);

    const handleSubmit = async () => {
        const trimmedCode = ruleCode.trim().toUpperCase();
        const trimmedNameVi = nameVi.trim();
        const trimmedPrefix = prefix.trim();
        const parsedLength = Number.parseInt(sequenceLength, 10);

        if (!trimmedCode || !trimmedNameVi || !trimmedPrefix) {
            toast.error(tGlobal("info"), tGlobal("requiredField"));
            return;
        }

        if (
            Number.isNaN(parsedLength) ||
            parsedLength < MIN_SEQUENCE_LENGTH ||
            parsedLength > MAX_SEQUENCE_LENGTH
        ) {
            toast.error(tGlobal("info"), tSys("msg.invalidSequenceLength"));
            return;
        }

        setIsSaving(true);
        try {
            if (isEdit && rule) {
                const res = await numberingRuleService.updateRule(
                    rule.ruleCode,
                    {
                        ruleCode: rule.ruleCode,
                        nameVi: trimmedNameVi,
                        nameEn: nameEn.trim() || null,
                        prefix: trimmedPrefix,
                        dateFormat: resolvedDateFormat || null,
                        separator,
                        sequenceLength: parsedLength,
                        resetPolicy,
                        status,
                        dataRowVersion: rule.dataRowVersion,
                    },
                );

                handleResponse(res, () => {
                    toast.success(
                        tGlobal("success"),
                        tSys("msg.updateSuccess"),
                    );
                    onOpenChange(false);
                    onSuccess();
                });
            } else {
                const res = await numberingRuleService.createRule({
                    ruleCode: trimmedCode,
                    nameVi: trimmedNameVi,
                    nameEn: nameEn.trim() || null,
                    prefix: trimmedPrefix,
                    dateFormat: resolvedDateFormat || null,
                    separator,
                    sequenceLength: parsedLength,
                    resetPolicy,
                    status,
                });

                handleResponse(res, () => {
                    toast.success(
                        tGlobal("success"),
                        tSys("msg.createSuccess"),
                    );
                    onOpenChange(false);
                    onSuccess();
                });
            }
        } catch (error) {
            handleError(error);
        } finally {
            setIsSaving(false);
        }
    };

    return (
        <Modal
            isOpen={isOpen}
            onClose={() => onOpenChange(false)}
            title={isEdit ? tSys("lbl.editTitle") : tSys("lbl.createTitle")}
            size="lg"
            footer={
                <div className="flex w-full justify-end gap-2">
                    <Button
                        variant="ghost"
                        onPress={() => onOpenChange(false)}
                        isDisabled={isSaving}
                    >
                        {tSys("btn.cancel")}
                    </Button>
                    <Button
                        variant="primary"
                        onPress={handleSubmit}
                        isLoading={isSaving}
                    >
                        {tSys("btn.save")}
                    </Button>
                </div>
            }
        >
            <div className="flex flex-col gap-4 py-2">
                <div className="border-default-200 bg-default-50 flex flex-col gap-1 rounded-lg border px-4 py-3">
                    <span className="text-default-500 text-xs font-medium uppercase tracking-wider">
                        {tSys("lbl.livePreview")}
                    </span>
                    <span className="text-primary font-mono text-xl font-bold tracking-wider">
                        {liveSampleCode}
                    </span>
                    <span className="text-default-400 text-xs">
                        {tSys("lbl.previewHint")}
                    </span>
                </div>

                <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                    <Input
                        id="ruleCode"
                        label={tSys("fields.ruleCode")}
                        placeholder={tSys("ph.ruleCode")}
                        value={ruleCode}
                        onChange={(e) => setRuleCode(e.target.value)}
                        disabled={isEdit}
                        isRequired
                    />

                    <Input
                        id="prefix"
                        label={tSys("fields.prefix")}
                        placeholder={tSys("ph.prefix")}
                        value={prefix}
                        onChange={(e) => setPrefix(e.target.value)}
                        isRequired
                    />
                </div>

                <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                    <Input
                        id="nameVi"
                        label={tSys("fields.nameVi")}
                        placeholder={tSys("ph.nameVi")}
                        value={nameVi}
                        onChange={(e) => setNameVi(e.target.value)}
                        isRequired
                    />

                    <Input
                        id="nameEn"
                        label={tSys("fields.nameEn")}
                        placeholder={tSys("ph.nameEn")}
                        value={nameEn}
                        onChange={(e) => setNameEn(e.target.value)}
                    />
                </div>

                <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
                    <Select
                        label={tSys("fields.dateFormat")}
                        selectedKey={dateFormatKey}
                        onSelectionChange={(key) => {
                            if (key !== null) setDateFormatKey(String(key));
                        }}
                    >
                        {DATE_FORMAT_OPTIONS.map((option) => (
                            <SelectItem
                                key={option.id}
                                id={option.id}
                                textValue={tSys(option.labelKey)}
                            >
                                {tSys(option.labelKey)}
                            </SelectItem>
                        ))}
                    </Select>

                    <Input
                        id="separator"
                        label={tSys("fields.separator")}
                        placeholder={tSys("ph.separator")}
                        value={separator}
                        onChange={(e) => setSeparator(e.target.value)}
                    />

                    <Input
                        id="sequenceLength"
                        type="number"
                        min={MIN_SEQUENCE_LENGTH}
                        max={MAX_SEQUENCE_LENGTH}
                        label={tSys("fields.sequenceLength")}
                        placeholder={tSys("ph.sequenceLength")}
                        value={sequenceLength}
                        onChange={(e) => setSequenceLength(e.target.value)}
                        isRequired
                    />
                </div>

                <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                    <Select
                        label={tSys("fields.resetPolicy")}
                        selectedKey={resetPolicy}
                        onSelectionChange={(key) => {
                            if (key !== null) setResetPolicy(String(key));
                        }}
                    >
                        {RESET_POLICY_OPTIONS.map((policy) => (
                            <SelectItem
                                key={policy}
                                id={policy}
                                textValue={tSys(`resetPolicies.${policy}`)}
                            >
                                {tSys(`resetPolicies.${policy}`)}
                            </SelectItem>
                        ))}
                    </Select>

                    <Select
                        label={tSys("fields.status")}
                        selectedKey={status}
                        onSelectionChange={(key) => {
                            if (key !== null) setStatus(String(key));
                        }}
                    >
                        <SelectItem id="active" textValue={tStatus("active")}>
                            {tStatus("active")}
                        </SelectItem>
                        <SelectItem
                            id="inactive"
                            textValue={tStatus("inactive")}
                        >
                            {tStatus("inactive")}
                        </SelectItem>
                    </Select>
                </div>
            </div>
        </Modal>
    );
}
