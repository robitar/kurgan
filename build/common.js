import fs from 'node:fs'
import path from 'node:path'

export const srcDir = "src";
export const outDir = "dist";
export const assetsDir = "assets";
export const wwwroot = `${assetsDir}/wwwroot`;

const programEntryFile = 'Program.fs.js';
const programEntryPoint = `${srcDir}/Kurgan.Web/${programEntryFile}`;

export const config = {
	entryPoints: [
		{ out: 'app', in: programEntryPoint}
	],
	loader: {
		'.js': 'jsx'
	},
	jsx: 'automatic',
	bundle: true,
	sourcemap: true
}

/**
 * @param {string} path
 * @param {Object} replacements
 */
export function srcReplace(path, replacements) {
    if (!fs.existsSync(path)) {
        throw new Error(`File not found: ${path}`);
    }

    const text = fs.readFileSync(path, 'utf8');

    const replaced = text.replace(/(src|href)="(.+)"/ig, (match, attr, key) => {
        return replacements.hasOwnProperty(key) 
			? `${attr}="${replacements[key]}"`
			: match;
    });

    fs.writeFileSync(path, replaced, 'utf8');
}

export function collectSrcReplacements(metafile) {
	let entries = [];

	for (const [key, value] of Object.entries(metafile.outputs)) {
		if (value.entryPoint == programEntryPoint) {
			entries.push(
				['app.js', path.relative(outDir, key)],
			)
		}
	}

	return Object.fromEntries(entries);
}
