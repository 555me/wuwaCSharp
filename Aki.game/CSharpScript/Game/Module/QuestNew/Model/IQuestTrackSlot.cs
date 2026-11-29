namespace CSharpScript.Game.Module.QuestNew.Model;

public interface IQuestTrackSlot
{
	Quest? GetTrack();

	void SetTrack(Quest? quest);

	bool Accept(Quest quest);
}
