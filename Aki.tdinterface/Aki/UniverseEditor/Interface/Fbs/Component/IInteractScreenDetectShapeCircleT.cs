namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractScreenDetectShapeCircleT
{
	public EInteractScreenDetectShape Type { get; set; }

	public float RadiusRatio { get; set; }

	public IInteractScreenDetectShapeCircleT()
	{
		Type = EInteractScreenDetectShape.Circle;
		RadiusRatio = 0f;
	}
}
