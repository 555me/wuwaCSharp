namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayRegisteredMontageT
{
	public int EntityId { get; set; }

	public int MontageId { get; set; }

	public bool IsOverlayMontage { get; set; }

	public bool IsAbpMontage { get; set; }

	public int FaceExpressionId { get; set; }

	public float LoopDuration { get; set; }

	public int RepeatTimes { get; set; }

	public bool KeepMontageWhenEnd { get; set; }

	public bool KeepMontageAfterFlow { get; set; }

	public byte NullMask { get; set; }

	public IPlayRegisteredMontageT()
	{
		EntityId = 0;
		MontageId = 0;
		IsOverlayMontage = false;
		IsAbpMontage = false;
		FaceExpressionId = 0;
		LoopDuration = 0f;
		RepeatTimes = 0;
		KeepMontageWhenEnd = false;
		KeepMontageAfterFlow = false;
		NullMask = 0;
	}
}
