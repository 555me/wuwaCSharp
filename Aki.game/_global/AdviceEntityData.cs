using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class AdviceEntityData
{
	private long PlayerId;

	private string PlayerName = "";

	private AdviceData? AdviceData;

	public void Phrase(AdviceComponentPb data)
	{
		AdviceData = new AdviceData();
		PlayerId = data.PlayerId;
		PlayerName = data.PlayerName;
		AdviceData.Phrase(data.Advice);
	}

	public void PhraseVote(long up)
	{
		AdviceData.PhraseUpDownData(up);
		EventSystem.Instance.Emit(EEventName.OnAdviceEntityNotify);
	}

	public void PhraseContent(List<PbAdviceContent> data)
	{
		AdviceData.PhraseData(data);
		EventSystem.Instance.Emit(EEventName.OnAdviceEntityNotify);
	}

	public long GetPlayerId()
	{
		return PlayerId;
	}

	public string GetPlayerName()
	{
		return PlayerName;
	}

	public AdviceData? GetAdviceData()
	{
		return AdviceData;
	}
}
