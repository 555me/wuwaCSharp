namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHookPerformanceConfigT
{
	public long HookEffectBuffId { get; set; }

	public byte NullMask { get; set; }

	public IHookPerformanceConfigT()
	{
		HookEffectBuffId = 0L;
		NullMask = 0;
	}
}
