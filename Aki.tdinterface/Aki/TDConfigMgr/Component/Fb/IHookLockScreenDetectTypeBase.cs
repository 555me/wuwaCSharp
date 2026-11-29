using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHookLockScreenDetectTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHookLockScreenDetectTypeBase Instance;

	public virtual EHookLockScreenDetectType Type => (EHookLockScreenDetectType)Instance.Type;

	public static IHookLockScreenDetectTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IHookLockScreenDetectTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHookLockScreenDetectTypeBase
		{
			Instance = instance.Value
		};
	}
}
