import { deleteAsync } from 'del';
import { outDir } from './common.js';

await deleteAsync(outDir);
console.log(`clean ${outDir} complete`);
