namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHookLockScreenDetectTypeFullScreenT
{
	public EHookLockScreenDetectType Type { get; set; }

	public IHookLockScreenDetectTypeFullScreenT()
	{
		Type = EHookLockScreenDetectType.CentralEllipse;
	}
}
