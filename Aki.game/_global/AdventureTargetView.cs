using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class AdventureTargetView : UiTabViewBase
{
	private enum ENodeDefine
	{
		RewardBtn,
		ProgressText,
		TargetItem,
		PreBtn,
		NextBtn,
		RewardItem,
		ChapterText,
		RewardLayout,
		FrontBar,
		RedDotItem,
		ConfirmText,
		PanelExpItem,
		TaskScroll,
		NextChapterTip,
		AdventureTaskItem,
		StateText,
		EmptyText,
		LeftRedDotItem,
		RightRedDotItem,
		NextLevelProgressText,
		CurrentRewardText,
		ChapterTargetText
	}

	private const string REWARD_RECEIVED = "ChapterRewardGet";

	private const string NOT_FINISH_TIP = "NotFinishedTip";

	private const string GET_REWARD = "GetReward";

	private const float FRONT_ADD_FRAME = 0.01f;

	private GenericLayout<AdventureTargetRewardItem, TItem>? RewardLayout;

	private int NowShowingChapter;

	private UUIButtonComponent? RewardBtn;

	private GenericScrollViewNew<AdventureTargetItem, AdventureTaskRecord>? TargetItemLayout;

	private UUISprite? FrontBarSprite;

	private float TargetFront;

	private bool StopFront;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool Clicking;

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUILayoutBase));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnRewardBtnClick));
		num++;
		span2[num] = (3, new Action(OnPreBtnClick));
		num++;
		span2[num] = (4, new Action(OnNextBtnClick));
		BtnBindInfo = list2;
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.AdventureTaskStateChange, OnTaskStateChange);
		EventSystem.Instance.Add(EEventName.ChapterRewardReceived, (Delegate)new Action<int>(OnChapterRewardReceived));
		EventSystem.Instance.Add(EEventName.OnCloseRewardView, (Action)OnCloseRewardView);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.AdventureTaskStateChange, (Delegate)new Action<IReadOnlyList<int>>(OnTaskStateChange));
		EventSystem.Instance.Remove(EEventName.ChapterRewardReceived, (Delegate)new Action<int>(OnChapterRewardReceived));
		EventSystem.Instance.Remove(EEventName.OnCloseRewardView, (Action)OnCloseRewardView);
	}

	protected override void OnTickUiTabViewBase(float deltaTime)
	{
		if (!StopFront)
		{
			float fillAmount = FrontBarSprite.fillAmount;
			if (fillAmount < TargetFront)
			{
				float fillAmount2 = Math.Min(fillAmount + 0.01f, TargetFront);
				FrontBarSprite.SetFillAmount(fillAmount2);
			}
		}
	}

	protected override void OnStart()
	{
		((UUIItem)GetText(1)).SetUIActive(false);
		FrontBarSprite = GetSprite(8);
		GetItem(14).SetUIActive(true);
		RewardBtn = GetButton(0);
		GetItem(5).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		RewardLayout = new GenericLayout<AdventureTargetRewardItem, TItem>(GetLayoutBase(7), OnRewardLayoutUpdater);
		TargetItemLayout = new GenericScrollViewNew<AdventureTargetItem, AdventureTaskRecord>(GetScrollViewWithScrollbar(12), OnTaskLayoutUpdater);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	private AdventureTargetRewardItem OnRewardLayoutUpdater()
	{
		AdventureTargetRewardItem adventureTargetRewardItem = new AdventureTargetRewardItem();
		adventureTargetRewardItem.BindOnExtendToggleClicked(OnRewardItemClick);
		adventureTargetRewardItem.BindOnCanExecuteChange(CanRewardItemChangeToggle);
		return adventureTargetRewardItem;
	}

	private void OnRewardItemClick(MediumItemGridExtendCallback callbackParameter)
	{
		ItemController.Instance.OpenItemTipsByItemId(((TItem)callbackParameter.Data).ItemData.ItemId);
	}

	private bool CanRewardItemChangeToggle(object _, bool result, EToggleState state)
	{
		return false;
	}

	private AdventureTargetItem OnTaskLayoutUpdater()
	{
		AdventureTargetItem adventureTargetItem = new AdventureTargetItem();
		adventureTargetItem.SetClickGetButtonCb(OnTaskItemGetClick);
		return adventureTargetItem;
	}

	private void OnTaskItemGetClick(int adventureId)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		if (Clicking)
		{
			return;
		}
		Clicking = true;
		AdventureTaskRecord[] chapterTasks = AdventureGuideModel.Instance.GetChapterTasks(NowShowingChapter);
		List<int> list = new List<int>();
		if (chapterTasks != null)
		{
			AdventureTaskRecord[] array = chapterTasks;
			foreach (AdventureTaskRecord adventureTaskRecord in array)
			{
				if ((int)adventureTaskRecord.Status == 1)
				{
					list.Add(adventureTaskRecord.AdventureTaskBase.Id);
				}
			}
		}
		UniTaskExtensions.ContinueWith(AdventureGuideController.Instance.RequestMultiForAdventureReward(list.ToArray()), (Action)(() =>
		{
			Clicking = false;
		}));
	}

	protected override void OnBeforeDestroy()
	{
		RewardLayout = null;
		TargetItemLayout = null;
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	private void UpdateBtnStatus(int nowChapter)
	{
		UUIButtonComponent button = GetButton(3);
		UUIButtonComponent button2 = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(true);
		}
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(true);
		}
		if (nowChapter == 1 && button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
		if (nowChapter == AdventureGuideConfig.Instance.GetMaxChapter() && button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(false);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		FrontBarSprite.SetFillAmount(0f);
		int[] unLockChaptersList = AdventureGuideModel.Instance.GetUnLockChaptersList();
		int i = 1;
		int[] rewardChaptersList = AdventureGuideModel.Instance.GetRewardChaptersList();
		int num = 1;
		bool flag = false;
		int num2 = 1;
		bool flag2 = false;
		int num3 = 1;
		bool flag3 = false;
		for (; i <= unLockChaptersList.Length; i++)
		{
			Nullable chapterAdventureConfig = AdventureGuideConfig.Instance.GetChapterAdventureConfig(i);
			if (chapterAdventureConfig.HasValue)
			{
				int chapterReceivedCount = AdventureGuideModel.Instance.GetChapterReceivedCount(i);
				AdventureTaskChapter value = chapterAdventureConfig.Value;
				int rewardUnlockCount = value.RewardUnlockCount;
				if (Array.IndexOf(rewardChaptersList, i) < 0 && chapterReceivedCount >= rewardUnlockCount && num <= i)
				{
					num = i;
					flag = true;
				}
				if (AdventureGuideModel.Instance.HaveChapterTasksFinish(i) && num2 <= i)
				{
					num2 = i;
					flag2 = true;
				}
				if (AdventureGuideModel.Instance.HaveChapterTasksUnFinish(i) && num3 <= i)
				{
					num3 = i;
					flag3 = true;
				}
			}
		}
		int maxChapter = AdventureGuideConfig.Instance.GetMaxChapter();
		if (flag)
		{
			i = num;
		}
		else if (flag2)
		{
			i = num2;
		}
		else if (flag3)
		{
			i = num3;
		}
		SetAdventureTargetInfoByChapter(Math.Min(i, maxChapter));
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		EventSystem.Instance.Emit(EEventName.AdventureHelpBtn, 0);
	}

	public void SetAdventureTargetInfoByChapter(int chapter, bool rebuildList = true)
	{
		NowShowingChapter = chapter;
		SetChapterInfo(chapter);
		if (rebuildList)
		{
			AdventureTaskRecord[] taskList = AdventureGuideModel.Instance.SortChapterTasks(chapter);
			BuildTaskList(taskList);
		}
		UpdateBtnStatus(chapter);
		SetAdventureProgress(chapter);
	}

	public void SetChapterInfo(int chapter)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		Nullable chapterAdventureConfig = AdventureGuideConfig.Instance.GetChapterAdventureConfig(chapter);
		AdventureGuideConfig instance = AdventureGuideConfig.Instance;
		AdventureTaskChapter val = chapterAdventureConfig.Value;
		Dictionary<int, int> dropShowInfo = instance.GetDropShowInfo(val.DropIds);
		List<TItem> list = new List<TItem>();
		int[] rewardChaptersList = AdventureGuideModel.Instance.GetRewardChaptersList();
		int[] unLockChaptersList = AdventureGuideModel.Instance.GetUnLockChaptersList();
		UUIItem item = GetItem(11);
		UUIItem rootComponent = ((ULGUIBehaviour)GetScrollViewWithScrollbar(12)).GetRootComponent();
		UUIItem item2 = GetItem(13);
		UUIText text = GetText(10);
		foreach (KeyValuePair<int, int> item4 in dropShowInfo)
		{
			int key = item4.Key;
			InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(key, 0);
			TItem item3 = new TItem(itemData, dropShowInfo[key]);
			list.Add(item3);
		}
		RewardLayout.RefreshByData(list, RefreshRewardItemReceive);
		int chapterReceivedCount = AdventureGuideModel.Instance.GetChapterReceivedCount(chapter);
		val = chapterAdventureConfig.Value;
		int rewardUnlockCount = val.RewardUnlockCount;
		UUIButtonComponent? rewardBtn = RewardBtn;
		if (rewardBtn != null)
		{
			((ULGUIBehaviour)rewardBtn).RootUIComp.Get().SetUIActive(Array.IndexOf(unLockChaptersList, chapter) >= 0);
		}
		((UUISelectableComponent)RewardBtn).SetSelfInteractive(chapterReceivedCount >= rewardUnlockCount && Array.IndexOf(rewardChaptersList, chapter) < 0);
		if (Array.IndexOf(unLockChaptersList, chapter) >= 0)
		{
			if (Array.IndexOf(rewardChaptersList, chapter) >= 0)
			{
				LguiUtil.Instance.SetLocalText(text, "ChapterRewardGet");
			}
			else if (chapterReceivedCount >= rewardUnlockCount)
			{
				LguiUtil.Instance.SetLocalText(text, "GetReward");
			}
			else
			{
				LguiUtil.Instance.SetLocalText(text, "Doing");
			}
			item.SetUIActive(true);
			rootComponent.SetUIActive(true);
			item2.SetUIActive(false);
			return;
		}
		rootComponent.SetUIActive(false);
		item2.SetUIActive(true);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(16);
		object[] array = new object[2]
		{
			chapter - 1,
			null
		};
		int? num;
		if (!chapterAdventureConfig.HasValue)
		{
			num = null;
		}
		else
		{
			val = chapterAdventureConfig.GetValueOrDefault();
			num = val.LevelUnlockCount;
		}
		array[1] = num;
		instance2.SetLocalTextNew(text2, "Adventure_Taget_UnlockTips", new _003C_003Ez__ReadOnlyArray<object>(array));
	}

	private void BuildTaskList(AdventureTaskRecord[] taskList)
	{
		TargetItemLayout?.RefreshByData(taskList, null, playGridAnim: true);
	}

	private void SetAdventureProgress(int chapter)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Nullable chapterAdventureConfig = AdventureGuideConfig.Instance.GetChapterAdventureConfig(chapter);
		if (chapterAdventureConfig.HasValue)
		{
			bool flag = chapter >= AdventureGuideConfig.Instance.GetMaxChapter();
			int chapterReceivedCount = AdventureGuideModel.Instance.GetChapterReceivedCount(chapter);
			AdventureTaskChapter value = chapterAdventureConfig.Value;
			int rewardUnlockCount = value.RewardUnlockCount;
			if (flag)
			{
				GetText(6).SetText(chapterReceivedCount.ToString(), true);
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(21);
				value = chapterAdventureConfig.Value;
				instance.SetLocalTextNew(text, "Wandering_Log_Prograss", new _003C_003Ez__ReadOnlySingleElementList<object>(value.LevelUnlockCount));
				TargetFront = Math.Min(1f, (float)chapterReceivedCount / (float)rewardUnlockCount);
				LguiUtil.Instance.SetLocalTextNew(GetText(19), "Adventure_Taget_LastLevel");
			}
			else
			{
				value = AdventureGuideConfig.Instance.GetChapterAdventureConfig(chapter + 1).Value;
				int levelUnlockCount = value.LevelUnlockCount;
				GetText(6).SetText(chapterReceivedCount.ToString(), true);
				LguiUtil.Instance.SetLocalTextNew(GetText(21), "Wandering_Log_Prograss", new _003C_003Ez__ReadOnlySingleElementList<object>(levelUnlockCount));
				LguiUtil.Instance.SetLocalTextNew(GetText(19), (chapterReceivedCount < levelUnlockCount) ? "Adventure_Taget_NextLevelLock" : "Adventure_Taget_NextLevelUnlock", new _003C_003Ez__ReadOnlySingleElementList<object>(chapter + 1));
				TargetFront = Math.Min(1f, (float)chapterReceivedCount / (float)levelUnlockCount);
			}
			bool uIActive = Array.IndexOf(AdventureGuideModel.Instance.GetUnLockChaptersList(), chapter) >= 0;
			((UUIItem)GetText(19)).SetUIActive(uIActive);
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "Adventure_Taget_State_Number", new _003C_003Ez__ReadOnlySingleElementList<object>(chapter));
			LguiUtil.Instance.SetLocalTextNew(GetText(20), "Adventure_Taget_RewardUnlock", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				Math.Min(chapterReceivedCount, rewardUnlockCount),
				rewardUnlockCount
			}));
			GetItem(9).SetUIActive(chapterReceivedCount >= rewardUnlockCount && Array.IndexOf(AdventureGuideModel.Instance.GetRewardChaptersList(), chapter) < 0);
		}
	}

	private void RefreshRewardItemReceive()
	{
		if (!AdventureGuideConfig.Instance.GetChapterAdventureConfig(NowShowingChapter).HasValue)
		{
			return;
		}
		int[] rewardChaptersList = AdventureGuideModel.Instance.GetRewardChaptersList();
		foreach (AdventureTargetRewardItem item in RewardLayout?.GetLayoutItemList() ?? new List<AdventureTargetRewardItem>())
		{
			item.SetReceivedFlagVisible(Array.IndexOf(rewardChaptersList, NowShowingChapter) >= 0);
		}
	}

	private void OnPreBtnClick()
	{
		if (NowShowingChapter > 1)
		{
			UUISprite? frontBarSprite = FrontBarSprite;
			if (frontBarSprite != null)
			{
				frontBarSprite.SetFillAmount(0f);
			}
			int num = NowShowingChapter - 1;
			SetAdventureTargetInfoByChapter(num, Array.IndexOf(AdventureGuideModel.Instance.GetUnLockChaptersList(), num) >= 0);
		}
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
	}

	private void OnNextBtnClick()
	{
		if (NowShowingChapter < AdventureGuideConfig.Instance.GetMaxChapter())
		{
			UUISprite? frontBarSprite = FrontBarSprite;
			if (frontBarSprite != null)
			{
				frontBarSprite.SetFillAmount(0f);
			}
			int num = NowShowingChapter + 1;
			SetAdventureTargetInfoByChapter(num, Array.IndexOf(AdventureGuideModel.Instance.GetUnLockChaptersList(), num) >= 0);
		}
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
	}

	private void OnRewardBtnClick()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable chapterAdventureConfig = AdventureGuideConfig.Instance.GetChapterAdventureConfig(NowShowingChapter);
		if (chapterAdventureConfig.HasValue)
		{
			int chapterReceivedCount = AdventureGuideModel.Instance.GetChapterReceivedCount(NowShowingChapter);
			AdventureTaskChapter value = chapterAdventureConfig.Value;
			int rewardUnlockCount = value.RewardUnlockCount;
			if (chapterReceivedCount >= rewardUnlockCount)
			{
				AdventureGuideController.Instance.RequestForChapterReward(NowShowingChapter);
				((UUISelectableComponent)RewardBtn).SetSelfInteractive(false);
			}
			else
			{
				string textById = TextConfig.Instance.GetTextById("NotFinishedTip");
				ScrollingTipsController.Instance.ShowTipsByText(textById);
			}
		}
	}

	private void OnChapterRewardReceived(int id)
	{
		if (NowShowingChapter == id)
		{
			SetAdventureTargetInfoByChapter(id, rebuildList: false);
			GetItem(9).SetUIActive(false);
			OnNextBtnClick();
			RefreshRewardItemReceive();
		}
	}

	private void OnTaskStateChange(IReadOnlyList<int> ids)
	{
		bool flag = false;
		foreach (int id in ids)
		{
			if (AdventureGuideModel.Instance.IsTaskOfChapter(id, NowShowingChapter))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			AdventureTaskRecord[] chapterTasks = AdventureGuideModel.Instance.GetChapterTasks(NowShowingChapter);
			SetAdventureTargetInfoByChapter(NowShowingChapter, rebuildList: false);
			chapterTasks = AdventureGuideModel.Instance.SortChapterTasks(NowShowingChapter);
			TargetItemLayout?.RefreshByData(chapterTasks);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		int displayIndex = int.Parse(configParams[0]);
		UUIItem gridByDisplayIndex = RewardLayout.GetGridByDisplayIndex(displayIndex);
		if (gridByDisplayIndex != null)
		{
			return new UUIItem[2] { gridByDisplayIndex, gridByDisplayIndex };
		}
		Log.Instance.Error((ELogModule)50, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
		return null;
	}

	private void OnCloseRewardView()
	{
		StopFront = false;
	}
}
