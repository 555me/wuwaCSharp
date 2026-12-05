namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorHookPerformanceConfigT
{
	public long HookEffectBuffId { get; set; }

	public byte NullMask { get; set; }

	public IMotorHookPerformanceConfigT()
	{
		HookEffectBuffId = 0L;
		NullMask = 0;
	}
}
