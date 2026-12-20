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
		Quest quest = instance.GetQuest(QuestId);
		bool flag = valueOrDefault.QuestType == 103;
		bool flag2 = State != EChronicleQuestState.Finished && QuestId > 0;
		if (flag || (quest != null && quest.IsProgressing))
		{
			BehaviorNodeBase behaviorNodeBase = ((quest != null && quest.CanShowInUiPanel()) ? quest.GetCurrentActiveChildQuestNode() : null);
			string text = ((behaviorNodeBase != null) ? GeneralLogicTreeController.Instance.GetNodeTrackText(behaviorNodeBase.TreeIncId, behaviorNodeBase.NodeId) : string.Empty);
			EChildType name = ((!flag) ? EChildType.Title : EChildType.SideTitle);
			GetText((int)name).SetText(text, true);
			flag2 &= !string.IsNullOrEmpty(text);
		}
		else
		{
			object obj;
			if (QuestId <= 0)
			{
				obj = string.Empty;
			}
			else
			{
				obj = quest?.NameKey;
				if (obj == null)
				{
					IQuest? questConfig = instance.GetQuestConfig(QuestId);
					obj = ((questConfig != null) ? questConfig.TidName : null) ?? string.Empty;
				}
			}
			string textStringId = (string)obj;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		}
		GetItem(0).SetUIActive(flag2 && !flag);
		GetItem(3).SetUIActive(flag2 & flag);
	}
}
