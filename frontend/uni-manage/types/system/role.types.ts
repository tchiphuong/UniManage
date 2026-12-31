import { PagingParams } from "../api";

/**
 * Model returned from Role list API (Screen: Roles)
 */
export interface RoleModel {
    id: number;
    code: string;
    nameVi: string;
    nameEn?: string;
    roleName: string;
    status: string;
    createdAt: string;
}

/**
 * Model returned when fetching a single Role detail (Screen: Roles)
 */
export interface RoleDetailModel extends RoleModel {
    createdBy?: string;
    updatedBy?: string;
    updatedAt?: string;
    dataRowVersion?: string;
}

/**
 * Payload to create a new Role (Screen: Roles)
 */
export interface CreateRolePayload {
    code: string;
    nameVi: string;
    nameEn?: string;
    status: string;
}

/**
 * Payload to update an existing Role (Screen: Roles)
 */
export interface UpdateRolePayload {
    code: string;
    nameVi: string;
    nameEn?: string;
    status: string;
    dataRowVersion?: string;
}

/**
 * Parameters used to filter the Role list (Screen: Roles)
 */
export interface RoleListParams extends PagingParams {
    keyword?: string;
    status?: string;
}

/**
 * Action permission details within a function (Screen: Roles)
 */
export interface ActionPermissionModel {
    actionCode: string;
    actionName: string;
    isAssigned: boolean;
}

/**
 * Permission matrix row returned from GET /api/v1/roles/{roleCode}/permissions
 */
export interface RolePermissionMatrixModel {
    functionCode: string;
    functionName: string;
    groupCode: string;
    actions: ActionPermissionModel[];
}

/**
 * Permission assignment request item
 */
export interface PermissionAssignmentItem {
    functionCode: string;
    actionCode: string;
}

/**
 * Request payload to update all permissions for a Role (Screen: Roles)
 */
export interface UpdateRolePermissionsPayload {
    roleCode: string;
    permissions: PermissionAssignmentItem[];
}
