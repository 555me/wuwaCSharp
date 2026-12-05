using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInhaledPerResultType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInhaledPerResultType Instance;

	public virtual EInhaledPerResultType Type => (EInhaledPerResultType)Instance.Type;

	public static IInhaledPerResultType Create(Aki.UniverseEditor.Interface.Fbs.Component.IInhaledPerResultType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInhaledPerResultType
		{
			Instance = instance.Value
		};
	}
}
