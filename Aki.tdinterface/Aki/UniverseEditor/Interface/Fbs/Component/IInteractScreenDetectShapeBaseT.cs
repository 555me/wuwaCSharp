namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractScreenDetectShapeBaseT
{
	public EInteractScreenDetectShape Type { get; set; }

	public IInteractScreenDetectShapeBaseT()
	{
		Type = EInteractScreenDetectShape.Circle;
	}
}
