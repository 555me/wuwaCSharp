namespace CSharpScript.Game.LevelGamePlay.SequencePlayback;

public sealed class LevelSequenceSegment
{
	public readonly string Mark;

	public readonly double StartFrame;

	public readonly double EndFrame;

	public readonly string? EndMark;

	public LevelSequenceSegment(string mark, double startFrame, double endFrame, string? endMark)
	{
		Mark = mark;
		StartFrame = startFrame;
		EndFrame = endFrame;
		EndMark = endMark;
	}
}
