using System;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestBigGridData : MultiTemplateGridDataBase<int, SolarSchoolQuestBigItem>
{
	public Action<int>? ClickCallback;

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override SolarSchoolQuestBigItem CreateProxy()
	{
		SolarSchoolQuestBigItem solarSchoolQuestBigItem = new SolarSchoolQuestBigItem();
		solarSchoolQuestBigItem.SetClickCallback(ClickCallback);
		return solarSchoolQuestBigItem;
	}
}
