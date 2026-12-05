namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFishingPointAdditionalInfoT
{
	public EInteractAdditionalInfoType Type { get; set; }

	public IFishingPointAdditionalInfoT()
	{
		Type = EInteractAdditionalInfoType.FishingPoint;
	}
}
