using Aki.Config;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleQuestSideGridData : MultiTemplateGridDataBase<WanderingTrailsBGroup, ChronicleQuestSideItem>
{
	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override ChronicleQuestSideItem CreateProxy()
	{
		return new ChronicleQuestSideItem();
	}
}
