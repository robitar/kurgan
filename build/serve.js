import { context } from 'esbuild';
import { wwwroot, config } from './common.js';

const port = 3000;

try {
	console.log("== esbuild serve");
	console.log(`== http://localhost:${port}`);

	const ctx = await context({
		...config,
		outdir: wwwroot,
		write: false,
		define: {
			'process.env.NODE_ENV': '"development"'
		}
	});

	await ctx.serve({
		servedir: wwwroot,
		port
	});
}
catch {
	process.exit(1);
}
