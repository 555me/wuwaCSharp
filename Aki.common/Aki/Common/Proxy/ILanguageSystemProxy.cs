namespace Aki.Common.Proxy;

public interface ILanguageSystemProxy
{
	bool GmShowLanguageKey { get; set; }

	string GmReplaceTextContent { get; set; }

	string GetCultureOrDefault(string? culture);
}
