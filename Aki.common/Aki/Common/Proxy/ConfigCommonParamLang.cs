using System;

namespace Aki.Common.Proxy;

public class ConfigCommonParamLang
{
	public static Func<int, string?, string?>? GetLocalTextFunc;

	public static string? GetLocalText(int id, string? culture = null)
	{
		return GetLocalTextFunc?.Invoke(id, culture);
	}
}
