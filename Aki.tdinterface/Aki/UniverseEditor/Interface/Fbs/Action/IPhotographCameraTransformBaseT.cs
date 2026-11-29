namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhotographCameraTransformBaseT
{
	public EPhotographCameraTransform Type { get; set; }

	public IPhotographCameraTransformBaseT()
	{
		Type = EPhotographCameraTransform.Absolute;
	}
}
