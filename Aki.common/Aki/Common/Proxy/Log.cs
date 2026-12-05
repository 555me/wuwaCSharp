namespace Aki.Common.Proxy;

public class Log
{
	private static ILog? _instance;

	public static ILog Instance => _instance;

	public static void SetInstance(ILog? instance)
	{
		_instance = instance;
	}
}
