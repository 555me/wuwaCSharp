using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Card;

public class PhantomArenaCardShowComponent : UiPanelBase
{
	protected UiSequencePlayer Sequence;

	protected bool SkipDisActive;

	protected override void OnStart()
	{
		Sequence = new UiSequencePlayer(RootItem);
		Sequence.BindOnEndSequenceEvent(SequenceEnd);
	}

	protected override void OnDestroy()
	{
		Sequence.Clear();
	}

	private void SequenceEnd(string sequenceName)
	{
		if (sequenceName == "Start" && !SkipDisActive)
		{
			PlayClose();
		}
		else if (sequenceName == "Close")
		{
			SetActive(visibility: false);
		}
	}

	public void PlayStart()
	{
		SkipDisActive = false;
		SetActive(visibility: true);
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequencePurely("Start");
	}

	public void PlayClose()
	{
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequencePurely("Close");
	}

	public void PlayLoop()
	{
		SkipDisActive = true;
		SetActive(visibility: true);
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequencePurely("Start");
		Sequence.PlaySequencePurely("Loop");
	}
}
