import re
p='39beauty-fix/index.html'
s=open(p,encoding='utf-8').read()
def rep(old,new,cnt=1):
    global s
    n=s.count(old)
    assert n==cnt,(n,old[:80])
    s=s.replace(old,new)

# 1) i18n block
i18n=open('.tmp/i18n.js',encoding='utf-8').read()
i18n=i18n.replace('''  // القاموس
  "Soins de la peau":"Soins de la peau"
};''','''  // محتوى المتجر الافتراضي
  "متجر الجمال":"Boutique de Beauté",
  "منتجات تجميل أصلية • توصيل لكل الولايات • الدفع عند الاستلام":"Produits de beauté authentiques • Livraison dans toutes les wilayas • Paiement à la livraison",
  "سيروم فيتامين C":"Sérum à la vitamine C","سيروم لتفتيح البشرة وتوحيد اللون.":"Sérum pour éclaircir la peau et unifier le teint.",
  "أحمر شفاه مات":"Rouge à lèvres mat","ثبات يدوم طوال اليوم.":"Tenue longue durée, toute la journée.",
  "عطر نسائي 100مل":"Parfum pour femme 100 ml","رائحة زهرية فاخرة تدوم طويلًا.":"Un luxueux parfum floral qui dure longtemps.",
  "شامبو بالكيراتين":"Shampooing à la kératine","لشعر ناعم ولامع.":"Pour des cheveux doux et brillants.",
  "زبدة الجسم بالشيا":"Beurre corporel au karité","ترطيب عميق لمدة 24 ساعة.":"Hydratation profonde pendant 24 heures.",
  "طقم فرش مكياج 12 قطعة":"Set de 12 pinceaux de maquillage","شعيرات ناعمة مع حقيبة.":"Poils doux, avec pochette."
};''')
rep('const LS_KEY = "vault_v3"', i18n+'\nconst LS_KEY = "vault_v3"')

# 2) money
rep('const money = n => (Number(n) || 0).toLocaleString("fr-FR") + " د.ج";','const money = n => (Number(n) || 0).toLocaleString("fr-FR") + t(" د.ج");')
# ghErr fallback
rep('return {msg: m[s] || ("خطأ من GitHub (" + s + ")")};','return {msg: m[s] || t("خطأ من GitHub ({0})", s)};')
# toast
rep('function toast(msg){ const t = $("toast"); t.textContent = msg; t.classList.add("show"); clearTimeout(t._t); t._t = setTimeout(() => t.classList.remove("show"), 3200); }',
    'function toast(msg){ const el = $("toast"); el.textContent = t(msg); el.classList.add("show"); clearTimeout(el._t); el._t = setTimeout(() => el.classList.remove("show"), 3200); }')

# pubProduct / pubData
rep('''  const o = {id:p.id, name:p.name, brand:p.brand || "", cat:p.cat || "عام", price};
  if(Number(p.old) > price) o.old = Number(p.old);
  o.desc = p.desc || ""; o.img = p.img || "";''','''  const o = {id:p.id, name:p.name, brand:p.brand || "", cat:p.cat || "عام", price};
  if(p.nameFr) o.nameFr = p.nameFr;
  if(p.catFr) o.catFr = p.catFr;
  if(Number(p.old) > price) o.old = Number(p.old);
  o.desc = p.desc || ""; if(p.descFr) o.descFr = p.descFr; o.img = p.img || "";''')
rep('''  store:{name:store.name, tagline:store.tagline || "", whatsapp:store.whatsapp},
  products: products.map(pubProduct)''','''  store:{name:store.name, ...(store.nameFr ? {nameFr:store.nameFr} : {}), tagline:store.tagline || "", ...(store.taglineFr ? {taglineFr:store.taglineFr} : {}), whatsapp:store.whatsapp},
  products: products.map(pubProduct)''')
rep('btn.textContent = "⏳ جارٍ النشر…";','btn.textContent = t("⏳ جارٍ النشر…");')
rep('store:{name:D.store.name, tagline:D.store.tagline || "", whatsapp:D.store.whatsapp},',
    'store:{name:D.store.name, nameFr:D.store.nameFr || "", tagline:D.store.tagline || "", taglineFr:D.store.taglineFr || "", whatsapp:D.store.whatsapp},')

# confirms
rep('confirm("وجدنا على GitHub نسخة أحدث من بياناتك. هل تحمّلها الآن؟")','confirm(t("وجدنا على GitHub نسخة أحدث من بياناتك. هل تحمّلها الآن؟"))')
rep('if(confirm("موافق = تحميل نسخة GitHub (وتُهمل تعديلات هذا الجهاز غير المرفوعة).\\nإلغاء = الإبقاء على نسخة هذا الجهاز ورفعها فوق GitHub.")){',
    'if(confirm(t("موافق = تحميل نسخة GitHub (وتُهمل تعديلات هذا الجهاز غير المرفوعة).\\nإلغاء = الإبقاء على نسخة هذا الجهاز ورفعها فوق GitHub."))){')
rep('if(!confirm("سيُحذف كل ما في الخزنة المحلية (بما فيها التوكن) من هذا الجهاز. النسخة على GitHub تبقى. متأكد؟")) return;',
    'if(!confirm(t("سيُحذف كل ما في الخزنة المحلية (بما فيها التوكن) من هذا الجهاز. النسخة على GitHub تبقى. متأكد؟"))) return;')
rep('if(!confirm("سيُحذف التوكن من هذا الجهاز وتتوقف المزامنة والنشر. ما على GitHub يبقى كما هو. متابعة؟")) return;',
    'if(!confirm(t("سيُحذف التوكن من هذا الجهاز وتتوقف المزامنة والنشر. ما على GitHub يبقى كما هو. متابعة؟"))) return;')
rep('act === "del" && confirm("حذف هذا المنتج نهائيًا مع بياناته الخاصة؟")','act === "del" && confirm(t("حذف هذا المنتج نهائيًا مع بياناته الخاصة؟"))')

# genHTML + ghHTML
rep('<button type="button" data-gen="syl" data-p="${p}">🎲 مقاطع عشوائية (موصى بها)</button>','<button type="button" data-gen="syl" data-p="${p}" data-i18n>🎲 مقاطع عشوائية (موصى بها)</button>')
rep('<button type="button" data-gen="chr" data-p="${p}">🎲 حروف عشوائية</button>','<button type="button" data-gen="chr" data-p="${p}" data-i18n>🎲 حروف عشوائية</button>')
rep('<button type="button" class="cp" data-copy="${p}">📋 نسخ</button>','<button type="button" class="cp" data-copy="${p}" data-i18n>📋 نسخ</button>')
rep('<label for="${p}Chk">حفظتها في مدير كلمات مرور وكتبتها على ورقة عندي</label>','<label for="${p}Chk" data-i18n>حفظتها في مدير كلمات مرور وكتبتها على ورقة عندي</label>')
rep('<label>اسم مستخدم GitHub</label>','<label data-i18n>اسم مستخدم GitHub</label>')
rep('<label>اسم المستودع (المتجر)</label>','<label data-i18n>اسم المستودع (المتجر)</label>')
rep('<label>التوكن (Fine-grained token)</label>','<label data-i18n>التوكن (Fine-grained token)</label>')
rep('<label>الفرع</label><input id="${p}Br"','<label data-i18n>الفرع</label><input id="${p}Br"')
rep('$("cGen").innerHTML = genHTML("c"); $("nGen").innerHTML = genHTML("n");','$("cGen").innerHTML = genHTML("c"); $("nGen").innerHTML = genHTML("n"); applyI18n();')
rep('$("ghA").innerHTML = ghHTML("a"); $("ghB").innerHTML = ghHTML("g");','$("ghA").innerHTML = ghHTML("a"); $("ghB").innerHTML = ghHTML("g"); applyI18n();')
rep('toast("تم النسخ ✅"); }catch(_){ toast("انسخها يدويًا من الشاشة"); }','toast("تم النسخ ✅"); }catch(_){ toast("انسخها يدويًا من الشاشة"); }')  # toast translates

# renderStatic
rep('''  document.title = s.name;
  $("storeName").textContent = s.name;
  $("heroTitle").textContent = "أهلًا بك في " + s.name + " ✨";
  $("heroTag").textContent = s.tagline || "";
  $("footName").textContent = "© " + new Date().getFullYear() + " " + s.name + " - جميع الحقوق محفوظة";''','''  const nm = loc(s, "name");
  document.title = nm;
  $("storeName").textContent = nm;
  $("heroTitle").textContent = t("أهلًا بك في {0} ✨", nm);
  $("heroTag").textContent = loc(s, "tagline");
  $("footName").textContent = t("© {0} {1} - جميع الحقوق محفوظة", new Date().getFullYear(), nm);''')
# renderCats
rep('''const cats = ["الكل", ...new Set(PL().filter(p => !A || state.status === "all" || (state.status === "pub") === !!p.published).map(p => p.cat).filter(Boolean))];''','''const cats = ["الكل", ...new Set(PL().filter(p => !A || state.status === "all" || (state.status === "pub") === !!p.published).map(p => p.cat).filter(Boolean))];''')
rep('data-c="${esc(c)}">${esc(c)}</button>','data-c="${esc(c)}">${esc(catLabel(c))}</button>')

# cardHTML
rep('''if(dl !== null) exp = dl < 0 ? "⛔ منتهي الصلاحية" : (dl <= 60 ? `⚠️ ينتهي بعد ${dl} يوم` : p.expiry);''','''if(dl !== null) exp = dl < 0 ? t("⛔ منتهي الصلاحية") : (dl <= 60 ? t("⚠️ ينتهي بعد {0} يوم", dl) : p.expiry);''')
rep('''    priv = `<div class="priv">🔒 <b>خاص بك فقط</b><br>
      التكلفة: ${c === null ? "—" : money(c)}<br>
      الربح للقطعة: ${profit === null ? "—" : money(profit) + (margin !== null ? " (هامش " + margin + "%)" : "")}<br>
      المخزون: ${st === null ? "—" : st + (st === 0 ? " ⛔" : st <= 3 ? " ⚠️" : "")}<br>
      الانتهاء: ${exp}${p.supplier ? "<br>المورّد: " + esc(p.supplier) : ""}${p.note ? "<br>📝 " + esc(p.note) : ""}</div>`;''','''    priv = `<div class="priv"><b>${t("🔒 خاص بك فقط")}</b><br>
      ${t("التكلفة: ")}${c === null ? "—" : money(c)}<br>
      ${t("الربح للقطعة: ")}${profit === null ? "—" : money(profit) + (margin !== null ? " " + t("(هامش {0}%)", margin) : "")}<br>
      ${t("المخزون: ")}${st === null ? "—" : st + (st === 0 ? " ⛔" : st <= 3 ? " ⚠️" : "")}<br>
      ${t("الانتهاء: ")}${exp}${p.supplier ? "<br>" + t("المورّد: ") + esc(p.supplier) : ""}${p.note ? "<br>📝 " + esc(p.note) : ""}</div>`;''')
rep('''    btns = `<div class="row"><button class="add" data-act="edit" data-id="${p.id}">✏️ تعديل</button>
      <button class="sm" data-act="pub" data-id="${p.id}" title="${p.published ? "إخفاء عن العامة" : "نشر للعامة"}">''','''    btns = `<div class="row"><button class="add" data-act="edit" data-id="${p.id}">${t("✏️ تعديل")}</button>
      <button class="sm" data-act="pub" data-id="${p.id}" title="${t(p.published ? "إخفاء عن العامة" : "نشر للعامة")}">''')
rep('''    btns = out ? `<button class="add" disabled>نفدت الكمية</button>`
               : `<button class="add" data-act="order" data-id="${p.id}">🛒 اطلب عبر واتساب</button>`;''','''    btns = out ? `<button class="add" disabled>${t("نفدت الكمية")}</button>`
               : `<button class="add" data-act="order" data-id="${p.id}">${t("🛒 اطلب عبر واتساب")}</button>`;''')
rep('const meta = [p.brand, p.cat].filter(Boolean).map(esc).join(" • ");','const meta = [p.brand, catLabel(p.cat)].filter(Boolean).map(esc).join(" • ");\n  const pname = loc(p, "name");')
rep('${disc ? `<div class="badge">خصم ${disc}%</div>` : ""}','${disc ? `<div class="badge">${t("خصم {0}%", disc)}</div>` : ""}')
rep('<div class="badge draft">مسودة • غير منشور</div>','<div class="badge draft">${t("مسودة • غير منشور")}</div>')
rep('<div class="badge sold">نفدت</div>','<div class="badge sold">${t("نفدت")}</div>')
rep('alt="${esc(p.name)}"','alt="${esc(pname)}"')
rep('<h3>${esc(p.name)}</h3>\n      <div class="desc">${esc(p.desc)}</div>','<h3>${esc(pname)}</h3>\n      <div class="desc">${esc(loc(p, "desc"))}</div>')

# renderGrid
rep('''    ((p.name || "") + (p.desc || "") + (p.brand || "")).includes(q));''','''    ((p.name || "") + " " + (p.nameFr || "") + " " + (p.desc || "") + " " + (p.descFr || "") + " " + (p.brand || "") + " " + loc(p, "name")).toLowerCase().includes(q.toLowerCase()));''')
rep('''`<div class="empty">لا توجد منتجات مطابقة 🔍</div>`''','''`<div class="empty">${t("لا توجد منتجات مطابقة 🔍")}</div>`''')

# renderDash
rep('''    <div class="stat"><small>المنتجات</small><b>${A.db.products.length}</b> <small>(${pubN} منشور)</small></div>
    <div class="stat"><small>قيمة المخزون بالتكلفة</small><b>${money(stockCost)}</b></div>
    <div class="stat"><small>الربح المتوقع من المخزون</small><b>${money(potential)}</b></div>
    <div class="stat"><small>تنبيهات</small><b>${low}</b> <small>قليلة • </small><b>${out}</b> <small>نافدة • </small><b>${exp}</b> <small>قريبة الانتهاء</small></div>`;''','''    <div class="stat"><small>${t("المنتجات")}</small><b>${A.db.products.length}</b> <small>${t("({0} منشور)", pubN)}</small></div>
    <div class="stat"><small>${t("قيمة المخزون بالتكلفة")}</small><b>${money(stockCost)}</b></div>
    <div class="stat"><small>${t("الربح المتوقع من المخزون")}</small><b>${money(potential)}</b></div>
    <div class="stat"><small>${t("تنبيهات")}</small><b>${low}</b> <small>${t("قليلة • ")}</small><b>${out}</b> <small>${t("نافدة • ")}</small><b>${exp}</b> <small>${t("قريبة الانتهاء")}</small></div>`;''')

# renderAdminBar
rep('''  const sy = !A.cfg ? "☁️ غير مرتبط بـ GitHub (بياناتك على هذا الجهاز فقط)"
    : !A.cfg.token ? "☁️ مرتبط للقراءة فقط: أضف التوكن من 🔗 لتفعيل المزامنة والنشر"
    : ({ok:"☁️ الخزنة المشفّرة متزامنة مع GitHub", wait:"⏳ بانتظار المزامنة…", busy:"⏳ جارٍ المزامنة…",
        err:"⚠️ فشلت المزامنة: " + (A.syncMsg || ""), conflict:"⚠️ تعارض: اضغط 🔄 لاختيار أي النسختين تعتمد"}[A.sync || "ok"]);''','''  const sy = t(!A.cfg ? "☁️ غير مرتبط بـ GitHub (بياناتك على هذا الجهاز فقط)"
    : !A.cfg.token ? "☁️ مرتبط للقراءة فقط: أضف التوكن من 🔗 لتفعيل المزامنة والنشر"
    : ({ok:"☁️ الخزنة المشفّرة متزامنة مع GitHub", wait:"⏳ بانتظار المزامنة…", busy:"⏳ جارٍ المزامنة…",
        err:"\\0", conflict:"⚠️ تعارض: اضغط 🔄 لاختيار أي النسختين تعتمد"}[A.sync || "ok"]).replace("\\0", t("⚠️ فشلت المزامنة: ") + t(A.syncMsg || ""));''')
rep('''<div><b>🔐 لوحتي الخاصة</b> ${pend ? `<span class="pending">• ⚠️ تغييرات لم تُنشر للعامة بعد</span>` : "• ✅ المتجر العام محدّث"}<br>''','''<div><b>${t("🔐 لوحتي الخاصة")}</b> ${pend ? `<span class="pending">${t("• ⚠️ تغييرات لم تُنشر للعامة بعد")}</span>` : t("• ✅ المتجر العام محدّث")}<br>''')
rep('''      <button data-a="add">➕ منتج</button>
      <button data-a="settings">⚙️ المتجر</button>
      <button data-a="gh">🔗 GitHub</button>
      ${hasGh(A) ? `<button data-a="sync" title="مزامنة الآن">🔄</button>` : ""}
      <button data-a="backup">💾 نسخة احتياطية</button>
      <button data-a="pass">🔑</button>
      <button class="primary" data-a="publish">🚀 نشر للعامة</button>
      <button data-a="logout">🔒 قفل</button>''','''      <button data-a="add">${t("➕ منتج")}</button>
      <button data-a="settings">${t("⚙️ المتجر")}</button>
      <button data-a="gh">🔗 GitHub</button>
      ${hasGh(A) ? `<button data-a="sync" title="${t("مزامنة الآن")}">🔄</button>` : ""}
      <button data-a="trall">${t("🌐 ترجمة الكل")}</button>
      <button data-a="backup">${t("💾 نسخة احتياطية")}</button>
      <button data-a="pass">🔑</button>
      <button class="primary" data-a="publish">${t("🚀 نشر للعامة")}</button>
      <button data-a="logout">${t("🔒 قفل")}</button>''')
rep('function renderAll(){ renderStatic(); renderCats(); renderGrid(); renderDash(); renderAdminBar(); }','function renderAll(){ renderStatic(); renderCats(); renderGrid(); renderDash(); renderAdminBar(); }')

# order
rep('''    const msg = `مرحبًا، أريد طلب:\\n• ${p.name}${p.brand ? " (" + p.brand + ")" : ""}\\nالسعر: ${money(p.price)}\\n\\nالرجاء تأكيد التوفر وتكلفة التوصيل.`;''','''    const msg = t("مرحبًا، أريد طلب:\\n• {0}\\nالسعر: {1}\\n\\nالرجاء تأكيد التوفر وتكلفة التوصيل.", loc(p, "name") + (p.brand ? " (" + p.brand + ")" : ""), money(p.price));''')

# openLogin texts
rep('''  $("pw2L").hidden = $("pw2").hidden = $("cGen").hidden = $("cNote").hidden = mode !== "create";
  $("ghA").hidden = mode !== "connect";
  $("wipeLink").hidden = mode !== "login";
  $("impLink").hidden = $("ghLink").hidden = (mode === "import" || mode === "connect");
  $("cNote").textContent = "⚠️ المستودع عام وسجله دائم: لا تنشئ العضوية بكلمة تجريبية أو ضعيفة، لأن أي نسخة تُرفع تبقى ظاهرة (مشفّرة) إلى الأبد. اترك المولّد يختار لك.";
  $("loginHint").textContent = {
    create:"أول مرة على هذا الجهاز: اضغط «اقتراح عشوائي» ليختار لك كلمة قوية جدًا، ثم احفظها في مدير كلمات مرور وعلى ورقة. لا يمكن استرجاعها إن نسيتها. إن كانت لديك بيانات سابقة على GitHub فاضغط «استعادة بياناتي من GitHub» بدل الإنشاء.",
    login: siteVault ? "أدخل كلمة مرور عضويتك (هذا المتصفح جديد، سيتم جلب خزنتك المشفّرة من الموقع تلقائيًا)." : "أدخل كلمة مرور عضويتك.",
    import:"أدخل كلمة مرور النسخة الاحتياطية لاستعادة بياناتك على هذا الجهاز.",
    connect:"أدخل اسم حسابك والمستودع وكلمة مرور الخزنة. التوكن اختياري للقراءة فقط، ولازم للمزامنة والنشر. تُفك الخزنة على هذا الجهاز فقط."
  }[mode];
  $("loginBtn").textContent = {create:"إنشاء العضوية", login:"دخول", import:"استعادة", connect:"استعادة من GitHub"}[mode];
  openM("loginM");''','''  $("pw2L").hidden = $("pw2").hidden = $("cGen").hidden = $("cNote").hidden = mode !== "create";
  $("ghA").hidden = mode !== "connect";
  $("wipeLink").hidden = mode !== "login";
  $("impLink").hidden = $("ghLink").hidden = (mode === "import" || mode === "connect");
  loginTexts();
  openM("loginM");''')
rep('async function openLogin(m){','''function loginTexts(){
  $("cNote").textContent = t(CNOTE);
  $("loginHint").textContent = t({create:H_CREATE, login: siteVault ? H_LOGIN_SITE : H_LOGIN, import:H_IMPORT, connect:H_CONNECT}[mode]);
  $("loginBtn").textContent = t({create:"إنشاء العضوية", login:"دخول", import:"استعادة", connect:"استعادة من GitHub"}[mode]);
}
async function openLogin(m){''')
rep('btn.disabled = true; btn.textContent = "جارٍ المعالجة…";','btn.disabled = true; btn.textContent = t("جارٍ المعالجة…");')
rep('const btn = $("loginBtn"), label = btn.textContent, m = mode;','const btn = $("loginBtn"), m = mode;')
rep('}finally{ btn.disabled = false; btn.textContent = label; }\n}\n$("loginBtn").onclick = login;','}finally{ btn.disabled = false; loginTexts(); }\n}\n$("loginBtn").onclick = login;')
# openGh placeholder
rep('$("gTok").placeholder = c.token ? "•••• محفوظ — اتركه فارغًا للإبقاء عليه" : "github_pat_...";','$("gTok").placeholder = c.token ? t("•••• محفوظ — اتركه فارغًا للإبقاء عليه") : "github_pat_...";')
# settings open
rep('if(a === "settings"){ const s = A.db.store; $("sName").value = s.name; $("sTag").value = s.tagline || ""; $("sWa").value = s.whatsapp; openM("setM"); }',
    'if(a === "settings"){ const s = A.db.store; $("sName").value = s.name; $("sNameFr").value = s.nameFr || ""; $("sTag").value = s.tagline || ""; $("sTagFr").value = s.taglineFr || ""; $("sWa").value = s.whatsapp; openM("setM"); }\n  if(a === "trall") translateAll();')
# saveGh
rep('btn.disabled = true; btn.textContent = "جارٍ الاختبار…";','btn.disabled = true; btn.textContent = t("جارٍ الاختبار…");')
rep('finally{ btn.disabled = false; btn.textContent = "حفظ واختبار الاتصال"; }','finally{ btn.disabled = false; btn.textContent = t("حفظ واختبار الاتصال"); }')
# saveSet
rep('''$("saveSet").onclick = async () => {
  const s = A.db.store;
  s.name = $("sName").value.trim() || "متجري"; s.tagline = $("sTag").value.trim(); s.whatsapp = $("sWa").value.replace(/\\D/g, "");
  await persist(); closeAll(); renderAll();
};''','''$("trSet").onclick = async () => {
  const b = $("trSet"); b.disabled = true; toast("جارٍ الترجمة…");
  const ok1 = await fillPair($("sName"), $("sNameFr")), ok2 = await fillPair($("sTag"), $("sTagFr"));
  b.disabled = false; toast(ok1 && ok2 ? "تمت الترجمة ✅" : "تعذّرت الترجمة التلقائية. تحقق من الاتصال أو اكتب الترجمة يدويًا");
};
$("saveSet").onclick = async () => {
  const s = A.db.store, b = $("saveSet"); b.disabled = true;
  await fillPair($("sName"), $("sNameFr")); await fillPair($("sTag"), $("sTagFr"));
  s.name = $("sName").value.trim() || $("sNameFr").value.trim() || t("متجري"); s.nameFr = $("sNameFr").value.trim();
  s.tagline = $("sTag").value.trim(); s.taglineFr = $("sTagFr").value.trim(); s.whatsapp = $("sWa").value.replace(/\\D/g, "");
  await persist(); b.disabled = false; closeAll(); renderAll();
};''')
# openProduct
rep('''  $("prodTitle").textContent = p ? "تعديل منتج" : "منتج جديد";
  $("eId").value = p ? p.id : "";
  $("eName").value = p?.name || ""; $("eBrand").value = p?.brand || ""; $("eCat").value = p?.cat || "";''','''  $("prodTitle").textContent = t(p ? "تعديل منتج" : "منتج جديد");
  $("eId").value = p ? p.id : "";
  $("eName").value = p?.name || ""; $("eNameFr").value = p?.nameFr || ""; $("eBrand").value = p?.brand || "";
  $("eCat").value = p?.cat || ""; $("eCatFr").value = p?.catFr || "";
  $("eDescFr").value = p?.descFr || "";''')
# saveProd
rep('''$("saveProd").onclick = async () => {
  const name = $("eName").value.trim(), ps = $("ePrice").value;
  if(!name || ps === "") return toast("أدخل اسم المنتج وسعر البيع");''','''async function fillProduct(){
  const r = await Promise.all([fillPair($("eName"), $("eNameFr")), fillPair($("eCat"), $("eCatFr"), CAT_FR), fillPair($("eDesc"), $("eDescFr"))]);
  return r.every(Boolean);
}
$("trProd").onclick = async () => {
  const b = $("trProd"); b.disabled = true; toast("جارٍ الترجمة…");
  const ok = await fillProduct(); b.disabled = false;
  toast(ok ? "تمت الترجمة ✅" : "تعذّرت الترجمة التلقائية. تحقق من الاتصال أو اكتب الترجمة يدويًا");
};
$("saveProd").onclick = async () => {
  const ps = $("ePrice").value;
  if(!($("eName").value.trim() || $("eNameFr").value.trim()) || ps === "") return toast("أدخل اسم المنتج وسعر البيع");
  const sb = $("saveProd"); sb.disabled = true;
  await fillProduct(); sb.disabled = false;
  const name = $("eName").value.trim() || $("eNameFr").value.trim();''')
rep('''    id, name, brand:$("eBrand").value.trim(), cat:$("eCat").value.trim() || "عام",
    price:Number(ps), old:n($("eOld").value), desc:$("eDesc").value.trim(), img:$("eImg").value.trim(),''','''    id, name, nameFr:$("eNameFr").value.trim(), brand:$("eBrand").value.trim(),
    cat:$("eCat").value.trim() || $("eCatFr").value.trim() || "عام", catFr:$("eCatFr").value.trim(),
    price:Number(ps), old:n($("eOld").value), desc:$("eDesc").value.trim() || $("eDescFr").value.trim(), descFr:$("eDescFr").value.trim(), img:$("eImg").value.trim(),''')

# translateAll + init
rep('\nrenderAll();\n</script>','''
async function translateAll(){
  if(!A) return;
  const jobs = [];
  const st = A.db.store;
  [["name","nameFr",st],["tagline","taglineFr",st]].forEach(([a, f, o]) => { if(o[a] && !o[f]) jobs.push([o, a, f]); });
  A.db.products.forEach(p => {
    ["name","desc"].forEach(a => { if(p[a] && !p[a + "Fr"]) jobs.push([p, a, a + "Fr"]); });
    if(p.cat && !p.catFr) jobs.push([p, "cat", "catFr"]);
  });
  let done = 0, failed = 0;
  for(const [o, a, f] of jobs){
    toast(t("ترجمة {0} من {1}…", ++done, jobs.length));
    try{ o[f] = CAT_FR[o[a]] || FR[o[a]] || await tr(o[a], "ar", "fr"); }catch(_){ failed++; }
  }
  await persist(); renderAll();
  toast(failed ? "تعذّرت الترجمة التلقائية. تحقق من الاتصال أو اكتب الترجمة يدويًا" : "تمت ترجمة المحتوى. اضغط «نشر للعامة» ليراه الزوار");
}
$("langBtn").onclick = () => setLang(lang === "fr" ? "ar" : "fr");
setLang(lang);
</script>''')
# fillPair: use built-in dict
rep('if(a){ frEl.value = (dict && dict[a]) || await tr(a, "ar", "fr"); }','if(a){ frEl.value = (dict && dict[a]) || FR[a] || await tr(a, "ar", "fr"); }')
# setLang: prodTitle update
rep('if(!$("prodM").classList.contains("show")) $("prodTitle").textContent = t("منتج");','if($("prodM").classList.contains("show")) $("prodTitle").textContent = t($("eId").value ? "تعديل منتج" : "منتج جديد");')
open(p,'w',encoding='utf-8').write(s)
print("ok")
