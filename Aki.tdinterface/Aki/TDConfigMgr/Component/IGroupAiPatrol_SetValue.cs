namespace Aki.TDConfigMgr.Component;

public class IGroupAiPatrol_SetValue
{
	public EGroupAiMode Type;

	public int Leader;

	public int SplineEntityId;

	public int? PlayerPlaceholderEntityId;

	public EGroupAiFormationBasis? FormationBasis;

	public bool? IsPreciseFormation;

	public IGroupAiEcologyGameplayAbp? EcologyGameplayAbp;
}
