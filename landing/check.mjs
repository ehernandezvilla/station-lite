import {chromium} from "playwright-core";
import assert from "node:assert/strict";
const browser=await chromium.launch({executablePath:process.env.CHROME_PATH || "C:/Program Files/Google/Chrome/Application/chrome.exe"});
try {
 const page=await browser.newPage();
 for(const lang of ["en","es"]){
  await page.goto("http://127.0.0.1:4321/"+(lang==="es"?"es/":""));
  assert.equal(await page.locator("html").getAttribute("lang"),lang);
  await page.evaluate(()=>document.fonts.ready);
  for(const width of [320,360,390,430,491,600,768,850,851,900,1024,1051,1280,1440]){
   await page.setViewportSize({width,height:920});
   const issues=await page.evaluate(()=>{
    const errors=[];
    if(document.body.scrollWidth>innerWidth)errors.push("overflow");
    for(const e of document.querySelectorAll("nav,.actions,.intro,.primary,article,.split>*,.bar")){
     if(e.scrollWidth>e.clientWidth+1)errors.push(e.className||e.tagName);
    }
    const title=document.querySelector("h1");
    if(title.offsetHeight-title.querySelector("strong").offsetHeight-12>2.2*parseFloat(getComputedStyle(title).fontSize))errors.push("title");
    return errors;
   });
   if(issues.length) console.log(lang,width,issues);
   if([390,1440].includes(width)){
    await page.waitForTimeout(800);
    await page.screenshot({path:"dist/"+lang+width+".png"});
   }
  }
  const player=page.locator("#player");
  assert.equal(await player.getAttribute("src"),"/winamp.png");
  assert.equal(await page.innerText('button[aria-pressed="true"]'),"Winamp");
  for(const skin of ["Aurora","Winamp"]){
   await page.getByRole("button",{name:skin}).click();
   await player.evaluate(img=>img.decode());
   assert.equal(await player.getAttribute("src"),"/"+skin.toLowerCase()+".png");
  }
  await page.locator(".wide").nth(1).click();
  await page.waitForSelector("#rendimiento.entered",{timeout:3000});
  await page.locator(".languages a:not([aria-current])").click();
  assert.notEqual(await page.locator("html").getAttribute("lang"),lang);
 }
 await page.emulateMedia({reducedMotion:"reduce"});
 await page.reload();
 assert.equal(await page.evaluate(()=>getComputedStyle(document.documentElement).scrollBehavior),"auto");
 console.log("Done");
}finally{await browser.close()}


