namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IEnergyFishFollowStateT
{
	public EEnergyFishState Type { get; set; }

	public string ActorKey { get; set; }

	public IVectorInfoT Offset { get; set; }

	public float MaxSpeed { get; set; }

	public float NiagaraFollowStrength { get; set; }

	public byte NullMask { get; set; }

	public IEnergyFishFollowStateT()
	{
		Type = EEnergyFishState.Spline;
		ActorKey = null;
		Offset = null;
		MaxSpeed = 0f;
		NiagaraFollowStrength = 0f;
		NullMask = 0;
	}
}
