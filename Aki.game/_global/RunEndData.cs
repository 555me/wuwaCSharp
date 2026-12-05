using Aki.Protocol;
using CSharpScript.Game.Ui;

public class RunEndData : UiViewData
{
	public int CurrentChallengeId;

	public int CurrentScore;

	public long CurrentTime;

	public bool IfNewRecord;

	public void Phrase(ParkourChallengeEndNotify message)
	{
		CurrentChallengeId = message.ChallengeId;
		CurrentScore = message.Score;
		CurrentTime = message.Duration;
	}

	public void SetIfNewRecord(bool state)
	{
		IfNewRecord = state;
	}
}
