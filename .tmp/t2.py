from playwright.sync_api import sync_playwright
with sync_playwright() as p:
    b=p.chromium.launch(); pg=b.new_page(viewport={'width':1100,'height':900})
    errs=[]; pg.on('pageerror',lambda e:errs.append(str(e)))
    pg.on('dialog',lambda d:d.accept())
    pg.goto('http://localhost:8080/index.html#admin'); pg.wait_for_timeout(1500)
    # create account in French UI
    pg.evaluate("document.getElementById('langBtn').click()"); pg.wait_for_timeout(300)
    print('login hint FR:', pg.inner_text('#loginHint')[:80], '|', pg.inner_text('#loginBtn'))
    pg.click('[data-gen=syl][data-p=c]'); pg.check('#cChk')
    pg.click('#loginBtn'); pg.wait_for_selector('#adminBar:not([hidden])', timeout=60000)
    pg.wait_for_timeout(500)
    print('bar FR:', pg.inner_text('#adminBar')[:250].replace('\n',' | '))
    # edit first product: add french manually
    pg.click('[data-act=edit]'); pg.wait_for_timeout(300)
    print('prod modal FR labels:', pg.evaluate("[...document.querySelectorAll('#prodM label')].slice(0,6).map(x=>x.textContent)"))
    pg.fill('#eNameFr','Sérum Vitamine C (manuel)'); pg.click('#saveProd'); pg.wait_for_timeout(500)
    print('card1 FR:', pg.inner_text('.card h3'))
    pg.evaluate("document.getElementById('langBtn').click()"); pg.wait_for_timeout(300)
    print('card1 AR:', pg.inner_text('.card h3'), pg.evaluate("document.documentElement.dir"))
    # new product: arabic only -> auto translate attempt (network may fail)
    pg.click('[data-a=add]'); pg.fill('#eName','كريم مرطب'); pg.fill('#ePrice','1500'); pg.fill('#eCat','العطور')
    pg.click('#saveProd'); pg.wait_for_timeout(6000)
    print('products:', pg.evaluate("[...document.querySelectorAll('.card h3')].map(x=>x.textContent)"))
    # store settings
    pg.click('[data-a=settings]'); print('settings fields:', pg.evaluate("[...document.querySelectorAll('#setM label')].map(x=>x.textContent)"))
    pg.screenshot(path='.tmp/admin.png')
    print('pubData sample:', pg.evaluate("JSON.stringify(pubData(A.db.store, A.db.products.slice(0,2).map(p=>({...p,published:true}))))")[:500])
    print('ERRS',errs); b.close()
