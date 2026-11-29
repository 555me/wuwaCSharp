namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractStyleEntityPartT
{
	public EInteractStyleType Type { get; set; }

	public TInteractEntityPartBindUnion Bind { get; set; }

	public float ShowAngle { get; set; }

	public float TriggerAngle { get; set; }

	public IInteractStyleEntityPartT()
	{
		Type = EInteractStyleType.Panorama;
		Bind = null;
		ShowAngle = 0f;
		TriggerAngle = 0f;
	}
}
