let base=0,lastScene=-1,lastFrame=0,rateAt=0,draws=0;
let cue=-1, autoAt=0;
const badge=id('badge'),seconds=id('seconds'),unit=id('unit'),slider=id('volume'),mute=id('mute');
function audioState(){
  const wanted=volumeLevel()>0&&!document.hidden;
  if(wanted && !AC && !initAudio()){id('note').textContent='Audio is unavailable on this device.';return}
  soundOn=wanted;
  if(!AC)return;
  if(wanted && AC.state==='suspended')AC.resume().catch(()=>{});
  syncMaster(0.12);
}
function updateControls(){
  for(const b of id('modes').children)b.setAttribute('aria-pressed',Number(b.dataset.mode)===mode);
  id('period').disabled=mode!==-1;
  id('description').textContent=mode===-1?'Rotate all four scenes in order.':'Select Rotate all to use the timer.';
  slider.value=volume;
  slider.style.setProperty('--v',volume+'%');
  id('val').textContent=volume+'%';
  mute.setAttribute('aria-checked',String(muted));
}
function displayTime(){
  unit.value=interval%60===0?'60':'1';
  seconds.value=interval/Number(unit.value);
  setLimits();
}
function setLimits(){
  seconds.min=unit.value==='1'?'5':'1';
  seconds.max=unit.value==='1'?'3600':'60';
}
function reset(){
  base=performance.now();
  lastScene=-1;S.rippleStart=-100;
}
function useTime(){
  if(mode===-1){
    if(!seconds.checkValidity())return false;
    const n=Number(seconds.value)*Number(unit.value);
    if(n!==interval){interval=n;reset()}
  }
  return true;
}
if(config){
  displayTime();updateControls();
  for(const b of id('modes').children)b.onclick=()=>{
    mode=Number(b.dataset.mode);updateControls();reset();
  };
  unit.onchange=()=>{
    setLimits();
    seconds.value=Math.max(+seconds.min,Math.min(+seconds.max,Math.round(+seconds.value)||1));
    useTime();
  };
  seconds.oninput=useTime;
  slider.oninput=()=>{volume=Number(slider.value);listen=true;updateControls();audioState()};
  mute.onclick=()=>{muted=!muted;listen=true;updateControls();audioState()};
  id('cancel').onclick=()=>native('exit');
  id('save').onclick=()=>{
    if(!useTime()){seconds.reportValidity();return}
    native(['save',mode,interval,volume,muted?1:0].join('|'));
  };
  id('expand').onclick=()=>{
    if(!useTime()){seconds.reportValidity();return}
    native('expand');
  };
  window.setTest=on=>{
    isTesting=on;document.body.classList.toggle('settings',!on);
    if(!on){listen=false;id('expand').focus()}
    resize();reset();audioState();
  };
  canvas.onpointerdown=e=>{
    if(playing())return;
    const box=canvas.getBoundingClientRect();
    S.rippleStart=S.simTime;
    S.rippleOrigin=[(e.clientX-box.left-box.width/2)/box.height,0.5-(e.clientY-box.top)/box.height];
    if(soundOn)audioTap(S.rippleOrigin[0]);
  };
}
function draw(ts){
  S.rafId=requestAnimationFrame(draw);
  if(document.hidden)return;
  if(tiny && ts-lastFrame<64)return;
  if(config&&!isTesting && ts-lastFrame<30)return;
  lastFrame=ts;
  if(!base)base=ts;
  const elapsed=Math.max(0,(ts-base)/1000);
  const slot=mode===-1?Math.floor(elapsed/interval):0;
  const age=mode===-1?elapsed-slot*interval:elapsed;
  const scene=mode===-1?slot%4:mode;
  const t=ts/1000;
  S.scene=scene;S.simTime=t;
  if(scene!==lastScene){
    badge.textContent=SCENES[scene].name;
    lastScene=scene;cue=-1;S.rippleStart=-100;
    autoAt=scene===2?Math.min(3.8,interval*0.42):7.3;
  }
  if((scene===2||scene===1)&&age>=autoAt){
    if(t-S.rippleStart>2.5){
      S.rippleStart=t;S.rippleOrigin=scene===2?[-0.09*fit,-0.17]:[0.11*fit,0.09];
    }
    autoAt+=scene===2?18:26;
  }
  // Keep the outgoing and incoming halves of each dip inside the selected cycle.
  let edge=mode===-1?Math.min(interval-age,slot?age:1):1;
  const dip=edge<0.575?Math.pow(Math.cos(Math.PI*edge/1.15),3):0;
  S.pointer[0]=0.23*Math.sin(t*0.32);S.pointer[1]=0.14*Math.sin(t*0.24);
  // Allow short rotations to include the travelling wave. Repeat it in long sessions.
  S.waveClock=scene===3?age%32+(mode===-1?Math.max(0,15-interval):0):0;
  const cam=computeCamera(t),focus=sceneFocusOf(scene,cam);
  gl.bindFramebuffer(gl.FRAMEBUFFER,sceneFbo.fbo);
  gl.viewport(0,0,rtW,rtH);
  gl.disable(gl.BLEND);
  renderScene(scene,t,dip,1+0.085*dip,cam,focus);
  postProcess(dip);
  audioTick();
  if(!tiny && playing() && ts-S.lastResize>2200){
    if(!rateAt){rateAt=ts;draws=0}
    draws++;
    if(ts-rateAt>2800){
      if(draws*1000/(ts-rateAt)<38 && S.pixelBudget>640000){
        S.pixelBudget=Math.max(640000,Math.floor(S.pixelBudget*0.72));resize();
      }
      rateAt=0;
    }
  }
}
document.addEventListener('visibilitychange',()=>{rateAt=0;audioState()});
canvas.addEventListener('webglcontextlost',e=>{e.preventDefault();native('restart')});
new ResizeObserver(()=>{resize();rateAt=0}).observe(stage);
resize();reset();audioState();
S.rafId=requestAnimationFrame(draw);
