"use client";

import {
    MagnifyingGlassIcon,
    PencilSquareIcon,
    PlusIcon,
    TrashIcon,
} from "@heroicons/react/24/outline";
import { useTranslations } from "next-intl";

import {
    Button,
    Chip,
    Input,
    Select,
    SelectItem,
    Table,
    TableAction,
    TableColumn,
} from "@/components/common";
import { useDateFormatter } from "@/hooks/use-date-formatter";
import { NumberingRuleModel } from "@/types/system";

const RESET_POLICY_OPTIONS = ["none", "daily", "monthly", "yearly"] as const;

interface NumberingRuleListProps {
    rules: NumberingRuleModel[];
    isLoading: boolean;
    page: number;
    pageSize: number;
    total: number;
    keyword: string;
    status: string;
    resetPolicy: string;
    onKeywordChange: (value: string) => void;
    onStatusChange: (value: string) => void;
    onResetPolicyChange: (value: string) => void;
    onPageChange: (page: number) => void;
    onAdd: () => void;
    onEdit: (rule: NumberingRuleModel) => void;
    onDelete: (ruleCode: string) => void;
}

/**
 * Displays the searchable, filterable, and paginated list of document numbering rules.
 */
export function NumberingRuleList({
    rules,
    isLoading,
    page,
    pageSize,
    total,
    keyword,
    status,
    resetPolicy,
    onKeywordChange,
    onStatusChange,
    onResetPolicyChange,
    onPageChange,
    onAdd,
    onEdit,
    onDelete,
}: Readonly<NumberingRuleListProps>) {
    const tCommon = useTranslations("common");
    const tStatus = useTranslations("common.status");
    const tGlobal = useTranslations("common.global.lbl");
    const tSys = useTranslations("system.numberingRules");
    const { formatDate } = useDateFormatter();

    const getResetPolicyLabel = (policy: string): string => {
        const normalized = policy?.toLowerCase();
        if (
            RESET_POLICY_OPTIONS.includes(
                normalized as (typeof RESET_POLICY_OPTIONS)[number],
            )
        ) {
            return tSys(`resetPolicies.${normalized}`);
        }
        return policy;
    };

    const columns: TableColumn<NumberingRuleModel>[] = [
        {
            key: "ruleCode",
            label: tSys("fields.ruleCode"),
            render: (item) => (
                <span className="font-semibold text-foreground">
                    {item.ruleCode}
                </span>
            ),
        },
        {
            key: "displayName",
            label: tSys("fields.displayName"),
            render: (item) => item.displayName || item.nameVi || "-",
        },
        {
            key: "sampleCode",
            label: tSys("fields.sampleCode"),
            render: (item) => (
                <Chip size="sm" variant="soft" color="accent">
                    <span className="font-mono font-semibold tracking-wide">
                        {item.sampleCode}
                    </span>
                </Chip>
            ),
        },
        {
            key: "resetPolicy",
            label: tSys("fields.resetPolicy"),
            render: (item) => getResetPolicyLabel(item.resetPolicy),
        },
        {
            key: "currentValue",
            label: tSys("fields.currentValue"),
            align: "end",
            render: (item) => (
                <span className="font-mono text-sm tabular-nums">
                    {item.currentValue}
                </span>
            ),
        },
        {
            key: "status",
            label: tSys("fields.status"),
            align: "center",
            render: (item) => {
                const isActive = item.status?.toLowerCase() === "active";
                return (
                    <Chip
                        size="sm"
                        variant="soft"
                        color={isActive ? "success" : "default"}
                    >
                        {isActive ? tStatus("active") : tStatus("inactive")}
                    </Chip>
                );
            },
        },
        {
            key: "updatedAt",
            label: tSys("fields.updatedAt"),
            render: (item) =>
                item.updatedAt ? formatDate(item.updatedAt) : "-",
        },
    ];

    const actions: TableAction<NumberingRuleModel>[] = [
        {
            key: "edit",
            label: tSys("btn.edit"),
            icon: <PencilSquareIcon className="h-4 w-4" />,
            onClick: onEdit,
        },
        {
            key: "delete",
            label: tSys("btn.delete"),
            icon: <TrashIcon className="h-4 w-4" />,
            color: "danger",
            onClick: (item) => onDelete(item.ruleCode),
        },
    ];

    return (
        <div className="flex flex-col gap-4">
            <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                <div className="flex flex-1 flex-col gap-3 sm:flex-row sm:items-center">
                    <div className="w-full sm:max-w-72">
                        <Input
                            aria-label={tSys("ph.search")}
                            placeholder={tSys("ph.search")}
                            value={keyword}
                            onChange={(e) => onKeywordChange(e.target.value)}
                            startContent={
                                <MagnifyingGlassIcon className="text-default-400 h-4 w-4" />
                            }
                        />
                    </div>

                    <div className="w-full sm:max-w-44">
                        <Select
                            aria-label={tSys("fields.status")}
                            placeholder={tSys("fields.status")}
                            selectedKey={status}
                            onSelectionChange={(key) => {
                                onStatusChange(key ? String(key) : "");
                            }}
                        >
                            <SelectItem id="" textValue={tGlobal("all")}>
                                {tGlobal("all")}
                            </SelectItem>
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

                    <div className="w-full sm:max-w-48">
                        <Select
                            aria-label={tSys("fields.resetPolicy")}
                            placeholder={tSys("fields.resetPolicy")}
                            selectedKey={resetPolicy}
                            onSelectionChange={(key) => {
                                onResetPolicyChange(key ? String(key) : "");
                            }}
                        >
                            <SelectItem id="" textValue={tGlobal("all")}>
                                {tGlobal("all")}
                            </SelectItem>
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
                    </div>
                </div>

                <Button
                    variant="primary"
                    onPress={onAdd}
                    startContent={<PlusIcon className="h-4 w-4" />}
                >
                    {tSys("btn.add")}
                </Button>
            </div>

            <Table<NumberingRuleModel>
                aria-label={tSys("title")}
                items={rules}
                columns={columns}
                getRowKey={(item) => item.ruleCode}
                isLoading={isLoading}
                emptyContent={tCommon("msg.noData")}
                actions={actions}
                pagination={{
                    page,
                    pageSize,
                    total,
                    onPageChange,
                }}
            />
        </div>
    );
}
