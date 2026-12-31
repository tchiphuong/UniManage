"use client";

import { ChatBubbleLeftRightIcon } from "@heroicons/react/24/outline";
import { useTranslations } from "next-intl";

import { Avatar } from "@/components/common";
import { Comment } from "@/types";

interface RecentCommentsProps {
    comments: Comment[];
}

export function RecentComments({ comments }: RecentCommentsProps) {
    const t = useTranslations();

    return (
        <div className="rounded-xl border border-zinc-200 bg-white p-6 shadow-lg dark:border-zinc-700 dark:bg-zinc-800">
            <h3 className="mb-4 flex items-center text-lg font-semibold text-gray-800 dark:text-gray-200">
                <ChatBubbleLeftRightIcon className="mr-2 h-5 w-5 text-indigo-500" />
                {t("widgets.recentFeedback")}
            </h3>
            <div className="space-y-4">
                {comments.map((comment) => (
                    <div
                        key={comment.id}
                        className="rounded-lg bg-gray-50 p-3 transition-colors hover:bg-gray-100 dark:bg-zinc-700/50 dark:hover:bg-gray-700"
                    >
                        <div className="flex items-start gap-3">
                            <div className="flex flex-shrink-0 items-center gap-2.5">
                                <Avatar size="sm">
                                    <Avatar.Image
                                        alt={comment.user.username}
                                        src={`https://i.pravatar.cc/150?u=${comment.user.id}`}
                                    />
                                    <Avatar.Fallback>
                                        {comment.user.username
                                            .slice(0, 2)
                                            .toUpperCase()}
                                    </Avatar.Fallback>
                                </Avatar>
                                <div className="flex flex-col">
                                    <span className="text-foreground text-sm font-medium leading-tight">
                                        {comment.user.username}
                                    </span>
                                    <span className="text-muted text-xs">
                                        @{comment.user.username}
                                    </span>
                                </div>
                            </div>
                            <div className="min-w-0 flex-1">
                                <p className="line-clamp-2 text-sm text-gray-600 italic dark:text-gray-300">
                                    "{comment.body}"
                                </p>
                            </div>
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}
