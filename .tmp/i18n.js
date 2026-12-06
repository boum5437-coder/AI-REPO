/* ===== اللغة / Langue ===== */
const GH_HINT = "مستودع واحد: يستقبل المنتجات المنشورة (data.js) وخزنتك المشفّرة (vault.enc.json). التوكن يُحفظ مشفّرًا في هذا المتصفح فقط ولا يُرفع لأي مكان.";
const GH_HELP = `1) في GitHub: الصورة الشخصية ← Settings ← Developer settings ← Personal access tokens ← Fine-grained tokens ← Generate new token.<br>
    2) Repository access: <b>Only select repositories</b> واختر مستودع المتجر فقط.<br>
    3) Permissions ← Repository permissions ← <b>Contents: Read and write</b>. لا تمنحه شيئًا آخر.<br>
    4) انسخ التوكن فورًا لأن GitHub لا يعرضه مرة ثانية.`;
const AR_TXT = {gh_hint: GH_HINT, gh_help: GH_HELP};
const CNOTE = "⚠️ المستودع عام وسجله دائم: لا تنشئ العضوية بكلمة تجريبية أو ضعيفة، لأن أي نسخة تُرفع تبقى ظاهرة (مشفّرة) إلى الأبد. اترك المولّد يختار لك.";
const H_CREATE = "أول مرة على هذا الجهاز: اضغط «اقتراح عشوائي» ليختار لك كلمة قوية جدًا، ثم احفظها في مدير كلمات مرور وعلى ورقة. لا يمكن استرجاعها إن نسيتها. إن كانت لديك بيانات سابقة على GitHub فاضغط «استعادة بياناتي من GitHub» بدل الإنشاء.";
const H_LOGIN_SITE = "أدخل كلمة مرور عضويتك (هذا المتصفح جديد، سيتم جلب خزنتك المشفّرة من الموقع تلقائيًا).";
const H_LOGIN = "أدخل كلمة مرور عضويتك.";
const H_IMPORT = "أدخل كلمة مرور النسخة الاحتياطية لاستعادة بياناتك على هذا الجهاز.";
const H_CONNECT = "أدخل اسم حسابك والمستودع وكلمة مرور الخزنة. التوكن اختياري للقراءة فقط، ولازم للمزامنة والنشر. تُفك الخزنة على هذا الجهاز فقط.";
const PW_HINT = "⚠️ سجل المستودع العام يحتفظ بالنسخ القديمة من الخزنة، وتبقى مشفّرة بكلمة المرور القديمة. تغيير الكلمة لا يمحوها. غيّر الكلمة فقط إلى كلمة أقوى، ولا تعتمد عليه لتعويض كلمة ضعيفة سبق استعمالها.";

// القاموس الفرنسي: المفتاح هو النص العربي الأصلي
const FR = {
  // الواجهة العامة
  "ابحث عن منتج...":"Rechercher un produit...",
  "كل المنتجات":"Tous les produits","المنشورة فقط":"Publiés uniquement","المسودات فقط":"Brouillons uniquement",
  "الترتيب الافتراضي":"Tri par défaut","السعر: الأقل أولًا":"Prix : du plus bas au plus haut","السعر: الأعلى أولًا":"Prix : du plus haut au plus bas",
  "للتواصل:":"Contact :","واتساب":"WhatsApp","الكل":"Tout","عام":"Général",
  "أهلًا بك في {0} ✨":"Bienvenue chez {0} ✨",
  "© {0} {1} - جميع الحقوق محفوظة":"© {0} {1} - Tous droits réservés",
  "لا توجد منتجات مطابقة 🔍":"Aucun produit correspondant 🔍",
  "🛒 اطلب عبر واتساب":"🛒 Commander via WhatsApp","نفدت الكمية":"Rupture de stock","نفدت":"Épuisé",
  "خصم {0}%":"Remise {0}%","مسودة • غير منشور":"Brouillon • non publié",
  " د.ج":" DA",
  // الدخول
  "🔐 عضويتي":"🔐 Mon espace","كلمة المرور":"Mot de passe","أعد كتابة كلمة المرور":"Retapez le mot de passe",
  "دخول":"Connexion","إلغاء":"Annuler","إنشاء العضوية":"Créer le compte","استعادة":"Restaurer","استعادة من GitHub":"Restaurer depuis GitHub",
  "جارٍ المعالجة…":"Traitement en cours…",
  "☁️ استعادة بياناتي من GitHub (جهاز جديد)":"☁️ Restaurer mes données depuis GitHub (nouvel appareil)",
  "📥 استيراد ملف نسخة احتياطية مشفّر":"📥 Importer une sauvegarde chiffrée",
  "نسيت كلمة المرور؟ مسح الخزنة من هذا الجهاز":"Mot de passe oublié ? Effacer le coffre de cet appareil",
  [CNOTE]:"⚠️ Le dépôt est public et son historique est permanent : ne créez pas le compte avec un mot de passe de test ou faible, car toute version envoyée reste visible (chiffrée) pour toujours. Laissez le générateur choisir pour vous.",
  [H_CREATE]:"Première fois sur cet appareil : cliquez sur « Suggestion aléatoire » pour obtenir un mot de passe très fort, puis enregistrez-le dans un gestionnaire de mots de passe et sur papier. Il est impossible de le récupérer si vous l'oubliez. Si vous avez déjà des données sur GitHub, cliquez sur « Restaurer mes données depuis GitHub » au lieu de créer un compte.",
  [H_LOGIN_SITE]:"Saisissez le mot de passe de votre compte (ce navigateur est nouveau, votre coffre chiffré sera récupéré automatiquement depuis le site).",
  [H_LOGIN]:"Saisissez le mot de passe de votre compte.",
  [H_IMPORT]:"Saisissez le mot de passe de la sauvegarde pour restaurer vos données sur cet appareil.",
  [H_CONNECT]:"Saisissez le nom de votre compte, le dépôt et le mot de passe du coffre. Le jeton est facultatif en lecture seule, mais indispensable pour la synchronisation et la publication. Le coffre est déchiffré uniquement sur cet appareil.",
  "افتح الموقع عبر رابط https":"Ouvrez le site via un lien https",
  "تعذّر التحقق من وجود عضويتك. تأكد من الاتصال بالإنترنت وأعد المحاولة":"Impossible de vérifier votre compte. Vérifiez votre connexion Internet et réessayez",
  "الكلمة المكتوبة يدويًا يجب ألا تقل عن 24 حرفًا. الأفضل استعمال زر «اقتراح عشوائي»":"Un mot de passe saisi à la main doit contenir au moins 24 caractères. Il vaut mieux utiliser le bouton « Suggestion aléatoire »",
  "الحروف متكررة كثيرًا، كلمة المرور ضعيفة":"Trop de caractères répétés, le mot de passe est faible",
  "تحتوي تسلسلًا أو تكرارًا سهل التخمين":"Contient une séquence ou une répétition facile à deviner",
  "تحتوي كلمة شائعة يسهل تخمينها":"Contient un mot courant facile à deviner",
  "كلمتا المرور غير متطابقتين":"Les deux mots de passe ne correspondent pas",
  "أكّد أنك حفظت كلمة المرور قبل المتابعة":"Confirmez que vous avez enregistré le mot de passe avant de continuer",
  "أدخل اسم الحساب واسم المستودع":"Saisissez le nom du compte et du dépôt",
  "لم أجد vault.enc.json في المستودع. أنشئ العضوية أولًا من الجهاز الأول وربط GitHub":"vault.enc.json est introuvable dans le dépôt. Créez d'abord le compte depuis le premier appareil et liez GitHub",
  "لم أجد ملف الخزنة. تحقق من الاسم والمستودع والفرع":"Fichier du coffre introuvable. Vérifiez le nom, le dépôt et la branche",
  "مرحبًا بك ✅":"Bienvenue ✅","الملف غير صالح أو تالف":"Fichier invalide ou endommagé","تعذّر الاتصال بالإنترنت":"Connexion Internet impossible",
  "كلمة المرور غير صحيحة":"Mot de passe incorrect","الملف غير صالح":"Fichier invalide",
  "سيُحذف كل ما في الخزنة المحلية (بما فيها التوكن) من هذا الجهاز. النسخة على GitHub تبقى. متأكد؟":"Tout le contenu du coffre local (y compris le jeton) sera supprimé de cet appareil. La copie sur GitHub reste intacte. Êtes-vous sûr ?",
  "تم المسح":"Effacé",
  "🔒 قُفلت العضوية تلقائيًا":"🔒 Compte verrouillé automatiquement","تم القفل":"Verrouillé",
  "تعذّر الحفظ على هذا الجهاز (هل المتصفح في وضع التصفح الخاص؟)":"Enregistrement impossible sur cet appareil (le navigateur est-il en navigation privée ?)",
  // مولد كلمات المرور
  "🎲 مقاطع عشوائية (موصى بها)":"🎲 Syllabes aléatoires (recommandé)","🎲 حروف عشوائية":"🎲 Caractères aléatoires","📋 نسخ":"📋 Copier",
  "حفظتها في مدير كلمات مرور وكتبتها على ورقة عندي":"Je l'ai enregistrée dans un gestionnaire de mots de passe et notée sur papier",
  "تم النسخ ✅":"Copié ✅","انسخها يدويًا من الشاشة":"Copiez-la manuellement depuis l'écran",
  // GitHub
  "🔗 ربط GitHub":"🔗 Lier GitHub",
  [GH_HINT]:"Un seul dépôt : il reçoit les produits publiés (data.js) et votre coffre chiffré (vault.enc.json). Le jeton est conservé chiffré dans ce navigateur uniquement et n'est envoyé nulle part.",
  "📖 كيف أنشئ التوكن؟":"📖 Comment créer le jeton ?",
  [GH_HELP]:`1) Sur GitHub : photo de profil ← Settings ← Developer settings ← Personal access tokens ← Fine-grained tokens ← Generate new token.<br>
    2) Repository access : <b>Only select repositories</b> et choisissez uniquement le dépôt de la boutique.<br>
    3) Permissions ← Repository permissions ← <b>Contents: Read and write</b>. Ne lui accordez rien d'autre.<br>
    4) Copiez le jeton immédiatement car GitHub ne l'affiche plus ensuite.`,
  "حفظ واختبار الاتصال":"Enregistrer et tester la connexion","جارٍ الاختبار…":"Test en cours…",
  "⬇️ تصدير data.js يدويًا (بدون GitHub API)":"⬇️ Exporter data.js manuellement (sans l'API GitHub)",
  "فك الربط وحذف التوكن من هذا الجهاز":"Délier et supprimer le jeton de cet appareil",
  "اسم مستخدم GitHub":"Nom d'utilisateur GitHub","اسم المستودع (المتجر)":"Nom du dépôt (boutique)",
  "التوكن (Fine-grained token)":"Jeton (Fine-grained token)","الفرع":"Branche",
  "•••• محفوظ — اتركه فارغًا للإبقاء عليه":"•••• enregistré — laissez vide pour le conserver",
  "التوكن غير صحيح أو منتهي":"Jeton incorrect ou expiré",
  "ممنوع: صلاحيات التوكن غير كافية (Contents: Read and write) أو تجاوزت حد الطلبات":"Interdit : permissions du jeton insuffisantes (Contents: Read and write) ou limite de requêtes dépassée",
  "المستودع أو الملف غير موجود، أو التوكن لا يشمل هذا المستودع":"Dépôt ou fichier introuvable, ou le jeton ne couvre pas ce dépôt",
  "تعارض في الحفظ، أعد المحاولة":"Conflit d'enregistrement, réessayez","تعذّر الحفظ (تحقق من اسم الفرع)":"Enregistrement impossible (vérifiez le nom de la branche)",
  "خطأ من GitHub ({0})":"Erreur GitHub ({0})",
  "التوكن لا يملك صلاحية الكتابة على هذا المستودع":"Le jeton n'a pas la permission d'écriture sur ce dépôt",
  "تعذّر الاتصال بـ GitHub":"Connexion à GitHub impossible",
  "أكمل الحقول كلها (الاسم والمستودع والتوكن)":"Remplissez tous les champs (nom, dépôt et jeton)",
  "تم الربط ✅ جارٍ مزامنة الخزنة…":"Lié ✅ synchronisation du coffre en cours…",
  "سيُحذف التوكن من هذا الجهاز وتتوقف المزامنة والنشر. ما على GitHub يبقى كما هو. متابعة؟":"Le jeton sera supprimé de cet appareil et la synchronisation et la publication s'arrêteront. Ce qui est sur GitHub reste inchangé. Continuer ?",
  "ارفع data.js إلى المستودع يدويًا":"Envoyez data.js manuellement vers le dépôt",
  // المزامنة
  "تعذّر الاتصال بالإنترنت":"Connexion Internet impossible",
  "وجدنا على GitHub نسخة أحدث من بياناتك. هل تحمّلها الآن؟":"Nous avons trouvé sur GitHub une version plus récente de vos données. La charger maintenant ?",
  "تم تحميل أحدث نسخة ✅":"Dernière version chargée ✅",
  "تعذّر فك التشفير أو الاتصال. تحقق من كلمة المرور والإنترنت":"Déchiffrement ou connexion impossible. Vérifiez le mot de passe et Internet",
  "موافق = تحميل نسخة GitHub (وتُهمل تعديلات هذا الجهاز غير المرفوعة).\nإلغاء = الإبقاء على نسخة هذا الجهاز ورفعها فوق GitHub.":"OK = charger la version GitHub (les modifications non envoyées de cet appareil seront ignorées).\nAnnuler = conserver la version de cet appareil et l'envoyer par-dessus celle de GitHub.",
  "تم تحميل نسخة GitHub":"Version GitHub chargée","تعذّر التحميل":"Chargement impossible",
  // النشر
  "اربط GitHub وأدخل التوكن أولًا":"Liez GitHub et saisissez d'abord le jeton",
  "⏳ جارٍ النشر…":"⏳ Publication en cours…",
  "🚀 تم النشر! يظهر للزوار خلال دقيقة تقريبًا":"🚀 Publié ! Visible pour les visiteurs dans environ une minute",
  "تعذّر النشر. تحقق من الاتصال":"Publication impossible. Vérifiez la connexion",
  // لوحة الإدارة
  "☁️ غير مرتبط بـ GitHub (بياناتك على هذا الجهاز فقط)":"☁️ Non lié à GitHub (vos données sont uniquement sur cet appareil)",
  "☁️ مرتبط للقراءة فقط: أضف التوكن من 🔗 لتفعيل المزامنة والنشر":"☁️ Lié en lecture seule : ajoutez le jeton via 🔗 pour activer la synchronisation et la publication",
  "☁️ الخزنة المشفّرة متزامنة مع GitHub":"☁️ Le coffre chiffré est synchronisé avec GitHub",
  "⏳ بانتظار المزامنة…":"⏳ En attente de synchronisation…","⏳ جارٍ المزامنة…":"⏳ Synchronisation en cours…",
  "⚠️ فشلت المزامنة: ":"⚠️ Échec de la synchronisation : ",
  "⚠️ تعارض: اضغط 🔄 لاختيار أي النسختين تعتمد":"⚠️ Conflit : cliquez sur 🔄 pour choisir quelle version conserver",
  "🔐 لوحتي الخاصة":"🔐 Mon tableau de bord privé",
  "• ⚠️ تغييرات لم تُنشر للعامة بعد":"• ⚠️ Modifications pas encore publiées","• ✅ المتجر العام محدّث":"• ✅ La boutique publique est à jour",
  "➕ منتج":"➕ Produit","⚙️ المتجر":"⚙️ Boutique","🔗 GitHub":"🔗 GitHub","مزامنة الآن":"Synchroniser maintenant",
  "💾 نسخة احتياطية":"💾 Sauvegarde","🌐 ترجمة الكل":"🌐 Tout traduire","🚀 نشر للعامة":"🚀 Publier","🔒 قفل":"🔒 Verrouiller",
  "احتفظ بالملف في مكان آمن":"Conservez le fichier en lieu sûr",
  "المنتجات":"Produits","({0} منشور)":"({0} publiés)","قيمة المخزون بالتكلفة":"Valeur du stock au coût","الربح المتوقع من المخزون":"Bénéfice estimé du stock",
  "تنبيهات":"Alertes","قليلة • ":"faibles • ","نافدة • ":"épuisés • ","قريبة الانتهاء":"bientôt périmés",
  "🔒 خاص بك فقط":"🔒 Privé, visible par vous seul","التكلفة: ":"Coût : ","الربح للقطعة: ":"Bénéfice par pièce : ","(هامش {0}%)":"(marge {0}%)",
  "المخزون: ":"Stock : ","الانتهاء: ":"Expiration : ","المورّد: ":"Fournisseur : ",
  "⛔ منتهي الصلاحية":"⛔ Périmé","⚠️ ينتهي بعد {0} يوم":"⚠️ Expire dans {0} jours",
  "✏️ تعديل":"✏️ Modifier","إخفاء عن العامة":"Masquer au public","نشر للعامة":"Publier",
  "سيظهر للعامة بعد الضغط على «نشر للعامة»":"Sera visible au public après avoir cliqué sur « Publier »",
  "سيُخفى عن العامة بعد الضغط على «نشر للعامة»":"Sera masqué au public après avoir cliqué sur « Publier »",
  "حذف هذا المنتج نهائيًا مع بياناته الخاصة؟":"Supprimer définitivement ce produit avec ses données privées ?",
  "مرحبًا، أريد طلب:\n• {0}\nالسعر: {1}\n\nالرجاء تأكيد التوفر وتكلفة التوصيل.":"Bonjour, je souhaite commander :\n• {0}\nPrix : {1}\n\nMerci de confirmer la disponibilité et le coût de livraison.",
  // نوافذ التحرير
  "منتج":"Produit","منتج جديد":"Nouveau produit","تعديل منتج":"Modifier le produit",
  "اسم المنتج (بالعربية)":"Nom du produit (en arabe)","اسم المنتج (بالفرنسية)":"Nom du produit (en français)",
  "الماركة":"Marque","القسم (بالعربية)":"Catégorie (en arabe)","القسم (بالفرنسية)":"Catégorie (en français)",
  "اختر أو اكتب":"Choisissez ou saisissez",
  "سعر البيع (د.ج)":"Prix de vente (DA)","السعر قبل الخصم (اختياري)":"Prix avant remise (facultatif)",
  "الوصف (بالعربية)":"Description (en arabe)","الوصف (بالفرنسية)":"Description (en français)",
  "🌐 ترجمة الحقول الفارغة إلى الفرنسية تلقائيًا":"🌐 Traduire automatiquement les champs vides",
  "رابط الصورة أو مسارها مثل img/a.jpg":"Lien de l'image ou chemin, par ex. img/a.jpg",
  "اتركه فارغًا إن اخترت صورة من جهازك":"Laissez vide si vous choisissez une image depuis votre appareil",
  "أو اختر صورة من جهازك (تُرفع تلقائيًا عند النشر)":"Ou choisissez une image depuis votre appareil (envoyée automatiquement lors de la publication)",
  "منشور للعامة في المتجر":"Publié au public dans la boutique","نفدت الكمية (إظهارها للزوار)":"Rupture de stock (affichée aux visiteurs)",
  "🔒 خاص بك فقط — لا يُنشر أبدًا":"🔒 Privé — jamais publié",
  "سعر التكلفة (د.ج)":"Prix de revient (DA)","الكمية في المخزون":"Quantité en stock","تاريخ انتهاء الصلاحية":"Date de péremption","المورّد":"Fournisseur","ملاحظة خاصة":"Note privée",
  "حفظ":"Enregistrer","أدخل اسم المنتج وسعر البيع":"Saisissez le nom du produit et le prix de vente",
  "تم تجهيز الصورة":"Image préparée",
  "⚙️ إعدادات المتجر":"⚙️ Paramètres de la boutique",
  "اسم المتجر (بالعربية)":"Nom de la boutique (en arabe)","اسم المتجر (بالفرنسية)":"Nom de la boutique (en français)",
  "الشعار الفرعي (بالعربية)":"Slogan (en arabe)","الشعار الفرعي (بالفرنسية)":"Slogan (en français)",
  "رقم واتساب (213550123456 بدون + وبدون 0 بعد 213)":"Numéro WhatsApp (213550123456 sans + et sans 0 après 213)",
  "متجري":"Ma boutique",
  "🔑 تغيير كلمة المرور":"🔑 Changer le mot de passe",
  [PW_HINT]:"⚠️ L'historique du dépôt public conserve les anciennes versions du coffre, qui restent chiffrées avec l'ancien mot de passe. Changer le mot de passe ne les efface pas. Choisissez seulement un mot de passe plus fort et ne comptez pas là-dessus pour compenser un mot de passe faible déjà utilisé.",
  "كلمة المرور الجديدة":"Nouveau mot de passe","أعد كتابتها":"Retapez-le","تغيير":"Changer","تم تغيير كلمة المرور":"Mot de passe modifié",
  "أدخل كلمة مرور جديدة":"Saisissez un nouveau mot de passe","أكّد أنك حفظت كلمة المرور":"Confirmez que vous avez enregistré le mot de passe",
  // الترجمة التلقائية
  "جارٍ الترجمة…":"Traduction en cours…","تمت الترجمة ✅":"Traduction terminée ✅",
  "تعذّرت الترجمة التلقائية. تحقق من الاتصال أو اكتب الترجمة يدويًا":"Traduction automatique impossible. Vérifiez la connexion ou saisissez la traduction manuellement",
  "ترجمة {0} من {1}…":"Traduction {0} sur {1}…",
  "تمت ترجمة المحتوى. اضغط «نشر للعامة» ليراه الزوار":"Contenu traduit. Cliquez sur « Publier » pour que les visiteurs le voient",
  // القاموس
  "Soins de la peau":"Soins de la peau"
};
const CAT_FR = {
  "العناية بالبشرة":"Soins de la peau","المكياج":"Maquillage","العطور":"Parfums","العناية بالشعر":"Soins capillaires",
  "العناية بالجسم":"Soins du corps","أدوات التجميل":"Accessoires de beauté","العناية بالأظافر":"Soins des ongles","مجموعات هدايا":"Coffrets cadeaux","عام":"Général"
};
let lang = "ar";
try{ lang = localStorage.getItem("lang_v1") || ""; }catch(_){}
if(lang !== "ar" && lang !== "fr"){ const m = document.cookie.match(/(?:^|; )lang_v1=(ar|fr)/); lang = m ? m[1] : "ar"; }
const t = (s, ...a) => { let r = (lang === "fr" && FR[s]) || s; a.forEach((v, i) => { r = r.split("{" + i + "}").join(v); }); return r; };

// أعلام SVG: الجزائر (العربية) وفرنسا (الفرنسية)
const FLAG_DZ = `<svg viewBox="0 0 30 20" aria-hidden="true"><rect width="15" height="20" fill="#006233"/><rect x="15" width="15" height="20" fill="#fff"/><mask id="dzm"><rect width="30" height="20" fill="#fff"/><circle cx="16.3" cy="10" r="4.1" fill="#000"/></mask><circle cx="15" cy="10" r="5" fill="#d21034" mask="url(#dzm)"/><polygon fill="#d21034" points="19.10,7.24 19.10,9.35 21.10,10.00 19.10,10.65 19.10,12.76 17.86,11.05 15.85,11.70 17.09,10.00 15.85,8.30 17.86,8.95"/></svg>`;
const FLAG_FR = `<svg viewBox="0 0 30 20" aria-hidden="true"><rect width="10" height="20" fill="#0055a4"/><rect x="10" width="10" height="20" fill="#fff"/><rect x="20" width="10" height="20" fill="#ef4135"/></svg>`;

function applyI18n(root){
  (root || document).querySelectorAll("[data-i18n]").forEach(el => {
    if(el.dataset.ar === undefined) el.dataset.ar = el.dataset.i18n ? AR_TXT[el.dataset.i18n] : el.textContent.trim();
    el.textContent = t(el.dataset.ar);
  });
  (root || document).querySelectorAll("[data-i18n-html]").forEach(el => {
    if(el.dataset.ar === undefined) el.dataset.ar = AR_TXT[el.dataset.i18nHtml];
    el.innerHTML = t(el.dataset.ar);
  });
  (root || document).querySelectorAll("[data-i18n-ph]").forEach(el => { el.placeholder = t(el.dataset.i18nPh); });
}
function setLang(l, silent){
  lang = l;
  try{ localStorage.setItem("lang_v1", l); }catch(_){}
  try{ document.cookie = "lang_v1=" + l + "; max-age=31536000; path=/; SameSite=Lax"; }catch(_){}
  document.documentElement.lang = l; document.documentElement.dir = l === "fr" ? "ltr" : "rtl";
  const b = $("langBtn");
  b.innerHTML = l === "fr" ? FLAG_FR : FLAG_DZ;
  b.title = b.ariaLabel = l === "fr" ? "Français — cliquez pour passer à l'arabe" : "العربية — اضغط للتحويل إلى الفرنسية";
  applyI18n();
  if(silent) return;
  renderAll();
  if($("loginM").classList.contains("show")) loginTexts();
  if(!$("prodM").classList.contains("show")) $("prodTitle").textContent = t("منتج");
}

/* ===== الترجمة التلقائية (MyMemory) ===== */
const TRC_KEY = "tr_cache_v1";
let TRC = {}; try{ TRC = JSON.parse(localStorage.getItem(TRC_KEY) || "{}"); }catch(_){}
const trFail = new Set(), trPend = [];
let trBusy = false, trRender;
const decodeEnt = s => new DOMParser().parseFromString(s, "text/html").documentElement.textContent;
function chunkText(s, n){
  if(s.length <= n) return [s];
  const parts = s.split(/(?<=[.!?؟،,])\s+/), out = []; let cur = "";
  for(const p of parts){
    if((cur + " " + p).trim().length > n && cur){ out.push(cur); cur = p; } else cur = (cur + " " + p).trim();
  }
  if(cur) out.push(cur);
  return out.flatMap(x => x.length > n ? x.match(new RegExp(".{1," + n + "}", "g")) : [x]);
}
async function mt(text, from, to){
  const out = [];
  for(const c of chunkText(text.trim(), 240)){
    const r = await fetch("https://api.mymemory.translated.net/get?q=" + encodeURIComponent(c) + "&langpair=" + from + "|" + to,
      {signal: window.AbortSignal && AbortSignal.timeout ? AbortSignal.timeout(9000) : undefined});
    const j = await r.json();
    const s = j && j.responseData && j.responseData.translatedText;
    if(!r.ok || !s || Number(j.responseStatus) !== 200 || /QUERY LENGTH LIMIT|MYMEMORY WARNING|INVALID/i.test(s)) throw new Error("mt");
    out.push(decodeEnt(s));
  }
  return out.join(" ");
}
const trKey = (text, from, to) => from + ">" + to + "|" + text;
async function tr(text, from, to){   // مع تخزين مؤقت
  text = String(text || "").trim(); if(!text) return "";
  const k = trKey(text, from, to);
  if(TRC[k]) return TRC[k];
  const r = await mt(text, from, to);
  TRC[k] = r; try{ localStorage.setItem(TRC_KEY, JSON.stringify(TRC)); }catch(_){}
  return r;
}
async function pumpTr(){
  if(trBusy) return; trBusy = true;
  while(trPend.length){
    const text = trPend.shift();
    try{ await tr(text, "ar", "fr"); clearTimeout(trRender); trRender = setTimeout(() => { if(lang === "fr") renderAll(); }, 350); }
    catch(_){ trFail.add(text); }
  }
  trBusy = false;
}
// نص فرنسي لزائر: المخزَّن أو المترجَم آليًا (مع الرجوع للعربية مؤقتًا)
function frAuto(text){
  text = String(text || "").trim(); if(!text) return "";
  const c = TRC[trKey(text, "ar", "fr")]; if(c) return c;
  if(!trFail.has(text) && !trPend.includes(text)){ trPend.push(text); pumpTr(); }
  return text;
}
const loc = (o, f) => lang === "fr" ? (o[f + "Fr"] || frAuto(o[f])) : (o[f] || "");
function catLabel(c){
  if(lang !== "fr" || c === "الكل") return t(c);
  if(CAT_FR[c]) return CAT_FR[c];
  const p = PL().find(x => x.cat === c && x.catFr); return p ? p.catFr : frAuto(c);
}
// إكمال زوج (عربي/فرنسي) إذا كان أحد الحقلين فارغًا. يعيد true عند النجاح أو عدم الحاجة
async function fillPair(arEl, frEl, dict){
  const a = arEl.value.trim(), f = frEl.value.trim();
  if(a && f || !a && !f) return true;
  try{
    if(a){ frEl.value = (dict && dict[a]) || await tr(a, "ar", "fr"); }
    else{
      const rev = dict && Object.keys(dict).find(k => dict[k].toLowerCase() === f.toLowerCase());
      arEl.value = rev || await tr(f, "fr", "ar");
    }
    return true;
  }catch(_){ return false; }
}
