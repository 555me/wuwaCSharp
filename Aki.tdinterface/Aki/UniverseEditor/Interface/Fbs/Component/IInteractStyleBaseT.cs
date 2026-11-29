namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractStyleBaseT
{
	public EInteractStyleType Type { get; set; }

	public IInteractStyleBaseT()
	{
		Type = EInteractStyleType.Panorama;
	}
}
