namespace Aki.Common.Proxy;

public class DeserializeConfig
{
	private static IDeserializeConfigProxy? _instance;

	public static IDeserializeConfigProxy Instance => _instance;

	public static void SetInstance(IDeserializeConfigProxy? instance)
	{
		_instance = instance;
	}
}
