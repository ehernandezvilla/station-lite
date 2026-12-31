import {chromium} from "playwright-core";
import assert from "node:assert/strict";
import {readFileSync} from "node:fs";
const origin=new URL(readFileSync("dist/index.html","utf8").match(/rel="canonical" href="([^"]+)"/)[1]).origin;
const browser=await chromium.launch({executablePath:process.env.CHROME_PATH || "C:/Program Files/Google/Chrome/Application/chrome.exe"});
try{
 for(const path of ["/","/es/"]){
  const page=await browser.newPage({viewport:{width:360,height:800}});
  let loads=0;
  await page.route("**/*",route=>{
   const url=new URL(route.request().url());
   if(url.origin===origin) return route.fulfill({path:"dist"+url.pathname+(url.pathname.endsWith("/")?"index.html":"")});
   if(url.hostname==="www.googletagmanager.com") loads++;
   return route.abort();
  });
  await page.goto(origin+path);
  page.setDefaultTimeout(3000);
  await page.click('[data-choice=no]');
  await page.reload();
  assert(await page.isHidden("#consent"));
  assert.equal(loads,0);
  await page.click("#privacy");
  await page.click('[data-choice=yes]');
  await page.waitForLoadState("networkidle");
  assert.equal(loads,1);
  const events=await page.evaluate(()=>{
   document.addEventListener("click",e=>e.preventDefault());
   for(const s of [".primary",".actions a:last-child",".switch button:last-child",".switch button:last-child",".languages a:not([aria-current])",".git",".support","#contribute p a"]) document.querySelector(s).click();
   return window.dataLayer.filter(a=>a[0]==="event").map(a=>a[1]);
  });
  assert.deepEqual(events,["download_installer","download_portable","skin_change","language_change","github_click","bakslash_click","portfolio_click"]);
  await page.reload();
  assert.equal(loads,2);
  await page.click("#privacy");
  await Promise.all([page.waitForEvent("load"),page.click('[data-choice=no]')]);
  assert.equal(loads,2);
  assert(await page.evaluate(()=>!window.dataLayer));
  console.log(path,"consent and events OK");
 }
}finally{await browser.close()}
