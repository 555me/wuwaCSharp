namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayWalkingOverlayMontageT
{
	public int EntityId { get; set; }

	public int OverlapMontageId { get; set; }

	public float LoopDuration { get; set; }

	public int RepeatTimes { get; set; }

	public byte NullMask { get; set; }

	public IPlayWalkingOverlayMontageT()
	{
		EntityId = 0;
		OverlapMontageId = 0;
		LoopDuration = 0f;
		RepeatTimes = 0;
		NullMask = 0;
	}
}
