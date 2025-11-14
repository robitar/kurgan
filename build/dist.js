import { build } from 'esbuild';
import { config, outDir, wwwroot, collectSrcReplacements, srcReplace } from './common.js';
import copy from 'recursive-copy';
import fs from 'node:fs';

try {
	const result = await build({
		...config,
		minify: true,
		outdir: outDir,
		entryNames: '[name]-[hash]',
		metafile: true,
		treeShaking: true,
		define: {
			'process.env.NODE_ENV': '"production"'
		}
	});

	fs.writeFileSync('./meta.json', JSON.stringify(result.metafile));
	console.log('esbuild complete');
	
	await copy(wwwroot, outDir, { overwrite: true });
	console.log('wwwroot copy complete');

	const replacements = collectSrcReplacements(result.metafile)
	srcReplace(`${outDir}/index.html`, replacements);
	console.log('src replacement complete');
}
catch (e) {
	console.error(e);
	process.exit(1);
}
