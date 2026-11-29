// Copies content/ into the Unity project, where com.rihla.core's ContentLibrary reads it
// (unity/Assets/AlQuds/Content, set in unity/Assets/AlQuds/Resources/RihlaCoreConfig.asset).
// Run with `npm run unity:export` after `npm run check`. No dependencies.
// content/ stays the one place to edit; files removed from content/ are removed from the copy too
// (Unity's .meta files are kept for files that still exist, so their GUIDs do not change).
import { cpSync, existsSync, mkdirSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { join, relative } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = fileURLToPath(new URL('..', import.meta.url));
const from = join(root, 'content');
const to = join(root, 'unity', 'Assets', 'AlQuds', 'Content');

function list(dir) {
  const out = [];
  for (const name of readdirSync(dir)) {
    const p = join(dir, name);
    if (statSync(p).isDirectory()) out.push(...list(p));
    else out.push(p);
  }
  return out;
}

mkdirSync(to, { recursive: true });
const wanted = new Set();
let copied = 0;
for (const file of list(from)) {
  if (!file.endsWith('.json')) continue; // content/README.md is for people, not the game
  const rel = relative(from, file);
  wanted.add(rel);
  const dest = join(to, rel);
  mkdirSync(join(dest, '..'), { recursive: true });
  cpSync(file, dest);
  copied++;
}

// Remove copies whose source is gone (and their .meta files).
let removed = 0;
for (const file of list(to)) {
  const rel = relative(to, file);
  if (rel === 'README.txt' || rel.endsWith('.meta')) continue;
  if (!wanted.has(rel)) {
    rmSync(file);
    if (existsSync(file + '.meta')) rmSync(file + '.meta');
    removed++;
  }
}

writeFileSync(join(to, 'README.txt'),
  'Copied from content/ by tools/export-unity.mjs. Do not edit here: edit content/ and run npm run unity:export.\n');
console.log(`Content exported to unity/Assets/AlQuds/Content: ${copied} files copied, ${removed} removed.`);
