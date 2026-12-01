// Development-only reference renderer. Node is never needed by consuming games.
import fs from 'node:fs';
import {createFrame,createFx} from '../external/pixelfx/src/core/fx.js';
import * as laser from '../external/pixelfx/src/fx/projectiles/laser-bolt.js';
import * as arrow from '../external/pixelfx/src/fx/projectiles/arrow.js';
for(const [id,mod] of [['laser-bolt',laser],['arrow',arrow]]){
 fs.mkdirSync('artifacts/parity/'+id,{recursive:true});
 for(const t of [0,.05,.1,.2,.35,.49]){
  const [w,h]=mod.meta.size,[ox,oy]=mod.meta.origin,f=createFrame(w,h,-ox,-oy),e=createFx(mod,{seed:1234});e.update(t);e.draw(f);
  for(const channel of ['color','light'])fs.writeFileSync(`artifacts/parity/${id}/source-${t}.${channel}`,Buffer.from(f[channel].buffer));
 }
}
