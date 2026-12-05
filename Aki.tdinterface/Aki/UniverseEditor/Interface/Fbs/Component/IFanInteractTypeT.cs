namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFanInteractTypeT
{
	public EFanInteractType Type { get; set; }

	public IFanInteractTypeT()
	{
		Type = EFanInteractType.Hit;
	}
}
