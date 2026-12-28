"use client";

import { useTranslations } from "next-intl";
import { useEffect, useState } from "react";

import {
    Button,
    Input,
    Modal,
    Select,
    SelectItem,
    useAppToast,
} from "@/components/common";
import { useApiHandler } from "@/hooks/use-api-handler";
import { roleService } from "@/services/system/role.service";
import { RoleDetailModel } from "@/types/system";

interface RoleFormModalProps {
    isOpen: boolean;
    onOpenChange: (isOpen: boolean) => void;
    role?: RoleDetailModel | null;
    onSuccess: () => void;
}

export function RoleFormModal({
    isOpen,
    onOpenChange,
    role,
    onSuccess,
}: Readonly<RoleFormModalProps>) {
    const tCommon = useTranslations("common.global.lbl");
    const tStatus = useTranslations("common.status");
    const tSys = useTranslations("system.roles");
    const toast = useAppToast();
    const { handleResponse, handleError } = useApiHandler();

    const [isLoading, setIsLoading] = useState(false);
    const [code, setCode] = useState("");
    const [nameVi, setNameVi] = useState("");
    const [nameEn, setNameEn] = useState("");
    const [status, setStatus] = useState("active");

    const isEdit = !!role;

    useEffect(() => {
        if (role) {
            setCode(role.code || "");
            setNameVi(role.nameVi || role.roleName || "");
            setNameEn(role.nameEn || "");
            setStatus(role.status || "active");
        } else {
            setCode("");
            setNameVi("");
            setNameEn("");
            setStatus("active");
        }
    }, [role, isOpen]);

    const handleSubmit = async () => {
        if (!code.trim() || !nameVi.trim()) {
            toast.error(tCommon("info"), tCommon("requiredField"));
            return;
        }

        setIsLoading(true);
        try {
            if (isEdit) {
                const res = await roleService.updateRole(role.code, {
                    code: role.code,
                    nameVi: nameVi.trim(),
                    nameEn: nameEn.trim() || undefined,
                    status,
                    dataRowVersion: role.dataRowVersion,
                });

                handleResponse(res, () => {
                    toast.success(tCommon("success"), tSys("msg.updateSuccess"));
                    onOpenChange(false);
                    onSuccess();
                });
            } else {
                const res = await roleService.createRole({
                    code: code.trim().toUpperCase(),
                    nameVi: nameVi.trim(),
                    nameEn: nameEn.trim() || undefined,
                    status,
                });

                handleResponse(res, () => {
                    toast.success(tCommon("success"), tSys("msg.createSuccess"));
                    onOpenChange(false);
                    onSuccess();
                });
            }
        } catch (error) {
            handleError(error);
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <Modal
            isOpen={isOpen}
            onClose={() => onOpenChange(false)}
            title={isEdit ? tSys("btn.edit") : tSys("btn.add")}
            size="md"
            footer={
                <div className="flex w-full justify-end gap-2">
                    <Button
                        variant="ghost"
                        onPress={() => onOpenChange(false)}
                        isDisabled={isLoading}
                    >
                        {tSys("btn.cancel")}
                    </Button>
                    <Button
                        variant="primary"
                        onPress={handleSubmit}
                        isLoading={isLoading}
                    >
                        {tSys("btn.save")}
                    </Button>
                </div>
            }
        >
            <div className="flex flex-col gap-4 py-2">
                <Input
                    id="roleCode"
                    label={tSys("fields.roleCode")}
                    placeholder="ADMIN, MANAGER, STAFF..."
                    value={code}
                    onChange={(e) => setCode(e.target.value)}
                    disabled={isEdit}
                    isRequired
                />

                <Input
                    id="roleNameVi"
                    label={`${tSys("fields.roleName")} (VI)`}
                    placeholder={tSys("fields.roleName")}
                    value={nameVi}
                    onChange={(e) => setNameVi(e.target.value)}
                    isRequired
                />

                <Input
                    id="roleNameEn"
                    label={`${tSys("fields.roleName")} (EN)`}
                    placeholder="Administrator, Manager..."
                    value={nameEn}
                    onChange={(e) => setNameEn(e.target.value)}
                />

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
                    <SelectItem id="inactive" textValue={tStatus("inactive")}>
                        {tStatus("inactive")}
                    </SelectItem>
                </Select>
            </div>
        </Modal>
    );
}
