namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowTalkFrameEventT
{
	public ISequenceFrameEventT FrameEvent { get; set; }

	public IShowTalkFrameEventPositionT Position { get; set; }

	public IShowTalkFrameEventT()
	{
		FrameEvent = null;
		Position = null;
	}
}
