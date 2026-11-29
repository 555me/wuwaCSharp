using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorQuestItem : GridProxyAbstract<int>
{
	private int QuestId;

	public Action<int, int>? ToggleClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClicked));
		BtnBindInfo = list2;
	}

	private void OnToggleClicked(EToggleState state)
	{
		ToggleClickCallback?.Invoke(GridIndex, QuestId);
		RefreshRedDot();
	}

	public override void Refresh(int questId, bool isSelected, int gridIndex)
	{
		UpdateItem(questId);
	}

	public void RefreshWithoutData()
	{
		UpdateItem(QuestId);
	}

	public void RefreshRedPoint(bool show)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(show);
		}
	}

	public void UpdateItem(int inQuestId)
	{
		QuestId = inQuestId;
		UpdateTrackIconActive();
		Quest quest = QuestNewModel.Instance.GetQuest(QuestId);
		if (quest == null)
		{
			RefreshLockState();
			return;
		}
		SetLockIcon();
		SetTrackIcon(quest);
		UpdateQuestName(quest);
		UpdateDistance(QuestId);
		RefreshRedDot();
	}

	public void RefreshRedDot()
	{
		UUIItem item = GetItem(1);
		if (!SpringManorModel.Instance.IsSubQuest(QuestId))
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		bool? flag = SpringManorModel.Instance?.ActivityData.HasSubQuestRedDot(QuestId);
		if (item != null)
		{
			item.SetUIActive(flag == true);
		}
	}

	private void RefreshLockState()
	{
		IQuest questConfig = QuestNewModel.Instance.GetQuestConfig(QuestId);
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.ShowTextNew(questConfig.TidName);
		}
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
	}

	private void SetLockIcon()
	{
		string questLockIconPath = QuestNewModel.Instance.GetQuestLockIconPath(QuestId);
		UUISprite sprite = GetSprite(2);
		if (StringUtils.IsEmpty(questLockIconPath))
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		if (SpringManorModel.Instance.IsCurrentTrackQuest(QuestId))
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		SetSpriteByPath(questLockIconPath, sprite, setSize: true);
		((UUIItem)sprite).SetUIActive(true);
	}

	private void SetTrackIcon(Quest quest)
	{
		SetSpriteByPath(QuestNewConfig.Instance.GetQuestTypeMark(quest.QuestMarkId), GetSprite(4), setSize: false);
	}

	public void UpdateTrackIconActive()
	{
		((UUIItem)GetSprite(4)).SetUIActive(SpringManorModel.Instance.IsCurrentTrackQuest(QuestId));
	}

	private void UpdateQuestName(Quest quest)
	{
		GetText(5).SetText(quest.Name, true);
	}

	private void UpdateDistance(int questId)
	{
		SpringManorModel instance = SpringManorModel.Instance;
		bool flag = instance.IsSubQuest(questId);
		bool flag2 = instance.IsCurrentTrackQuest(questId);
		UUIText text = GetText(6);
		if (flag && !flag2)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		string questTrackDistanceText = instance.GetQuestTrackDistanceText(questId);
		((UUIItem)text).SetUIActive(questTrackDistanceText != null);
		if (questTrackDistanceText != null)
		{
			text.SetText(questTrackDistanceText, true);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleSelect(select: false, fireEvent: false);
	}

	public void SetToggleSelect(bool select, bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(select ? 1 : 0), fireEvent, false, false);
		}
	}
}
