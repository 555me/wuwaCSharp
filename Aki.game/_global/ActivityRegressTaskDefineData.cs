using System;
using System.Collections.Generic;

public class ActivityRegressTaskDefineData : IStaticVariableResetter
{
	public static Dictionary<EActivityRegressTaskSubViewType, ITaskSubViewTabData>? taskSubViewTabDataMap;

	static ActivityRegressTaskDefineData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		taskSubViewTabDataMap = new Dictionary<EActivityRegressTaskSubViewType, ITaskSubViewTabData>
		{
			{
				EActivityRegressTaskSubViewType.MainTask,
				new ITaskSubViewTabData
				{
					TitleKey = "RecallActivity_Task_Title",
					IconName = "SP_IconCircumfluence1",
					Type = EActivityRegressTaskSubViewType.MainTask,
					RedDotName = ERedDotName.ActivityRegressConstantTask
				}
			},
			{
				EActivityRegressTaskSubViewType.Cultivate,
				new ITaskSubViewTabData
				{
					TitleKey = "Recall_Cultivation_Task_Title",
					IconName = "SP_IconCircumfluence2",
					Type = EActivityRegressTaskSubViewType.Cultivate,
					RedDotName = ERedDotName.ActivityRegressCultivate
				}
			},
			{
				EActivityRegressTaskSubViewType.DoubleDrop,
				new ITaskSubViewTabData
				{
					TitleKey = "Recall_Double_Reward_Title",
					IconName = "SP_IconCircumfluence3",
					Type = EActivityRegressTaskSubViewType.DoubleDrop,
					RedDotName = ERedDotName.ActivityRegressDoubleDrop
				}
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		taskSubViewTabDataMap = null;
	}
}
