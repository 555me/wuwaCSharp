namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFanInteractByFKeyT
{
	public EFanInteractType Type { get; set; }

	public string TidInteractOptionText { get; set; }

	public IFanInteractByFKeyT()
	{
		Type = EFanInteractType.Hit;
		TidInteractOptionText = null;
	}
}
