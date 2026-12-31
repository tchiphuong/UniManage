"use client";

import { useTranslations } from "next-intl";
import { useCallback, useEffect, useState } from "react";

import { Card, PageHeader, Tabs } from "@/components/common";
import { useApiHandler } from "@/hooks/use-api-handler";
import { useDebounce } from "@/hooks/use-debounce";
import { configService } from "@/services/system/config.service";
import { SystemConfigModel } from "@/types/system";

import { CompanyProfileForm } from "./components/company-profile-form";
import { ConfigEditModal } from "./components/config-edit-modal";
import { ConfigList } from "./components/config-list";

const DEFAULT_PAGE_SIZE = 20;

/**
 * System settings page providing configuration parameters management and company profile settings.
 */
export default function SettingsPage() {
    const tSettings = useTranslations("system.settings");
    const { handleResponse, handleError } = useApiHandler();

    // Active tab state
    const [activeTab, setActiveTab] = useState("parameters");

    // Parameters table state
    const [configs, setConfigs] = useState<SystemConfigModel[]>([]);
    const [total, setTotal] = useState(0);
    const [page, setPage] = useState(1);
    const [isLoading, setIsLoading] = useState(true);

    // Filter state
    const [keyword, setKeyword] = useState("");
    const debouncedKeyword = useDebounce(keyword, 500);
    const [dataType, setDataType] = useState("");

    // Edit modal state
    const [isEditOpen, setIsEditOpen] = useState(false);
    const [selectedConfig, setSelectedConfig] =
        useState<SystemConfigModel | null>(null);

    const fetchConfigs = useCallback(async () => {
        setIsLoading(true);
        try {
            const res = await configService.getConfigs({
                pageIndex: page,
                pageSize: DEFAULT_PAGE_SIZE,
                keyword: debouncedKeyword || undefined,
                dataType: dataType || undefined,
            });

            handleResponse(
                res,
                (data) => {
                    setConfigs(data?.items ?? []);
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
    }, [page, debouncedKeyword, dataType, handleResponse, handleError]);

    useEffect(() => {
        fetchConfigs();
    }, [fetchConfigs]);

    const handleEdit = (config: SystemConfigModel) => {
        setSelectedConfig(config);
        setIsEditOpen(true);
    };

    return (
        <div className="flex flex-col gap-4">
            <PageHeader
                title={tSettings("title")}
                description={tSettings("description")}
            />

            <Tabs
                selectedKey={activeTab}
                onSelectionChange={(key) => setActiveTab(String(key))}
            >
                <Tabs.ListContainer>
                    <Tabs.List aria-label={tSettings("title")}>
                        <Tabs.Tab id="parameters">
                            {tSettings("tabs.parameters")}
                            <Tabs.Indicator />
                        </Tabs.Tab>
                        <Tabs.Tab id="company">
                            {tSettings("tabs.company")}
                            <Tabs.Indicator />
                        </Tabs.Tab>
                    </Tabs.List>
                </Tabs.ListContainer>

                <Tabs.Panel id="parameters">
                    <div className="pt-4">
                        <Card>
                            <ConfigList
                                configs={configs}
                                isLoading={isLoading}
                                page={page}
                                pageSize={DEFAULT_PAGE_SIZE}
                                total={total}
                                keyword={keyword}
                                dataType={dataType}
                                onKeywordChange={(val) => {
                                    setKeyword(val);
                                    setPage(1);
                                }}
                                onDataTypeChange={(val) => {
                                    setDataType(val);
                                    setPage(1);
                                }}
                                onPageChange={setPage}
                                onRefresh={fetchConfigs}
                                onEdit={handleEdit}
                            />
                        </Card>
                    </div>
                </Tabs.Panel>

                <Tabs.Panel id="company">
                    <div className="pt-4">
                        <CompanyProfileForm />
                    </div>
                </Tabs.Panel>
            </Tabs>

            <ConfigEditModal
                isOpen={isEditOpen}
                onOpenChange={setIsEditOpen}
                config={selectedConfig}
                onSuccess={fetchConfigs}
            />
        </div>
    );
}
