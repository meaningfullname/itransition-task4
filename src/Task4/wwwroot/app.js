const DEFAULT_MOVES = ["Rock", "Paper", "Scissors"];
const MAX_MOVES = 99;
const MAX_NAME = 24;
const ICONS = {
  rock: "🪨", paper: "📄", scissors: "✂️", fire: "🔥", water: "💧", earth: "🌍", air: "💨", lightning: "⚡",
  ice: "🧊", storm: "⛈️", lava: "🌋", volcano: "🌋", shadow: "🌑", light: "💡", dragon: "🐉", phoenix: "🐦‍🔥",
  kraken: "🐙", unicorn: "🦄", golem: "🗿", sphinx: "🦁", robot: "🤖", cyborg: "🦾", borg: "🤖", ninja: "🥷",
  pirate: "🏴‍☠️", wizard: "🧙", knight: "🛡️", viking: "🪓", tiger: "🐅", wolf: "🐺", cobra: "🐍", falcon: "🦅",
  eagle: "🦅", shark: "🦈", bear: "🐻", scorpion: "🦂", panther: "🐆", tornado: "🌪️", tsunami: "🌊", glacier: "🏔️",
  avalanche: "🏔️", desert: "🏜️", jungle: "🌴", sword: "🗡️", dagger: "🗡️", shield: "🛡️", hammer: "🔨", arrow: "🏹",
  axe: "🪓", diamond: "💎", crystal: "🔮", gold: "🥇", comet: "☄️", meteor: "☄️", eclipse: "🌘", nova: "🌟",
  supernova: "💥", nebula: "🌌", saturn: "🪐", jupiter: "🪐", mars: "🔴", pluto: "🪐", thor: "⚡", zeus: "⚡",
  poseidon: "🔱", hades: "💀", anubis: "🐺", ra: "☀️", apollo: "☀️", artemis: "🏹", odin: "👁️", loki: "🐍",
  osiris: "🌾", isis: "🪽", horus: "🦅", thoth: "📜", bastet: "🐈‍⬛", sekhmet: "🦁", athena: "🦉", ares: "⚔️",
  hermes: "🪽", freya: "🌸", tyr: "⚖️", heimdall: "📯", fenrir: "🐺", minotaur: "🐂", hydra: "🐍", griffin: "🦅",
  pegasus: "🐎", cerberus: "🐕", leviathan: "🐋", banshee: "👻", basilisk: "🐍", chimera: "🦁", wyvern: "🐉",
  samurai: "⚔️", spear: "🔱", emerald: "💚", ruby: "♦️", obsidian: "🖤", iron: "⚙️", quasar: "✨", pulsar: "💫",
  titan: "🌕", venus: "♀️", mercury: "☿️", neptune: "🔵", europa: "🌑"
};

let moves = [...DEFAULT_MOVES];
let draft = [];
let round = null;
let reveal = null;

const $ = id => document.getElementById(id);
const settingsModal = new bootstrap.Modal($("settingsModal"));
const sleep = ms => new Promise(r => setTimeout(r, ms));

function outcome(i, j, n) {
  const d = (j - i + n) % n;
  if (d === 0) return "draw";
  return d <= (n - 1) / 2 ? "lose" : "win";
}

function el(tag, cls, text) {
  const e = document.createElement(tag);
  if (cls) e.className = cls;
  if (text !== undefined) e.textContent = text;
  return e;
}

const color = (i, n) => `hsl(${Math.round(i * 360 / n + 15)}, 70%, 52%)`;
const icon = name => ICONS[name.trim().toLowerCase()] ?? (name.trim()[0] ?? "?").toUpperCase();

function card(target, name, i, n) {
  target.style.setProperty("--c", color(i, n));
  target.replaceChildren(el("div", "icon", icon(name)), el("div", "name", name));
  return target;
}

function showError(msg) {
  $("error").textContent = msg;
  $("error").classList.toggle("d-none", !msg);
}

async function api(url, body) {
  const res = await fetch(url, { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(body) });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) throw new Error(data.error || `Request failed (${res.status})`);
  return data;
}

function idleSlots() {
  $("youSlot").className = "slot empty";
  $("youSlot").replaceChildren(el("div", "placeholder", "?"));
  $("cpuSlot").className = "slot sealed";
  $("cpuSlot").replaceChildren(el("i", "bi bi-lock-fill"), el("div", "sealed-text", "Move sealed"));
}

async function newRound() {
  showError("");
  round = reveal = null;
  idleSlots();
  $("vs").classList.remove("d-none");
  $("result").classList.add("d-none");
  $("proof").classList.add("d-none");
  $("deckPanel").classList.remove("d-none");
  $("hmac").textContent = "…";
  $("movePill").textContent = `${moves.length} moves`;
  renderDeck(true);
  renderTable($("rulesTable"), moves);
  try {
    round = await api("/api/rounds", { moves });
    $("hmac").textContent = round.hmac;
    renderDeck(false);
  } catch (e) {
    showError(e.message);
  }
}

function renderDeck(disabled) {
  const n = moves.length;
  $("deck").replaceChildren(...moves.map((name, i) => {
    const b = card(el("button", "move"), name, i, n);
    b.disabled = disabled;
    b.title = "Beats: " + moves.filter((_, j) => outcome(i, j, n) === "win").join(", ");
    b.onclick = () => play(i);
    return b;
  }));
}

async function play(i) {
  if (!round) return;
  const n = moves.length;
  [...$("deck").children].forEach((b, j) => { b.disabled = true; b.classList.toggle("picked", j === i); });
  $("youSlot").className = "slot pop";
  card($("youSlot"), moves[i], i, n);
  $("cpuSlot").classList.add("thinking");

  try {
    [reveal] = await Promise.all([api(`/api/rounds/${round.id}/play`, { move: i }), sleep(900)]);
  } catch (e) {
    await newRound();
    showError(e.message);
    return;
  }

  $("cpuSlot").className = "slot flip";
  card($("cpuSlot"), reveal.computerMove, reveal.computerIndex, n);
  $("youSlot").classList.add(reveal.outcome);
  $("cpuSlot").classList.add({ win: "lose", lose: "win", draw: "draw" }[reveal.outcome]);

  $("banner").className = `banner ${reveal.outcome}`;
  $("banner").textContent = { win: "Victory!", lose: "Defeat", draw: "Draw" }[reveal.outcome];
  $("explain").textContent = {
    win: `${moves[i]} beats ${reveal.computerMove}`,
    lose: `${reveal.computerMove} beats ${moves[i]}`,
    draw: "Same move on both sides"
  }[reveal.outcome];
  $("vs").classList.add("d-none");
  $("result").classList.remove("d-none");

  $("keyOut").textContent = reveal.key;
  $("moveOut").textContent = reveal.computerMove;
  $("hmacOut").textContent = round.hmac;
  $("verifyResult").replaceChildren();
  $("cliHint").textContent = `printf '%s' '${reveal.computerMove.replace(/'/g, "'\\''")}' | openssl dgst -sha256 -mac HMAC -macopt hexkey:${reveal.key}`;
  $("deckPanel").classList.add("d-none");
  $("proof").classList.remove("d-none");
}

async function hmacHex(keyHex, message) {
  const keyBytes = new Uint8Array(keyHex.match(/../g).map(h => parseInt(h, 16)));
  const key = await crypto.subtle.importKey("raw", keyBytes, { name: "HMAC", hash: "SHA-256" }, false, ["sign"]);
  const sig = await crypto.subtle.sign("HMAC", key, new TextEncoder().encode(message));
  return [...new Uint8Array(sig)].map(b => b.toString(16).padStart(2, "0")).join("");
}

$("verifyBtn").onclick = async () => {
  const out = $("verifyResult");
  try {
    const computed = await hmacHex(reveal.key, reveal.computerMove);
    const ok = computed === round.hmac;
    out.className = ok ? "verify ok" : "verify bad";
    out.replaceChildren(
      el("i", ok ? "bi bi-check-circle-fill" : "bi bi-x-circle-fill"),
      ok ? " Match! Your browser got the same HMAC: " : " Mismatch! Your browser got: ",
      el("code", "", computed));
  } catch {
    out.className = "verify bad";
    out.textContent = "This browser can't compute HMAC here (WebCrypto needs HTTPS or localhost).";
  }
};

$("nextBtn").onclick = newRound;

function renderTable(box, list) {
  const n = list.length;
  const valid = n >= 3 && n % 2 === 1;
  const t = el("table", "table table-sm table-bordered rules mb-0");
  const head = t.createTHead().insertRow();
  head.appendChild(el("th", "", "You ↓ / PC →"));
  list.forEach((m, j) => head.appendChild(el("th", "", m)).style.setProperty("--c", color(j, n)));
  const body = t.createTBody();
  list.forEach((m, i) => {
    const r = body.insertRow();
    r.appendChild(el("th", "", m)).style.setProperty("--c", color(i, n));
    list.forEach((_, j) => {
      const o = valid ? outcome(i, j, n) : "";
      r.appendChild(el("td", o, { win: "Win", lose: "Lose", draw: "—" }[o] ?? "?"));
    });
  });
  box.replaceChildren(t);
}

function validate(list) {
  if (list.length < 3) return "At least 3 moves are needed.";
  if (list.length % 2 === 0) return `The number of moves must be odd, now it is ${list.length}. Add or remove one.`;
  if (list.length > MAX_MOVES) return `No more than ${MAX_MOVES} moves, please.`;
  const seen = new Set();
  for (const m of list) {
    if (!m) return "Move names can't be empty.";
    if (m.length > MAX_NAME) return `"${m}" is too long (max ${MAX_NAME} characters).`;
    if (seen.has(m.toLowerCase())) return `"${m}" is used twice.`;
    seen.add(m.toLowerCase());
  }
  return null;
}

function renderDraft() {
  $("editList").replaceChildren(...draft.map((name, i) => {
    const li = el("li", "edit-item");
    const input = el("input", "form-control form-control-sm");
    input.value = name;
    input.maxLength = MAX_NAME;
    input.oninput = () => { draft[i] = input.value; refreshDraft(); };
    const del = el("button", "btn btn-sm btn-outline-danger");
    del.title = "Remove";
    del.appendChild(el("i", "bi bi-trash"));
    del.onclick = () => { draft.splice(i, 1); renderDraft(); };
    li.append(el("i", "bi bi-grip-vertical handle"), el("span", "dot"), el("span", "idx", i + 1), input, del);
    return li;
  }));
  refreshDraft();
}

function refreshDraft() {
  const list = draft.map(m => m.trim());
  const n = list.length;
  const err = validate(list);
  [...$("editList").children].forEach((li, i) => li.style.setProperty("--c", color(i, n)));
  const count = $("count");
  const odd = n >= 3 && n % 2 === 1;
  count.className = `ms-auto count ${odd ? "ok" : "bad"}`;
  count.textContent = `${n} moves · ${odd ? "odd ✓" : n < 3 ? "need at least 3" : "even ✗"}`;
  $("settingsError").textContent = err ?? "";
  $("settingsError").classList.toggle("d-none", !err);
  $("saveSettings").disabled = !!err;
  $("addMove").disabled = n >= MAX_MOVES;
  renderTable($("editTable"), list);
}

new Sortable($("editList"), {
  handle: ".handle",
  animation: 150,
  onEnd: () => {
    draft = [...$("editList").querySelectorAll("input")].map(i => i.value);
    renderDraft();
  }
});

$("openSettings").onclick = () => {
  draft = [...moves];
  renderDraft();
  settingsModal.show();
};

$("addMove").onclick = async () => {
  try {
    const { name } = await api("/api/names/next", { moves: draft.map(m => m.trim()) });
    draft.push(name);
    renderDraft();
    $("editList").lastElementChild?.scrollIntoView({ block: "nearest" });
  } catch (e) {
    $("settingsError").textContent = e.message;
    $("settingsError").classList.remove("d-none");
  }
};

$("resetMoves").onclick = () => { draft = [...DEFAULT_MOVES]; renderDraft(); };

$("saveSettings").onclick = () => {
  moves = draft.map(m => m.trim());
  settingsModal.hide();
  newRound();
};

newRound();
