using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.Sequence;

public class PlotSubtitleConfig
{
	public ITalkItem? Subtitles;

	public float GuardTime;

	public float AudioDelay;

	public float AudioTransitionDuration;

	public float AutoPlayDelay;

	public void CopyFrom(PlotSubtitleConfig other)
	{
		Subtitles = other.Subtitles;
		GuardTime = other.GuardTime;
		AudioDelay = other.AudioDelay;
		AudioTransitionDuration = other.AudioTransitionDuration;
		AutoPlayDelay = other.AutoPlayDelay;
	}

	public void Clear()
	{
		Subtitles = null;
		GuardTime = 0f;
		AudioDelay = 0f;
		AudioTransitionDuration = 0f;
		AutoPlayDelay = 0f;
	}
}
