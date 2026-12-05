using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractStyleBase Instance;

	public virtual EInteractStyleType Type => (EInteractStyleType)Instance.Type;

	public static IInteractStyleBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractStyleBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractStyleBase
		{
			Instance = instance.Value
		};
	}
}
