// ═══════════════════════════════════════════════════════════════
// similarity.js — Offcanvas panel logic for Ideas Similares
// ═══════════════════════════════════════════════════════════════

let currentIdeaId = null;
let currentThreshold = 5;
let cachedResults = [];

function openSimilarityPanel(ideaId) {
    currentIdeaId = ideaId;
    currentThreshold = parseInt(document.getElementById('thresholdSlider').value);

    document.getElementById('similarityPanel').classList.add('offcanvas-open');
    document.getElementById('offcanvasBackdrop').classList.add('offcanvas-backdrop-visible');
    document.body.style.overflow = 'hidden';

    fetchSimilarity(ideaId, currentThreshold / 100);
}

function closeSimilarityPanel() {
    document.getElementById('similarityPanel').classList.remove('offcanvas-open');
    document.getElementById('offcanvasBackdrop').classList.remove('offcanvas-backdrop-visible');
    document.body.style.overflow = '';
    cachedResults = [];
}

function updateThreshold(value) {
    currentThreshold = parseInt(value);
    document.getElementById('thresholdValue').textContent = value + '%';

    // Filter cached results client-side for instant feedback
    if (cachedResults.length > 0) {
        renderResults(cachedResults.filter(r => r.score * 100 >= currentThreshold));
    }
}

async function fetchSimilarity(ideaId, umbral) {
    const loading = document.getElementById('similarityLoading');
    const results = document.getElementById('similarityResults');

    loading.style.display = 'flex';
    results.innerHTML = '';

    try {
        const response = await fetch(`/Ideas/AnalizarSimilitud?id=${ideaId}&umbral=0.01`);
        if (!response.ok) throw new Error('Error del servidor');

        cachedResults = await response.json();
        const filtered = cachedResults.filter(r => r.score * 100 >= currentThreshold);
        renderResults(filtered);
    } catch (err) {
        results.innerHTML = `<div class="match-empty"><p style="color:#f87171">❌ Error al analizar: ${err.message}</p></div>`;
    } finally {
        loading.style.display = 'none';
    }
}

function renderResults(matches) {
    const container = document.getElementById('similarityResults');

    if (matches.length === 0) {
        container.innerHTML = `
            <div class="match-empty">
                <div style="font-size:2.5rem; margin-bottom:0.75rem">🌟</div>
                <p style="color:var(--text-dim)">¡Tu idea es única! No se encontraron similitudes por encima del umbral.</p>
            </div>`;
        return;
    }

    container.innerHTML = matches.map((m, idx) => {
        const pct = (m.score * 100).toFixed(1);
        const barColor = getScoreColor(m.score);
        const delay = idx * 60;
        const truncDesc = m.descripcion.length > 120 ? m.descripcion.substring(0, 120) + '…' : m.descripcion;

        return `
            <div class="match-card" style="animation-delay:${delay}ms">
                <div class="match-header">
                    <div class="match-score-ring" style="--ring-color:${barColor}">
                        <span class="match-score-pct">${pct}%</span>
                    </div>
                    <div class="match-meta">
                        <h4 class="match-title">${escapeHtml(m.titulo)}</h4>
                        <span class="match-team">🏷️ ${escapeHtml(m.equipoNombre)} · ${formatDate(m.fecha)}</span>
                    </div>
                </div>
                <p class="match-desc">${escapeHtml(truncDesc)}</p>
                <div class="match-tokens">
                    ${m.commonWords.map(w => `<span class="token-pill">${escapeHtml(w)}</span>`).join('')}
                </div>
                <div class="match-bar-track">
                    <div class="match-bar-fill" style="width:${pct}%; background:${barColor}"></div>
                </div>
            </div>`;
    }).join('');
}

function getScoreColor(score) {
    if (score >= 0.7) return '#ef4444';
    if (score >= 0.5) return '#f97316';
    if (score >= 0.3) return '#eab308';
    if (score >= 0.15) return '#22c55e';
    return '#6366f1';
}

function formatDate(dateStr) {
    const d = new Date(dateStr);
    return d.toLocaleDateString('es-AR', { day: '2-digit', month: '2-digit', year: 'numeric' });
}

function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

// Close on Escape key
document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') closeSimilarityPanel();
});
