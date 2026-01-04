var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .SetIsOriginAllowed(_ => true);
    });
});

var app = builder.Build();
app.UseCors();

string ledDurum = "KAPALI";
const string SIFRE = "16072016";  // ← Şifreni değiştir
const string BASLIK = "LyonLink";

// Şifre sayfası ve cihaz seçim (değişmedi)
app.MapGet("/", () => Results.Content(
    "<!DOCTYPE html><html lang=\"tr\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"><title>" + BASLIK + " - Giriş</title>" +
    "<style>body{background:#0d1117;color:#58a6ff;font-family:'Segoe UI',Arial,sans-serif;text-align:center;margin:0;padding:20px;min-height:100vh;display:flex;align-items:center;justify-content:center}" +
    ".container{width:90%;max-width:450px;padding:30px;background:#161b22;border-radius:20px;box-shadow:0 10px 40px rgba(0,0,0,0.8)}" +
    "h1{font-size:2.8em;margin:20px 0;color:#58a6ff}input{padding:14px;font-size:1.4em;width:80%;border-radius:10px;border:1px solid #30363d;background:#0d1117;color:#c9d1d9;margin:15px 0}" +
    "button{padding:14px 40px;font-size:1.4em;background:#238636;color:white;border:none;border-radius:10px;cursor:pointer}button:hover{background:#2ea043}#hata{color:#f85149;margin-top:15px;font-size:1.2em}</style></head>" +
    "<body><div class=\"container\"><h1>" + BASLIK + "</h1><p>Şifreyi gir</p><input type=\"password\" id=\"sifre\" placeholder=\"Şifre\" /><br/>" +
    "<button onclick=\"giris()\">GİRİŞ YAP</button><p id=\"hata\"></p></div>" +
    "<script>function giris(){if(document.getElementById('sifre').value==='" + SIFRE + "'){location.href='/cihazsec'}else{document.getElementById('hata').innerText='Yanlış şifre!'}}" +
    "document.getElementById('sifre').addEventListener('keypress',e=>{if(e.key==='Enter')giris()});</script></body></html>", "text/html"));

app.MapGet("/cihazsec", () => Results.Content(
    "<!DOCTYPE html><html lang=\"tr\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"><title>" + BASLIK + " - Cihaz Seç</title>" +
    "<style>body{background:#0d1117;color:#58a6ff;font-family:'Segoe UI',Arial,sans-serif;text-align:center;margin:0;padding:20px;min-height:100vh;display:flex;flex-direction:column;justify-content:center}" +
    "h1{font-size:3em;margin:40px 0}button{padding:20px 40px;font-size:1.8em;margin:20px;width:80%;max-width:400px;background:#238636;color:white;border:none;border-radius:15px;cursor:pointer}" +
    "button:hover{background:#2ea043}</style></head><body><h1>" + BASLIK + "</h1><p>Hangi cihazdan bağlanıyorsun?</p>" +
    "<button onclick=\"location.href='/panel?mode=mobile'\">TELEFON</button>" +
    "<button onclick=\"location.href='/panel?mode=pc'\">BİLGİSAYAR</button></body></html>", "text/html"));

// Ana panel
app.MapGet("/panel", (string? mode) =>
{
    bool isMobile = mode == "mobile";
    string bulbEmoji = ledDurum == "AÇIK" ? "🌙" : "☀️";
    string switchChecked = ledDurum == "AÇIK" ? "checked" : "";
    string bodyClass = isMobile ? "mobile-mode" : "pc-mode";

    string html = "<!DOCTYPE html><html lang=\"tr\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">" +
                  "<title>" + BASLIK + "</title><style>" +
                  "body{background:#0d1117;color:#c9d1d9;font-family:'Segoe UI',Arial,sans-serif;text-align:center;margin:0;padding:20px;min-height:100vh;display:flex;flex-direction:column;justify-content:center}" +
                  "h1{font-size:3.5em;margin:30px 0 10px 0;color:#58a6ff}" +
                  ".status{font-size:2.8em;margin:20px 0 40px 0}.bulb{font-size:5.5em;margin:10px 0}" +
                  /* Bilgisayar modu */
                  ".pc-mode .controls{display:flex;flex-wrap:wrap;justify-content:center;gap:40px;margin:20px 0}" +
                  ".pc-mode button{padding:20px 60px;font-size:2.2em;border:none;border-radius:20px;cursor:pointer;box-shadow:0 8px 20px rgba(0,0,0,0.5);flex:1 1 300px;max-width:400px}" +
                  ".pc-mode #yak{background:#238636;color:white}.pc-mode #yak:hover{background:#2ea043}" +
                  ".pc-mode #sondur{background:#da3633;color:white}.pc-mode #sondur:hover{background:#f85149}" +
                  /* Telefon modu - küçük toggle */
                  ".mobile-mode .toggle-container{margin:40px 0}" +
                  ".mobile-mode .switch{position:relative;display:inline-block;width:160px;height:80px}" +
                  ".mobile-mode .switch input{opacity:0;width:0;height:0}" +
                  ".mobile-mode .slider{position:absolute;cursor:pointer;top:0;left:0;right:0;bottom:0;background:#30363d;transition:.4s;border-radius:80px}" +
                  ".mobile-mode .slider:before{position:absolute;content:\"\";height:64px;width:64px;left:8px;bottom:8px;background:white;transition:.4s;border-radius:50%}" +
                  ".mobile-mode input:checked + .slider{background:#238636}" +
                  ".mobile-mode input:checked + .slider:before{transform:translateX(80px)}" +
                  ".mobile-mode .labels{font-size:1.8em;margin-top:20px}" +
                  ".mobile-mode .status{font-size:2.2em;margin:30px 0}.mobile-mode .bulb{font-size:4.5em}" +
                  "</style></head><body class=\"" + bodyClass + "\">" +
                  "<h1>" + BASLIK + "</h1>" +
                  "<div class=\"status\"><div class=\"bulb\">" + bulbEmoji + "</div><div>Durum: " + ledDurum + "</div></div>";

    if (isMobile)
    {
        html += "<div class=\"toggle-container\">" +
                "<label class=\"switch\">" +
                "<input type=\"checkbox\" id=\"toggle\" " + switchChecked + " onchange=\"toggleLED()\">" +
                "<span class=\"slider\"></span>" +
                "</label>" +
                "<div class=\"labels\">KAPALI / AÇIK</div>" +
                "</div>";
    }
    else
    {
        html += "<div class=\"controls\">" +
                "<button id=\"yak\">YAK</button>" +
                "<button id=\"sondur\">SÖNDÜR</button>" +
                "</div>";
    }

    html += "<script>" +
            "function guncelle(){" +
            "fetch('/durum').then(res=>res.text()).then(text=>{" +
            "const trimmed=text.trim();" +
            "document.querySelector('.status > div:nth-child(2)').innerText='Durum: '+trimmed;" +
            "document.querySelector('.bulb').innerText=(trimmed==='AÇIK'?'🌙':'☀️');" +
            (isMobile ? "document.getElementById('toggle').checked=(trimmed==='AÇIK');" : "") +
            "})}" +
            (isMobile ? "function toggleLED(){const isOn=document.getElementById('toggle').checked;fetch(isOn?'/komut/yak':'/komut/sondur').then(guncelle)}" : "") +
            "document.getElementById('yak')?.addEventListener('click',()=>fetch('/komut/yak').then(guncelle));" +
            "document.getElementById('sondur')?.addEventListener('click',()=>fetch('/komut/sondur').then(guncelle));" +
            "setInterval(guncelle,1000);guncelle();" +
            "</script></body></html>";

    return Results.Content(html, "text/html");
});

// Komutlar
app.MapGet("/komut/yak", () => { ledDurum = "AÇIK"; return "OK"; });
app.MapGet("/komut/sondur", () => { ledDurum = "KAPALI"; return "OK"; });
app.MapGet("/durum", () => ledDurum);

app.Run("http://0.0.0.0:2026");