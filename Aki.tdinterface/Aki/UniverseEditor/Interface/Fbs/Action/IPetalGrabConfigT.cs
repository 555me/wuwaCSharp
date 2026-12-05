namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPetalGrabConfigT
{
	public ESportStateType Type { get; set; }

	public int FirstGrabEntityId { get; set; }

	public IPetalGrabConfigT()
	{
		Type = ESportStateType.Slide;
		FirstGrabEntityId = 0;
	}
}
