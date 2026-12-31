import { apiClient } from "@/lib/api-client";
import { ApiResponse, PagedResponse, PagedResult } from "@/types";
import {
    CreateNumberingRulePayload,
    NumberingRuleListParams,
    NumberingRuleModel,
    UpdateNumberingRulePayload,
} from "@/types/system";

const BASE_PATH = "/api/v1/numbering-rules";

/**
 * Service for managing system document numbering rules.
 */
export const numberingRuleService = {
    /**
     * Get a paginated list of numbering rules with optional filters.
     */
    getRules: async (
        params: NumberingRuleListParams,
    ): Promise<PagedResponse<NumberingRuleModel>> => {
        return apiClient.get<PagedResult<NumberingRuleModel>>(BASE_PATH, {
            params,
        });
    },

    /**
     * Get a single numbering rule detail by rule code.
     */
    getRuleByCode: async (
        code: string,
    ): Promise<ApiResponse<NumberingRuleModel>> => {
        return apiClient.get<NumberingRuleModel>(
            `${BASE_PATH}/${encodeURIComponent(code)}`,
        );
    },

    /**
     * Create a new numbering rule.
     */
    createRule: async (
        payload: CreateNumberingRulePayload,
    ): Promise<ApiResponse<{ id: number; uuid: string }>> => {
        return apiClient.post<{ id: number; uuid: string }>(BASE_PATH, payload);
    },

    /**
     * Update an existing numbering rule by rule code.
     */
    updateRule: async (
        code: string,
        payload: UpdateNumberingRulePayload,
    ): Promise<ApiResponse<{ success: boolean }>> => {
        return apiClient.put<{ success: boolean }>(
            `${BASE_PATH}/${encodeURIComponent(code)}`,
            payload,
        );
    },

    /**
     * Delete one or more numbering rules by rule codes.
     */
    deleteRules: async (
        ruleCodes: string[],
    ): Promise<ApiResponse<{ deletedCount: number }>> => {
        return apiClient.delete<{ deletedCount: number }>(BASE_PATH, {
            data: { ruleCodes },
        });
    },
};
