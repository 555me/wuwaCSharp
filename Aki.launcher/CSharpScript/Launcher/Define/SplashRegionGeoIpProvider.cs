using System.Text.RegularExpressions;

namespace CSharpScript.Launcher.Define;

public class SplashRegionGeoIpProvider
{
	public readonly string Name;

	public readonly string Url;

	public readonly Regex CountryRegex;

	public SplashRegionGeoIpProvider(string name, string url, Regex countryRegex)
	{
		Name = name;
		Url = url;
		CountryRegex = countryRegex;
	}
}
