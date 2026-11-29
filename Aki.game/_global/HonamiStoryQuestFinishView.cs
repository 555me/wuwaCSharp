using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryQuestFinishView : UiViewBase
{
	private enum EHonamiStoryQuestComponents
	{
		TextTitle,
		TextQuestName
	}

	private HonamiStorySubQuestData? QuestData;

	public HonamiStoryQuestFinishView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		QuestData = (HonamiStorySubQuestData)OpenParam;
		UiViewSequence?.AddSequenceFinishEvent("Start", (string _) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected Obj, but got Unknown
			TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float num) =>
			{
				CloseMe();
			}), (Stat)null, (string)null);
		});
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		HonamiStorySubQuestData questData = QuestData;
		if (questData == null)
		{
			return;
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(questData.GetNameKey(), (string)null);
		UUIText text = GetText(1);
		HonamiStoryAreaTask value = questData.Config.Value;
		string text2;
		if (value.TaskType != 1)
		{
			if (text != null)
			{
				text.SetRichText(false);
			}
			text2 = localTextNew;
		}
		else
		{
			if (text != null)
			{
				text.SetRichText(true);
			}
			text2 = StringUtils.Format("<color=#b3dffa>{0}</color>", new string[1] { localTextNew });
		}
		if (text != null)
		{
			text.SetText(text2, true);
		}
	}
}
