namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowTalkFrameEventPositionT
{
	public int TalkItemId { get; set; }

	public int Offset { get; set; }

	public IShowTalkFrameEventPositionT()
	{
		TalkItemId = 0;
		Offset = 0;
	}
}
