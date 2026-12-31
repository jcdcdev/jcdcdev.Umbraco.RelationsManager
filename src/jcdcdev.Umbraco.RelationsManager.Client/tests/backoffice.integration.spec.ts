import { expect, test, type Locator, type Page } from "@playwright/test";

const adminEmail = "admin@example.com";
const adminPassword = "1234567890";
const relatedElementRelationTypeKey = "9eaf0f14-a7bc-3883-9300-88a7ae23cf75";
const relationComment = "Integration test relation";

async function login(page: Page) {
    await page.goto("/umbraco");
    await expect(page.locator('input[name="username"]')).toBeVisible();
    await page.locator('input[name="username"]').fill(adminEmail);
    await page.locator('input[name="password"]').fill(adminPassword);
    await page.getByRole("button", { name: "Login" }).click();
    await expect(page).toHaveURL(/\/umbraco\/section\/content/);
}

async function pickDocument(page: Page, editor: Locator, cardIndex: number, itemName: string) {
    await editor.locator(".content-picker").nth(cardIndex).click();

    const entityIcon = editor.locator(".entity-icon").filter({ hasText: "Document" });
    await expect(entityIcon).toBeVisible();
    await entityIcon.click();

    const modal = page.locator("umb-document-picker-modal, umb-tree-picker-modal");
    await expect(modal).toBeVisible();

    await modal.locator('uui-menu-item[label="Content"]').locator("#caret-button").click();
    await expect(modal.locator('uui-menu-item[label="Home"]')).toBeVisible();

    if (itemName !== "Home") {
        await modal.locator('uui-menu-item[label="Home"]').locator("#caret-button").click();
    }

    const item = modal.locator(`uui-menu-item[label="${itemName}"]`);
    await expect(item).toBeVisible();
    await item.click();

    const choose = modal.locator('uui-button[label="Choose"]');
    await expect(choose).not.toHaveAttribute("disabled", "");
    await choose.click();
    await expect(modal).toBeHidden();

    await expect(editor.locator("uui-card-block-type").nth(cardIndex)).toHaveAttribute("name", itemName);
}

async function getRelationCount(page: Page, relationTypeKey: string, authorizationHeader?: string) {
    return await page.evaluate(async ({ key, authorization }) => {
        const response = await fetch(`/umbraco/relationsmanager/api/v1/relation/${key}?page=1&take=10`, {
            credentials: "include",
            headers: authorization ? { Authorization: authorization } : undefined
        });
        const body = await response.json();
        return body.relations.totalItems as number;
    }, { key: relationTypeKey, authorization: authorizationHeader });
}

test.describe.configure({ mode: "serial" });

test("relations manager backoffice creates, lists and deletes a relation", async ({ page }) => {
    let authorizationHeader: string | undefined;
    page.on("request", request => {
        const authorization = request.headers()["authorization"];
        if (authorization?.startsWith("Bearer ")) {
            authorizationHeader = authorization;
        }
    });

    await login(page);

    const sectionLink = page.locator('a[href$="section/relations-manager"]');
    await expect(sectionLink).toBeVisible();
    await sectionLink.click();
    await expect(page).toHaveURL(/\/umbraco\/section\/relations-manager$/);

    const relationTypesMenu = page.locator('uui-menu-item[label="Relation Types"]');
    await expect(relationTypesMenu).toBeVisible();
    await relationTypesMenu.locator("#caret-button").click();

    const relationTypeLink = page.getByRole("link", { name: "Related Element", exact: true });
    await expect(relationTypeLink).toBeVisible();
    await relationTypeLink.click();
    await expect(page).toHaveURL(new RegExp(relatedElementRelationTypeKey));

    const editor = page.locator("relations-manager-editor");
    await expect(editor.locator("p").filter({ hasText: "No relations found" })).toBeVisible();
    expect(await getRelationCount(page, relatedElementRelationTypeKey, authorizationHeader)).toBe(0);

    await page.locator("uui-tab").filter({ hasText: "Create" }).click();
    const createEditor = page.locator("create-relation-editor");
    await expect(createEditor).toBeVisible();

    await pickDocument(page, createEditor, 0, "Home");
    await pickDocument(page, createEditor, 1, "Content 1");
    await createEditor.locator('input[name="comment"]').fill(relationComment);

    const submit = createEditor.locator('uui-button[label="Submit"]');
    await expect(submit).not.toHaveAttribute("disabled", "");
    await submit.click();
    await expect(createEditor.locator("uui-toast-notification").filter({ hasText: "Relation created" })).toBeVisible();
    expect(await getRelationCount(page, relatedElementRelationTypeKey, authorizationHeader)).toBe(1);

    await page.locator("uui-tab").filter({ hasText: "Edit" }).click();
    const row = editor.locator("uui-table-row").filter({ hasText: "Home" }).filter({ hasText: "Content 1" });
    await expect(row).toBeVisible();
    await expect(row).toContainText(relationComment);

    await row.locator("uui-checkbox").click();
    const deleteButton = editor.locator('uui-button[label="Delete"]');
    await expect(deleteButton).not.toHaveAttribute("disabled", "");
    await deleteButton.click();

    const confirmDelete = editor.locator("uui-modal-dialog uui-button").filter({ hasText: "Delete" });
    await expect(confirmDelete).toBeVisible();
    await confirmDelete.click();

    await expect(editor.locator("uui-toast-notification").filter({ hasText: "Relations deleted" })).toBeVisible();
    await expect(editor.locator("p").filter({ hasText: "No relations found" })).toBeVisible();
    expect(await getRelationCount(page, relatedElementRelationTypeKey, authorizationHeader)).toBe(0);
});
