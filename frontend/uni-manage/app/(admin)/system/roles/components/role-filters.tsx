"use client";

import { MagnifyingGlassIcon, PlusIcon } from "@heroicons/react/24/outline";
import { useTranslations } from "next-intl";

import { Button, Input, Select, SelectItem } from "@/components/common";

interface RoleFiltersProps {
    keyword: string;
    onKeywordChange: (val: string) => void;
    status: string;
    onStatusChange: (val: string) => void;
    onAdd: () => void;
}

export function RoleFilters({
    keyword,
    onKeywordChange,
    status,
    onStatusChange,
    onAdd,
}: Readonly<RoleFiltersProps>) {
    const tCommon = useTranslations("common.global.lbl");
    const tSys = useTranslations("system.roles");
    const tStatus = useTranslations("common.status");

    return (
        <div className="mb-4 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
            <div className="flex flex-1 flex-col gap-3 sm:flex-row sm:items-center">
                <div className="w-full sm:max-w-72">
                    <Input
                        placeholder={tSys("fields.roleName") + ", " + tSys("fields.roleCode") + "..."}
                        value={keyword}
                        onChange={(e) => onKeywordChange(e.target.value)}
                        startContent={
                            <MagnifyingGlassIcon className="text-default-400 h-4 w-4" />
                        }
                    />
                </div>

                <div className="w-full sm:max-w-48">
                    <Select
                        aria-label={tSys("fields.status")}
                        placeholder={tSys("fields.status")}
                        selectedKey={status}
                        onSelectionChange={(key) => {
                            onStatusChange(key ? String(key) : "");
                        }}
                    >
                        <SelectItem id="" textValue={tCommon("all")}>
                            {tCommon("all")}
                        </SelectItem>
                        <SelectItem id="active" textValue={tStatus("active")}>
                            {tStatus("active")}
                        </SelectItem>
                        <SelectItem id="inactive" textValue={tStatus("inactive")}>
                            {tStatus("inactive")}
                        </SelectItem>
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
    );
}
