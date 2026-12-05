namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFanInteractByHitT
{
	public EFanInteractType Type { get; set; }

	public IFanInteractByHitT()
	{
		Type = EFanInteractType.Hit;
	}
}
