import {chromium} from "playwright-core";
import assert from "node:assert/strict";
import {readFileSync} from "node:fs";
const base="http://127.0.0.1:4321";
const browser=await chromium.launch({executablePath:process.env.CHROME_PATH || "C:/Program Files/Google/Chrome/Application/chrome.exe"});
try{
 const page=await browser.newPage({viewport:{width:1200,height:630},javaScriptEnabled:process.argv.includes("--cards")});
 for(const lang of ["en","es"]){
  const path=lang==="en"?"/":"/es/";
  const response=await page.goto(base+path);
  assert.equal(response.status(),200);
  if(process.argv.includes("--cards")) await page.evaluate(async()=>{await document.fonts.ready});
  if(process.argv.includes("--cards")){
   await page.addStyleTag({content:`
    header,#funciones,.split,footer,.intro>*:not(h1),.switch{display:none!important}
    .hero{height:630px;border:0}.demo{margin:0}
    .intro h1{font-size:66px;letter-spacing:-.05em;margin:0}
    h1 strong{font-size:37px;margin-bottom:34px;background:url(/logo.svg) no-repeat left center;padding-left:52px}
    .intro:after{content:"${lang==="en"?"Spotify player for Windows":"Reproductor de Spotify para Windows"}";display:block;margin-top:36px;font-size:26px;color:#ddd9eb}
   `});
   await page.screenshot({path:"public/og-"+lang+".png"});
   continue;
  }
  const html=await response.text();
  assert.equal(html,readFileSync("dist"+path+"index.html","utf8"));
  assert.equal(await page.locator("html").getAttribute("lang"),lang);
  assert.equal(await page.locator("h1").count(),1);
  assert.match(await page.innerText("h1"),/Station Lite/);
  const attr=(sel,key)=>page.locator(sel).getAttribute(key);
  const canonical=await attr('[rel=canonical]',"href");
  const origin=new URL(canonical).origin;
  assert.equal(canonical,origin+path);
  assert.equal(await attr('[property="og:url"]',"content"),canonical);
  for(const locale of ["en","es","x-default"])assert.equal(await attr('[hreflang="'+locale+'"]',"href"),origin+(locale==="es"?"/es/":"/"));
  const app=JSON.parse(await page.locator('script[type="application/ld+json"]').textContent());
  assert.equal(app["@type"],"SoftwareApplication");
  assert.equal(app.url,canonical);
  assert.equal(app.downloadUrl,await attr(".primary","href"));
  for(const sel of ['[property="og:image"]','[name="twitter:image"]'])assert.equal(await attr(sel,"content"),origin+"/og-"+lang+".png");
  const card=await page.request.get(base+"/og-"+lang+".png");
  assert.equal(card.status(),200);
  const png=await card.body();
  assert.equal(png.readUInt32BE(16),1200);
  assert.equal(png.readUInt32BE(20),630);
  for(const link of await page.locator('a[href^="#"]').all())assert.equal(await page.locator(await link.getAttribute("href")).count(),1);
  assert.ok(readFileSync("dist/sitemap.xml","utf8").includes("<loc>"+canonical+"</loc>"));
  assert.ok(readFileSync("dist/robots.txt","utf8").includes(origin+"/sitemap.xml"));
  console.log(lang,canonical,await page.title(),png.length);
 }
}finally{await browser.close()}


