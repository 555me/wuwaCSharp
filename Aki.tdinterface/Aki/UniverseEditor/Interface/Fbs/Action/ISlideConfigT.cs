namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISlideConfigT
{
	public ESportStateType Type { get; set; }

	public int SlideId { get; set; }

	public ISlideConfigT()
	{
		Type = ESportStateType.Slide;
		SlideId = 0;
	}
}
