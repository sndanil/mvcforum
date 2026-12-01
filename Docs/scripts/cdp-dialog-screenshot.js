// Открывает диалог вставки изображения и снимает скриншот.
// Запуск: node cdp-dialog-screenshot.js <url> <out.png> <cookieValue> <expression>
const http = require('http');
const fs = require('fs');

const [url, out, cookie, expression] = process.argv.slice(2);
const DEBUG_PORT = 9333;

function getJson(path) {
    return new Promise((resolve, reject) => {
        http.get({ host: '127.0.0.1', port: DEBUG_PORT, path }, (res) => {
            let data = '';
            res.on('data', (chunk) => (data += chunk));
            res.on('end', () => resolve(JSON.parse(data)));
        }).on('error', reject);
    });
}

const sleep = (ms) => new Promise((r) => setTimeout(r, ms));

(async () => {
    const targets = await getJson('/json');
    const page = targets.find((t) => t.type === 'page');
    const ws = new WebSocket(page.webSocketDebuggerUrl);
    const pending = new Map();
    let nextId = 0;

    ws.onmessage = (event) => {
        const message = JSON.parse(event.data);
        if (message.id && pending.has(message.id)) {
            const { resolve, reject } = pending.get(message.id);
            pending.delete(message.id);
            message.error ? reject(new Error(JSON.stringify(message.error))) : resolve(message.result);
        }
    };

    const send = (method, params) => new Promise((resolve, reject) => {
        const id = ++nextId;
        pending.set(id, { resolve, reject });
        ws.send(JSON.stringify({ id, method, params }));
    });

    await new Promise((resolve) => (ws.onopen = resolve));
    await send('Network.enable');
    await send('Network.setCookie', { name: 'MvcForumAuth', value: cookie, domain: '127.0.0.1', path: '/', httpOnly: true });
    await send('Page.enable');
    await send('Emulation.setDeviceMetricsOverride', { width: 1400, height: 1000, deviceScaleFactor: 1, mobile: false });
    await send('Page.navigate', { url });
    await sleep(9000);

    const result = await send('Runtime.evaluate', { expression, returnByValue: true, awaitPromise: true });
    console.log('eval:', JSON.stringify(result.result && result.result.value));
    await sleep(3000);

    const shot = await send('Page.captureScreenshot', { format: 'png' });
    fs.writeFileSync(out, Buffer.from(shot.data, 'base64'));
    console.log('saved', out);
    ws.close();
})().catch((error) => {
    console.error('error', error.message);
    process.exit(1);
});
