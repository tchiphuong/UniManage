"use client";

import {
    ArrowPathIcon,
    MagnifyingGlassIcon,
    PencilSquareIcon,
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
import { SystemConfigModel } from "@/types/system";

interface ConfigListProps {
    configs: SystemConfigModel[];
    isLoading: boolean;
    page: number;
    pageSize: number;
    total: number;
    keyword: string;
    dataType: string;
    onKeywordChange: (value: string) => void;
    onDataTypeChange: (value: string) => void;
    onPageChange: (page: number) => void;
    onRefresh: () => void;
    onEdit: (config: SystemConfigModel) => void;
}

/**
 * Displays a searchable, filterable, server-paginated table of system configuration parameters.
 */
export function ConfigList({
    configs,
    isLoading,
    page,
    pageSize,
    total,
    keyword,
    dataType,
    onKeywordChange,
    onDataTypeChange,
    onPageChange,
    onRefresh,
    onEdit,
}: Readonly<ConfigListProps>) {
    const tCommon = useTranslations("common");
    const tSettings = useTranslations("system.settings");
    const { formatDate } = useDateFormatter();

    const formatConfigValue = (item: SystemConfigModel) => {
        if (item.configValue === null || item.configValue === "") {
            return (
                <span className="text-default-400 italic">
                    {tSettings("lbl.emptyValue")}
                </span>
            );
        }

        const normalizedType = item.dataType?.toUpperCase();
        if (normalizedType === "BOOL" || normalizedType === "BOOLEAN") {
            const isTrue = item.configValue.toLowerCase() === "true";
            return (
                <Chip
                    size="sm"
                    variant="soft"
                    color={isTrue ? "success" : "default"}
                >
                    {isTrue
                        ? tSettings("lbl.boolEnabled")
                        : tSettings("lbl.boolDisabled")}
                </Chip>
            );
        }

        return (
            <span className="line-clamp-2 max-w-xs break-all font-mono text-sm">
                {item.configValue}
            </span>
        );
    };

    const columns: TableColumn<SystemConfigModel>[] = [
        {
            key: "configCode",
            label: tSettings("fields.configCode"),
            render: (item) => (
                <div className="flex flex-col gap-0.5">
                    <span className="font-mono text-sm font-medium text-foreground">
                        {item.configCode}
                    </span>
                    <span className="text-default-500 text-xs">
                        {item.configName}
                    </span>
                </div>
            ),
        },
        {
            key: "configValue",
            label: tSettings("fields.configValue"),
            render: (item) => formatConfigValue(item),
        },
        {
            key: "dataType",
            label: tSettings("fields.dataType"),
            align: "center",
            render: (item) => (
                <Chip size="sm" variant="soft" color="accent">
                    {item.dataType || "-"}
                </Chip>
            ),
        },
        {
            key: "isSystem",
            label: tSettings("fields.isSystem"),
            align: "center",
            render: (item) => (
                <Chip
                    size="sm"
                    variant="soft"
                    color={item.isSystem ? "warning" : "default"}
                >
                    {item.isSystem
                        ? tSettings("lbl.systemBadge")
                        : tSettings("lbl.customBadge")}
                </Chip>
            ),
        },
        {
            key: "description",
            label: tSettings("fields.description"),
            render: (item) => (
                <span className="text-default-500 line-clamp-2 max-w-xs text-sm">
                    {item.description || "-"}
                </span>
            ),
        },
        {
            key: "updatedAt",
            label: tSettings("fields.updatedAt"),
            render: (item) => (
                <div className="flex flex-col gap-0.5 text-xs">
                    <span>
                        {item.updatedAt
                            ? formatDate(item.updatedAt)
                            : "-"}
                    </span>
                    {item.updatedBy && (
                        <span className="text-default-400">
                            {item.updatedBy}
                        </span>
                    )}
                </div>
            ),
        },
    ];

    const actions: TableAction<SystemConfigModel>[] = [
        {
            key: "edit",
            label: tSettings("btn.edit"),
            icon: <PencilSquareIcon className="h-4 w-4" />,
            onClick: onEdit,
        },
    ];

    return (
        <div className="flex w-full flex-col gap-4">
            <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                <div className="flex flex-1 flex-col gap-3 sm:flex-row sm:items-center">
                    <div className="w-full sm:max-w-80">
                        <Input
                            aria-label={tSettings("ph.search")}
                            placeholder={tSettings("ph.search")}
                            value={keyword}
                            onValueChange={onKeywordChange}
                            startContent={
                                <MagnifyingGlassIcon className="text-default-400 h-4 w-4" />
                            }
                        />
                    </div>

                    <div className="w-full sm:max-w-52">
                        <Select
                            aria-label={tSettings("filters.dataType")}
                            placeholder={tSettings("filters.dataType")}
                            selectedKey={dataType}
                            onSelectionChange={(key) => {
                                onDataTypeChange(key ? String(key) : "");
                            }}
                        >
                            <SelectItem
                                id=""
                                textValue={tSettings("filters.allTypes")}
                            >
                                {tSettings("filters.allTypes")}
                            </SelectItem>
                            <SelectItem
                                id="STRING"
                                textValue={tSettings("filters.typeString")}
                            >
                                {tSettings("filters.typeString")}
                            </SelectItem>
                            <SelectItem
                                id="INT"
                                textValue={tSettings("filters.typeInt")}
                            >
                                {tSettings("filters.typeInt")}
                            </SelectItem>
                            <SelectItem
                                id="BOOL"
                                textValue={tSettings("filters.typeBool")}
                            >
                                {tSettings("filters.typeBool")}
                            </SelectItem>
                            <SelectItem
                                id="JSON"
                                textValue={tSettings("filters.typeJson")}
                            >
                                {tSettings("filters.typeJson")}
                            </SelectItem>
                        </Select>
                    </div>
                </div>

                <Button
                    variant="outline"
                    onPress={onRefresh}
                    isDisabled={isLoading}
                >
                    <ArrowPathIcon className="h-4 w-4" />
                    {tSettings("btn.refresh")}
                </Button>
            </div>

            <Table<SystemConfigModel>
                aria-label={tSettings("tabs.parameters")}
                items={configs}
                columns={columns}
                getRowKey={(item) => item.uuid}
                isLoading={isLoading}
                emptyContent={tCommon("global.lbl.noResults")}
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
