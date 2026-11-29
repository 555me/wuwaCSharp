namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHookLockScreenDetectTypeBaseT
{
	public EHookLockScreenDetectType Type { get; set; }

	public IHookLockScreenDetectTypeBaseT()
	{
		Type = EHookLockScreenDetectType.CentralEllipse;
	}
}
