namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IQuestBranchPageIdT
{
	public ESystemVarName Type { get; set; }

	public int QuestBranchPageId { get; set; }

	public IQuestBranchPageIdT()
	{
		Type = ESystemVarName.CommonHotFixVar;
		QuestBranchPageId = 0;
	}
}
