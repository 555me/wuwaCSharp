namespace Aki.Game.Module.Chronicle.View;

public class ChronicleQuestAreaGridData : MultiTemplateGridDataBase<ChronicleQuestAreaData, ChronicleQuestAreaTitle>
{
	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override ChronicleQuestAreaTitle CreateProxy()
	{
		return new ChronicleQuestAreaTitle();
	}
}
