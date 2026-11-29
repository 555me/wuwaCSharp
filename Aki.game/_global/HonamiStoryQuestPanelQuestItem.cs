using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class HonamiStoryQuestPanelQuestItem : GridProxyAbstract<HonamiStoryQuestDataBase>
{
	private enum EHonamiStoryQuestItemComponent
	{
		QuestNameText,
		UnFinishSprite,
		FinishSprite
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(HonamiStoryQuestDataBase data, bool isSelected, int gridIndex)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		EHonamiStoryQuestType taskType = data.TaskType;
		UUIText text = GetText(0);
		if (taskType == EHonamiStoryQuestType.Main)
		{
			if (text != null)
			{
				text.SetRichText(true);
			}
			BehaviorTreeStepTextInfo behaviorTreeStepTextInfo = data.GetTreeShowData()?.MainStepInfo;
			string text2 = "";
			if (behaviorTreeStepTextInfo != null)
			{
				text2 = PublicUtil.Instance.GetConfigTextByKey(behaviorTreeStepTextInfo.TidTitle);
			}
			if (text != null)
			{
				text.SetText(StringUtils.Format("<color=#b3dffa>{0}</color>", new string[1] { text2 }), true);
			}
		}
		else
		{
			Nullable config = (data as HonamiStorySubQuestData).Config;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(data.GetNameKey(), (string)null);
			HonamiStoryAreaTask value = config.Value;
			if (value.TaskType != 1)
			{
				if (text != null)
				{
					text.SetRichText(false);
				}
				if (text != null)
				{
					text.SetText(localTextNew, true);
				}
			}
			else
			{
				if (text != null)
				{
					text.SetRichText(true);
				}
				if (text != null)
				{
					text.SetText(StringUtils.Format("<color=#b3dffa>{0}</color>", new string[1] { localTextNew }), true);
				}
			}
		}
		((UUIItem)GetSprite(2)).SetUIActive(false);
		((UUIItem)GetSprite(1)).SetUIActive(true);
	}
}
