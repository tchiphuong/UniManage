"use client";

import { useTranslations } from "next-intl";
import { useCallback, useEffect, useState } from "react";

import {
    Button,
    Card,
    Input,
    Label,
    Spinner,
    TextField,
    Textarea,
    useAppToast,
} from "@/components/common";
import { useApiHandler } from "@/hooks/use-api-handler";
import { configService } from "@/services/system/config.service";
import { CompanyProfileModel } from "@/types/system";

const EMPTY_PROFILE: CompanyProfileModel = {
    companyName: "",
    companyAddress: "",
    companyPhone: "",
    companyEmail: "",
    companyTaxCode: "",
    companyLogo: "",
};

/**
 * Form for viewing and updating company profile configuration settings.
 */
export function CompanyProfileForm() {
    const tCommon = useTranslations("common.global.lbl");
    const tSettings = useTranslations("system.settings");
    const toast = useAppToast();
    const { handleResponse, handleError } = useApiHandler();

    const [form, setForm] = useState<CompanyProfileModel>(EMPTY_PROFILE);
    const [isLoading, setIsLoading] = useState(true);
    const [isSaving, setIsSaving] = useState(false);
    const [emailError, setEmailError] = useState<string | undefined>(undefined);

    const fetchProfile = useCallback(async () => {
        setIsLoading(true);
        try {
            const res = await configService.getCompanyProfile();
            handleResponse(
                res,
                (data) => {
                    setForm({
                        companyName: data?.companyName ?? "",
                        companyAddress: data?.companyAddress ?? "",
                        companyPhone: data?.companyPhone ?? "",
                        companyEmail: data?.companyEmail ?? "",
                        companyTaxCode: data?.companyTaxCode ?? "",
                        companyLogo: data?.companyLogo ?? "",
                    });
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
    }, [handleResponse, handleError]);

    useEffect(() => {
        fetchProfile();
    }, [fetchProfile]);

    const updateField = (
        field: keyof CompanyProfileModel,
        value: string,
    ) => {
        setForm((prev) => ({ ...prev, [field]: value }));
        if (field === "companyEmail") {
            setEmailError(undefined);
        }
    };

    const handleSubmit = async () => {
        const emailValue = (form.companyEmail ?? "").trim();
        if (
            emailValue !== "" &&
            !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(emailValue)
        ) {
            setEmailError(tSettings("msg.invalidEmail"));
            return;
        }

        setIsSaving(true);
        try {
            const payload: CompanyProfileModel = {
                companyName: form.companyName?.trim() || null,
                companyAddress: form.companyAddress?.trim() || null,
                companyPhone: form.companyPhone?.trim() || null,
                companyEmail: emailValue || null,
                companyTaxCode: form.companyTaxCode?.trim() || null,
                companyLogo: form.companyLogo?.trim() || null,
            };

            const res = await configService.updateCompanyProfile(payload);
            handleResponse(
                res,
                () => {
                    toast.success(
                        tCommon("success"),
                        tSettings("msg.companyUpdateSuccess"),
                    );
                },
                undefined,
                undefined,
                true,
                false,
            );
        } catch (error) {
            handleError(error);
        } finally {
            setIsSaving(false);
        }
    };

    if (isLoading) {
        return (
            <Card>
                <div className="flex min-h-60 items-center justify-center">
                    <Spinner />
                </div>
            </Card>
        );
    }

    const logoUrl = (form.companyLogo ?? "").trim();

    return (
        <Card>
            <div className="flex flex-col gap-6">
                <div>
                    <h2 className="text-lg font-semibold text-foreground">
                        {tSettings("lbl.companySectionTitle")}
                    </h2>
                    <p className="text-default-500 mt-1 text-sm">
                        {tSettings("lbl.companySectionDesc")}
                    </p>
                </div>

                <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                    <Input
                        label={tSettings("fields.companyName")}
                        placeholder={tSettings("ph.companyName")}
                        value={form.companyName ?? ""}
                        onValueChange={(val) => updateField("companyName", val)}
                    />

                    <Input
                        label={tSettings("fields.companyTaxCode")}
                        placeholder={tSettings("ph.companyTaxCode")}
                        value={form.companyTaxCode ?? ""}
                        onValueChange={(val) =>
                            updateField("companyTaxCode", val)
                        }
                    />

                    <Input
                        label={tSettings("fields.companyPhone")}
                        placeholder={tSettings("ph.companyPhone")}
                        value={form.companyPhone ?? ""}
                        onValueChange={(val) =>
                            updateField("companyPhone", val)
                        }
                    />

                    <Input
                        type="email"
                        label={tSettings("fields.companyEmail")}
                        placeholder={tSettings("ph.companyEmail")}
                        value={form.companyEmail ?? ""}
                        onValueChange={(val) =>
                            updateField("companyEmail", val)
                        }
                        isInvalid={Boolean(emailError)}
                        errorMessage={emailError}
                    />
                </div>

                <TextField>
                    <Label>{tSettings("fields.companyAddress")}</Label>
                    <Textarea
                        placeholder={tSettings("ph.companyAddress")}
                        value={form.companyAddress ?? ""}
                        onChange={(e) =>
                            updateField("companyAddress", e.target.value)
                        }
                        rows={3}
                    />
                </TextField>

                <div className="flex flex-col gap-3">
                    <Input
                        type="url"
                        label={tSettings("fields.companyLogo")}
                        placeholder={tSettings("ph.companyLogo")}
                        value={form.companyLogo ?? ""}
                        onValueChange={(val) => updateField("companyLogo", val)}
                    />

                    {logoUrl && (
                        <div className="flex flex-col gap-2">
                            <span className="text-default-500 text-xs">
                                {tSettings("lbl.logoPreview")}
                            </span>
                            <div className="flex h-24 w-48 items-center justify-center overflow-hidden rounded-lg border border-zinc-200 bg-zinc-50 p-2 dark:border-zinc-700 dark:bg-zinc-900">
                                {/* Dynamic external logo URL configured by admin */}
                                {/* eslint-disable-next-line @next/next/no-img-element */}
                                <img
                                    src={logoUrl}
                                    alt={tSettings("fields.companyLogo")}
                                    className="max-h-full max-w-full object-contain"
                                />
                            </div>
                        </div>
                    )}
                </div>

                <div className="flex justify-end gap-2 border-t border-zinc-200 pt-4 dark:border-zinc-700">
                    <Button
                        variant="outline"
                        onPress={fetchProfile}
                        isDisabled={isSaving}
                    >
                        {tSettings("btn.refresh")}
                    </Button>
                    <Button
                        variant="primary"
                        onPress={handleSubmit}
                        isLoading={isSaving}
                    >
                        {tSettings("btn.save")}
                    </Button>
                </div>
            </div>
        </Card>
    );
}
