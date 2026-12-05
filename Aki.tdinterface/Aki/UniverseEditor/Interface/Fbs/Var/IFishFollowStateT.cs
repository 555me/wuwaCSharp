namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IFishFollowStateT
{
	public EFishState Type { get; set; }

	public TTargetTypeUnion Target { get; set; }

	public IVectorInfoT Offset { get; set; }

	public bool FollowOffsetInTargetSpace { get; set; }

	public float MaxSpeed { get; set; }

	public float StopDistance { get; set; }

	public float FollowDistanceGraceTime { get; set; }

	public float NiagaraFollowStrength { get; set; }

	public byte NullMask { get; set; }

	public IFishFollowStateT()
	{
		Type = EFishState.Idle;
		Target = null;
		Offset = null;
		FollowOffsetInTargetSpace = false;
		MaxSpeed = 0f;
		StopDistance = 0f;
		FollowDistanceGraceTime = 0f;
		NiagaraFollowStrength = 0f;
		NullMask = 0;
	}
}
