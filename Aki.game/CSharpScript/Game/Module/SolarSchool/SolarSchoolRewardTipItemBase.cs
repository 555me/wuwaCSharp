namespace CSharpScript.Game.Module.SolarSchool;

public abstract class SolarSchoolRewardTipItemBase : ItemHintItemBase<SolarSchoolRewardTipData>
{
	private LevelSequencePlayer? SequencePlayer;

	private string StartSequenceName = "Start";

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnSequenceFinished);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	protected override void PlayStart()
	{
		StartSequenceName = GetStartSequenceName();
		SequencePlayer.PlayLevelSequenceByName(StartSequenceName);
	}

	protected virtual string GetStartSequenceName()
	{
		return "Start";
	}

	public override void PlayEnd()
	{
		SequencePlayer.PlayLevelSequenceByName("Close");
	}

	protected override void OnActiveStatusChange(bool active)
	{
		if (active)
		{
			SequencePlayer?.ResumeSequence();
		}
		else
		{
			SequencePlayer?.PauseSequence();
		}
	}

	protected static string FormatDelta(int delta)
	{
		if (delta <= 0)
		{
			return delta.ToString();
		}
		return $"+{delta}";
	}

	private void OnSequenceFinished(string sequenceName)
	{
		if (sequenceName == StartSequenceName)
		{
			FinishPlayStart();
		}
		else if (sequenceName == "Close")
		{
			FinishPlayEnd();
		}
	}
}
