"use client";

import { useTranslations } from "next-intl";
import { useCallback, useEffect, useState } from "react";

import { ConfirmModal, PageHeader, useAppToast } from "@/components/common";
import { useApiHandler } from "@/hooks/use-api-handler";
import { useDebounce } from "@/hooks/use-debounce";
import { roleService } from "@/services/system/role.service";
import { RoleDetailModel, RoleModel } from "@/types/system";

import { RoleFilters } from "./components/role-filters";
import { RoleFormModal } from "./components/role-form-modal";
import { RoleList } from "./components/role-list";
import { RolePermissionModal } from "./components/role-permission-modal";

export default function RolesPage() {
    const toast = useAppToast();
    const tSys = useTranslations("system.roles");
    const tCommon = useTranslations("common.global.lbl");
    const { handleResponse, handleError } = useApiHandler();

    // Data state
    const [roles, setRoles] = useState<RoleModel[]>([]);
    const [total, setTotal] = useState(0);
    const [page, setPage] = useState(1);
    const [isLoading, setIsLoading] = useState(true);

    // Filter state
    const [keyword, setKeyword] = useState("");
    const debouncedKeyword = useDebounce(keyword, 500);
    const [status, setStatus] = useState("");

    // Modal state
    const [isFormOpen, setIsFormOpen] = useState(false);
    const [isPermissionOpen, setIsPermissionOpen] = useState(false);
    const [isDeleteModalOpen, setIsDeleteModalOpen] = useState(false);
    const [selectedRole, setSelectedRole] = useState<RoleDetailModel | null>(
        null,
    );
    const [roleForPermission, setRoleForPermission] = useState<RoleModel | null>(
        null,
    );

    // Delete confirm state
    const [roleToDelete, setRoleToDelete] = useState<string | null>(null);
    const [isDeleting, setIsDeleting] = useState(false);

    const fetchRoles = useCallback(async () => {
        setIsLoading(true);
        try {
            const res = await roleService.getRoles({
                pageIndex: page,
                pageSize: 20,
                keyword: debouncedKeyword,
                status: status || undefined,
            });

            handleResponse(res, (data) => {
                setRoles(data?.items || []);
                setTotal(data?.paging?.totalItems || 0);
            });
        } catch (error) {
            handleError(error);
        } finally {
            setIsLoading(false);
        }
    }, [page, debouncedKeyword, status, handleResponse, handleError]);

    useEffect(() => {
        fetchRoles();
    }, [fetchRoles]);

    const handleAdd = () => {
        setSelectedRole(null);
        setIsFormOpen(true);
    };

    const handleEdit = async (role: RoleModel) => {
        try {
            const res = await roleService.getRoleByCode(role.code);
            handleResponse(res, (data) => {
                if (data) {
                    setSelectedRole(data);
                    setIsFormOpen(true);
                }
            });
        } catch (error) {
            handleError(error);
        }
    };

    const handlePermissions = (role: RoleModel) => {
        setRoleForPermission(role);
        setIsPermissionOpen(true);
    };

    const handleDeleteRequest = (roleCode: string) => {
        setRoleToDelete(roleCode);
        setIsDeleteModalOpen(true);
    };

    const handleDeleteConfirm = async () => {
        if (!roleToDelete) return;

        setIsDeleting(true);
        try {
            const res = await roleService.deleteRoles([roleToDelete]);
            handleResponse(res, () => {
                toast.success(tCommon("success"), tSys("msg.deleteSuccess"));
                fetchRoles();
            });
        } catch (error) {
            handleError(error);
        } finally {
            setIsDeleting(false);
            setIsDeleteModalOpen(false);
            setRoleToDelete(null);
        }
    };

    return (
        <div className="flex flex-col gap-4">
            <PageHeader
                title={tSys("title")}
                description={tSys("description")}
            />

            <div className="bg-content1 rounded-large shadow-small flex w-full flex-1 flex-col p-4">
                <RoleFilters
                    keyword={keyword}
                    onKeywordChange={(val) => {
                        setKeyword(val);
                        setPage(1);
                    }}
                    status={status}
                    onStatusChange={(val) => {
                        setStatus(val);
                        setPage(1);
                    }}
                    onAdd={handleAdd}
                />

                <RoleList
                    roles={roles}
                    isLoading={isLoading}
                    page={page}
                    total={total}
                    onPageChange={setPage}
                    onEdit={handleEdit}
                    onPermissions={handlePermissions}
                    onDelete={handleDeleteRequest}
                />
            </div>

            <RoleFormModal
                isOpen={isFormOpen}
                onOpenChange={setIsFormOpen}
                role={selectedRole}
                onSuccess={fetchRoles}
            />

            <RolePermissionModal
                isOpen={isPermissionOpen}
                onOpenChange={setIsPermissionOpen}
                roleCode={roleForPermission?.code || null}
                roleName={roleForPermission?.roleName}
                onSuccess={fetchRoles}
            />

            <ConfirmModal
                isOpen={isDeleteModalOpen}
                onClose={() => setIsDeleteModalOpen(false)}
                title={tSys("btn.delete")}
                message={tSys("msg.deleteConfirm")}
                onConfirm={handleDeleteConfirm}
                isLoading={isDeleting}
                variant="danger"
            />
        </div>
    );
}
