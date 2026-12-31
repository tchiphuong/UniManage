import { apiClient } from "@/lib/api-client";
import { ApiResponse, PagedResponse, PagedResult } from "@/types";
import {
    CompanyProfileModel,
    SystemConfigListParams,
    SystemConfigModel,
    UpdateSystemConfigPayload,
} from "@/types/system";

const BASE_PATH = "/api/v1/system-configs";

/**
 * Service for managing system configuration parameters and company profile.
 */
export const configService = {
    /**
     * Get a paginated list of system configuration parameters with optional filters.
     */
    getConfigs: async (
        params: SystemConfigListParams,
    ): Promise<PagedResponse<SystemConfigModel>> => {
        return apiClient.get<PagedResult<SystemConfigModel>>(BASE_PATH, {
            params,
        });
    },

    /**
     * Get a single system configuration parameter by its unique code.
     */
    getConfigByCode: async (
        code: string,
    ): Promise<ApiResponse<SystemConfigModel>> => {
        return apiClient.get<SystemConfigModel>(
            `${BASE_PATH}/${encodeURIComponent(code)}`,
        );
    },

    /**
     * Update the value of a system configuration parameter by UUID.
     */
    updateConfig: async (
        uuid: string,
        payload: UpdateSystemConfigPayload,
    ): Promise<ApiResponse<boolean>> => {
        return apiClient.put<boolean>(
            `${BASE_PATH}/${encodeURIComponent(uuid)}`,
            payload,
        );
    },

    /**
     * Get the current company profile settings.
     */
    getCompanyProfile: async (): Promise<ApiResponse<CompanyProfileModel>> => {
        return apiClient.get<CompanyProfileModel>(
            `${BASE_PATH}/company-profile`,
        );
    },

    /**
     * Update the company profile settings.
     */
    updateCompanyProfile: async (
        payload: CompanyProfileModel,
    ): Promise<ApiResponse<boolean>> => {
        return apiClient.put<boolean>(`${BASE_PATH}/company-profile`, payload);
    },
};
