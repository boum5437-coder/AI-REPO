
const D = window.STORE_DATA;
const $ = id => document.getElementById(id);
const esc = s => String(s ?? "").replace(/[&<>"']/g, c => ({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]));
const money = n => (Number(n) || 0).toLocaleString("fr-FR") + t(" د.ج");
const numOrNull = v => (v === "" || v == null || isNaN(Number(v))) ? null : Number(v);
const PLACEHOLDER = "data:image/svg+xml;utf8," + encodeURIComponent('<svg xmlns="http://www.w3.org/2000/svg" width="500" height="400"><rect width="100%" height="100%" fill="#f6e9ed"/><text x="50%" y="55%" text-anchor="middle" font-size="64">💄</text></svg>');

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
  // محتوى المتجر الافتراضي
  "متجر الجمال":"Boutique de Beauté",
  "منتجات تجميل أصلية • توصيل لكل الولايات • الدفع عند الاستلام":"Produits de beauté authentiques • Livraison dans toutes les wilayas • Paiement à la livraison",
  "سيروم فيتامين C":"Sérum à la vitamine C","سيروم لتفتيح البشرة وتوحيد اللون.":"Sérum pour éclaircir la peau et unifier le teint.",
  "أحمر شفاه مات":"Rouge à lèvres mat","ثبات يدوم طوال اليوم.":"Tenue longue durée, toute la journée.",
  "عطر نسائي 100مل":"Parfum pour femme 100 ml","رائحة زهرية فاخرة تدوم طويلًا.":"Un luxueux parfum floral qui dure longtemps.",
  "شامبو بالكيراتين":"Shampooing à la kératine","لشعر ناعم ولامع.":"Pour des cheveux doux et brillants.",
  "زبدة الجسم بالشيا":"Beurre corporel au karité","ترطيب عميق لمدة 24 ساعة.":"Hydratation profonde pendant 24 heures.",
  "طقم فرش مكياج 12 قطعة":"Set de 12 pinceaux de maquillage","شعيرات ناعمة مع حقيبة.":"Poils doux, avec pochette."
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
  if($("prodM").classList.contains("show")) $("prodTitle").textContent = t($("eId").value ? "تعديل منتج" : "منتج جديد");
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
    if(a){ frEl.value = (dict && dict[a]) || FR[a] || await tr(a, "ar", "fr"); }
    else{
      const rev = dict && Object.keys(dict).find(k => dict[k].toLowerCase() === f.toLowerCase());
      arEl.value = rev || await tr(f, "fr", "ar");
    }
    return true;
  }catch(_){ return false; }
}

const LS_KEY = "vault_v3", VAULT_PATH = "vault.enc.json";
const ITER = 1500000, PAD = 32768, LOCK_MS = 5 * 60 * 1000, PUSH_DELAY = 20000;
let A = null;   // {key,salt,db,cfg,_pass,remoteTs,sync} — في الذاكرة فقط ويُمسح عند القفل
let lockTimer = null, pushT = null, mode = "login", pending = null, gens = {}, siteVault = null;
// جلب الخزنة المشفّرة المنشورة على نفس الموقع. الحالات: found / none (غير موجودة) / net (خطأ اتصال)
async function fetchSiteVault(){
  try{
    const r = await fetch(VAULT_PATH + "?t=" + Date.now(), {cache:"no-store"});
    if(r.status === 404) return {status:"none"};
    if(!r.ok) return {status:"net"};
    const b = JSON.parse(await r.text());
    return (b && b.salt && b.iv && b.ct) ? {status:"found", blob:b} : {status:"none"};
  }catch(_){ return {status:"net"}; }
}
let state = {cat:"الكل", q:"", sort:"", status:"all"};
const hasGh = X => !!(X && X.cfg && X.cfg.token);

/* ===== تخزين محلي (IndexedDB) ===== */
function idb(){ return new Promise((res, rej) => {
  const r = indexedDB.open("beauty_shop", 1);
  r.onupgradeneeded = () => r.result.createObjectStore("kv");
  r.onsuccess = () => res(r.result); r.onerror = () => rej(r.error);
}); }
async function kvGet(k){ const db = await idb(); return new Promise((res, rej) => {
  const q = db.transaction("kv").objectStore("kv").get(k); q.onsuccess = () => res(q.result); q.onerror = () => rej(q.error); }); }
async function kvSet(k, v){ const db = await idb(); return new Promise((res, rej) => {
  const t = db.transaction("kv", "readwrite"); t.objectStore("kv").put(v, k); t.oncomplete = () => res(); t.onerror = () => rej(t.error); }); }
async function kvDel(k){ const db = await idb(); return new Promise((res, rej) => {
  const t = db.transaction("kv", "readwrite"); t.objectStore("kv").delete(k); t.oncomplete = () => res(); t.onerror = () => rej(t.error); }); }

/* ===== التشفير: AES-256-GCM + PBKDF2-SHA256 ===== */
const te = new TextEncoder(), td = new TextDecoder();
const toB64 = buf => { const u = new Uint8Array(buf); let s = ""; for(let i = 0; i < u.length; i += 0x8000) s += String.fromCharCode.apply(null, u.subarray(i, i + 0x8000)); return btoa(s); };
const fromB64 = s => Uint8Array.from(atob(s), c => c.charCodeAt(0));
async function deriveKey(pass, salt, iter){
  const base = await crypto.subtle.importKey("raw", te.encode(pass), "PBKDF2", false, ["deriveKey"]);
  return crypto.subtle.deriveKey({name:"PBKDF2", salt, iterations:iter, hash:"SHA-256"}, base, {name:"AES-GCM", length:256}, false, ["encrypt","decrypt"]);
}
// يُضاف حشو عشوائي ليصير حجم الملف المشفّر بمضاعفات 32 كيلوبايت فلا يكشف عدد المنتجات بدقة
async function seal(X, obj){
  const ts = X.db.updatedAt || 0;
  const o = {...obj, pad:""};
  const n = te.encode(JSON.stringify(o)).length;
  o.pad = "0".repeat((PAD - n % PAD) % PAD);
  const iv = crypto.getRandomValues(new Uint8Array(12));
  const ct = await crypto.subtle.encrypt({name:"AES-GCM", iv}, X.key, te.encode(JSON.stringify(o)));
  return {v:4, kdf:"PBKDF2-SHA256", iter:ITER, salt:toB64(X.salt), iv:toB64(iv), ct:toB64(ct), ts};
}
async function openBlob(blob, pass){
  const iter = Math.min(Math.max(Number(blob.iter) || ITER, 100000), 10000000);
  const salt = fromB64(blob.salt);
  const key = await deriveKey(pass, salt, iter);
  const pt = await crypto.subtle.decrypt({name:"AES-GCM", iv:fromB64(blob.iv)}, key, fromB64(blob.ct));
  const o = JSON.parse(td.decode(pt));
  const db = o.db || (o.products ? o : null);
  if(!db || !Array.isArray(db.products) || !db.store) throw new Error("bad");
  return {key, salt, db, cfg:(o.cfg && o.cfg.repo) ? o.cfg : null, legacyIter: iter !== ITER};
}
// keep=true: حفظ محلي فقط بدون رفع وبدون تغيير الطابع الزمني
async function persist(keep){
  if(!A) return true;
  try{
    if(A.legacyIter){ A.salt = crypto.getRandomValues(new Uint8Array(16)); A.key = await deriveKey(A._pass, A.salt, ITER); A.legacyIter = false; }
    if(!keep) A.db.updatedAt = Date.now();
    await kvSet(LS_KEY, await seal(A, {db:A.db, cfg:A.cfg}));
    if(!keep) schedulePush();
    return true;
  }catch(e){ toast("تعذّر الحفظ على هذا الجهاز (هل المتصفح في وضع التصفح الخاص؟)"); return false; }
}

/* ===== مولّد كلمات المرور وفحصها ===== */
function randInt(n){ const lim = Math.floor(4294967296 / n) * n, b = new Uint32Array(1); do{ crypto.getRandomValues(b); }while(b[0] >= lim); return b[0] % n; }
function genPass(kind){
  if(kind === "syl"){ // 5 كلمات × 3 مقاطع، المقطع = 1 من 16 حرفًا ساكنًا + 1 من 5 حروف علة (80 احتمالًا) ≈ 95 بت
    const C = "bdfghjklmnprstvz", V = "aeiou", w = [];
    for(let i = 0; i < 5; i++){ let s = ""; for(let j = 0; j < 3; j++) s += C[randInt(C.length)] + V[randInt(V.length)]; w.push(s); }
    return w.join("-");
  }
  const AL = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789"; // 56 رمزًا × 20 ≈ 116 بت
  let s = ""; for(let i = 0; i < 20; i++) s += AL[randInt(AL.length)]; return s;
}
function checkPw(pw, gen){
  if(gen && pw === gen) return null;
  if(pw.length < 24) return "الكلمة المكتوبة يدويًا يجب ألا تقل عن 24 حرفًا. الأفضل استعمال زر «اقتراح عشوائي»";
  if(new Set(pw).size < 14) return "الحروف متكررة كثيرًا، كلمة المرور ضعيفة";
  const low = pw.toLowerCase();
  if(/(.)\1{3,}/.test(pw) || /(0123|1234|2345|3456|4567|5678|6789|abcd|bcde|qwer|asdf|zxcv)/.test(low)) return "تحتوي تسلسلًا أو تكرارًا سهل التخمين";
  if(/password|qwerty|admin|123456|iloveyou|متجر|جمال|كلمة|مرور/.test(low)) return "تحتوي كلمة شائعة يسهل تخمينها";
  return null;
}
const TARGET = {c:["pw","pw2"], n:["np1","np2"]};
const genHTML = p => `<div class="gen">
  <div class="two">
    <button type="button" data-gen="syl" data-p="${p}" data-i18n>🎲 مقاطع عشوائية (موصى بها)</button>
    <button type="button" data-gen="chr" data-p="${p}" data-i18n>🎲 حروف عشوائية</button>
  </div>
  <div id="${p}Out" hidden>
    <code id="${p}Val"></code>
    <button type="button" class="cp" data-copy="${p}" data-i18n>📋 نسخ</button>
    <div class="chk"><input type="checkbox" id="${p}Chk"><label for="${p}Chk" data-i18n>حفظتها في مدير كلمات مرور وكتبتها على ورقة عندي</label></div>
  </div>
</div>`;
$("cGen").innerHTML = genHTML("c"); $("nGen").innerHTML = genHTML("n"); applyI18n();
document.addEventListener("click", async e => {
  const g = e.target.closest("[data-gen]");
  if(g){
    const p = g.dataset.p, v = genPass(g.dataset.gen); gens[p] = v;
    const [a, b] = TARGET[p]; $(a).value = v; $(b).value = v; $(a).type = "text"; $(b).type = "text";
    $(p + "Val").textContent = v; $(p + "Out").hidden = false; $(p + "Chk").checked = false;
  }
  const cp = e.target.closest("[data-copy]");
  if(cp){ try{ await navigator.clipboard.writeText(gens[cp.dataset.copy]); toast("تم النسخ ✅"); }catch(_){ toast("انسخها يدويًا من الشاشة"); } }
});

/* ===== GitHub API ===== */
const repoP = c => `/repos/${c.owner}/${c.repo}`;
const ghFetch = (c, path, o = {}) => fetch("https://api.github.com" + path, {
  cache:"no-store", ...o,
  headers:{"Accept":"application/vnd.github+json","Authorization":"Bearer " + c.token,"X-GitHub-Api-Version":"2022-11-28", ...(o.body ? {"Content-Type":"application/json"} : {})}
});
function ghErr(s){
  const m = {401:"التوكن غير صحيح أو منتهي", 403:"ممنوع: صلاحيات التوكن غير كافية (Contents: Read and write) أو تجاوزت حد الطلبات",
             404:"المستودع أو الملف غير موجود، أو التوكن لا يشمل هذا المستودع", 409:"تعارض في الحفظ، أعد المحاولة", 422:"تعذّر الحفظ (تحقق من اسم الفرع)"};
  return {msg: m[s] || t("خطأ من GitHub ({0})", s)};
}
async function ghGet(c, path){
  const r = await ghFetch(c, `${repoP(c)}/contents/${encodeURI(path)}?ref=${encodeURIComponent(c.branch)}`);
  if(r.status === 404) return null;
  if(!r.ok) throw ghErr(r.status);
  const j = await r.json();
  let b64 = j.content;
  if(!b64 || j.encoding === "none"){
    const br = await ghFetch(c, `${repoP(c)}/git/blobs/${j.sha}`);
    if(!br.ok) throw ghErr(br.status);
    b64 = (await br.json()).content;
  }
  return {sha:j.sha, text:td.decode(fromB64(String(b64).replace(/\s/g, "")))};
}
async function ghPut(c, path, b64, sha, msg){
  const body = {message:msg, content:b64, branch:c.branch}; if(sha) body.sha = sha;
  const r = await ghFetch(c, `${repoP(c)}/contents/${encodeURI(path)}`, {method:"PUT", body:JSON.stringify(body)});
  if(!r.ok) throw ghErr(r.status);
}
async function verifyRepo(c){
  const r = await ghFetch(c, repoP(c));
  if(!r.ok) throw ghErr(r.status);
  const j = await r.json();
  if(j.permissions && !j.permissions.push) throw {msg:"التوكن لا يملك صلاحية الكتابة على هذا المستودع"};
}

/* ===== مزامنة الخزنة المشفّرة (طابور يمنع تداخل الطلبات) ===== */
let Q = Promise.resolve();
const enqueue = fn => { const r = Q.then(fn); Q = r.catch(() => {}); return r; };
const pushVault = (force, X) => enqueue(() => _push(force, X || A));
function schedulePush(){
  if(!hasGh(A)) return;
  A.sync = "wait"; renderAdminBar();
  clearTimeout(pushT); const X = A; pushT = setTimeout(() => pushVault(false, X), PUSH_DELAY);
}
async function _push(force, X){
  if(!hasGh(X)) return;
  X.sync = "busy"; if(A === X) renderAdminBar();
  try{
    const c = X.cfg, cur = await ghGet(c, VAULT_PATH);
    if(cur && !force){
      let rts = 0; try{ rts = Number(JSON.parse(cur.text).ts) || 0; }catch(_){ rts = Infinity; }
      if(rts > (X.remoteTs || 0)){ X.sync = "conflict"; return; }
      if((X.db.updatedAt || 0) <= rts){ X.sync = "ok"; return; }
    }
    const ts = X.db.updatedAt || 0;
    const blob = await seal(X, {db:X.db});     // الرمز المميّز (token) لا يدخل الخزنة المرفوعة أبدًا
    await ghPut(c, VAULT_PATH, toB64(te.encode(JSON.stringify(blob))), cur && cur.sha, "update");
    X.remoteTs = ts; X.sync = "ok";
  }catch(err){ X.sync = "err"; X.syncMsg = (err && err.msg) || "تعذّر الاتصال بالإنترنت"; }
  finally{ if(A === X) renderAdminBar(); }
}
async function loadRemote(b){
  const r = await openBlob(b, A._pass);
  A.db = r.db; A.key = r.key; A.salt = r.salt; A.legacyIter = r.legacyIter;
  A.remoteTs = Number(b.ts) || r.db.updatedAt || 0;
  await persist(true); A.sync = "ok"; renderAll();
}
async function pullRemote(){
  const X = A; if(!hasGh(X)) return;
  X.sync = "busy"; renderAdminBar();
  try{
    const cur = await ghGet(X.cfg, VAULT_PATH);
    if(!cur){ X.remoteTs = 0; return pushVault(true, X); }
    const b = JSON.parse(cur.text), rts = Number(b.ts) || 0, lts = X.db.updatedAt || 0;
    if(rts > lts){
      if(confirm(t("وجدنا على GitHub نسخة أحدث من بياناتك. هل تحمّلها الآن؟"))){ await loadRemote(b); toast("تم تحميل أحدث نسخة ✅"); return; }
      X.sync = "conflict";
    } else if(rts < lts){ X.remoteTs = rts; return pushVault(false, X); }
    else { X.remoteTs = rts; X.sync = "ok"; }
  }catch(err){ X.sync = "err"; X.syncMsg = (err && err.msg) || "تعذّر فك التشفير أو الاتصال. تحقق من كلمة المرور والإنترنت"; }
  if(A === X) renderAdminBar();
}

/* ===== النشر للعامة ===== */
// قائمة بيضاء: هذه الحقول فقط تُنشر. أي حقل آخر (تكلفة، مخزون...) لا يخرج أبدًا.
function pubProduct(p){
  const price = Number(p.price) || 0, st = numOrNull(p.stock);
  const o = {id:p.id, name:p.name, brand:p.brand || "", cat:p.cat || "عام", price};
  if(p.nameFr) o.nameFr = p.nameFr;
  if(p.catFr) o.catFr = p.catFr;
  if(Number(p.old) > price) o.old = Number(p.old);
  o.desc = p.desc || ""; if(p.descFr) o.descFr = p.descFr; o.img = p.img || "";
  if(p.soldout || (st !== null && st <= 0)) o.soldout = true;
  return o;
}
const pubData = (store, products) => ({
  store:{name:store.name, ...(store.nameFr ? {nameFr:store.nameFr} : {}), tagline:store.tagline || "", ...(store.taglineFr ? {taglineFr:store.taglineFr} : {}), whatsapp:store.whatsapp},
  products: products.map(pubProduct)
});
const dataJsText = out => "window.STORE_DATA = " + JSON.stringify(out, null, 2) + ";\n";
async function publish(){
  if(!hasGh(A)){ toast("اربط GitHub وأدخل التوكن أولًا"); return openGh(); }
  const btn = document.querySelector('[data-a="publish"]'); if(btn){ btn.disabled = true; btn.textContent = t("⏳ جارٍ النشر…"); }
  try{
    await enqueue(async () => {
      const c = A.cfg;
      for(const p of A.db.products){
        if(p.published && /^data:image\//.test(p.img || "")){
          const path = `img/p${p.id}-${Date.now().toString(36)}.jpg`;
          await ghPut(c, path, p.img.split(",")[1], null, "add image");
          p.img = path;
        }
      }
    });
    await persist(); clearTimeout(pushT); await pushVault(false);
    await enqueue(async () => {
      const c = A.cfg, out = pubData(A.db.store, A.db.products.filter(p => p.published));
      const cur = await ghGet(c, "data.js");
      await ghPut(c, "data.js", toB64(te.encode(dataJsText(out))), cur && cur.sha, "update store");
      D.store = out.store; D.products = out.products;
    });
    renderAll(); toast("🚀 تم النشر! يظهر للزوار خلال دقيقة تقريبًا");
  }catch(err){ toast((err && err.msg) || "تعذّر النشر. تحقق من الاتصال"); renderAll(); }
}

const S = () => A ? A.db.store : D.store;
const PL = () => A ? A.db.products : D.products;

/* ===== الواجهة ===== */
function toast(msg){ const el = $("toast"); el.textContent = t(msg); el.classList.add("show"); clearTimeout(el._t); el._t = setTimeout(() => el.classList.remove("show"), 3200); }
function openM(id){ $(id).classList.add("show"); }
function closeAll(){
  document.querySelectorAll(".modal").forEach(m => m.classList.remove("show"));
  ["pw","pw2","np1","np2","aTok","gTok"].forEach(i => { const e = $(i); if(e){ e.value = ""; if(/^(pw|np)/.test(i)) e.type = "password"; } });
  $("cOut").hidden = true; $("nOut").hidden = true; gens = {};
}
document.querySelectorAll("[data-close]").forEach(b => b.onclick = closeAll);
function daysLeft(d){ if(!d) return null; return Math.ceil((new Date(d + "T00:00:00") - new Date()) / 864e5); }

const ghHTML = p => `
  <label data-i18n>اسم مستخدم GitHub</label><input id="${p}Owner" dir="ltr" autocomplete="off">
  <label data-i18n>اسم المستودع (المتجر)</label><input id="${p}Repo" dir="ltr" placeholder="my-store">
  <label data-i18n>التوكن (Fine-grained token)</label><input id="${p}Tok" type="password" dir="ltr" autocomplete="off" placeholder="github_pat_...">
  <label data-i18n>الفرع</label><input id="${p}Br" dir="ltr" value="main">`;
$("ghA").innerHTML = ghHTML("a"); $("ghB").innerHTML = ghHTML("g"); applyI18n();
const readGh = p => ({owner:$(p+"Owner").value.trim(), repo:$(p+"Repo").value.trim(), token:$(p+"Tok").value.trim(), branch:$(p+"Br").value.trim() || "main"});

function renderStatic(){
  const s = S();
  const nm = loc(s, "name");
  document.title = nm;
  $("storeName").textContent = nm;
  $("heroTitle").textContent = t("أهلًا بك في {0} ✨", nm);
  $("heroTag").textContent = loc(s, "tagline");
  $("footName").textContent = t("© {0} {1} - جميع الحقوق محفوظة", new Date().getFullYear(), nm);
  $("waLink").href = "https://wa.me/" + s.whatsapp;
  $("statusSel").hidden = !A;
}
function renderCats(){
  const cats = ["الكل", ...new Set(PL().filter(p => !A || state.status === "all" || (state.status === "pub") === !!p.published).map(p => p.cat).filter(Boolean))];
  if(!cats.includes(state.cat)) state.cat = "الكل";
  $("cats").innerHTML = cats.map(c => `<button class="cat ${c===state.cat?"active":""}" data-c="${esc(c)}">${esc(catLabel(c))}</button>`).join("");
}
function cardHTML(p){
  const price = Number(p.price) || 0, old = Number(p.old) || 0;
  const disc = old > price ? Math.round((1 - price / old) * 100) : 0;
  const st = numOrNull(p.stock);
  const out = p.soldout || (st !== null && st <= 0);
  let priv = "", btns;
  if(A){
    const c = numOrNull(p.cost), profit = c === null ? null : price - c;
    const margin = profit !== null && price > 0 ? Math.round(profit / price * 100) : null;
    const dl = daysLeft(p.expiry);
    let exp = "—";
    if(dl !== null) exp = dl < 0 ? t("⛔ منتهي الصلاحية") : (dl <= 60 ? t("⚠️ ينتهي بعد {0} يوم", dl) : p.expiry);
    priv = `<div class="priv"><b>${t("🔒 خاص بك فقط")}</b><br>
      ${t("التكلفة: ")}${c === null ? "—" : money(c)}<br>
      ${t("الربح للقطعة: ")}${profit === null ? "—" : money(profit) + (margin !== null ? " " + t("(هامش {0}%)", margin) : "")}<br>
      ${t("المخزون: ")}${st === null ? "—" : st + (st === 0 ? " ⛔" : st <= 3 ? " ⚠️" : "")}<br>
      ${t("الانتهاء: ")}${exp}${p.supplier ? "<br>" + t("المورّد: ") + esc(p.supplier) : ""}${p.note ? "<br>📝 " + esc(p.note) : ""}</div>`;
    btns = `<div class="row"><button class="add" data-act="edit" data-id="${p.id}">${t("✏️ تعديل")}</button>
      <button class="sm" data-act="pub" data-id="${p.id}" title="${t(p.published ? "إخفاء عن العامة" : "نشر للعامة")}">${p.published ? "🙈" : "🌍"}</button>
      <button class="del" data-act="del" data-id="${p.id}">🗑</button></div>`;
  } else {
    btns = out ? `<button class="add" disabled>${t("نفدت الكمية")}</button>`
               : `<button class="add" data-act="order" data-id="${p.id}">${t("🛒 اطلب عبر واتساب")}</button>`;
  }
  const meta = [p.brand, catLabel(p.cat)].filter(Boolean).map(esc).join(" • ");
  const pname = loc(p, "name");
  return `<div class="card">
    <div class="imgwrap">
      ${disc ? `<div class="badge">${t("خصم {0}%", disc)}</div>` : ""}
      ${A && !p.published ? `<div class="badge draft">${t("مسودة • غير منشور")}</div>` : ""}
      ${out ? `<div class="badge sold">${t("نفدت")}</div>` : ""}
      <img src="${esc(p.img || PLACEHOLDER)}" alt="${esc(pname)}" loading="lazy" onerror="this.onerror=null;this.src='${PLACEHOLDER}'">
    </div>
    <div class="info">
      <div class="cat-name">${meta}</div>
      <h3>${esc(pname)}</h3>
      <div class="desc">${esc(loc(p, "desc"))}</div>
      <div class="price">${money(price)}${disc ? `<span class="old">${money(old)}</span>` : ""}</div>
      ${priv}${btns}
    </div></div>`;
}
function renderGrid(){
  const q = state.q.trim();
  let list = PL().filter(p =>
    (state.cat === "الكل" || p.cat === state.cat) &&
    (!A || state.status === "all" || (state.status === "pub") === !!p.published) &&
    ((p.name || "") + " " + (p.nameFr || "") + " " + (p.desc || "") + " " + (p.descFr || "") + " " + (p.brand || "") + " " + loc(p, "name")).toLowerCase().includes(q.toLowerCase()));
  if(state.sort === "asc") list = [...list].sort((a,b) => a.price - b.price);
  if(state.sort === "desc") list = [...list].sort((a,b) => b.price - a.price);
  $("grid").innerHTML = list.length ? list.map(cardHTML).join("") : `<div class="empty">${t("لا توجد منتجات مطابقة 🔍")}</div>`;
}
function renderDash(){
  const d = $("dash"); d.hidden = !A; if(!A) return;
  let stockCost = 0, potential = 0, low = 0, out = 0, exp = 0;
  A.db.products.forEach(p => {
    const c = numOrNull(p.cost), s = numOrNull(p.stock), price = Number(p.price) || 0;
    if(c !== null && s !== null && s > 0){ stockCost += c * s; potential += (price - c) * s; }
    if(s !== null){ if(s === 0) out++; else if(s <= 3) low++; }
    const dl = daysLeft(p.expiry); if(dl !== null && dl <= 60) exp++;
  });
  const pubN = A.db.products.filter(p => p.published).length;
  d.innerHTML = `
    <div class="stat"><small>${t("المنتجات")}</small><b>${A.db.products.length}</b> <small>${t("({0} منشور)", pubN)}</small></div>
    <div class="stat"><small>${t("قيمة المخزون بالتكلفة")}</small><b>${money(stockCost)}</b></div>
    <div class="stat"><small>${t("الربح المتوقع من المخزون")}</small><b>${money(potential)}</b></div>
    <div class="stat"><small>${t("تنبيهات")}</small><b>${low}</b> <small>${t("قليلة • ")}</small><b>${out}</b> <small>${t("نافدة • ")}</small><b>${exp}</b> <small>${t("قريبة الانتهاء")}</small></div>`;
}
function renderAdminBar(){
  const bar = $("adminBar"); bar.hidden = !A; if(!A) return;
  const live = JSON.stringify(pubData(D.store, D.products));
  const mine = JSON.stringify(pubData(A.db.store, A.db.products.filter(p => p.published)));
  const pend = live !== mine;
  const SYN = {ok:"☁️ الخزنة المشفّرة متزامنة مع GitHub", wait:"⏳ بانتظار المزامنة…", busy:"⏳ جارٍ المزامنة…", conflict:"⚠️ تعارض: اضغط 🔄 لاختيار أي النسختين تعتمد"};
  const sy = !A.cfg ? t("☁️ غير مرتبط بـ GitHub (بياناتك على هذا الجهاز فقط)")
    : !A.cfg.token ? t("☁️ مرتبط للقراءة فقط: أضف التوكن من 🔗 لتفعيل المزامنة والنشر")
    : A.sync === "err" ? t("⚠️ فشلت المزامنة: ") + t(A.syncMsg || "")
    : t(SYN[A.sync || "ok"]);
  bar.innerHTML = `<div class="abar-in">
    <div><b>${t("🔐 لوحتي الخاصة")}</b> ${pend ? `<span class="pending">${t("• ⚠️ تغييرات لم تُنشر للعامة بعد")}</span>` : t("• ✅ المتجر العام محدّث")}<br><span class="syncs">${esc(sy)}</span></div>
    <div class="actions">
      <button data-a="add">${t("➕ منتج")}</button>
      <button data-a="settings">${t("⚙️ المتجر")}</button>
      <button data-a="gh">🔗 GitHub</button>
      ${hasGh(A) ? `<button data-a="sync" title="${t("مزامنة الآن")}">🔄</button>` : ""}
      <button data-a="trall">${t("🌐 ترجمة الكل")}</button>
      <button data-a="backup">${t("💾 نسخة احتياطية")}</button>
      <button data-a="pass">🔑</button>
      <button class="primary" data-a="publish">${t("🚀 نشر للعامة")}</button>
      <button data-a="logout">${t("🔒 قفل")}</button>
    </div></div>`;
}
function renderAll(){ renderStatic(); renderCats(); renderGrid(); renderDash(); renderAdminBar(); }

$("cats").onclick = e => { const c = e.target.dataset.c; if(c){ state.cat = c; renderCats(); renderGrid(); } };
$("q").oninput = e => { state.q = e.target.value; renderGrid(); };
$("sort").onchange = e => { state.sort = e.target.value; renderGrid(); };
$("statusSel").onchange = e => { state.status = e.target.value; renderCats(); renderGrid(); };

$("grid").onclick = async e => {
  const b = e.target.closest("[data-act]"); if(!b) return;
  const id = Number(b.dataset.id), p = PL().find(x => x.id === id); if(!p) return;
  const act = b.dataset.act;
  if(act === "order"){
    const msg = t("مرحبًا، أريد طلب:\n• {0}\nالسعر: {1}\n\nالرجاء تأكيد التوفر وتكلفة التوصيل.", loc(p, "name") + (p.brand ? " (" + p.brand + ")" : ""), money(p.price));
    window.open(`https://wa.me/${S().whatsapp}?text=${encodeURIComponent(msg)}`, "_blank");
  }
  if(!A) return;
  if(act === "edit") openProduct(p);
  if(act === "pub"){ p.published = !p.published; await persist(); renderAll(); toast(p.published ? "سيظهر للعامة بعد الضغط على «نشر للعامة»" : "سيُخفى عن العامة بعد الضغط على «نشر للعامة»"); }
  if(act === "del" && confirm(t("حذف هذا المنتج نهائيًا مع بياناته الخاصة؟"))){
    A.db.products = A.db.products.filter(x => x.id !== id); await persist(); renderAll();
  }
};

/* ===== الدخول ===== */
function loginTexts(){
  $("cNote").textContent = t(CNOTE);
  $("loginHint").textContent = t({create:H_CREATE, login: siteVault ? H_LOGIN_SITE : H_LOGIN, import:H_IMPORT, connect:H_CONNECT}[mode]);
  $("loginBtn").textContent = t({create:"إنشاء العضوية", login:"دخول", import:"استعادة", connect:"استعادة من GitHub"}[mode]);
}
async function openLogin(m){
  if(A) return;
  if(!window.crypto || !crypto.subtle) return toast("افتح الموقع عبر رابط https");
  if(!m) pending = null;
  let blob = null, idbErr = false;
  try{ blob = await kvGet(LS_KEY); }catch(_){ idbErr = true; }
  siteVault = null;
  if(!blob && !m){
    // لا توجد خزنة على هذا الجهاز/المتصفح: ابحث عن الخزنة المشفّرة المنشورة على الموقع نفسه
    const r = await fetchSiteVault();
    if(r.status === "found") siteVault = r.blob;
    else if(r.status === "net" || idbErr){ return toast("تعذّر التحقق من وجود عضويتك. تأكد من الاتصال بالإنترنت وأعد المحاولة"); }
  }
  mode = m || ((blob || siteVault) ? "login" : "create");
  closeAll();
  $("pw2L").hidden = $("pw2").hidden = $("cGen").hidden = $("cNote").hidden = mode !== "create";
  $("ghA").hidden = mode !== "connect";
  $("wipeLink").hidden = mode !== "login";
  $("impLink").hidden = $("ghLink").hidden = (mode === "import" || mode === "connect");
  loginTexts();
  openM("loginM"); setTimeout(() => $("pw").focus(), 50);
}
async function login(){
  const pw = $("pw").value; if(!pw) return;
  const btn = $("loginBtn"), m = mode;
  btn.disabled = true; btn.textContent = t("جارٍ المعالجة…");
  await new Promise(r => setTimeout(r, 30));
  try{
    if(m === "create"){
      const err = checkPw(pw, gens.c); if(err) throw {msg:err};
      if(pw !== $("pw2").value) throw {msg:"كلمتا المرور غير متطابقتين"};
      if(gens.c && pw === gens.c && !$("cChk").checked) throw {msg:"أكّد أنك حفظت كلمة المرور قبل المتابعة"};
      const salt = crypto.getRandomValues(new Uint8Array(16));
      const key = await deriveKey(pw, salt, ITER);
      const db = {
        store:{name:D.store.name, nameFr:D.store.nameFr || "", tagline:D.store.tagline || "", taglineFr:D.store.taglineFr || "", whatsapp:D.store.whatsapp},
        products: D.products.map(p => ({...p, published:true, cost:"", stock:"", expiry:"", supplier:"", note:""}))
      };
      A = {key, salt, db, cfg:null, legacyIter:false, _pass:pw, sync:"ok"};
      if(!(await persist())){ A = null; throw {msg:""}; }
      if(navigator.storage && navigator.storage.persist) navigator.storage.persist();
    } else if(m === "connect"){
      const c = readGh("a");
      if(!c.owner || !c.repo) throw {msg:"أدخل اسم الحساب واسم المستودع"};
      let text;
      if(c.token){
        await verifyRepo(c);
        const cur = await ghGet(c, VAULT_PATH);
        if(!cur) throw {msg:"لم أجد vault.enc.json في المستودع. أنشئ العضوية أولًا من الجهاز الأول وربط GitHub"};
        text = cur.text;
      } else {
        const r = await fetch(`https://raw.githubusercontent.com/${encodeURIComponent(c.owner)}/${encodeURIComponent(c.repo)}/${encodeURIComponent(c.branch)}/${VAULT_PATH}?t=${Date.now()}`, {cache:"no-store"});
        if(!r.ok) throw {msg:"لم أجد ملف الخزنة. تحقق من الاسم والمستودع والفرع"};
        text = await r.text();
      }
      const b = JSON.parse(text);
      A = await openBlob(b, pw); A._pass = pw; A.cfg = c; A.sync = "ok";
      A.remoteTs = Number(b.ts) || A.db.updatedAt || 0;
      await persist(true);
    } else {
      let blob = m === "import" ? pending : await kvGet(LS_KEY).catch(() => null);
      const fromSite = !blob && m === "login" && !!siteVault;
      if(fromSite) blob = siteVault;
      A = await openBlob(blob, pw); A._pass = pw; A.sync = "ok";
      A.remoteTs = fromSite ? (Number(blob.ts) || A.db.updatedAt || 0) : (A.db.updatedAt || 0);
      if(fromSite && !A.cfg){
        const h = location.hostname;   // مثال: 39beauty.github.io => الحساب 39beauty والمستودع 39beauty.github.io
        if(/\.github\.io$/i.test(h)) A.cfg = {owner:h.split(".")[0], repo:h, token:"", branch:"main"};
      }
      if(m === "import" || fromSite){ await persist(true); pending = null; siteVault = null; }
    }
    closeAll(); renderAll(); touch(); toast("مرحبًا بك ✅");
    if(m === "login" && hasGh(A)) pullRemote();
  }catch(err){
    A = null;
    if(err instanceof SyntaxError) toast("الملف غير صالح أو تالف");
    else if(err instanceof TypeError) toast("تعذّر الاتصال بالإنترنت");
    else if(err && err.msg !== "") toast(err.msg || "كلمة المرور غير صحيحة");
  }finally{ btn.disabled = false; loginTexts(); }
}
$("loginBtn").onclick = login;
$("pw").onkeydown = $("pw2").onkeydown = e => { if(e.key === "Enter") login(); };
$("ghLink").onclick = () => openLogin("connect");
$("impLink").onclick = () => $("impFile").click();
$("impFile").onchange = async e => {
  const f = e.target.files[0]; e.target.value = ""; if(!f) return;
  try{
    const b = JSON.parse(await f.text());
    if(!(b && b.salt && b.iv && b.ct)) throw 0;
    pending = b; openLogin("import");
  }catch(_){ toast("الملف غير صالح"); }
};
$("wipeLink").onclick = async () => {
  if(!confirm(t("سيُحذف كل ما في الخزنة المحلية (بما فيها التوكن) من هذا الجهاز. النسخة على GitHub تبقى. متأكد؟"))) return;
  await kvDel(LS_KEY); toast("تم المسح"); openLogin();
};

/* القفل التلقائي */
function lock(){
  const a = A;
  if(a && hasGh(a) && a.sync === "wait"){ clearTimeout(pushT); pushVault(false, a); }
  A = null; clearTimeout(lockTimer); closeAll(); state.status = "all"; $("statusSel").value = "all"; renderAll();
}
function touch(){ clearTimeout(lockTimer); if(A) lockTimer = setTimeout(() => { lock(); toast("🔒 قُفلت العضوية تلقائيًا"); }, LOCK_MS); }
["click","keydown","touchstart"].forEach(ev => document.addEventListener(ev, touch, {passive:true}));
window.addEventListener("beforeunload", e => { if(A && (A.sync === "wait" || A.sync === "busy")){ e.preventDefault(); e.returnValue = ""; } });

/* فتح العضوية: اضغط 5 مرات على سطر الحقوق في الأسفل، أو أضف #admin للرابط */
let taps = 0, tapT;
$("footName").onclick = () => { taps++; clearTimeout(tapT); tapT = setTimeout(() => taps = 0, 1500); if(taps >= 5){ taps = 0; openLogin(); } };
if(location.hash === "#admin") openLogin();
window.addEventListener("hashchange", () => { if(location.hash === "#admin") openLogin(); });

/* ===== أدوات اللوحة ===== */
function download(name, text, type){
  const a = document.createElement("a");
  a.href = URL.createObjectURL(new Blob([text], {type})); a.download = name; a.click();
  setTimeout(() => URL.revokeObjectURL(a.href), 4000);
}
function openGh(){
  const c = A.cfg || {};
  $("gOwner").value = c.owner || ""; $("gRepo").value = c.repo || ""; $("gTok").value = ""; $("gBr").value = c.branch || "main";
  $("gTok").placeholder = c.token ? t("•••• محفوظ — اتركه فارغًا للإبقاء عليه") : "github_pat_...";
  $("unlinkGh").hidden = !c.owner;
  openM("ghM");
}
$("adminBar").onclick = async e => {
  const a = e.target.closest("[data-a]")?.dataset.a; if(!a) return;
  if(a === "add") openProduct(null);
  if(a === "settings"){ const s = A.db.store; $("sName").value = s.name; $("sNameFr").value = s.nameFr || ""; $("sTag").value = s.tagline || ""; $("sTagFr").value = s.taglineFr || ""; $("sWa").value = s.whatsapp; openM("setM"); }
  if(a === "trall") translateAll();
  if(a === "pass") openM("pwM");
  if(a === "gh") openGh();
  if(a === "publish") publish();
  if(a === "sync"){
    if(A.sync === "conflict"){
      if(confirm(t("موافق = تحميل نسخة GitHub (وتُهمل تعديلات هذا الجهاز غير المرفوعة).\nإلغاء = الإبقاء على نسخة هذا الجهاز ورفعها فوق GitHub."))){
        try{ const cur = await ghGet(A.cfg, VAULT_PATH); await loadRemote(JSON.parse(cur.text)); toast("تم تحميل نسخة GitHub"); }
        catch(err){ toast((err && err.msg) || "تعذّر التحميل"); }
      } else pushVault(true);
    } else if(A.sync === "err") pushVault(false); else pullRemote();
  }
  if(a === "backup"){
    if(!(await persist(true))) return;
    const blob = await seal(A, {db:A.db});
    download("beauty-backup-" + new Date().toISOString().slice(0,10) + ".enc.json", JSON.stringify(blob), "application/json");
    toast("احتفظ بالملف في مكان آمن");
  }
  if(a === "logout"){ lock(); toast("تم القفل"); }
};
$("saveGh").onclick = async () => {
  const c = readGh("g"); if(!c.token && A.cfg && A.cfg.token) c.token = A.cfg.token;
  if(!c.owner || !c.repo || !c.token) return toast("أكمل الحقول كلها (الاسم والمستودع والتوكن)");
  const btn = $("saveGh"); btn.disabled = true; btn.textContent = t("جارٍ الاختبار…");
  try{
    await verifyRepo(c);
    A.cfg = c; A.sync = "ok"; await persist(true); closeAll(); toast("تم الربط ✅ جارٍ مزامنة الخزنة…");
    await pullRemote(); renderAll();
  }catch(err){ toast((err && err.msg) || "تعذّر الاتصال بـ GitHub"); }
  finally{ btn.disabled = false; btn.textContent = t("حفظ واختبار الاتصال"); }
};
$("unlinkGh").onclick = async () => {
  if(!confirm(t("سيُحذف التوكن من هذا الجهاز وتتوقف المزامنة والنشر. ما على GitHub يبقى كما هو. متابعة؟"))) return;
  A.cfg = null; A.sync = "ok"; await persist(true); closeAll(); renderAll();
};
$("exportMan").onclick = () => {
  const out = pubData(A.db.store, A.db.products.filter(p => p.published));
  download("data.js", dataJsText(out), "text/javascript");
  toast("ارفع data.js إلى المستودع يدويًا");
};
$("trSet").onclick = async () => {
  const b = $("trSet"); b.disabled = true; toast("جارٍ الترجمة…");
  const ok1 = await fillPair($("sName"), $("sNameFr")), ok2 = await fillPair($("sTag"), $("sTagFr"));
  b.disabled = false; toast(ok1 && ok2 ? "تمت الترجمة ✅" : "تعذّرت الترجمة التلقائية. تحقق من الاتصال أو اكتب الترجمة يدويًا");
};
$("saveSet").onclick = async () => {
  const s = A.db.store, b = $("saveSet"); b.disabled = true;
  await fillPair($("sName"), $("sNameFr")); await fillPair($("sTag"), $("sTagFr"));
  s.name = $("sName").value.trim() || $("sNameFr").value.trim() || t("متجري"); s.nameFr = $("sNameFr").value.trim();
  s.tagline = $("sTag").value.trim(); s.taglineFr = $("sTagFr").value.trim(); s.whatsapp = $("sWa").value.replace(/\D/g, "");
  await persist(); b.disabled = false; closeAll(); renderAll();
};
$("savePw").onclick = async () => {
  const a = $("np1").value, b = $("np2").value;
  const err = checkPw(a, gens.n); if(err) return toast(err);
  if(a !== b) return toast("كلمتا المرور غير متطابقتين");
  if(gens.n && a === gens.n && !$("nChk").checked) return toast("أكّد أنك حفظت كلمة المرور");
  const btn = $("savePw"); btn.disabled = true;
  A.salt = crypto.getRandomValues(new Uint8Array(16)); A.key = await deriveKey(a, A.salt, ITER); A._pass = a;
  await persist(); btn.disabled = false; closeAll(); toast("تم تغيير كلمة المرور");
};

function openProduct(p){
  $("prodTitle").textContent = t(p ? "تعديل منتج" : "منتج جديد");
  $("eId").value = p ? p.id : "";
  $("eName").value = p?.name || ""; $("eNameFr").value = p?.nameFr || ""; $("eBrand").value = p?.brand || "";
  $("eCat").value = p?.cat || ""; $("eCatFr").value = p?.catFr || "";
  $("eDescFr").value = p?.descFr || "";
  $("ePrice").value = p ? p.price : ""; $("eOld").value = p?.old || "";
  $("eDesc").value = p?.desc || ""; $("eImg").value = p?.img || ""; $("eFile").value = "";
  $("ePub").checked = p ? !!p.published : true; $("eSold").checked = !!p?.soldout;
  $("eCost").value = p?.cost ?? ""; $("eStock").value = p?.stock ?? "";
  $("eExp").value = p?.expiry || ""; $("eSup").value = p?.supplier || ""; $("eNote").value = p?.note || "";
  openM("prodM");
}
$("eFile").onchange = e => {
  const f = e.target.files[0]; if(!f) return;
  const r = new FileReader();
  r.onload = () => { const im = new Image(); im.onload = () => {
    const s = Math.min(1, 600 / Math.max(im.width, im.height));
    const c = document.createElement("canvas"); c.width = Math.round(im.width * s); c.height = Math.round(im.height * s);
    c.getContext("2d").drawImage(im, 0, 0, c.width, c.height);
    $("eImg").value = c.toDataURL("image/jpeg", 0.72); toast("تم تجهيز الصورة");
  }; im.src = r.result; };
  r.readAsDataURL(f);
};
async function fillProduct(){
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
  const name = $("eName").value.trim() || $("eNameFr").value.trim();
  const n = v => v === "" ? "" : Number(v);
  const eid = $("eId").value, id = eid ? Number(eid) : Date.now();
  const p = {
    id, name, nameFr:$("eNameFr").value.trim(), brand:$("eBrand").value.trim(),
    cat:$("eCat").value.trim() || $("eCatFr").value.trim() || "عام", catFr:$("eCatFr").value.trim(),
    price:Number(ps), old:n($("eOld").value), desc:$("eDesc").value.trim() || $("eDescFr").value.trim(), descFr:$("eDescFr").value.trim(), img:$("eImg").value.trim(),
    published:$("ePub").checked, soldout:$("eSold").checked,
    cost:n($("eCost").value), stock:n($("eStock").value), expiry:$("eExp").value,
    supplier:$("eSup").value.trim(), note:$("eNote").value.trim()
  };
  const i = A.db.products.findIndex(x => x.id === id);
  if(i >= 0) A.db.products[i] = p; else A.db.products.unshift(p);
  await persist(); closeAll(); renderAll();
};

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
