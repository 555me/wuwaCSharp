namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILookAtPerformOverlapMontageConfigT
{
	public float OverlapMontageLoopDuration { get; set; }

	public int OverlapMontageRepeatTimes { get; set; }

	public byte NullMask { get; set; }

	public ILookAtPerformOverlapMontageConfigT()
	{
		OverlapMontageLoopDuration = 0f;
		OverlapMontageRepeatTimes = 0;
		NullMask = 0;
	}
}
