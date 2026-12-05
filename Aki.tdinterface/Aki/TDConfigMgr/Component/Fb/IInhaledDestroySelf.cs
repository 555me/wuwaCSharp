using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInhaledDestroySelf : IInhaledPerResultType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInhaledDestroySelf Instance;

	public override EInhaledPerResultType Type => (EInhaledPerResultType)Instance.Type;

	public static IInhaledDestroySelf Create(Aki.UniverseEditor.Interface.Fbs.Component.IInhaledDestroySelf? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInhaledDestroySelf
		{
			Instance = instance.Value
		};
	}
}
