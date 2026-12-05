using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestChapterItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTitle = 0;

		public const int TxtChapter = 1;

		public const int UiItemQuestPrefab = 2;

		public const int UiQuestParent = 3;

		public const int ToggleItem = 4;

		public const int TitleBg = 5;

		public const int SelectOutline = 6;

		public const int TextureLine = 7;
	}

	public List<QuestItem>? QuestList;

	private int ChapterId;

	private TQuestItemSelectHandle? ToggleSelectHandle;

	public void Init(UUIItem uiItem, int inChapterId, int inQuestType, List<int> inQuestList, TQuestItemSelectHandle? toggleSelectHandle)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		((UActorComponent)uiItem).SetActive(true, false);
		ToggleSelectHandle = toggleSelectHandle;
		QuestList = new List<QuestItem>();
		UpdateItem(inChapterId, inQuestType, inQuestList);
		UpdateToggle();
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void OnTick(float delta)
	{
		if (QuestList == null)
		{
			return;
		}
		foreach (QuestItem quest in QuestList)
		{
			quest.OnTick(delta);
		}
	}

	public void UpdateItem(int inChapterId, int inQuestType, List<int> inQuestList)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		ChapterId = inChapterId;
		Nullable questMainTypeConfig = QuestNewConfig.Instance.GetQuestMainTypeConfig(inQuestType);
		UUITexture? texture = GetTexture(7);
		QuestMainType val;
		if (texture != null)
		{
			object obj;
			if (!questMainTypeConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				val = questMainTypeConfig.GetValueOrDefault();
				obj = val.TypeColor;
			}
			if (obj == null)
			{
				obj = "";
			}
			((UUIItem)texture).SetColor(FColor.FromHex((string)obj));
		}
		object obj2;
		if (!questMainTypeConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			val = questMainTypeConfig.GetValueOrDefault();
			obj2 = val.QuestChapterBg;
		}
		if (!StringUtils.IsEmpty((string)obj2))
		{
			val = questMainTypeConfig.Value;
			SetSpriteByPath(val.QuestChapterBg, GetSprite(5), setSize: false);
		}
		int num = 0;
		foreach (int inQuest in inQuestList)
		{
			QuestItem questItem = null;
			if (num < QuestList.Count)
			{
				questItem = QuestList[num];
			}
			else
			{
				UUIItem val2 = LguiUtil.Instance.CopyItem(GetItem(2), (USceneComponent?)(object)GetItem(2).GetParentAsUIItem());
				questItem = new QuestItem(ToggleSelectHandle);
				questItem.SetRootActor(((UActorComponent)val2).GetOwner());
				QuestList.Add(questItem);
			}
			questItem.UpdateItem(inQuest, inQuestType);
			num++;
		}
		for (int i = 0; i < QuestList.Count; i++)
		{
			QuestList[i].SetActiveItem(i < inQuestList.Count);
		}
		RefreshChapterItem();
	}

	public QuestItem? FindByQuestId(int questId)
	{
		if (QuestList == null)
		{
			return null;
		}
		foreach (QuestItem quest in QuestList)
		{
			if (quest.QuestId == questId)
			{
				return quest;
			}
		}
		return null;
	}

	private void RefreshChapterItem()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		QuestChapter value = QuestNewConfig.Instance.GetChapterConfig(ChapterId).Value;
		string text = ConfigMultiTextLang.GetLocalTextNew(value.ChapterName, (string)null) ?? "";
		GetText(0).SetText(text, true);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.ChapterNum, (string)null);
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(value.SectionNum, (string)null);
		LguiUtil.Instance.SetLocalText(GetText(1), "QuestChapterText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { localTextNew, localTextNew2 }));
	}

	private void UpdateToggle()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		extendToggle.SetToggleState((EToggleState)1, false, false, false);
		extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			GetItem(3).SetUIActive(true);
		}
		else
		{
			GetItem(3).SetUIActive(false);
		}
	}

	public void SetSelected(bool isSelected)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (isSelected)
		{
			GetExtendToggle(4).SetToggleState((EToggleState)1, true, false, false);
		}
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isSelected);
		}
	}
}
