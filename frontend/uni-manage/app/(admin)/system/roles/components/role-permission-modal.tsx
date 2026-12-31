"use client";

import { useTranslations } from "next-intl";
import { useCallback, useEffect, useMemo, useState } from "react";

import {
    Button,
    Checkbox,
    Modal,
    Spinner,
    useAppToast,
} from "@/components/common";
import { useApiHandler } from "@/hooks/use-api-handler";
import { roleService } from "@/services/system/role.service";
import { RolePermissionMatrixModel } from "@/types/system";

interface RolePermissionModalProps {
    isOpen: boolean;
    onOpenChange: (isOpen: boolean) => void;
    roleCode: string | null;
    roleName?: string;
    onSuccess: () => void;
}

export function RolePermissionModal({
    isOpen,
    onOpenChange,
    roleCode,
    roleName,
    onSuccess,
}: Readonly<RolePermissionModalProps>) {
    const tCommon = useTranslations("common.global.lbl");
    const tSys = useTranslations("system.roles");
    const toast = useAppToast();
    const { handleResponse, handleError } = useApiHandler();

    const [isLoading, setIsLoading] = useState(false);
    const [isSaving, setIsSaving] = useState(false);
    const [matrix, setMatrix] = useState<RolePermissionMatrixModel[]>([]);
    // Selected keys format: `${functionCode}:${actionCode}`
    const [selectedPermissions, setSelectedPermissions] = useState<Set<string>>(
        new Set(),
    );

    const fetchPermissions = useCallback(async () => {
        if (!roleCode) return;
        setIsLoading(true);
        try {
            const res = await roleService.getRolePermissions(roleCode);
            handleResponse(res, (data) => {
                const items = data || [];
                setMatrix(items);

                const initialSelected = new Set<string>();
                for (const item of items) {
                    for (const action of item.actions) {
                        if (action.isAssigned) {
                            initialSelected.add(`${item.functionCode}:${action.actionCode}`);
                        }
                    }
                }
                setSelectedPermissions(initialSelected);
            });
        } catch (error) {
            handleError(error);
        } finally {
            setIsLoading(false);
        }
    }, [roleCode, handleResponse, handleError]);

    useEffect(() => {
        if (isOpen && roleCode) {
            fetchPermissions();
        } else {
            setMatrix([]);
            setSelectedPermissions(new Set());
        }
    }, [isOpen, roleCode, fetchPermissions]);

    // Group items by groupCode
    const groupedMatrix = useMemo(() => {
        const groups: Record<string, RolePermissionMatrixModel[]> = {};
        for (const item of matrix) {
            const grp = item.groupCode || "SYSTEM";
            if (!groups[grp]) {
                groups[grp] = [];
            }
            groups[grp].push(item);
        }
        return groups;
    }, [matrix]);

    const handleToggle = (functionCode: string, actionCode: string) => {
        const key = `${functionCode}:${actionCode}`;
        setSelectedPermissions((prev) => {
            const next = new Set(prev);
            if (next.has(key)) {
                next.delete(key);
            } else {
                next.add(key);
            }
            return next;
        });
    };

    const handleToggleFunctionAll = (item: RolePermissionMatrixModel) => {
        const allChecked = item.actions.every((act) =>
            selectedPermissions.has(`${item.functionCode}:${act.actionCode}`),
        );

        setSelectedPermissions((prev) => {
            const next = new Set(prev);
            for (const act of item.actions) {
                const key = `${item.functionCode}:${act.actionCode}`;
                if (allChecked) {
                    next.delete(key);
                } else {
                    next.add(key);
                }
            }
            return next;
        });
    };

    const handleSelectAll = () => {
        const allKeys = new Set<string>();
        for (const item of matrix) {
            for (const act of item.actions) {
                allKeys.add(`${item.functionCode}:${act.actionCode}`);
            }
        }
        setSelectedPermissions(allKeys);
    };

    const handleDeselectAll = () => {
        setSelectedPermissions(new Set());
    };

    const handleSave = async () => {
        if (!roleCode) return;
        setIsSaving(true);
        try {
            const permissions = Array.from(selectedPermissions).map((key) => {
                const [functionCode, actionCode] = key.split(":");
                return { functionCode, actionCode };
            });

            const res = await roleService.updateRolePermissions(roleCode, {
                roleCode,
                permissions,
            });

            handleResponse(res, () => {
                toast.success(tCommon("success"), tSys("msg.updatePermissionsSuccess"));
                onOpenChange(false);
                onSuccess();
            });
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
            title={`${tSys("btn.permissions")} - ${roleName || roleCode || ""}`}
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
                        onPress={handleSave}
                        isPending={isSaving}
                        isDisabled={isLoading || matrix.length === 0}
                    >
                        {tSys("btn.savePermissions")}
                    </Button>
                </div>
            }
        >
            <div className="flex flex-col gap-4">
                <div className="flex items-center justify-between border-b border-divider pb-3">
                    <span className="text-sm text-default-500">
                        {tSys("description")}
                    </span>
                    <div className="flex items-center gap-2">
                        <Button
                            variant="ghost"
                            onPress={handleSelectAll}
                            isDisabled={isLoading || matrix.length === 0}
                        >
                            {tSys("btn.selectAll")}
                        </Button>
                        <Button
                            variant="ghost"
                            onPress={handleDeselectAll}
                            isDisabled={isLoading || matrix.length === 0}
                        >
                            {tSys("btn.deselectAll")}
                        </Button>
                    </div>
                </div>

                {isLoading ? (
                    <div className="flex h-64 items-center justify-center">
                        <Spinner size="lg" />
                    </div>
                ) : matrix.length === 0 ? (
                    <div className="py-12 text-center text-default-400">
                        {tSys("msg.noPermissionsFound")}
                    </div>
                ) : (
                    <div className="flex max-h-[60vh] flex-col gap-6 overflow-y-auto pr-1">
                        {Object.entries(groupedMatrix).map(([groupName, items]) => (
                            <div key={groupName} className="flex flex-col gap-3">
                                <div className="bg-default-100 rounded-medium px-3 py-1.5 font-semibold text-sm text-primary uppercase">
                                    {groupName}
                                </div>
                                <div className="flex flex-col divide-y divide-divider">
                                    {items.map((item) => {
                                        const isAllChecked = item.actions.every((act) =>
                                            selectedPermissions.has(
                                                `${item.functionCode}:${act.actionCode}`,
                                            ),
                                        );

                                        return (
                                            <div
                                                key={item.functionCode}
                                                className="flex flex-col gap-2 py-3 sm:flex-row sm:items-center sm:justify-between"
                                            >
                                                <div className="flex items-center gap-2 sm:w-1/3">
                                                    <Checkbox
                                                        isSelected={isAllChecked}
                                                        onChange={() => handleToggleFunctionAll(item)}
                                                    >
                                                        <span className="font-medium text-sm">
                                                            {item.functionName}
                                                        </span>
                                                    </Checkbox>
                                                </div>

                                                <div className="flex flex-wrap items-center gap-4 sm:w-2/3">
                                                    {item.actions.map((act) => {
                                                        const isChecked = selectedPermissions.has(
                                                            `${item.functionCode}:${act.actionCode}`,
                                                        );

                                                        return (
                                                            <Checkbox
                                                                key={act.actionCode}
                                                                isSelected={isChecked}
                                                                onChange={() =>
                                                                    handleToggle(
                                                                        item.functionCode,
                                                                        act.actionCode,
                                                                    )
                                                                }
                                                                variant="secondary"
                                                            >
                                                                <span className="text-sm">
                                                                    {act.actionName || act.actionCode}
                                                                </span>
                                                            </Checkbox>
                                                        );
                                                    })}
                                                </div>
                                            </div>
                                        );
                                    })}
                                </div>
                            </div>
                        ))}
                    </div>
                )}
            </div>
        </Modal>
    );
}
