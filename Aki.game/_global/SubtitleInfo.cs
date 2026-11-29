using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Sequence;

public class SubtitleInfo
{
	private readonly PlotSubtitleConfig CurSubConfig = new PlotSubtitleConfig();

	public bool HasOption;

	public bool ShowAllText;

	public bool ShowOption;

	public bool Skip;

	public double EnableSkipTime;

	public bool NeedDelay;

	public bool StartFinish;

	public ITalkItem? CurrentConfig => CurSubConfig.Subtitles;

	public float CurrentDelayTime => CurSubConfig.AudioDelay;

	public float CurrentAutoPlayDelayTime => CurSubConfig.AutoPlayDelay;

	public float CurrentAudioTransitionDuration => CurSubConfig.AudioTransitionDuration;

	public bool HasSubtitle()
	{
		return CurSubConfig.Subtitles != null;
	}

	public void SetCurrentSubtitle(PlotSubtitleConfig subtitleInfo)
	{
		CurSubConfig.CopyFrom(subtitleInfo);
		InitSubtitle();
	}

	private void InitSubtitle()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		if (HasSubtitle())
		{
			HasOption = (CurrentConfig.Options?.Count ?? 0) > 0 || (int)CurrentConfig.Type.GetValueOrDefault() == 3;
			ShowAllText = false;
			ShowOption = false;
			EnableSkipTime = TimeUtil.Instance.GetServerTimeStamp() + (double)CurSubConfig.GuardTime;
			NeedDelay = CurSubConfig.AutoPlayDelay > 0f;
			StartFinish = false;
		}
	}

	public void Clear()
	{
		CurSubConfig.Clear();
		HasOption = false;
		ShowAllText = false;
		ShowOption = false;
		Skip = false;
		EnableSkipTime = 0.0;
		NeedDelay = false;
		StartFinish = false;
	}
}
