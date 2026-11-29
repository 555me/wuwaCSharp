using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHookFetchMoveModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHookFetchMoveModeBase Instance;

	public virtual EHookFetchMoveMode Type => (EHookFetchMoveMode)Instance.Type;

	public static IHookFetchMoveModeBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IHookFetchMoveModeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHookFetchMoveModeBase
		{
			Instance = instance.Value
		};
	}
}
