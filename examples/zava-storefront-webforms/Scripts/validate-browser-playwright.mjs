import fs from 'node:fs/promises';
import path from 'node:path';

const playwrightImport = process.env.PLAYWRIGHT_IMPORT || 'playwright';
const { chromium } = await import(playwrightImport.startsWith('file:')
  ? playwrightImport
  : playwrightImport);

const baseUrl = process.env.ZAVA_BASE_URL || 'http://localhost:5108/';
const outputDir = path.resolve('output/playwright/zava-webforms');

function absolute(relativePath) {
  return new URL(relativePath, baseUrl).toString();
}

async function assertText(page, expected) {
  const bodyText = await page.locator('body').textContent({ timeout: 10000 });
  if (!bodyText.includes(expected)) {
    throw new Error(`Expected page text to include "${expected}" at ${page.url()}`);
  }
}

async function assertStatus(page, relativePath, expectedText) {
  const response = await page.goto(absolute(relativePath), { waitUntil: 'domcontentloaded' });
  if (!response || response.status() !== 200) {
    throw new Error(`${relativePath} returned ${response ? response.status() : 'no response'}`);
  }
  await assertText(page, expectedText);
}

async function clickAndWait(page, locator) {
  await Promise.all([
    page.waitForLoadState('domcontentloaded'),
    locator.click()
  ]);
}

async function main() {
  await fs.mkdir(outputDir, { recursive: true });
  const browser = await chromium.launch({ headless: true });
  const context = await browser.newContext({ viewport: { width: 1280, height: 900 } });
  const page = await context.newPage();
  const evidence = [];

  try {
    await assertStatus(page, '/', 'Our Products');
    await page.screenshot({ path: path.join(outputDir, '01-home.png'), fullPage: true });
    evidence.push('Home loaded at /');

    const productCards = await page.locator('.product-card').count();
    if (productCards !== 10) {
      throw new Error(`Expected 10 product cards, found ${productCards}`);
    }
    evidence.push('Catalog shows 10 products');

    await assertStatus(page, '/Default.aspx', 'Our Products');
    await assertStatus(page, '/Privacy.aspx', 'Privacy Policy');
    await assertStatus(page, '/Cart.aspx', 'Your cart is empty');
    evidence.push('Direct links /Default.aspx, /Privacy.aspx, /Cart.aspx validate');

    await page.getByRole('link', { name: 'Continue Shopping' }).click();
    await page.waitForLoadState('domcontentloaded');
    await assertText(page, 'Our Products');
    evidence.push('Empty cart Continue Shopping link works');

    await page.getByRole('link', { name: 'Privacy' }).first().click();
    await page.waitForLoadState('domcontentloaded');
    await assertText(page, 'Privacy Policy');
    evidence.push('Header Privacy link works');

    await page.getByRole('link', { name: 'Home' }).click();
    await page.waitForLoadState('domcontentloaded');
    await assertText(page, 'Our Products');
    evidence.push('Header Home link works');

    await clickAndWait(page, page.locator('input[type="submit"][value="Buy"]').first());
    await clickAndWait(page, page.locator('input[type="submit"][value="Buy"]').first());
    await assertText(page, 'Cart (2)');
    evidence.push('Buy postback adds duplicate product and cart badge increments');

    await page.getByRole('link', { name: 'Cart (2)' }).click();
    await page.waitForLoadState('domcontentloaded');
    await assertText(page, 'Shopping Cart');
    await assertText(page, 'Wireless Noise-Canceling Headphones');
    await assertText(page, '$399.98');
    await page.screenshot({ path: path.join(outputDir, '02-cart.png'), fullPage: true });
    evidence.push('Cart link shows line item, subtotal, and order summary');

    const quantityBox = page.locator('input.quantity-box');
    await quantityBox.fill('3');
    await clickAndWait(page, page.locator('input[type="submit"][value="Update"]'));
    await assertText(page, 'Cart (3)');
    await assertText(page, '$599.97');
    evidence.push('Quantity update postback works');

    await clickAndWait(page, page.locator('input[type="submit"][value="Remove"]'));
    await assertText(page, 'Your cart is empty');
    evidence.push('Remove postback works');

    await page.getByRole('link', { name: 'Continue Shopping' }).click();
    await page.waitForLoadState('domcontentloaded');
    await clickAndWait(page, page.locator('input[type="submit"][value="Buy"]').first());
    await page.getByRole('link', { name: 'Cart (1)' }).click();
    await page.waitForLoadState('domcontentloaded');
    await clickAndWait(page, page.locator('input[type="submit"][value="Checkout"]'));
    await assertText(page, 'Order Successful!');
    await assertText(page, 'Cart (0)');
    await page.screenshot({ path: path.join(outputDir, '03-success.png'), fullPage: true });
    evidence.push('Checkout saves order, clears cart, and shows success page');

    await page.getByRole('link', { name: 'Continue Shopping' }).click();
    await page.waitForLoadState('domcontentloaded');
    await assertText(page, 'Our Products');
    evidence.push('Success Continue Shopping link works');

    await page.getByRole('link', { name: 'Privacy' }).last().click();
    await page.waitForLoadState('domcontentloaded');
    await assertText(page, 'Privacy Policy');
    evidence.push('Footer Privacy link works');

    console.log(JSON.stringify({
      baseUrl,
      screenshots: [
        path.join(outputDir, '01-home.png'),
        path.join(outputDir, '02-cart.png'),
        path.join(outputDir, '03-success.png')
      ],
      evidence
    }, null, 2));
  } finally {
    await browser.close();
  }
}

main().catch(error => {
  console.error(error);
  process.exit(1);
});
