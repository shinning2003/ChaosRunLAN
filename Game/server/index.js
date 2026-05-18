const dgram = require('dgram');
const http = require('http');
const WebSocket = require('ws');
const os = require('os');

const BROADCAST_PORT = 7777;
const GAME_PORT = 8080;

let players = {};
let nextId = 1;
let roomName = 'Chaos Room';
let gameStarted = false;

// Get local IP
function getLocalIP() {
    const interfaces = os.networkInterfaces();
    for (const name of Object.keys(interfaces)) {
        for (const iface of interfaces[name]) {
            if (iface.family === 'IPv4' && !iface.internal) {
                if (iface.address.startsWith('192.168.') || iface.address.startsWith('10.')) {
                    return iface.address;
                }
            }
        }
    }
    return '127.0.0.1';
}

const localIP = getLocalIP();

// UDP Broadcast Server Discovery
const broadcastServer = dgram.createSocket({ type:'udp4', reuseAddr:true });

broadcastServer.on('message', (msg, rinfo) => {
    const message = msg.toString();
    if (message === 'CHAOSRUN_DISCOVER') {
        const response = JSON.stringify({
            type:'server_found',
            name: roomName,
            ip: localIP,
            port: GAME_PORT,
            players: Object.keys(players).length,
            maxPlayers: 5,
            version: '1.0.0'
        });
        broadcastServer.send(response, rinfo.port, rinfo.address);
        console.log(`[Discovery] Responded to ${rinfo.address}`);
    }
});

broadcastServer.bind(BROADCAST_PORT, () => {
    broadcastServer.setBroadcast(true);
    console.log(`[Discovery] Listening on port ${BROADCAST_PORT}`);
});

// Periodic broadcast
setInterval(() => {
    const msg = JSON.stringify({
        type:'broadcast',
        name: roomName,
        ip: localIP,
        port: GAME_PORT,
        players: Object.keys(players).length,
        maxPlayers: 5
    });
    broadcastServer.send(msg, BROADCAST_PORT, '255.255.255.255');
}, 2000);

// HTTP Server for game files
const httpServer = http.createServer((req, res) => {
    if (req.url === '/' || req.url === '/index.html') {
        const fs = require('fs');
        const path = require('path');
        const htmlPath = path.join(__dirname, 'index.html');
        fs.readFile(htmlPath, (err, data) => {
            if (err) {
                res.writeHead(500);
                res.end('Error loading game');
                return;
            }
            res.writeHead(200, { 'Content-Type':'text/html' });
            res.end(data);
        });
    } else {
        res.writeHead(404);
        res.end('Not found');
    }
});

// WebSocket Server for game networking
const wss = new WebSocket.Server({ server: httpServer });

wss.on('connection', (ws) => {
    const id = nextId++;
    players[id] = { ws, id, name:'Player', x:0, y:0, vx:0, vy:0, health:100, score:0, ready:false };

    ws.send(JSON.stringify({ type:'welcome', id }));
    broadcastPlayerList();

    console.log(`[Game] Player ${id} connected (${Object.keys(players).length} total)`);

    ws.on('message', (data) => {
        try {
            const msg = JSON.parse(data);
            handleMessage(id, msg);
        } catch(e) {}
    });

    ws.on('close', () => {
        delete players[id];
        broadcastPlayerList();
        console.log(`[Game] Player ${id} disconnected`);
    });
});

function handleMessage(playerId, msg) {
    switch(msg.type) {
        case 'join':
            if (players[playerId]) {
                players[playerId].name = msg.name || 'Player';
                broadcastPlayerList();
            }
            break;
        case 'ready':
            if (players[playerId]) {
                players[playerId].ready = msg.ready;
                broadcastPlayerList();
            }
            break;
        case 'input':
            if (players[playerId]) {
                players[playerId].vx = msg.vx || 0;
                if (msg.jump) players[playerId].vy = -15;
            }
            break;
        case 'start':
            if (playerId === 1) { // Host only
                gameStarted = true;
                broadcastToAll({ type:'gameStart', map:'jungle' });
            }
            break;
    }
}

function broadcastPlayerList() {
    const list = Object.values(players).map(p => ({
        id: p.id,
        name: p.name,
        ready: p.ready,
        isHost: p.id === 1
    }));
    broadcastToAll({ type:'playerList', players:list });
}

function broadcastToAll(msg) {
    const data = JSON.stringify(msg);
    Object.values(players).forEach(p => {
        if (p.ws.readyState === WebSocket.OPEN) {
            p.ws.send(data);
        }
    });
}

// Game state broadcast
setInterval(() => {
    if (gameStarted && Object.keys(players).length > 0) {
        const state = {};
        Object.values(players).forEach(p => {
            state[p.id] = { x:p.x, y:p.y, vx:p.vx, vy:p.vy, health:p.health, score:p.score };
        });
        broadcastToAll({ type:'state', players:state });
    }
}, 50);

httpServer.listen(GAME_PORT, '0.0.0.0', () => {
    console.log(`\n========================================`);
    console.log(`  CHAOS RUN LAN Server`);
    console.log(`  IP: ${localIP}`);
    console.log(`  Port: ${GAME_PORT}`);
    console.log(`  Share this IP with friends!`);
    console.log(`  Open browser: http://${localIP}:${GAME_PORT}`);
    console.log(`========================================\n`);
});
