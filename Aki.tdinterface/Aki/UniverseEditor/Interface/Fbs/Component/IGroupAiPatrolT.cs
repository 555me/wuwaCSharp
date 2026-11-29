namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupAiPatrolT
{
	public EGroupAiMode Type { get; set; }

	public int Leader { get; set; }

	public int SplineEntityId { get; set; }

	public int PlayerPlaceholderEntityId { get; set; }

	public EGroupAiFormationBasis FormationBasis { get; set; }

	public bool IsPreciseFormation { get; set; }

	public IGroupAiEcologyGameplayAbpT EcologyGameplayAbp { get; set; }

	public byte NullMask { get; set; }

	public IGroupAiPatrolT()
	{
		Type = EGroupAiMode.Default;
		Leader = 0;
		SplineEntityId = 0;
		PlayerPlaceholderEntityId = 0;
		FormationBasis = EGroupAiFormationBasis.Spline;
		IsPreciseFormation = false;
		EcologyGameplayAbp = new IGroupAiEcologyGameplayAbpT();
		NullMask = 0;
	}
}
