using System.Collections.Generic;

namespace AndroidBooster;

// Friendly names so popular apps can be found by name, not only by package id.
internal static class KnownApps
{
	public static readonly Dictionary<string, string> Names = new Dictionary<string, string>();

	public static readonly Dictionary<string, bool> Heavy = new Dictionary<string, bool>();

	public static readonly Dictionary<string, bool> Messaging = new Dictionary<string, bool>();

	private static void Add(Dictionary<string, bool> group, string package, string name)
	{
		Names[package] = name;
		if (group != null)
		{
			group[package] = true;
		}
	}

	static KnownApps()
	{
		Add(Messaging, "com.whatsapp", "WhatsApp واتساب");
		Add(Messaging, "com.whatsapp.w4b", "WhatsApp Business واتساب للأعمال");
		Add(Messaging, "org.telegram.messenger", "Telegram تيليجرام");
		Add(Messaging, "org.thoughtcrime.securesms", "Signal سيغنال");
		Add(Messaging, "com.viber.voip", "Viber فايبر");
		Add(Messaging, "com.facebook.orca", "Messenger ماسنجر");
		Add(Messaging, "com.imo.android.imoim", "imo إيمو");
		Add(Messaging, "com.google.android.apps.messaging", "Messages الرسائل");
		Add(Messaging, "com.google.android.gm", "Gmail البريد");
		Add(Heavy, "com.facebook.katana", "Facebook فيسبوك");
		Add(Heavy, "com.facebook.lite", "Facebook Lite فيسبوك لايت");
		Add(Heavy, "com.zhiliaoapp.musically", "TikTok تيك توك");
		Add(Heavy, "com.ss.android.ugc.trill", "TikTok تيك توك");
		Add(Heavy, "com.zhiliaoapp.musically.go", "TikTok Lite تيك توك لايت");
		Add(Heavy, "com.instagram.android", "Instagram إنستغرام");
		Add(Heavy, "com.snapchat.android", "Snapchat سناب شات");
		Add(Heavy, "com.twitter.android", "X Twitter تويتر");
		Add(Heavy, "com.pinterest", "Pinterest بنترست");
		Add(Heavy, "com.google.android.youtube", "YouTube يوتيوب");
		Add(Heavy, "com.netflix.mediaclient", "Netflix نتفليكس");
		Add(Heavy, "com.kwai.video", "Kwai كواي");
		Add(Heavy, "video.like", "Likee لايكي");
		Add(Heavy, "com.lemon.lvoverseas", "CapCut كاب كات");
		Add(Heavy, "com.alibaba.aliexpresshd", "AliExpress علي إكسبريس");
		Add(Heavy, "com.einnovation.temu", "Temu تيمو");
		Add(Heavy, "com.zzkko", "SHEIN شي إن");
		Add(Heavy, "com.tencent.ig", "PUBG Mobile ببجي");
		Add(Heavy, "com.dts.freefireth", "Free Fire فري فاير");
		Add(null, "com.android.chrome", "Chrome كروم");
		Add(null, "com.google.android.apps.maps", "Maps خرائط");
		Add(null, "com.spotify.music", "Spotify سبوتيفاي");
		Add(null, "com.lenovo.anyshare.gps", "SHAREit شير إت");
	}
}
