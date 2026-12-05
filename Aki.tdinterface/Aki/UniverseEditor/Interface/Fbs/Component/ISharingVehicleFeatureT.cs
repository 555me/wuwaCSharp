namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISharingVehicleFeatureT
{
	public EVehicleFeatureFlag Type { get; set; }

	public EAffectionDegreeSourceType AffectionDegreeSourceType { get; set; }

	public byte NullMask { get; set; }

	public ISharingVehicleFeatureT()
	{
		Type = EVehicleFeatureFlag.None;
		AffectionDegreeSourceType = EAffectionDegreeSourceType.CyberpunkCollaboration;
		NullMask = 0;
	}
}
