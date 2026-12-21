const DEFAULT_MOVES = ["Rock", "Paper", "Scissors"];
const MAX_MOVES = 99;
const MAX_NAME = 24;
const ICONS = {
  rock: "🪨", paper: "📄", scissors: "✂️", fire: "🔥", water: "💧", earth: "🌍", air: "💨", lightning: "⚡",
  ice: "🧊", storm: "⛈️", lava: "🌋", volcano: "🌋", shadow: "🌑", light: "💡", dragon: "🐉", kraken: "🐙",
  unicorn: "🦄", golem: "🗿", robot: "🤖", borg: "🤖", cyborg: "🦾", ninja: "🥷", wizard: "🧙", knight: "🛡️",
  viking: "🪓", tiger: "🐅", wolf: "🐺", cobra: "🐍", eagle: "🦅", falcon: "🦅", shark: "🦈", bear: "🐻",
  scorpion: "🦂", tornado: "🌪️", tsunami: "🌊", sword: "🗡️", shield: "🛡️", hammer: "🔨", arrow: "🏹",
  diamond: "💎", crystal: "🔮", gold: "🥇", comet: "☄️", meteor: "☄️", nova: "🌟", nebula: "🌌",
  saturn: "🪐", jupiter: "🪐", zeus: "⚡", thor: "⚡", poseidon: "🔱", hades: "💀", ra: "☀️", apollo: "☀️"
};

let moves = [...DEFAULT_MOVES];
let draft = [];
let round = null;
let reveal = null;

const $ = id => document.getElementById(id);
const settingsModal = new bootstrap.Modal($("settingsModal"));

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

const icon = name => ICONS[name.trim().toLowerCase()] ?? (name.trim()[0] ?? "?").toUpperCase();

function moveFace(name) {
  return [el("div", "move-icon", icon(name)), el("div", "fw-semibold text-break", name)];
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

async function newRound() {
  showError("");
  round = reveal = null;
  $("youSlot").replaceChildren(el("div", "move-icon text-muted", "?"), el("div", "text-muted", "Pick a move"));
  $("cpuSlot").replaceChildren(el("div", "move-icon text-muted", "?"), el("div", "text-muted", "Hidden"));
  $("result").classList.add("d-none");
  $("pick").classList.remove("d-none");
  $("hmac").textContent = "…";
  $("moveCount").textContent = `${moves.length} moves`;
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
  $("deck").replaceChildren(...moves.map((name, i) => {
    const b = el("button", "btn btn-outline-primary move-btn");
    b.append(...moveFace(name));
    b.disabled = disabled;
    b.onclick = () => play(i);
    return b;
  }));
}

async function play(i) {
  if (!round) return;
  renderDeck(true);
  try {
    reveal = await api(`/api/rounds/${round.id}/play`, { move: i });
  } catch (e) {
    await newRound();
    showError(e.message);
    return;
  }

  $("youSlot").replaceChildren(...moveFace(moves[i]));
  $("cpuSlot").replaceChildren(...moveFace(reveal.computerMove));
  $("banner").className = "alert d-flex flex-wrap align-items-center justify-content-between gap-2 " +
    { win: "alert-success", lose: "alert-danger", draw: "alert-warning" }[reveal.outcome];
  $("outcome").textContent = { win: "Victory!", lose: "Defeat.", draw: "Draw." }[reveal.outcome];
  $("explain").textContent = {
    win: `${moves[i]} beats ${reveal.computerMove}.`,
    lose: `${reveal.computerMove} beats ${moves[i]}.`,
    draw: "Same move."
  }[reveal.outcome];

  $("keyOut").textContent = reveal.key;
  $("moveOut").textContent = reveal.computerMove;
  $("hmacOut").textContent = round.hmac;
  $("verifyResult").replaceChildren();
  $("cliHint").textContent = `printf '%s' '${reveal.computerMove.replace(/'/g, "'\\''")}' | openssl dgst -sha256 -mac HMAC -macopt hexkey:${reveal.key}`;
  $("pick").classList.add("d-none");
  $("result").classList.remove("d-none");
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
    out.className = `text-break fw-semibold ${ok ? "text-success" : "text-danger"}`;
    out.replaceChildren(ok ? "Match. Computed in your browser: " : "Mismatch. Computed in your browser: ", el("code", "", computed));
  } catch {
    out.className = "text-danger";
    out.textContent = "This browser can't compute HMAC here (WebCrypto needs HTTPS or localhost).";
  }
};

$("nextBtn").onclick = newRound;

function renderTable(box, list) {
  const n = list.length;
  const valid = n >= 3 && n % 2 === 1;
  const t = el("table", "table table-sm table-bordered text-center rules mb-0");
  const head = t.createTHead().insertRow();
  head.appendChild(el("th", "", "You \\ PC"));
  list.forEach(m => head.appendChild(el("th", "", m)));
  const body = t.createTBody();
  list.forEach((m, i) => {
    const r = body.insertRow();
    r.appendChild(el("th", "", m));
    list.forEach((_, j) => {
      const o = valid ? outcome(i, j, n) : "";
      r.appendChild(el("td", { win: "text-success", lose: "text-danger", draw: "text-muted" }[o] ?? "", { win: "Win", lose: "Lose", draw: "—" }[o] ?? "?"));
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
    const li = el("li", "list-group-item d-flex align-items-center gap-2");
    const input = el("input", "form-control form-control-sm");
    input.value = name;
    input.maxLength = MAX_NAME;
    input.oninput = () => { draft[i] = input.value; refreshDraft(); };
    const del = el("button", "btn btn-sm btn-outline-danger");
    del.title = "Remove";
    del.appendChild(el("i", "bi bi-trash"));
    del.onclick = () => { draft.splice(i, 1); renderDraft(); };
    li.append(el("i", "bi bi-grip-vertical handle"), el("span", "text-muted idx", i + 1), input, del);
    return li;
  }));
  refreshDraft();
}

function refreshDraft() {
  const list = draft.map(m => m.trim());
  const n = list.length;
  const err = validate(list);
  const odd = n >= 3 && n % 2 === 1;
  $("count").className = `badge ms-auto ${odd ? "text-bg-success" : "text-bg-danger"}`;
  $("count").textContent = `${n} moves${odd ? "" : n < 3 ? ", need at least 3" : ", must be odd"}`;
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
