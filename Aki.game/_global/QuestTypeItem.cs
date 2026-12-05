using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestTypeItem : UiPanelBase
{
	private class EQuestListItemComponent
	{
		public const int TypeButton = 0;

		public const int PanelQuestList = 1;

		public const int ListItemName = 2;

		public const int TypeIcon = 3;

		public const int TitleNode = 4;

		public const int QuestItem = 5;

		public const int ChapterItem = 6;

		public const int TitleBg = 7;
	}

	private TQuestItemSelectHandle? ToggleSelectHandle;

	public int QuestType;

	private List<QuestItem>? QuestList;

	private List<QuestChapterItem>? ChapterList;

	private List<QuestItemData>? QuestItemList;

	private List<IQuestChapterData>? QuestChapterItemList;

	public void Init(UUIItem uiItem, int inQuestType, TQuestItemSelectHandle selectedHandle)
	{
		QuestType = inQuestType;
		ToggleSelectHandle = selectedHandle;
		uiItem.SetUIActive(true);
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(HandleTypeButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		GetItem(4).SetUIActive(true);
		Nullable questMainTypeConfig = QuestNewConfig.Instance.GetQuestMainTypeConfig(QuestType);
		object obj;
		QuestMainType val;
		if (!questMainTypeConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = questMainTypeConfig.GetValueOrDefault();
			obj = val.TypeColor;
		}
		if (!StringUtils.IsEmpty((string)obj))
		{
			UUISprite? sprite = GetSprite(7);
			object obj2;
			if (!questMainTypeConfig.HasValue)
			{
				obj2 = null;
			}
			else
			{
				val = questMainTypeConfig.GetValueOrDefault();
				obj2 = val.TypeColor;
			}
			if (obj2 == null)
			{
				obj2 = "";
			}
			((UUIItem)sprite).SetColor(FColor.FromHex((string)obj2));
		}
		GetText(2).SetText(QuestNewConfig.Instance.GetQuestMainTypeName(QuestType), true);
		val = questMainTypeConfig.Value;
		string questTypeTitleIcon = val.QuestTypeTitleIcon;
		if (questTypeTitleIcon == null || questTypeTitleIcon.Length != 0)
		{
			UUISprite sprite2 = GetSprite(3);
			SetSpriteByPath(questTypeTitleIcon, sprite2, setSize: false);
		}
		QuestList = new List<QuestItem>();
		ChapterList = new List<QuestChapterItem>();
		UpdateList();
	}

	public void OnTick(float delta)
	{
		if (ChapterList != null)
		{
			foreach (QuestChapterItem chapter in ChapterList)
			{
				chapter.OnTick(delta);
			}
		}
		if (QuestList == null)
		{
			return;
		}
		foreach (QuestItem quest in QuestList)
		{
			quest.OnTick(delta);
		}
	}

	public void UpdateList()
	{
		GetQuestItems();
		List<QuestItemData> questItemList = QuestItemList;
		List<IQuestChapterData> questChapterItemList = QuestChapterItemList;
		int num = 0;
		foreach (IQuestChapterData item in questChapterItemList)
		{
			QuestChapterItem questChapterItem = null;
			if (num < ChapterList.Count)
			{
				questChapterItem = ChapterList[num];
				questChapterItem.UpdateItem(item.ChapterId, item.QuestType, item.QuestList);
			}
			else
			{
				UUIItem uiItem = LguiUtil.Instance.CopyItem(GetItem(6), (USceneComponent?)(object)GetItem(1));
				questChapterItem = new QuestChapterItem();
				questChapterItem.Init(uiItem, item.ChapterId, item.QuestType, item.QuestList, ToggleSelectHandle);
				ChapterList.Add(questChapterItem);
			}
			num++;
		}
		for (int i = 0; i < ChapterList.Count; i++)
		{
			ChapterList[i].SetActive(i < questChapterItemList.Count);
		}
		num = 0;
		foreach (QuestItemData item2 in questItemList)
		{
			QuestItem questItem = null;
			if (num < QuestList.Count)
			{
				questItem = QuestList[num];
			}
			else
			{
				UUIItem val = LguiUtil.Instance.CopyItem(GetItem(5), (USceneComponent?)(object)GetItem(1));
				questItem = new QuestItem(ToggleSelectHandle);
				questItem.SetRootActor(((UActorComponent)val).GetOwner());
				QuestList.Add(questItem);
			}
			questItem.UpdateItem(item2.QuestId, item2.QuestType);
			num++;
		}
		for (int j = 0; j < QuestList.Count; j++)
		{
			QuestList[j].SetActiveItem(j < questItemList.Count);
		}
	}

	public void UpdateItem(int questId)
	{
		QuestItem questItem = QuestList.Find((QuestItem value) => value.QuestId == questId);
		if (questItem == null)
		{
			foreach (QuestChapterItem chapter in ChapterList)
			{
				QuestItem questItem2 = chapter.FindByQuestId(questId);
				if (questItem2 != null)
				{
					questItem = questItem2;
					break;
				}
			}
		}
		questItem?.UpdateItem(questItem.QuestId, questItem.QuestType);
	}

	public void UpdateAllItem()
	{
		foreach (QuestChapterItem chapter in ChapterList)
		{
			foreach (QuestItem item in chapter.QuestList ?? new List<QuestItem>())
			{
				item.UpdateItem(item.QuestId, item.QuestType);
			}
		}
	}

	public void OnSelect(int? inQuestId)
	{
		int num = ((inQuestId.HasValue && inQuestId.Value != 0) ? inQuestId.Value : (GetDefaultItem()?.QuestId ?? 0));
		foreach (QuestItem quest in QuestList)
		{
			quest.SetSelected(quest.QuestId == num);
			quest.SetNotAllowNoneSelect();
		}
		foreach (QuestChapterItem chapter in ChapterList)
		{
			bool selected = false;
			foreach (QuestItem quest2 in chapter.QuestList)
			{
				quest2.SetSelected(quest2.QuestId == num);
				quest2.SetNotAllowNoneSelect();
				if (quest2.QuestId == num)
				{
					selected = true;
				}
			}
			chapter.SetSelected(selected);
		}
	}

	public QuestItem? GetDefaultItem()
	{
		if (QuestList.Count == 0 && ChapterList.Count == 0)
		{
			return null;
		}
		if (ChapterList.Count != 0)
		{
			return ChapterList[0].QuestList[0];
		}
		return QuestList[0];
	}

	public bool IsQuestEmpty()
	{
		List<QuestItemData>? questItemList = QuestItemList;
		if (questItemList != null && questItemList.Count == 0)
		{
			List<QuestChapterItem>? chapterList = ChapterList;
			if (chapterList == null)
			{
				return false;
			}
			return chapterList.Count == 0;
		}
		return false;
	}

	public void UpdateListTrackState()
	{
		foreach (QuestItem quest3 in QuestList)
		{
			quest3.UpdateTrackIconActive();
			Quest quest = QuestNewModel.Instance.GetQuest(quest3.QuestId);
			if (quest != null)
			{
				quest3.UpdateFunctionIcon(quest);
			}
		}
		foreach (QuestChapterItem chapter in ChapterList)
		{
			foreach (QuestItem quest4 in chapter.QuestList)
			{
				quest4.UpdateTrackIconActive();
				Quest quest2 = QuestNewModel.Instance.GetQuest(quest4.QuestId);
				if (quest2 != null)
				{
					quest4.UpdateFunctionIcon(quest2);
				}
			}
		}
	}

	public QuestItem? GetQuestItem(int questId)
	{
		foreach (QuestChapterItem chapter in ChapterList)
		{
			QuestItem questItem = chapter.QuestList.Find((QuestItem value) => value.QuestId == questId);
			if (questItem != null)
			{
				return questItem;
			}
		}
		return QuestList.Find((QuestItem value) => value.QuestId == questId);
	}

	private void GetQuestItems()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected I4, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected I4, but got Unknown
		QuestItemList = new List<QuestItemData>();
		QuestChapterItemList = new List<IQuestChapterData>();
		foreach (QuestType item in QuestNewConfig.Instance.GetQuesTypesByMainType(QuestType))
		{
			QuestType current = item;
			List<Quest> questsByType = QuestNewModel.Instance.GetQuestsByType(current.Id);
			if (questsByType.Count == 0)
			{
				continue;
			}
			questsByType.Sort(QuestNewModel.Instance.SortQuestInView);
			foreach (Quest item2 in questsByType)
			{
				if (item2.CanShowInUiPanel())
				{
					int? chapterId = item2.ChapterId;
					if (chapterId.HasValue && chapterId.GetValueOrDefault() != 0)
					{
						PushChapterItemList(item2.ChapterId.Value, (int)item2.Type, item2.Id);
					}
					else
					{
						QuestItemList.Add(new QuestItemData(item2.Id, (int)item2.Type));
					}
				}
			}
		}
	}

	private void PushChapterItemList(int chapterId, int questType, int questId)
	{
		foreach (IQuestChapterData questChapterItem in QuestChapterItemList)
		{
			if (questChapterItem.ChapterId == chapterId)
			{
				questChapterItem.QuestList.Add(questId);
				return;
			}
		}
		QuestChapterItemList.Add(new QuestChapterData
		{
			ChapterId = chapterId,
			QuestType = questType,
			QuestList = new List<int> { questId }
		});
	}

	private void HandleTypeButton()
	{
		UUIItem? item = GetItem(1);
		item.SetUIActive(!item.bIsUIActive);
	}
}
