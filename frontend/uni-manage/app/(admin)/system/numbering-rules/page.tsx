"use client";

import { useTranslations } from "next-intl";
import { useCallback, useEffect, useState } from "react";

import {
    Card,
    ConfirmModal,
    PageHeader,
    useAppToast,
} from "@/components/common";
import { useApiHandler } from "@/hooks/use-api-handler";
import { useDebounce } from "@/hooks/use-debounce";
import { numberingRuleService } from "@/services/system/numbering-rule.service";
import { NumberingRuleModel } from "@/types/system";

import { NumberingRuleFormModal } from "./components/numbering-rule-form-modal";
import { NumberingRuleList } from "./components/numbering-rule-list";

const DEFAULT_PAGE_SIZE = 20;

/**
 * System page for managing document numbering rules.
 */
export default function NumberingRulesPage() {
    const toast = useAppToast();
    const tSys = useTranslations("system.numberingRules");
    const tGlobal = useTranslations("common.global.lbl");
    const { handleResponse, handleError } = useApiHandler();

    // List data state
    const [rules, setRules] = useState<NumberingRuleModel[]>([]);
    const [total, setTotal] = useState(0);
    const [page, setPage] = useState(1);
    const [isLoading, setIsLoading] = useState(true);

    // Filter state
    const [keyword, setKeyword] = useState("");
    const debouncedKeyword = useDebounce(keyword, 500);
    const [status, setStatus] = useState("");
    const [resetPolicy, setResetPolicy] = useState("");

    // Modal state
    const [isFormOpen, setIsFormOpen] = useState(false);
    const [selectedRule, setSelectedRule] = useState<NumberingRuleModel | null>(
        null,
    );

    // Delete confirm state
    const [isDeleteModalOpen, setIsDeleteModalOpen] = useState(false);
    const [ruleCodeToDelete, setRuleCodeToDelete] = useState<string | null>(
        null,
    );
    const [isDeleting, setIsDeleting] = useState(false);

    const fetchRules = useCallback(async () => {
        setIsLoading(true);
        try {
            const res = await numberingRuleService.getRules({
                pageIndex: page,
                pageSize: DEFAULT_PAGE_SIZE,
                keyword: debouncedKeyword || undefined,
                status: status || undefined,
                resetPolicy: resetPolicy || undefined,
            });

            handleResponse(
                res,
                (data) => {
                    setRules(data?.items ?? []);
                    setTotal(data?.paging?.totalItems ?? 0);
                },
                undefined,
                undefined,
                true,
                false,
            );
        } catch (error) {
            handleError(error);
        } finally {
            setIsLoading(false);
        }
    }, [
        page,
        debouncedKeyword,
        status,
        resetPolicy,
        handleResponse,
        handleError,
    ]);

    useEffect(() => {
        fetchRules();
    }, [fetchRules]);

    const handleAdd = () => {
        setSelectedRule(null);
        setIsFormOpen(true);
    };

    const handleEdit = async (rule: NumberingRuleModel) => {
        try {
            const res = await numberingRuleService.getRuleByCode(rule.ruleCode);
            handleResponse(res, (data) => {
                if (data) {
                    setSelectedRule(data);
                    setIsFormOpen(true);
                }
            });
        } catch (error) {
            handleError(error);
        }
    };

    const handleDeleteRequest = (ruleCode: string) => {
        setRuleCodeToDelete(ruleCode);
        setIsDeleteModalOpen(true);
    };

    const handleDeleteConfirm = async () => {
        if (!ruleCodeToDelete) return;

        setIsDeleting(true);
        try {
            const res = await numberingRuleService.deleteRules([
                ruleCodeToDelete,
            ]);
            handleResponse(res, () => {
                toast.success(tGlobal("success"), tSys("msg.deleteSuccess"));
                fetchRules();
            });
        } catch (error) {
            handleError(error);
        } finally {
            setIsDeleting(false);
            setIsDeleteModalOpen(false);
            setRuleCodeToDelete(null);
        }
    };

    return (
        <div className="flex flex-col gap-4">
            <PageHeader
                title={tSys("title")}
                description={tSys("description")}
            />

            <Card>
                <div className="p-4">
                    <NumberingRuleList
                        rules={rules}
                        isLoading={isLoading}
                        page={page}
                        pageSize={DEFAULT_PAGE_SIZE}
                        total={total}
                        keyword={keyword}
                        status={status}
                        resetPolicy={resetPolicy}
                        onKeywordChange={(val) => {
                            setKeyword(val);
                            setPage(1);
                        }}
                        onStatusChange={(val) => {
                            setStatus(val);
                            setPage(1);
                        }}
                        onResetPolicyChange={(val) => {
                            setResetPolicy(val);
                            setPage(1);
                        }}
                        onPageChange={setPage}
                        onAdd={handleAdd}
                        onEdit={handleEdit}
                        onDelete={handleDeleteRequest}
                    />
                </div>
            </Card>

            <NumberingRuleFormModal
                isOpen={isFormOpen}
                onOpenChange={setIsFormOpen}
                rule={selectedRule}
                onSuccess={fetchRules}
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
