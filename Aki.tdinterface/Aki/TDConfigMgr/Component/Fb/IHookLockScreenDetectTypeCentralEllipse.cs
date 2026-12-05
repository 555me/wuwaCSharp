using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHookLockScreenDetectTypeCentralEllipse : IHookLockScreenDetectTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHookLockScreenDetectTypeCentralEllipse Instance;

	public override EHookLockScreenDetectType Type => (EHookLockScreenDetectType)Instance.Type;

	public static IHookLockScreenDetectTypeCentralEllipse Create(Aki.UniverseEditor.Interface.Fbs.Component.IHookLockScreenDetectTypeCentralEllipse? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHookLockScreenDetectTypeCentralEllipse
		{
			Instance = instance.Value
		};
	}
}
