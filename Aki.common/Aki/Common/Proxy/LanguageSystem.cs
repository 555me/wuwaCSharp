namespace Aki.Common.Proxy;

public class LanguageSystem
{
	private static ILanguageSystemProxy? _instance;

	public static ILanguageSystemProxy Instance => _instance;

	public static void SetInstance(ILanguageSystemProxy? instance)
	{
		_instance = instance;
	}
}
