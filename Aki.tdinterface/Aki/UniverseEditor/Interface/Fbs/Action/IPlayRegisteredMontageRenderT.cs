namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayRegisteredMontageRenderT
{
	public int EntityId { get; set; }

	public bool IsOverlayMontage { get; set; }

	public IMontageIdT MontageId { get; set; }

	public int FaceExpressionId { get; set; }

	public float LoopDuration { get; set; }

	public int RepeatTimes { get; set; }

	public bool KeepMontageWhenEnd { get; set; }

	public bool KeepMontageAfterFlow { get; set; }

	public byte NullMask { get; set; }

	public IPlayRegisteredMontageRenderT()
	{
		EntityId = 0;
		IsOverlayMontage = false;
		MontageId = null;
		FaceExpressionId = 0;
		LoopDuration = 0f;
		RepeatTimes = 0;
		KeepMontageWhenEnd = false;
		KeepMontageAfterFlow = false;
		NullMask = 0;
	}
}
