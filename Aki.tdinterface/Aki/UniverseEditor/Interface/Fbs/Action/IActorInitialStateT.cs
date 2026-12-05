namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorInitialStateT
{
	public IActorInitialMontageT InitialMontage { get; set; }

	public IActorLookAtData_UnionUnion InitialLookAt { get; set; }

	public IActorInitialEffectT InitialEffects { get; set; }

	public int InitialFaceExpressionId { get; set; }

	public byte NullMask { get; set; }

	public IActorInitialStateT()
	{
		InitialMontage = null;
		InitialLookAt = null;
		InitialEffects = null;
		InitialFaceExpressionId = 0;
		NullMask = 0;
	}
}
