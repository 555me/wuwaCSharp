using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Common.InputView;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MonsterDetectView : UiTabViewBase
{
	private enum ENodeDefine
	{
		FilterBtn,
		DetectBtn,
		DetectItem,
		RewardItem,
		NameText,
		DescText,
		LowDangerItem,
		DetectScroll,
		RewardLayout,
		DropItem,
		ConfirmText,
		LowLevelText,
		TxtUnlock,
		UnlockItem,
		MonsterItem,
		LeftTimeText,
		LeftTimeBtn,
		UiItemInputBoxItem,
		RightItem,
		EmptyItem
	}

	private const int MONSTER_HELP = 17;

	private const int LEFT_TIME_HELP = 72;

	private const int NIGHT_MARE_TYPE = 23;

	private const int NIGHT_MARE_TAG = 63;

	private LoopScrollView<MonsterDetectItem, MonsterDetectionRecord>? DetectLoopScroll;

	private List<MonsterDetectionRecord>? DetectItemList;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private int CurShowingDetectingTarget;

	private FilterSortEntrance<MonsterDetectionRecord>? FilterBtn;

	private UUIExtendToggle? CurrentSelectedToggle;

	private UUIText? DetectText;

	private int? PreSelectedMonster = -1;

	private int? PreSelectedDangerType;

	private UUIButtonComponent? DetectBtn;

	private bool DetectInteractive = true;

	private double LastClickTime;

	private CommonItemSmallItemGrid? MonsterHeadItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool IsNavigationJumpToGrid;

	private int JumpIndex;

	private CommonSearchComponent? SearchComponent;

	private List<MonsterDetectionRecord>? FilterResult;

	public int GetCurrentId()
	{
		return CurShowingDetectingTarget;
	}

	public UUIExtendToggle? GetCurrentToggle()
	{
		return CurrentSelectedToggle;
	}

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnDetectClickFunction));
		num++;
		span2[num] = (16, new Action(OnLeftTimeBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(7);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		DetectLoopScroll = new LoopScrollView<MonsterDetectItem, MonsterDetectionRecord>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () =>
		{
			MonsterDetectItem monsterDetectItem = new MonsterDetectItem();
			monsterDetectItem.BindCallback(RefreshByDetectingId);
			return monsterDetectItem;
		});
		DetectLoopScroll.SetAnimFinishDelegate(OnAnimFinishDelegate);
		MonsterHeadItem = new CommonItemSmallItemGrid();
		MonsterHeadItem.Initialize(((UActorComponent)GetItem(14)).GetOwner());
		DetectItemList = new List<MonsterDetectionRecord>();
		RewardLayout = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(8), OnRewardLayoutUpdater);
		FilterBtn = new FilterSortEntrance<MonsterDetectionRecord>(GetItem(0), OnFilterUpdate);
		DetectText = GetText(10);
		DetectText.OnSelfLanguageChange.Bind((Action)OnRefreshTimeLangChange);
		DetectBtn = GetButton(1);
		CurShowingDetectingTarget = AdventureGuideModel.Instance.GetCurDetectingMonsterConfId();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		int leftIntensifyCaptureGuarantee = CalabashModel.Instance.GetLeftIntensifyCaptureGuarantee();
		LguiUtil.Instance.SetLocalTextNew(GetText(15), "UpAbsorptionTimeWithTagText", new _003C_003Ez__ReadOnlySingleElementList<object>(leftIntensifyCaptureGuarantee));
		InitNavigationParam();
		SearchComponent = new CommonSearchComponent(GetItem(17), SearchResult, ResetSearch);
	}

	private void InitNavigationParam()
	{
		AdventureGuideViewOpenData adventureGuideViewOpenData = ExtraParams as AdventureGuideViewOpenData;
		int? num = ((adventureGuideViewOpenData?.OpenTabViewName == EUiTabViewName.MonsterDetectView) ? adventureGuideViewOpenData.OpenParam : ((int?)null));
		if (num.HasValue && num > 0)
		{
			IsNavigationJumpToGrid = true;
		}
	}

	private void NavigationJumpToGrid()
	{
		if (IsNavigationJumpToGrid)
		{
			IsNavigationJumpToGrid = false;
			MonsterDetectItem monsterDetectItem = DetectLoopScroll.UnsafeGetGridProxy(JumpIndex);
			if (monsterDetectItem != null)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(monsterDetectItem.GetToggleItem());
			}
		}
	}

	protected override void OnBeforeShow()
	{
		AdventureGuideViewOpenData adventureGuideViewOpenData = ExtraParams as AdventureGuideViewOpenData;
		int? num = ((adventureGuideViewOpenData?.OpenTabViewName == EUiTabViewName.MonsterDetectView) ? adventureGuideViewOpenData.OpenParam : ((int?)null));
		int? num2 = null;
		if (num.HasValue)
		{
			if (num > 0)
			{
				num2 = num;
			}
			else
			{
				PreSelectedDangerType = -num;
			}
		}
		PreSelectedMonster = num2;
		AdventureGuideModel.Instance.CurrentMonsterId = num2;
		List<MonsterDetectionRecord> dataList = new List<MonsterDetectionRecord>(AdventureGuideModel.Instance.GetAllDetectMonsters().Values);
		FilterBtn.UpdateData(EFilterSortGroupId.MonsterDetection, dataList);
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		EventSystem.Instance.Emit(EEventName.AdventureHelpBtn, 17);
	}

	private CommonItemSmallItemGrid OnRewardLayoutUpdater()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnRefreshTimeLangChange()
	{
		UpdateRefreshTime();
	}

	protected override void OnBeforeDestroy()
	{
		RewardLayout = null;
		if (DetectLoopScroll != null)
		{
			DetectLoopScroll.ClearGridProxies();
			DetectLoopScroll = null;
		}
		((FScriptDelegate)DetectText.OnSelfLanguageChange).Unbind();
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	private void BuildDetectList(List<MonsterDetectionRecord> list)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		DetectItemList.Clear();
		foreach (MonsterDetectionRecord item in list)
		{
			DetectItemList.Add(item);
			if (PreSelectedMonster != -1)
			{
				int? preSelectedMonster = PreSelectedMonster;
				MonsterDetection conf = item.Conf;
				if (preSelectedMonster == conf.Id)
				{
					PreSelectedMonster = -1;
				}
			}
		}
		if (!AdventureGuideModel.Instance.CurrentMonsterId.HasValue)
		{
			int firstMonsterIdByDangerType = GetFirstMonsterIdByDangerType();
			AdventureGuideModel.Instance.CurrentMonsterId = firstMonsterIdByDangerType;
		}
		Action callBack = () =>
		{
			JumpToTarget(AdventureGuideModel.Instance.CurrentMonsterId.Value);
		};
		DetectLoopScroll.RefreshByData(DetectItemList, keepContentPosition: false, callBack, playGridAnim: true);
	}

	public void RefreshByDetectingId(int id, UUIExtendToggle toggle)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectedToggle != null && CurrentSelectedToggle != toggle)
		{
			CurrentSelectedToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
		AdventureGuideModel.Instance.CurrentMonsterId = id;
		CurrentSelectedToggle = toggle;
		CurShowingDetectingTarget = id;
		MonsterDetectionRecord monsterDetectData = AdventureGuideModel.Instance.GetMonsterDetectData(id);
		MonsterInfoConfig instance = MonsterInfoConfig.Instance;
		MonsterDetection conf = monsterDetectData.Conf;
		MonsterInfo value = instance.GetMonsterInfoConfig(conf.MonsterInfoId).Value;
		string name = value.Name;
		conf = monsterDetectData.Conf;
		TItem tItem = new TItem(new InventoryDefine.GetItemData(conf.MonsterInfoId, 0), 1);
		PhantomSmallItemGrid phantomSmallItemGrid = new PhantomSmallItemGrid
		{
			Data = tItem,
			BottomText = "",
			IsNotFoundVisible = monsterDetectData.IsLock,
			IsSelectedFlag = false
		};
		conf = monsterDetectData.Conf;
		phantomSmallItemGrid.MonsterId = conf.MonsterInfoId;
		phantomSmallItemGrid.IsQualityHidden = true;
		phantomSmallItemGrid.IconHidden = monsterDetectData.IsLock;
		PhantomSmallItemGrid parameters = phantomSmallItemGrid;
		MonsterHeadItem?.Apply(parameters);
		MonsterHeadItem?.SetToggleInteractive(state: false);
		Text value2 = ConfigTextById.GetConfig("Detect", true).Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.TextContent, (string)null);
		DetectText.SetText(localTextNew, true);
		if (monsterDetectData.IsLock)
		{
			LguiUtil.Instance.SetLocalText(GetText(4), "Unknown");
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(5);
			conf = monsterDetectData.Conf;
			instance2.SetLocalTextNew(text, conf.AttributesDescriptionLock);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), name);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text2 = GetText(5);
			conf = monsterDetectData.Conf;
			instance3.SetLocalTextNew(text2, conf.AttributesDescriptionUnlock);
			UpdateRefreshTime();
		}
		AdventureGuideConfig instance4 = AdventureGuideConfig.Instance;
		conf = monsterDetectData.Conf;
		Nullable secondaryGuideDataConf = instance4.GetSecondaryGuideDataConf(conf.DangerType);
		LguiUtil instance5 = LguiUtil.Instance;
		UUIText? text3 = GetText(11);
		AdventureGuideConfig instance6 = AdventureGuideConfig.Instance;
		conf = monsterDetectData.Conf;
		instance5.SetLocalTextNew(text3, instance6.GetSecondaryGuideDataTextById(conf.DangerType));
		SecondaryGuideData value3 = secondaryGuideDataConf.Value;
		SetSpriteByPath(value3.Icon, GetSprite(6), setSize: false);
		conf = monsterDetectData.Conf;
		if (conf.ShowReward == 0)
		{
			GetItem(9).SetUIActive(false);
		}
		else
		{
			GetItem(9).SetUIActive(true);
			conf = monsterDetectData.Conf;
			BuildRewardList(conf.ShowReward, isReceived: false);
		}
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("CanUpAbsorbDangerTypeList");
		IReadOnlyList<int> intArrayConfig2 = ConfigCommonParamById.GetIntArrayConfig("CanUpAbsorbTypeDescription2List");
		IReadOnlyList<int> intArrayConfig3 = ConfigCommonParamById.GetIntArrayConfig("CanUpAbsorbLowDangerTypeList");
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (int item in intArrayConfig2)
		{
			conf = monsterDetectData.Conf;
			if (item == conf.TypeDescription2)
			{
				flag3 = true;
				break;
			}
		}
		foreach (int item2 in intArrayConfig)
		{
			conf = monsterDetectData.Conf;
			if (item2 == conf.DangerType)
			{
				flag = true;
				break;
			}
		}
		foreach (int item3 in intArrayConfig3)
		{
			conf = monsterDetectData.Conf;
			if (item3 == conf.DangerType)
			{
				flag2 = true;
				break;
			}
		}
		flag &= flag3;
		flag2 &= flag3;
		UUIText text4 = GetText(15);
		if (flag)
		{
			int leftIntensifyCaptureGuarantee = CalabashModel.Instance.GetLeftIntensifyCaptureGuarantee();
			LguiUtil.Instance.SetLocalTextNew(text4, "UpAbsorptionTimeWithTagText", new _003C_003Ez__ReadOnlySingleElementList<object>(leftIntensifyCaptureGuarantee));
			if (text4 != null)
			{
				((UUIItem)text4).SetUIActive(true);
			}
		}
		else if (flag2)
		{
			int leftLowCostIntensifyCaptureGuarantee = CalabashModel.Instance.GetLeftLowCostIntensifyCaptureGuarantee();
			LguiUtil.Instance.SetLocalTextNew(text4, "UpAbsorptionTimeWithTagText", new _003C_003Ez__ReadOnlySingleElementList<object>(leftLowCostIntensifyCaptureGuarantee));
			if (text4 != null)
			{
				((UUIItem)text4).SetUIActive(true);
			}
		}
		else if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(false);
		}
		bool uIActive = flag | flag2;
		UUIButtonComponent? button = GetButton(16);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private int GetFirstMonsterIdByDangerType()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		int? preSelectedDangerType = PreSelectedDangerType;
		PreSelectedDangerType = null;
		if (DetectItemList.Count <= 0)
		{
			return -1;
		}
		MonsterDetection conf = DetectItemList[0].Conf;
		int id = conf.Id;
		if (!preSelectedDangerType.HasValue)
		{
			return id;
		}
		foreach (MonsterDetectionRecord detectItem in DetectItemList)
		{
			if (!detectItem.IsLock)
			{
				conf = detectItem.Conf;
				if (conf.DangerType == preSelectedDangerType)
				{
					conf = detectItem.Conf;
					return conf.Id;
				}
			}
		}
		return id;
	}

	private void UpdateRefreshTime()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int currentId = GetCurrentId();
		if (currentId == 0)
		{
			return;
		}
		MonsterDetectionRecord monsterDetectData = AdventureGuideModel.Instance.GetMonsterDetectData(currentId);
		if (monsterDetectData == null)
		{
			return;
		}
		GetItem(13).SetUIActive(monsterDetectData.IsLock);
		if (!monsterDetectData.IsLock)
		{
			((ULGUIBehaviour)DetectBtn).RootUIComp.Get().SetUIActive(true);
			if (!monsterDetectData.IsLock && !DetectInteractive)
			{
				((UUISelectableComponent)DetectBtn).SetSelfInteractive(true);
				DetectInteractive = true;
			}
		}
	}

	public void Tick(float delta)
	{
		UpdateRefreshTime();
	}

	private void BuildRewardList(int dropId, bool isReceived)
	{
		Dictionary<int, int> dropShowInfo = AdventureGuideConfig.Instance.GetDropShowInfo(dropId);
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in dropShowInfo)
		{
			int key = item2.Key;
			TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), dropShowInfo[key]);
			list.Add(item);
		}
		RewardLayout.RefreshByData(list);
	}

	private void OnFilterUpdate(List<MonsterDetectionRecord> list, bool result, EFilterSortType type)
	{
		List<MonsterDetectionRecord> list2 = new List<MonsterDetectionRecord>();
		foreach (MonsterDetectionRecord item in list)
		{
			list2.Add(item);
		}
		BuildDetectList(list2);
		FilterResult = list2;
		GetItem(18).SetUIActive(list2.Count > 0);
		GetItem(19).SetUIActive(list2.Count <= 0);
		SearchComponent.ResetSearch(isFire: true);
	}

	private void OnDetectClickFunction()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if (Time.Instance.Now - LastClickTime <= (double)(TimeUtil.Instance.InverseMillisecond * 2))
		{
			return;
		}
		LastClickTime = Time.Instance.Now;
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		int currentId = GetCurrentId();
		MonsterDetectionRecord monsterDetectData = AdventureGuideModel.Instance.GetMonsterDetectData(currentId);
		if (monsterDetectData != null && monsterDetectData.IsLock)
		{
			MonsterDetection conf = monsterDetectData.Conf;
			if (conf.TypeDescription2 == 23)
			{
				AdventureGuideModel instance = AdventureGuideModel.Instance;
				conf = monsterDetectData.Conf;
				SilentAreaDetectionRecord? silentAreaDetectData = instance.GetSilentAreaDetectData(conf.NightMareDetectionId);
				if (silentAreaDetectData != null && silentAreaDetectData.IsLock)
				{
					if (!AdventureGuideModel.Instance.CheckTargetDungeonTypeCanShow(EDungeonType.NightMare))
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("ConditionGroup_12005113_HintText");
						return;
					}
					AdventureGuideViewOpenData adventureGuideViewOpenData = new AdventureGuideViewOpenData();
					adventureGuideViewOpenData.OpenTabViewName = EUiTabViewName.NewSoundAreaView;
					adventureGuideViewOpenData.OpenParam = 63;
					AdventureGuideModel instance2 = AdventureGuideModel.Instance;
					conf = monsterDetectData.Conf;
					instance2.HandleShowNightMareParam = conf.NightMareDetectionId;
					AdventureGuideController.Instance.OpenGuideViewWithOpenData(adventureGuideViewOpenData);
					return;
				}
			}
		}
		Log.Instance.Info((ELogModule)163, (ELogAuthor)5, "手动探测怪物", new ReadOnlySpan<(string, object)>(("探测Id", (object)currentId)));
		AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
		AdventureGuideController.Instance.RequestForDetection((DetectionType)0, Array.Empty<int>(), CurShowingDetectingTarget);
	}

	private void OnLeftTimeBtn()
	{
		HelpController.Instance.OpenHelpById(72);
	}

	private void OnAnimFinishDelegate()
	{
		NavigationJumpToGrid();
		DetectLoopScroll?.SetAnimFinishDelegate(null);
	}

	public void JumpToTarget(int target)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		bool flag = false;
		foreach (MonsterDetectionRecord detectItem in DetectItemList)
		{
			MonsterDetection conf = detectItem.Conf;
			if (target == conf.Id)
			{
				DetectLoopScroll.DeselectCurrentGridProxy();
				DetectLoopScroll.ScrollToGridIndex(num);
				DetectLoopScroll.SelectGridProxy(num);
				flag = true;
				break;
			}
			num++;
		}
		JumpIndex = num;
	}

	private void SearchResult(string content)
	{
		MonsterDetectionRecord[] searchList = AdventureGuideModel.Instance.GetSearchList(DetectItemList?.ToArray() ?? Array.Empty<MonsterDetectionRecord>(), content);
		GetItem(18).SetUIActive(searchList.Length != 0);
		GetItem(19).SetUIActive(searchList.Length == 0);
		DetectLoopScroll.RefreshByData(searchList);
	}

	private void ResetSearch()
	{
		if (FilterResult != null)
		{
			GetItem(18).SetUIActive(FilterResult.Count > 0);
			GetItem(19).SetUIActive(FilterResult.Count <= 0);
		}
		else
		{
			GetItem(18).SetUIActive(false);
			GetItem(19).SetUIActive(true);
		}
		DetectLoopScroll.RefreshByData(FilterResult ?? new List<MonsterDetectionRecord>());
	}
}
