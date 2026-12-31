/**
 * System configuration parameter model matching backend SystemConfigModel.
 */
export interface SystemConfigModel {
    id: number;
    uuid: string;
    configCode: string;
    configName: string;
    configValue: string | null;
    dataType: string | null;
    description: string | null;
    isSystem: boolean | null;
    updatedBy: string | null;
    updatedAt: string | null;
    dataRowVersion?: string;
}

/**
 * Query parameters for listing system configuration parameters.
 */
export interface SystemConfigListParams {
    keyword?: string;
    dataType?: string;
    isSystem?: boolean;
    pageIndex?: number;
    pageSize?: number;
    sortBy?: string;
    sortDirection?: string;
}

/**
 * Request payload for updating a system configuration parameter value.
 */
export interface UpdateSystemConfigPayload {
    configValue: string | null;
}

/**
 * Company profile model matching backend CompanyProfileModel.
 */
export interface CompanyProfileModel {
    companyName?: string | null;
    companyAddress?: string | null;
    companyPhone?: string | null;
    companyEmail?: string | null;
    companyTaxCode?: string | null;
    companyLogo?: string | null;
}
