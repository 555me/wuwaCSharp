namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroyVisionDisplayT
{
	public EDynamicEntityType Type { get; set; }

	public IDestroyVisionDisplayT()
	{
		Type = EDynamicEntityType.VisionDisplay;
	}
}
