namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTalkMessageT
{
	public string Text { get; set; }

	public int TalkerId { get; set; }

	public float TextShowDelay { get; set; }

	public float TextShowDuration { get; set; }

	public byte NullMask { get; set; }

	public ICommonTalkMessageT()
	{
		Text = null;
		TalkerId = 0;
		TextShowDelay = 0f;
		TextShowDuration = 0f;
		NullMask = 0;
	}
}
