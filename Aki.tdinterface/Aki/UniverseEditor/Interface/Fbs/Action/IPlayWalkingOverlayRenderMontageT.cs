namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayWalkingOverlayRenderMontageT
{
	public int EntityId { get; set; }

	public IMontageIdT OverlapMontageId { get; set; }

	public float LoopDuration { get; set; }

	public int RepeatTimes { get; set; }

	public byte NullMask { get; set; }

	public IPlayWalkingOverlayRenderMontageT()
	{
		EntityId = 0;
		OverlapMontageId = null;
		LoopDuration = 0f;
		RepeatTimes = 0;
		NullMask = 0;
	}
}
