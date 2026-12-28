// Checks the content files: run with `npm run check`. No dependencies.
// 1. Every .json file under content/ parses.
// 2. Every text object (one with an "en" key) also has "ar", both non-empty strings (or lists of paragraphs).
// 3. "ar_f" never appears without "ar".
// 4. content/i18n/en.json and ar.json have the same keys, except that ar.json may add feminine forms (keys ending
//    ".f") whose plain key exists.
// 5. Every religious text has kind, reference, ar, en and a boolean "reviewed".
// 6. Every item in today.json has id, layer, asOf (YYYY-MM-DD), source, en, ar, reviewed.
// 7. Every "layer" value is "child" or "adult".
import { readFileSync, readdirSync, statSync } from 'node:fs';
import { join, relative } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = fileURLToPath(new URL('../content/', import.meta.url)); // a plain path on Windows too
const problems = [];
const files = [];

function walk(dir) {
  for (const name of readdirSync(dir)) {
    const p = join(dir, name);
    if (statSync(p).isDirectory()) walk(p);
    else if (name.endsWith('.json')) files.push(p);
  }
}
walk(root);

const data = {};
for (const f of files) {
  const rel = relative(root, f);
  try {
    data[rel] = JSON.parse(readFileSync(f, 'utf8'));
  } catch (e) {
    problems.push(`${rel}: does not parse (${e.message})`);
  }
}

function visit(node, path, rel) {
  if (Array.isArray(node)) {
    node.forEach((v, i) => visit(v, `${path}[${i}]`, rel));
    return;
  }
  if (node && typeof node === 'object') {
    if ('en' in node && !rel.startsWith('i18n/')) {
      for (const k of ['en', 'ar']) {
        const v = node[k]; // a string, or a list of paragraphs (Rihla's journal)
        const ok = typeof v === 'string' ? v.trim() !== '' : Array.isArray(v) && v.length > 0 && v.every((p) => typeof p === 'string' && p.trim() !== '');
        if (!ok) problems.push(`${rel} ${path}: missing or empty "${k}"`);
      }
    }
    if ('ar_f' in node && !('ar' in node)) problems.push(`${rel} ${path}: "ar_f" without "ar"`);
    if ('layer' in node && !['child', 'adult'].includes(node.layer)) problems.push(`${rel} ${path}: layer must be "child" or "adult"`);
    for (const [k, v] of Object.entries(node)) visit(v, path ? `${path}.${k}` : k, rel);
  }
}
for (const [rel, d] of Object.entries(data)) visit(d, '', rel);

const en = data['i18n/en.json'], ar = data['i18n/ar.json'];
if (en && ar) {
  for (const k of Object.keys(en)) if (!(k in ar)) problems.push(`i18n/ar.json: missing key "${k}"`);
  for (const k of Object.keys(ar)) {
    if (k in en) continue;
    if (k.endsWith('.f') && k.slice(0, -2) in ar) continue; // a feminine form only Arabic needs
    problems.push(`i18n/en.json: missing key "${k}"`);
  }
  for (const [k, v] of Object.entries(ar)) if (typeof v !== 'string' || !v.trim()) problems.push(`i18n/ar.json: "${k}" is empty`);
}

const rt = data['religious_texts.json'];
if (rt) {
  for (const [id, t] of Object.entries(rt.texts ?? {})) {
    for (const k of ['kind', 'reference', 'ar', 'en']) if (!t[k]) problems.push(`religious_texts.json ${id}: missing "${k}"`);
    if (typeof t.reviewed !== 'boolean') problems.push(`religious_texts.json ${id}: "reviewed" must be true or false`);
  }
}

const today = data['today.json'];
if (today) {
  for (const [i, it] of (today.items ?? []).entries()) {
    for (const k of ['id', 'layer', 'asOf', 'source', 'en', 'ar']) if (!it[k]) problems.push(`today.json items[${i}]: missing "${k}"`);
    if (it.asOf && !/^\d{4}-\d{2}-\d{2}$/.test(it.asOf)) problems.push(`today.json items[${i}]: asOf must be YYYY-MM-DD`);
    if (typeof it.reviewed !== 'boolean') problems.push(`today.json items[${i}]: "reviewed" must be true or false`);
  }
}

const unreviewed = rt ? Object.values(rt.texts ?? {}).filter((t) => t.reviewed === false).length : 0;
if (problems.length) {
  console.error(`Content check failed (${problems.length}):`);
  for (const p of problems) console.error(`  - ${p}`);
  process.exit(1);
}
console.log(`Content OK: ${files.length} files. Religious texts awaiting review: ${unreviewed}.`);
