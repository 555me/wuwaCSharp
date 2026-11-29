namespace CSharpScript.Game.Module.QuestNew.Model;

public class DefaultQuestTrackSlot : IQuestTrackSlot
{
	private Quest? CurTrackQuest;

	public Quest? GetTrack()
	{
		return CurTrackQuest;
	}

	public void SetTrack(Quest? quest)
	{
		CurTrackQuest = quest;
	}

	public bool Accept(Quest quest)
	{
		return true;
	}
}
