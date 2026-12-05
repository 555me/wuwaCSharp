namespace CSharpScript.Game.Module.VisualNovel;

public readonly struct VisualNovelCharacterAnimation
{
	public int AvgTalkerId { get; }

	public string Body { get; }

	public string Mouth { get; }

	public string MouthOpenSmall { get; }

	public string MouthOpenLarge { get; }

	public string Eye { get; }

	public string Blink { get; }

	public VisualNovelCharacterAnimation(int avgTalkerId, string body, string mouth, string mouthOpenSmall, string mouthOpenLarge, string eye, string blink)
	{
		AvgTalkerId = avgTalkerId;
		Body = body;
		Mouth = mouth;
		MouthOpenSmall = mouthOpenSmall;
		MouthOpenLarge = mouthOpenLarge;
		Eye = eye;
		Blink = blink;
	}
}
