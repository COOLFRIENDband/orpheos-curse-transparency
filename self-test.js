(async()=>{
const say=m=>window.chrome.webview.postMessage(m);
const wait=t=>new Promise(r=>setTimeout(r,t));
const until=async(fn,n=6000)=>{const t=Date.now();while(!fn()){if(Date.now()-t>n)throw Error('Timeout '+fn);await wait(40)}};
const check=(v,t)=>{if(!v)throw Error(t)};
await until(()=>typeof screen==='string'&&screen==='title');
say(rows.map(x=>x[0]).join(', '));
await until(()=>nativeFull101);
const opening=document.getElementById('opening107');
if(opening&&!matchMedia('(prefers-reduced-motion: reduce)').matches){
 await until(()=>opening.currentTime>0||!opening.isConnected||opening.error);
 say('Launch film '+[opening.videoWidth,opening.videoHeight,opening.currentTime,opening.muted,opening.getVideoPlaybackQuality().totalVideoFrames,opening.error?.code].join('/'));
 check(!opening.error&&opening.muted,'Silent launch animation');
 await until(()=>!opening.isConnected,12000);
}
say('Launch in WebView '+JSON.stringify(window.timing107)+' paint '+performance.getEntriesByType('paint').map(e=>Math.round(e.startTime)));
const edge106=document.getElementById('launchFull106');
check(!screenEl.style.transform&&settings.menuAspect102===0&&settings.aspect101===0,'Fullscreen Natural startup');
check(edge106.getAttribute('aria-pressed')==='true'&&getComputedStyle(edge106).visibility==='hidden','Fullscreen button starts hidden');
showCorner106(innerWidth/2,1);check(edge106.classList.contains('reveal106'),'Top edge reveals fullscreen');
edge106.click();await until(()=>!nativeFull101);action('f');await until(()=>nativeFull101);
check(!screenEl.style.transform&&edge106.getAttribute('aria-pressed')==='true','Natural after re-entry');
edge106.click();await until(()=>!nativeFull101);
say('Native fullscreen launch, Natural ratio, corner toggle and F passed');
const n=new Image();n.src='Art100/26.webp';await n.decode();check(n.naturalWidth===3840,'4k');
const art37=new Image();art37.src='Art100/launch38.png';await art37.decode();
check(art37.naturalWidth===3840&&art37.naturalHeight===2400,'launch cover');
check(document.querySelector('#title37').textContent.includes('Orpheo'),'launch lettering');
const sound37=new Audio('Art100/wind37.ogg');
await until(()=>sound37.readyState>=2||sound37.error);
check(!sound37.error&&sound37.duration>30,'wind loop');
sound37.removeAttribute('src');sound37.load();
say('4K decoded');
for(const [id,frames] of [[3295,212562],[3509,168462],[3547,417682],["rooftop",410625]]){
 const a=new Audio(id==='rooftop'?'Audio112/rooftop.wav':'Audio111/'+id+'.wav');
 a.muted=true;
 await until(()=>a.readyState>=2||a.error);
 check(!a.error&&Math.abs(a.duration-frames/44100)<.002,'Restored master '+id);
 a.currentTime=a.duration-.12;
 await until(()=>!a.seeking&&a.readyState>=2);
 a.removeAttribute('src');a.load();
}
say('Decoded and seeked all four Restored audio masters');
await Promise.all([warmBarrel33(),warmRat33()]);
check(barrelSet33?.length===5&&ratSheet33?.width===1448,'Enhanced animal textures');
check(sideKeys33.size>100&&rank33({extras:50,extrasTotal:100,caught:1}).score===48,'Story score');
say('Alley assets and story score checked');
const sconce34=new Image();sconce34.src='Art100/sconce34.webp';await sconce34.decode();
check(sconce34.naturalWidth>0&&sconce34.naturalHeight>0,'Restored sconce sprite sheet');
say('Sconce sheet decoded '+sconce34.naturalWidth+'x'+sconce34.naturalHeight);
const velvet31=new Image();velvet31.src='Art100/Velvet31.webp';await velvet31.decode();check(velvet31.naturalWidth===1586,'velvet');
check(typeof barrelFrame31==='function'&&typeof shadowGlass31==='function'&&typeof discPalace31==='function','visual hooks missing');
const footer33=document.getElementById('foot');
check(footer33.dataset.build==='1.0.17'&&!footer33.textContent.includes('0.9.')&&footer33.textContent.includes('youtube.com/coolfriend')&&footer33.textContent.includes('unofficial fan project'),'Title disclaimer');
openMenu('extras');check(rows[7][0]==='Credits','Credits in Extras');
{
 check(rows[8][0]==='Self-Running CD-ROM Demo'&&rows[9][0]==='The Midnight Society','Disc extras');
 rows[9][1](1);
 await until(()=>document.querySelectorAll('.strip117 img').length===17&&[...document.querySelectorAll('.strip117 img')].every(im=>im.naturalWidth===640&&im.naturalHeight===400));
 action('ArrowLeft');
 await until(()=>document.querySelector('.photo117')?.src.endsWith('/V_END17.png')&&document.querySelector('.photo117').naturalWidth===640);
 action('Escape');check(screen==='extras'&&focus===9,'Gallery return');
 rows[1][1](1);
 check(rows.map(row=>row[0]).join('|')==='The Back Door, Part I|The Back Door, Part II|Welcome back|Intermission|Back','Original Back Room list');
 action('Escape');check(screen==='extras','Back Room return');
 rows[8][1](1);
 const demo=document.querySelector('#archive117 video');
 await until(()=>demo?.currentTime>0.08||demo?.error,10000);
 check(!demo.error&&demo.duration>148&&demo.duration<150,'DOS demo playback');
 demo.pause();demo.currentTime=74;
 await until(()=>!demo.seeking&&demo.readyState>=2&&demo.currentTime>=73.9);
 action('Escape');check(screen==='extras'&&focus===8&&!archive117&&!extrasPlayback102,'Demo return');
 say('Disc gallery, Back Room, DOS demo playback and seek passed');
}

openMenu('title');
const art32=[80,81,86,87,89,272,279,280,284,287,292,302,338,339,340,341,342,640,659,844,1316,1320,1321,1322,1323,1534,1537,1548,1553,1556,1574,2187,2188,2189,2190,2191];
check(art32.length>0&&art32.every(id=>artIds100.has(id)),'Enhanced scene registration');
const restoredViews=[...new Set([308,309,126,127,729,730,1180,1181,1187,1188,1189,1196,1197,1203,1204,1213,1237,1238,1239,1240,1241,1242,2052,2163,2167,2172,2173,...art32])];
for(const id of restoredViews){
 const sample=new Image();
 sample.src='Art100/'+id+'.webp';
 await sample.decode();
 check(sample.naturalWidth===3840&&sample.naturalHeight===2400,'Enhanced dimensions '+id);
}
say('Restored views decoded '+restoredViews.join(', '));
say('Updated 4K views decoded '+art32.join(', '));
const velvet110=await medallion110(),backpack110=new Image();
backpack110.src='Ui15/medallion110.webp';await backpack110.decode();
check(velvet110?.naturalWidth===516&&velvet110.naturalHeight===2112,'Pickup ribbon texture');
check(backpack110.naturalWidth===256&&backpack110.naturalHeight===256,'Inventory medallion');
say('Chandelier and inventory textures decoded');
const loadOne14=async k=>{
 let pic=await rtx14(k);
 check(pic?.naturalWidth===2560&&pic?.naturalHeight===1600,'RTX '+k);
 check(rtxCache14.size<=3,'cache bound');
 return pic
};
for(let id of [41,137,228,285,454,463,595,709,915,1422,1779,2188,2626,2889,3160,26])await loadOne14(id);
say('16 remastered scenes decoded');
check(Object.keys(specs15).length===70&&Object.keys(sprRects15).length===107&&Object.keys(uiList15).length===570,'remastered totals');
for(let id of [138,2119,2831]){
 const row=sprRects15[id][0],s=fetchSpr15(row);
 await s.ready;check(s.state===1,'sprite '+id)
}
for(let k of ['b991','b1819','b1821','b1858','T1736','c2948','c2911'])check(await uiReady15(k),'UI '+k);
say('animation, puzzle, title and cursor frames decoded');
for(const id of ['INTRO','E17','CA','FFKG','BONUS0','DUA','SC34','ZD2C']){
 const t=prepFilm15(id);await t.ready;check(t.decoded,'decode '+id);
 let v=t.video;v.currentTime=v.duration*.85;await until(()=>!v.seeking&&v.readyState>=2);
 check(Math.abs(v.currentTime-v.duration*.85)<.06,'movie seek '+id);releaseFilm15(t)
}
say('8 native-rate movies decoded and seeked');
for(let m of [0,1,2,1,0,2]){
 chooseMode(m);await paint();
 check(mode()===m&&back.width===[1280,2560,3840][m],'title mode '+m+' grid '+back.width);
 if(m===1){
  let img=await loadOne14(26),tmp=make(2560,1600),ct=tmp.getContext('2d');ct.drawImage(img,0,0);
  let a=ct.getImageData(1000,400,620,600).data,b=bc.getImageData(1000,400,620,600).data;
  check(a.every((v,i)=>Math.abs(v-b[i])<=1),'title art mismatch');
 }
}
say('Original, Remastered, Enhanced title switch and 4x pixel check passed');
for(const key of ['b26','mINTRO']){let bytes=await inflate(key);check(bytes.length>0,'unpack '+key);say([key,bytes.length])}
for(const f of ['Fmv15/INTRO.mp4','Mirror100/LA4A1.mp4','Ghost100/CA.mp4','Ghost100/FFB3.mp4']){
 const v=document.createElement('video');v.src=f;v.muted=true;v.playsInline=true;document.body.append(v);await v.play();
 await until(()=>v.currentTime>.08);v.currentTime=v.duration/2;await until(()=>!v.seeking&&v.readyState>=2);
 if(f==='Ghost100/FFB3.mp4'){
  check(Math.abs(v.duration-18)<.01&&v.videoWidth===1920&&v.videoHeight===1200,'Showtime format');
  v.pause();
  for(const t of [15.8,16,16.4,17.1]){
   v.currentTime=t;await until(()=>!v.seeking&&v.readyState>=2&&Math.abs(v.currentTime-t)<.06)
  }
  say('Showtime hand repair seek passed')
 }
 say([f,v.duration,v.videoWidth]);v.pause();v.remove();v.removeAttribute('src');v.load()
}
const clip=new Audio(BANK.board3723);await clip.play();await until(()=>clip.ended,3600);say('audio '+clip.duration);

check(rows.map(x=>x[0]).join('|')==='New game|Load game|Extras|Options|Quit game','main menu');
let choose=name=>{const fn=rows.find(x=>x[0]===name);check(fn,'missing '+name);fn[1](1)};
say('Animated title '+$('flame37').style.visibility+' '+$('flame37').width+'x'+$('flame37').height);
choose('Extras');check(edge106.hidden&&$('full').parentElement===$('tools'),'Corner toggle limited to launch menu');check(onLaunch37()&&launchScore102(),'animated Extras');choose('Scene gallery');check(launchScore102(),'gallery score');
const saveImage38=async id=>{
 await until(()=>scene===id&&!download38.hidden&&!download38.disabled);
 say('Exporting gallery '+id+' ready='+galleryReady38());
 let reply='';
 const receive=e=>{if(e.data.startsWith('gallery38:'))reply=e.data};
 window.chrome.webview.addEventListener('message',receive);
 try{
   $('download38').click();
   await until(()=>!!reply,8000);
   check(reply==='gallery38:saved','PNG export failed '+reply);
 }finally{window.chrome.webview.removeEventListener('message',receive)}
};
await saveImage38(0);
check(cover38.naturalWidth===3000&&cover38.naturalHeight===4104&&shot===0,'Cover page');
action('ArrowRight');await saveImage38(-1);
check(cover38.naturalWidth===3840&&cover38.naturalHeight===2400&&shot===1,'Launch wallpaper');
action('ArrowRight');await saveImage38(26);
check(mode()===2&&shot===2&&cover38.hidden,'First scene');
$('prev').click();check(screen==='extras'&&focus===5&&download38.hidden,'Gallery Back to Extras');
action('Escape');check(screen==='title','Title after gallery');
say('Gallery poster, wallpaper and first scene saved');
choose('Options');
check(settings.menuAspect102===0&&settings.aspect101===0&&rows[1][0]==='Aspect ratio (R)'&&rows[1][2]==='Natural','Natural menu and game defaults');
choose('Aspect ratio (R)');
check(preferences31().menuAspect102===1&&rows[1][2]==='Fit to screen'&&!screenEl.style.transform,'Menu fit, window still natural');
choose('Aspect ratio (R)');
check(preferences31().menuAspect102===0&&rows[1][2]==='Natural'&&!screenEl.style.transform,'Natural menu saved');
for(const mode of [1,0]){
 document.dispatchEvent(new KeyboardEvent('keydown',{key:'r',bubbles:true,cancelable:true}));
 check(preferences31().menuAspect102===mode&&preferences31().aspect101===0&&!screenEl.style.transform,'R remembers fullscreen menu preference only')
}
say('Aspect ratio defaults, fullscreen-only selection, hotkey and persistence passed');
choose('Sound levels');
check(screen==='mix114'&&settings.music114===100&&settings.voice114===45,'Sound levels defaults');
action('ArrowDown');action('ArrowLeft');
check(settings.music114===95&&settings.voice114===45,'Music control is independent');
action('ArrowRight');
check(settings.music114===100&&settings.voice114===45,'Restore music');
action('b');
check(screen==='options'&&rows[focus][0]==='Sound levels','Sound levels return');
say('Sound levels and independent music control passed');
choose('Controller');
check(screen==='pad32'&&$('speed32').type==='range'&&$('speed32').value==='110'&&!settings.swap32,'controller default');
check(rows[2]?.[0]==='Action button'&&settings.action37===0,'default action button');
choose('Swap sticks');action('ArrowDown');action('ArrowRight');
check(settings.swap32&&settings.speed32===115&&$('speed32').value==='115','stick controls');
check(preferences31().swap32&&preferences31().speed32===115,'controller persistence');
choose('Restore defaults');check(!settings.swap32&&settings.speed32===110&&settings.action37===0,'controller reset');
action('b');check(screen==='options'&&rows[focus][0]==='Controller','controller return');
action('Escape');check(screen==='title','controller exit');
say('Controller, cursor speed, restore defaults and saved preferences passed');

choose('Extras');check(!rows.some(r=>/mirror|compare/i.test(r[0])),'Extras list');choose('Character Bios');check(screen==='bios19'&&company19.length===10,'ten bios');await document.fonts.ready;
for(let i=0;i<company19.length;i++){
 character19(i);
 const heading=document.querySelector('.program19 h2'),left=document.querySelector('.photo19>div'),deco=document.querySelector('.program19 article svg');
 const nameBox=heading.getBoundingClientRect(),bar=deco.getBoundingClientRect();
 const range=document.createRange();range.selectNodeContents(heading);const label=range.getBoundingClientRect();
 check(getComputedStyle(heading).color===getComputedStyle(left).color&&Math.abs(label.x+label.width/2-bar.x-bar.width/2)<1.1&&label.width<=nameBox.width,'Ink and centering '+heading.textContent);
}
character19(0);say('Ten centered biography names in matching ink');await document.querySelector('.program19 figure img').decode();action('ArrowLeft');check(bioIndex19===9,'bio back');action('Enter');await document.querySelector('.leaf19 img').decode();action('Escape');action('Escape');check(screen==='extras'&&focus===6,'bio return');say('Character Bios');choose('Theater');check(theaterSeen12.size===0&&launchScore102(),'Theater new');action('Escape');
choose('Achievements');check(earned12.size===0&&honors12.length===22,'Awards');
action('ArrowLeft');
check(page12===3&&rows[4][2]==='4 / 4'&&rows[0][0]==='Initiate'&&rows[3][0]==='Keeper of the Flame','Rank achievements page');
rows[3][1]();check(screen==='awardItem12'&&$('menucontent').textContent.includes('75'),'Rank threshold');
action('Escape');check(screen==='awards12'&&focus===3,'Return to rank');
action('ArrowRight');check(page12===0&&focus===6,'Achievement page wrap');
action('Escape');say('22 achievements and rank controls passed');
choose('Listening Room');await until(()=>roomPlayer12?.contentDocument?.querySelector('#play'));
let other=roomPlayer12.contentWindow;other.document.querySelector('#play').click();
await until(()=>other.current?.()>.05);say('Listening Room playback');
other.document.body.dispatchEvent(new other.KeyboardEvent('keydown',{key:'Escape',bubbles:true}));
await until(()=>!roomPlayer12);check(screen==='extras','Listening Room return');action('Escape');
await theaterTest12();
async function theaterTest12(){
 theaterSeen12.add('LA4A1');theaterGroup12=3;openMenu('reels12');theaterPlay12('LA4A1',0);
 await until(()=>reel?.k==='LA4A1'&&voice?.currentTime>.35);
 const t=voice.currentTime;
 action('g');check(mode()===0,'Original');action('g');check(mode()===1,'Remastered');
 await until(()=>reel?.rt15?.decoded&&!reel.rt15.container.hidden&&reel.rt15.video.currentTime>.4&&!reel.rt15.video.seeking);
 await wait(550);
 const vid=reel.rt15.video;
 check(!vid.paused&&!reel.rt15.container.hidden&&Math.abs(vid.currentTime-voice.currentTime)<.25,'remastered sync '+vid.currentTime+' '+voice.currentTime);
 say('Elizabeth Remastered '+vid.currentTime+' / '+voice.currentTime);
 const sample=voice.currentTime;
 openMenu('pause');check(vid.paused&&voice.paused,'not paused');
 chooseMode(0);check(!vid.isConnected,'still in scene');
 chooseMode(2);await until(()=>reel.natural99?.decoded&&!reel.natural99.video.hidden&&!reel.natural99.video.seeking);
 check(Math.abs(voice.currentTime-sample)<.08&&Math.abs(reel.natural99.video.currentTime-sample)<.16,'paused switch');
 chooseMode(1);await until(()=>reel.rt15?.decoded&&!reel.rt15.container.hidden&&!reel.rt15.video.seeking);
 check(Math.abs(voice.currentTime-sample)<.08&&Math.abs(reel.rt15.video.currentTime-sample)<.16,'paused restore');
 say('Paused mode cycle passed');closeMenu();
 action('g');check(!vid.isConnected,'decoder release');check(mode()===2,'Enhanced');
 await until(()=>reel?.natural99?.video&&!reel.natural99.video.hidden&&!reel.natural99.video.seeking);
 check(voice.currentTime>=t,'graphics jump');say('FMV '+voice.currentTime+' / '+reel.natural99.video.currentTime);
 const prof=voiceMode91();action('v');await until(()=>voiceMode91()!==prof&&voice?.take12?.file===take12('LA4A1').file);
 check(voice.currentTime>=t-.06,'voice jump');action('Escape');await until(()=>screen==='reels12');title()
}
game(false);await until(()=>voice?.take12?.id===3254);check(!beds12.get('street').audio,'street before line');action(' ');
await until(()=>zone12==='street'&&beds12.get('street')?.audio?.currentTime>.24);
let prev=beds12.get('street').audio;const oldTime=prev.currentTime;action('score19');
await until(()=>beds12.get('street').audio!==prev&&beds12.get('street').audio.currentTime>=oldTime-.03);
check(beds12.get('street').audio.src.endsWith('.flac'),'native source');say('music switched to '+beds12.get('street').audio.src);
await until(()=>!locked);action('h');check(settings.hints&&settings.labels,'in-game easy');action('h');
openMenu('pause');
choose('Play mode');check(settings.hints&&settings.labels,'Easy from pause');
choose('Play mode');check(!settings.hints&&!settings.labels,'Original from pause');
closeMenu();
action('m');check(screen==='map19'&&document.querySelector('.plan19 .here')?.dataset.room==='palaceEntrance','Map');action('ArrowUp');check(screen==='map19'&&!document.querySelector('.plan19 .here'),'Other floor');action('m');check(!screen,'Close map');
action('i');check(screen==='pack12','Backpack');action('i');check(!screen,'resume');
{
 setZone12('');score92=true;
 resumeList12.set('explore',{i:1,time:164.1});sceneTo(536);
 await until(()=>beds12.get('explore')?.audio?.currentTime>164.36);
 const a=beds12.get('explore').audio;
 check(!a.gain32&&a.volume>0&&a.volume<=.98&&a.src.endsWith('audio-EXPLORE1.mp3'),'Explore I direct playback');
 await until(()=>a.currentTime>164.9&&a.volume>.5);
 action('score19');
 await until(()=>beds12.get('explore')?.audio?.src?.endsWith('native-EXPLORE1.flac'));
 check(!a.gain32&&!beds12.get('explore').audio.gain32,'Mix cleanup');
 say('Explore I streamed directly and switched to Original');
}
title();
say('menu checks passed');

if(!score92)changeMusic12();
choose('Options');
if(voiceMode91()!==1)choose('Voices');
if(voiceMode91()!==1)choose('Voices');
check(voiceMode91()===1,'Choose Clean voices in Options');
action('Escape');check(screen==='title','Return to title with Clean voices');
const chosenVoice112=voiceMode91();
let first=rows.find(a=>/^New game$/i.test(a[0]));first[1](1);
check(screen==='new26'&&rows[focus][0]==='Start game','New game setup');
for(const id of ['graphics31-2','aspect31-0','audio31-1','choose26-cc'])check(document.getElementById(id).getAttribute('aria-checked')==='true','New game default '+id);
const groups32=document.querySelectorAll('#menucontent .group31[role=radiogroup]');
check(groups32.length===3&&document.querySelectorAll('#menucontent .tip31').length===3,'Shortcut hint count');
for(const [i,name,key] of [[0,'Graphics','G'],[1,'Fullscreen aspect ratio','R'],[2,'Audio','Shift+M']]){
 const box=groups32[i],hint=box.lastElementChild;
 check(box.firstElementChild.textContent===name&&box.getAttribute('aria-describedby')===hint.id&&hint.classList.contains('tip31'),'Hint under '+name);
 check(hint.querySelector('kbd')?.textContent===key&&hint.textContent.includes(key==='R'?'during play':'top menu'),'Shortcut for '+name);
}
const easy32=document.getElementById('choose26-easy');
check(!next26.easy&&!settings.hints&&!settings.labels,'Easy mode off at first launch');
easy32.click();check(next26.easy&&easy32.getAttribute('aria-checked')==='true'&&!settings.hints,'Easy mode draft');
say('Title, pause, shortcut placement and Easy mode draft passed');
const beforeSetup31=[mode(),score92,settings.cc,voiceMode91()].join();
action('g');action('score19');document.getElementById('choose26-cc').click();
check(next26.graphics===0&&next26.audio===0&&!next26.cc,'Draft changes');
const jim26=document.getElementById('choose26-jim');check(jim26.textContent.includes('developer Easter egg'),'Jim description');check(jim26.getAttribute('aria-checked')==='false','Default room');
jim26.click();check(jim26.getAttribute('aria-checked')==='true','Hidden requested');
action('Escape');check(screen==='title','Back');
check([mode(),score92,settings.cc,voiceMode91()].join()===beforeSetup31,'Back discards changes');
first[1](1);check(!next26.jim&&!next26.easy&&!settings.hints&&!settings.labels,'No carry over');action('Enter');
check(mode()===2&&score92&&settings.cc&&voiceMode91()===chosenVoice112&&preferences31().voices91===chosenVoice112,'New game keeps selected voices');
await until(()=>!!opening91);say('opening title sequence');
start8(1971);go(1903,false);state.pit.part=3;state.eyes=true;go(1986);
await until(()=>reel?.k==='JA2D'&&job&&locked);
advance();
await until(()=>state.pit.deadline>clock&&steps115?.audio.currentTime>.2);
const walk115=steps115.audio;
check(!walk115.paused&&!walk115.error&&Math.abs(walk115.duration-10)<.1,'Footstep media');
check(saved.pit.finished&&saved.pit.escapeCheckpoint115,'Completed mirror checkpoint');
openMenu('pause');check(walk115.paused,'Pause the walk');closeMenu();
await until(()=>!walk115.paused);
chooseMode(0);check(walk115.paused,'No extra steps in Original');
chooseMode(1);check(walk115.paused,'No extra steps in Remastered');
chooseMode(2);await until(()=>!walk115.paused);
backStep();go(1986);check(!locked&&!spots.some(h=>h.order===29),'Mirror does not repeat');
go(1906);use(spots.findIndex(h=>h.order===28));
check(scene===1998&&state.pit.hidden&&walk115.paused,'Stop the walk when hidden');
say('Enhanced approach, pause, view switching, one-time mirror and hiding passed');
window.palaceResult='ok'
})().catch(err=>{window.palaceResult=String(err)+' '+err.stack})
