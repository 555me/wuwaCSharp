using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

internal sealed class ChronicleQuestPopDescription : UiPanelBase
{
	private enum EChildType
	{
		TitleRoot,
		Title,
		Description,
		SideTitleRoot,
		SideTitle
	}

	private Nullable Group;

	private EChronicleQuestState State;

	private int QuestId;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetText(2).OnSelfLanguageChange.Bind((Action)RefreshText);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetText(2).OnSelfLanguageChange).Unbind();
	}

	public void Refresh(WanderingTrailsBGroup group, EChronicleQuestState state, int questId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Group = group;
		State = state;
		QuestId = questId;
		RefreshText();
	}

	private void RefreshText()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Group;
		if (val.HasValue)
		{
			WanderingTrailsBGroup valueOrDefault = val.GetValueOrDefault();
			RefreshTitle();
			string branchGroupDescription = ChronicleModel.Instance.GetBranchGroupDescription(valueOrDefault, State);
			GetText(2).SetText(ChronicleConfig.Instance.ConvertDescriptionColors(branchGroupDescription), true);
		}
	}

	public void RefreshTitle()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Group;
		if (!val.HasValue)
		{
			return;
		}
		WanderingTrailsBGroup valueOrDefault = val.GetValueOrDefault();
		QuestNewModel instance = QuestNewModel.Instance;
		bool flag = State != EChronicleQuestState.Finished && QuestId > 0;
		bool flag2 = valueOrDefault.QuestType == 103;
		GetItem(0).SetUIActive(flag && !flag2);
		string text;
		if (flag2)
		{
			Quest quest = instance.GetQuest(QuestId);
			BehaviorNodeBase behaviorNodeBase = ((quest != null && quest.CanShowInUiPanel()) ? quest.GetCurrentActiveChildQuestNode() : null);
			long? num = quest?.TreeId;
			if (num.HasValue)
			{
				long valueOrDefault2 = num.GetValueOrDefault();
				if (behaviorNodeBase != null)
				{
					text = GeneralLogicTreeController.Instance.GetNodeTrackText(valueOrDefault2, behaviorNodeBase.NodeId);
					goto IL_00d0;
				}
			}
			text = string.Empty;
			goto IL_00d0;
		}
		GetItem(3).SetUIActive(false);
		object obj;
		if (QuestId <= 0)
		{
			obj = string.Empty;
		}
		else
		{
			obj = instance.GetQuest(QuestId)?.NameKey;
			if (obj == null)
			{
				IQuest? questConfig = instance.GetQuestConfig(QuestId);
				obj = ((questConfig != null) ? questConfig.TidName : null) ?? string.Empty;
			}
		}
		string textStringId = (string)obj;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		return;
		IL_00d0:
		string text2 = text;
		GetItem(3).SetUIActive(flag && !string.IsNullOrEmpty(text2));
		GetText(4).SetText(text2, true);
	}
}
