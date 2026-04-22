// ═══════════════════════════════════════════════════════════════
// heatmap.js — Generates CSS Grid heatmap from similarity matrix
// ═══════════════════════════════════════════════════════════════

document.addEventListener('DOMContentLoaded', loadHeatmap);

async function loadHeatmap() {
    const loading = document.getElementById('heatmapLoading');
    const container = document.getElementById('heatmapContainer');

    try {
        const response = await fetch('/Ideas/MatrizCalor');
        if (!response.ok) throw new Error('Error del servidor');

        const data = await response.json();

        if (data.labels.length === 0) {
            loading.innerHTML = '<p style="color:var(--text-dim)">No hay ideas para analizar.</p>';
            return;
        }

        renderHeatmap(data, container);
    } catch (err) {
        loading.innerHTML = `<p style="color:#f87171">❌ Error: ${err.message}</p>`;
    }
}

function renderHeatmap(data, container) {
    const n = data.labels.length;
    const cellSize = Math.max(40, Math.min(65, 700 / n));

    // Build the grid: (n+1) cols x (n+1) rows (header col + header row)
    let html = '<div class="heatmap-grid" style="grid-template-columns: 140px ' + `repeat(${n}, ${cellSize}px)` + ';">';

    // Top-left empty corner
    html += '<div class="hm-corner"></div>';

    // Column headers
    for (const label of data.labels) {
        html += `<div class="hm-col-label" title="Idea #${label.id}: ${escH(label.shortTitle)}">
            <span>#${label.id}</span>
        </div>`;
    }

    // Rows
    for (let row = 0; row < n; row++) {
        // Row label
        const rl = data.labels[row];
        html += `<div class="hm-row-label" title="Idea #${rl.id}: ${escH(rl.shortTitle)}">
            <span class="hm-row-id">#${rl.id}</span>
            <span class="hm-row-title">${escH(rl.shortTitle)}</span>
        </div>`;

        // Cells
        for (let col = 0; col < n; col++) {
            const cell = data.cells[row * n + col];
            const score = cell.score;
            const pct = (score * 100).toFixed(1);
            const bg = heatColor(score);
            const isDiag = row === col;

            html += `<div class="hm-cell ${isDiag ? 'hm-diag' : ''}" 
                          style="background:${bg}; width:${cellSize}px; height:${cellSize}px"
                          title="#${data.labels[row].id} vs #${data.labels[col].id}: ${pct}%">
                <span class="hm-cell-val">${isDiag ? '—' : pct + '%'}</span>
            </div>`;
        }
    }

    html += '</div>';

    container.innerHTML = html;
    container.style.display = 'block';
    document.getElementById('heatmapLoading').style.display = 'none';
}

function heatColor(score) {
    // Gradient: dark blue → purple → pink → orange → yellow
    if (score >= 0.99) return '#1e293b'; // Diagonal (self)
    if (score >= 0.75) return '#fbbf24';
    if (score >= 0.50) return '#f97316';
    if (score >= 0.35) return '#db2777';
    if (score >= 0.20) return '#7c3aed';
    if (score >= 0.10) return '#4338ca';
    if (score >= 0.05) return '#312e81';
    return '#1e293b';
}

function escH(str) {
    return str.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
}
