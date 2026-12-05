using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.View.Astrology;

public class AstrologyLineView : UiPanelBase
{
	private UiSequencePlayer? SequencePlayer;

	private bool IsActive;

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.BindOnEndSequenceEvent(SequenceEnd);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void SequenceEnd(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SetActive(visibility: false);
		}
	}

	public void SetLineActive(bool isActive)
	{
		if (isActive != IsActive)
		{
			IsActive = isActive;
			SequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
			if (isActive)
			{
				SetActive(visibility: true);
				SequencePlayer.PlaySequencePurely("Start");
			}
			else
			{
				SequencePlayer.PlaySequencePurely("Close");
			}
		}
	}
}
