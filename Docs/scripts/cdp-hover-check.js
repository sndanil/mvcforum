// Проверяет цвет ссылки при наведении: наводит мышь через CDP и читает computed style.
// Запуск: node cdp-hover-check.js <url> <cookie> <selector>
const http = require('http');

const [url, cookie, selector] = process.argv.slice(2);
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
    await sleep(7000);

    const rectResult = await send('Runtime.evaluate', {
        expression: "(function(){var el=document.querySelector('" + selector + "');if(!el)return null;var r=el.getBoundingClientRect();el.scrollIntoView({block:'center'});r=el.getBoundingClientRect();return {x:r.left+r.width/2,y:r.top+r.height/2,text:el.textContent.trim().slice(0,40)};})()",
        returnByValue: true
    });

    const rect = rectResult.result && rectResult.result.value;
    if (!rect) {
        console.log('элемент не найден:', selector);
        ws.close();
        return;
    }

    await sleep(500);
    await send('Input.dispatchMouseEvent', { type: 'mouseMoved', x: Math.round(rect.x), y: Math.round(rect.y), button: 'none', clickCount: 0 });
    await sleep(700);

    const colorResult = await send('Runtime.evaluate', {
        expression: "(function(){var el=document.querySelector('" + selector + "');return el?getComputedStyle(el).color:null;})()",
        returnByValue: true
    });

    console.log(JSON.stringify({ text: rect.text, color: colorResult.result.value }));
    ws.close();
})().catch((error) => {
    console.error('error', error.message);
    process.exit(1);
});
