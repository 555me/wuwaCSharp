using System.Text.RegularExpressions;

namespace CSharpScript.Launcher.Define;

[StaticVariableRuleIgnore]
public class SplashRegionBlockConfig
{
	private const int SECS_PER_DAY = 86400;

	private const int CACHE_TTL_DAYS = 30;

	public static readonly bool Enabled = false;

	public static readonly string[] BlockedRegions = new string[2] { "TW", "KR" };

	public static readonly int CacheTtlSecs = 2592000;

	public static readonly int RequestTimeoutSecs = 3;

	public static readonly bool FallbackBlockOnFailure = false;

	public static readonly bool TestMode = false;

	public static readonly string TestForcedRegion = "";

	public static readonly SplashRegionGeoIpProvider[] GeoIpProviders = new SplashRegionGeoIpProvider[3]
	{
		new SplashRegionGeoIpProvider("country.is", "https://api.country.is/", new Regex("\"country\"\\s*:\\s*\"(?<code>[A-Za-z]{2})\"")),
		new SplashRegionGeoIpProvider("ipinfo.io", "https://ipinfo.io/json", new Regex("\"country\"\\s*:\\s*\"(?<code>[A-Za-z]{2})\"")),
		new SplashRegionGeoIpProvider("ipapi.is", "https://api.ipapi.is/", new Regex("\"country_code\"\\s*:\\s*\"(?<code>[A-Za-z]{2})\""))
	};
}
