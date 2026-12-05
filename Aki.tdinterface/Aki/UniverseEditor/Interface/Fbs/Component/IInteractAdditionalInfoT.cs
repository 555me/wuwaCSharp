namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractAdditionalInfoT
{
	public EInteractAdditionalInfoType Type { get; set; }

	public IInteractAdditionalInfoT()
	{
		Type = EInteractAdditionalInfoType.FishingPoint;
	}
}
