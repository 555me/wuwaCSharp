using System;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public static class SolarSchoolQuestNodeGridData
{
	public static IMultiTemplateGridData? Create(int questId, Action<int>? clickCallback)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable quest = SolarSchoolConfig.Instance.GetQuest(questId);
		if (!quest.HasValue)
		{
			return null;
		}
		SolarSchoolQuest value = quest.Value;
		if (value.ShowType == 1)
		{
			return new SolarSchoolQuestSmallGridData
			{
				Data = questId
			};
		}
		return new SolarSchoolQuestBigGridData
		{
			Data = questId,
			ClickCallback = clickCallback
		};
	}
}
