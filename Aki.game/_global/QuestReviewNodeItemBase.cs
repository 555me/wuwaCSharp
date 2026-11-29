using CSharpScript.Game.Ui;

public class QuestReviewNodeItemBase : UiPanelBase
{
	protected LevelSequencePlayer SeqPlayer;

	public virtual void Refresh(IQuestReviewNodeParam param)
	{
	}

	public void SetSeqPlayer(LevelSequencePlayer seqPlayer)
	{
		SeqPlayer = seqPlayer;
	}

	public void PlaySeqByName(string seqName)
	{
		SeqPlayer?.PlayLevelSequenceByName(seqName);
	}
}
