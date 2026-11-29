using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInitState
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInitState Instance;

	public virtual EInitStateType Type => (EInitStateType)Instance.Type;

	public static IInitState Create(Aki.UniverseEditor.Interface.Fbs.Component.IInitState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInitState
		{
			Instance = instance.Value
		};
	}
}
