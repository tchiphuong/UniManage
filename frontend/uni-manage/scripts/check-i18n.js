/**
 * Pre-build / CI guard to ensure all i18n message JSON files share the exact same key structure.
 * Exits with code 1 if any key is missing or mismatched across locales.
 */
const fs = require("node:fs");
const path = require("node:path");

const messagesDir = path.join(__dirname, "..", "messages");
const jsonFiles = fs
    .readdirSync(messagesDir)
    .filter((file) => file.endsWith(".json"))
    .sort();

if (jsonFiles.length < 2) {
    console.error("Expected at least 2 locale JSON files in messages/.");
    process.exit(1);
}

/**
 * Flattens a nested JSON object into a sorted Set of dot-notation leaf keys.
 */
function flattenKeys(obj, prefix = "") {
    const keys = new Set();
    for (const [key, value] of Object.entries(obj)) {
        const fullKey = prefix ? `${prefix}.${key}` : key;
        if (value && typeof value === "object" && !Array.isArray(value)) {
            for (const nested of flattenKeys(value, fullKey)) {
                keys.add(nested);
            }
        } else {
            keys.add(fullKey);
        }
    }
    return keys;
}

const localeKeys = new Map();
for (const file of jsonFiles) {
    const content = JSON.parse(
        fs.readFileSync(path.join(messagesDir, file), "utf8"),
    );
    localeKeys.set(file, flattenKeys(content));
}

const allKeys = new Set();
for (const keys of localeKeys.values()) {
    for (const key of keys) {
        allKeys.add(key);
    }
}

let hasMismatch = false;
for (const [file, keys] of localeKeys.entries()) {
    const missing = [...allKeys].filter((k) => !keys.has(k)).sort();
    if (missing.length > 0) {
        hasMismatch = true;
        console.error(`[i18n:check] ${file} missing ${missing.length} key(s):`);
        for (const k of missing.slice(0, 30)) {
            console.error(`  - ${k}`);
        }
        if (missing.length > 30) {
            console.error(`  ... and ${missing.length - 30} more`);
        }
    }
}

if (hasMismatch) {
    process.exit(1);
}

console.log(
    `[i18n:check] OK - ${jsonFiles.join(", ")} share ${allKeys.size} matching keys.`,
);
