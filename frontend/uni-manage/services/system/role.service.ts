import { apiClient } from "@/lib/api-client";
import { ApiResponse, ComboboxItem, PagedResponse, PagedResult } from "@/types";
import {
    CreateRolePayload,
    RoleDetailModel,
    RoleListParams,
    RoleModel,
    RolePermissionMatrixModel,
    UpdateRolePayload,
    UpdateRolePermissionsPayload,
} from "@/types/system";

const BASE_PATH = "/api/v1/roles";

export const roleService = {
    /**
     * Get combobox list of roles
     */
    getCombobox: async (
        keyword?: string,
        status?: string,
    ): Promise<ApiResponse<ComboboxItem[]>> => {
        return apiClient.get<ComboboxItem[]>(`${BASE_PATH}/combobox`, {
            params: { keyword, status },
        });
    },
    /**
     * Get paginated list of roles with filters
     */
    getRoles: async (
        params: RoleListParams,
    ): Promise<PagedResponse<RoleModel>> => {
        return apiClient.get<PagedResult<RoleModel>>(BASE_PATH, { params });
    },

    /**
     * Get role detail by roleCode
     */
    getRoleByCode: async (
        code: string,
    ): Promise<ApiResponse<RoleDetailModel>> => {
        return apiClient.get<RoleDetailModel>(`${BASE_PATH}/${code}`);
    },

    /**
     * Create a new role
     */
    createRole: async (
        payload: CreateRolePayload,
    ): Promise<ApiResponse<{ id: number }>> => {
        return apiClient.post<{ id: number }>(BASE_PATH, payload);
    },

    /**
     * Update an existing role
     */
    updateRole: async (
        code: string,
        payload: UpdateRolePayload,
    ): Promise<ApiResponse<{ success: boolean }>> => {
        return apiClient.put<{ success: boolean }>(
            `${BASE_PATH}/${code}`,
            payload,
        );
    },

    /**
     * Delete roles by codes
     */
    deleteRoles: async (
        roleCodes: string[],
    ): Promise<ApiResponse<{ deletedCount: number }>> => {
        return apiClient.delete<{ deletedCount: number }>(BASE_PATH, {
            data: { roleCodes },
        });
    },

    /**
     * Get permission matrix for a role
     */
    getRolePermissions: async (
        roleCode: string,
    ): Promise<ApiResponse<RolePermissionMatrixModel[]>> => {
        return apiClient.get<RolePermissionMatrixModel[]>(
            `${BASE_PATH}/${roleCode}/permissions`,
        );
    },

    /**
     * Update permissions for a role
     */
    updateRolePermissions: async (
        roleCode: string,
        payload: UpdateRolePermissionsPayload,
    ): Promise<ApiResponse<boolean>> => {
        return apiClient.put<boolean>(
            `${BASE_PATH}/${roleCode}/permissions`,
            payload,
        );
    },
};
