import { PagingParams } from "../api";

/**
 * Supported reset policies for document numbering rules.
 */
export type NumberingResetPolicy =
    | "NEVER"
    | "DAILY"
    | "MONTHLY"
    | "YEARLY"
    | string;

/**
 * Model returned from the Numbering Rules API.
 */
export interface NumberingRuleModel {
    id: number;
    uuid: string;
    ruleCode: string;
    nameVi: string;
    nameEn?: string | null;
    displayName: string;
    prefix: string;
    dateFormat?: string | null;
    separator: string;
    sequenceLength: number;
    currentValue: number;
    resetPolicy: NumberingResetPolicy;
    lastResetAt?: string | null;
    status: string;
    sampleCode: string;
    updatedAt?: string | null;
    dataRowVersion?: string;
}

/**
 * Payload used to create a new numbering rule.
 */
export interface CreateNumberingRulePayload {
    ruleCode: string;
    nameVi: string;
    nameEn?: string | null;
    prefix: string;
    dateFormat?: string | null;
    separator: string;
    sequenceLength: number;
    resetPolicy: NumberingResetPolicy;
    status: string;
}

/**
 * Payload used to update an existing numbering rule.
 */
export interface UpdateNumberingRulePayload {
    ruleCode: string;
    nameVi: string;
    nameEn?: string | null;
    prefix: string;
    dateFormat?: string | null;
    separator: string;
    sequenceLength: number;
    resetPolicy: NumberingResetPolicy;
    status: string;
    dataRowVersion?: string;
}

/**
 * Query parameters for filtering and paginating the numbering rules list.
 */
export interface NumberingRuleListParams extends PagingParams {
    keyword?: string;
    status?: string;
    resetPolicy?: string;
}
