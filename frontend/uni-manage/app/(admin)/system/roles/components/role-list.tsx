"use client";

import {
    PencilSquareIcon,
    ShieldCheckIcon,
    TrashIcon,
} from "@heroicons/react/24/outline";
import { useTranslations } from "next-intl";

import { Chip, Table, TableAction, TableColumn } from "@/components/common";
import { useDateFormatter } from "@/hooks/use-date-formatter";
import { RoleModel } from "@/types/system";

interface RoleListProps {
    roles: RoleModel[];
    isLoading: boolean;
    page: number;
    total: number;
    onPageChange: (page: number) => void;
    onEdit: (role: RoleModel) => void;
    onPermissions: (role: RoleModel) => void;
    onDelete: (code: string) => void;
}

export function RoleList({
    roles,
    isLoading,
    page,
    total,
    onPageChange,
    onEdit,
    onPermissions,
    onDelete,
}: Readonly<RoleListProps>) {
    const tCommon = useTranslations("common");
    const tSys = useTranslations("system.roles");
    const { formatDate } = useDateFormatter();

    const columns: TableColumn<RoleModel>[] = [
        {
            key: "code",
            label: tSys("fields.roleCode"),
            render: (item) => (
                <span className="font-medium text-foreground">{item.code}</span>
            ),
        },
        {
            key: "roleName",
            label: tSys("fields.roleName"),
            render: (item) => item.roleName || item.nameVi || "-",
        },
        {
            key: "createdAt",
            label: tSys("fields.createdAt"),
            render: (item) => formatDate(item.createdAt),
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
                        {isActive
                            ? tCommon("status.active")
                            : tCommon("status.inactive")}
                    </Chip>
                );
            },
        },
    ];

    const actions: TableAction<RoleModel>[] = [
        {
            key: "edit",
            label: tSys("btn.edit"),
            icon: <PencilSquareIcon className="h-4 w-4" />,
            onClick: onEdit,
        },
        {
            key: "permissions",
            label: tSys("btn.permissions"),
            icon: <ShieldCheckIcon className="h-4 w-4" />,
            onClick: onPermissions,
        },
        {
            key: "delete",
            label: tSys("btn.delete"),
            icon: <TrashIcon className="h-4 w-4" />,
            color: "danger",
            onClick: (item) => onDelete(item.code),
        },
    ];

    return (
        <Table<RoleModel>
            aria-label={tSys("title")}
            items={roles}
            columns={columns}
            getRowKey={(item) => item.code}
            isLoading={isLoading}
            emptyContent={tCommon("msg.noData")}
            actions={actions}
            pagination={{
                page,
                pageSize: 20,
                total,
                onPageChange,
            }}
        />
    );
}
