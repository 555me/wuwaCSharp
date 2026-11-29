using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHookLockScreenDetectTypeFullScreen : IHookLockScreenDetectTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHookLockScreenDetectTypeFullScreen Instance;

	public override EHookLockScreenDetectType Type => (EHookLockScreenDetectType)Instance.Type;

	public static IHookLockScreenDetectTypeFullScreen Create(Aki.UniverseEditor.Interface.Fbs.Component.IHookLockScreenDetectTypeFullScreen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHookLockScreenDetectTypeFullScreen
		{
			Instance = instance.Value
		};
	}
}
