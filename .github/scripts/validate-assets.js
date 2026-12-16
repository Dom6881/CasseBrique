// Valide la cohérence du dossier Assets sans Unity :
// - chaque fichier asset a son .meta (et inversement)
// - les GUID référencés par la scène existent dans les .meta
const fs = require('fs');
const path = require('path');

const root = path.join(__dirname, '..', '..');
const assets = path.join(root, 'Assets');
const scene = path.join(assets, 'Scenes', 'SampleScene.unity');

let errors = [];

// 1. .meta manquants / orphelins
function walk(dir) {
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) { walk(p); continue; }
    if (e.name.endsWith('.meta')) continue;
    if (!fs.existsSync(p + '.meta')) errors.push('meta manquant: ' + path.relative(root, p));
  }
}
walk(assets);
for (const dir of ['Assets']) {
  // meta de dossiers
}
function walkMeta(dir) {
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) {
      if (!fs.existsSync(p + '.meta')) errors.push('meta de dossier manquant: ' + path.relative(root, p));
      walkMeta(p);
    }
  }
}
walkMeta(assets);

// 2. GUID référencés par la scène = présents dans les .meta
const sceneText = fs.readFileSync(scene, 'utf8');
const guidRefs = new Set([...sceneText.matchAll(/guid: ([0-9a-f]{32})/g)].map(m => m[1]));
// GUIDs des scripts/packages Unity (uGUI, URP...) : résolus depuis le cache packages, pas depuis Assets.
const PACKAGE_GUIDS = new Set([
  '5f7201a12d95ffc409449d95f23cf332', // UnityEngine.UI.Text
  'dc42784cf147c0c48a680349fa168899', // UnityEngine.UI.Image
  '0cd44c1031e13a943bb63640046fad76', // UnityEngine.UI (Canvas/CanvasScaler/GraphicRaycaster)
  'a79441f348de89743a2939f4d699eac1', // URP UniversalAdditionalCameraData
  '073797afb82c5a1438f328866b10b3f0', // URP UniversalAdditionalLightData
  'a97c105638bdf8b4a8650670310a4cd3',
  'fe87c0e1cc204ed48ad3b37840f39efc',
  '311925a002f4447b3a28927169b83ea6',
  'e19747de3f5aca642ab2be37e372fb86', // UnityEngine.UI.Outline (ajouté issue #30 liseré HUD)
]);
const knownGuids = new Set();
function collectGuids(dir) {
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) { collectGuids(p); continue; }
    if (e.name.endsWith('.meta')) {
      const m = fs.readFileSync(p, 'utf8').match(/guid: ([0-9a-f]{32})/);
      if (m) knownGuids.add(m[1]);
    }
  }
}
collectGuids(assets);
// GUIDs builtin Unity (0000...f000...) toujours valides
for (const g of guidRefs) {
  if (g.startsWith('0000000000000000')) continue; // ressources builtin Unity
  if (PACKAGE_GUIDS.has(g)) continue;
  if (!knownGuids.has(g)) errors.push('GUID de la scène introuvable dans Assets: ' + g);
}

if (errors.length) {
  console.error('❌ Échecs de validation :');
  for (const e of errors) console.error('  - ' + e);
  process.exit(1);
}
console.log('✅ Assets cohérents (' + knownGuids.size + ' GUIDs, ' + guidRefs.size + ' références de scène résolues)');
