using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public class CardCommonComponent : CardComponentBase
{
	protected UiSequencePlayer Sequence;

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
		if (sequenceName == "Close".ToString())
		{
			SetActive(visibility: false);
		}
	}

	public void SetComponentActive(bool isActive)
	{
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		if (isActive)
		{
			SetActive(visibility: true);
			Sequence.PlaySequencePurely("Start");
		}
		else
		{
			Sequence.PlaySequencePurely("Close");
		}
	}

	public void SetComponentDisActiveWithoutSequence()
	{
		SetActive(visibility: false);
	}

	public override void Refresh(object data)
	{
	}
}
