using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorAlbumView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public class Params
	{
		public required EBrochureType OpenTab;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorAlbumView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorAlbumView springManorAlbumView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					springManorAlbumView.TogCharacterTab = new SpringManorAlbumTabItem();
					AActor owner = ((UActorComponent)springManorAlbumView.GetExtendToggle(1)).GetOwner();
					list.Add(springManorAlbumView.TogCharacterTab.CreateThenShowByActorAsync(owner));
					springManorAlbumView.TogEasterEggTab = new SpringManorAlbumTabItem();
					AActor owner2 = ((UActorComponent)springManorAlbumView.GetExtendToggle(2)).GetOwner();
					list.Add(springManorAlbumView.TogEasterEggTab.CreateThenShowByActorAsync(owner2));
					springManorAlbumView.BtnConfirmItem = new SpringManorAlbumConfirmItem();
					AActor owner3 = ((UActorComponent)springManorAlbumView.GetButton(11)).GetOwner();
					list.Add(springManorAlbumView.BtnConfirmItem.CreateThenShowByActorAsync(owner3));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				AUIBaseActor? rootActor = springManorAlbumView.RootActor;
				if (rootActor != null)
				{
					rootActor.OnSequencePlayEvent.Bind((Action<string, string>)springManorAlbumView.OnPlaySequenceEvent);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private PopupCaptionItem? CaptionItem;

	private SpringManorAlbumTabItem? TogCharacterTab;

	private SpringManorAlbumTabItem? TogEasterEggTab;

	private GenericScrollViewNew<SpringManorAlbumTaskItem, AlbumTaskData>? ScrollList;

	private SpringManorAlbumConfirmItem? BtnConfirmItem;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? ItemLayout;

	private UUIScrollViewWithScrollbarComponent? ScrollViewComponent;

	private EBrochureType CurTabType = EBrochureType.Brochure;

	private int ActivityId;

	private bool IsRewarded;

	private int CurrentTaskItemIndex;

	private int CurrentTaskItemCfgId;

	private readonly Dictionary<EBrochureType, List<AlbumTaskData>> AlbumTaskDataMap = new Dictionary<EBrochureType, List<AlbumTaskData>>();

	private LevelSequencePlayer? SequencePlayer;

	private UUIInturnAnimController? AnimationController;

	private string? CacheInformationTexturePath;

	private string CacheCharacterLockTexturePath = "";

	private string CacheEasterEggLockTexturePath = "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIVerticalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIText)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIScrollViewWithScrollbarComponent)),
			(15, typeof(UUIHorizontalLayout)),
			(16, typeof(UUIItem)),
			(17, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action<EToggleState>(OnClickTogAlbum1)),
			(2, new Action<EToggleState>(OnClickTogAlbum2)),
			(8, new Action(OnClickPicAmplifier)),
			(11, new Action(OnClickBtnSecConfirmB))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		CacheCharacterLockTexturePath = ConfigCommonParamById.GetStringConfig("Spring26CharacterLockTexPath") ?? "";
		CacheEasterEggLockTexturePath = ConfigCommonParamById.GetStringConfig("Spring26EasterEggLockTexPath") ?? "";
		UActorComponent componentByClass = ((UActorComponent)GetVerticalLayout(4)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		AnimationController = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		SequencePlayer = new LevelSequencePlayer(RootItem);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetHelpBtnActive(state: false);
		CaptionItem.SetCloseCallBack(() =>
		{
			UiManager.Instance.ResetToBattleView();
		});
		ScrollList = new GenericScrollViewNew<SpringManorAlbumTaskItem, AlbumTaskData>(GetScrollViewWithScrollbar(3), InitDeTermItem);
		ScrollViewComponent = GetScrollViewWithScrollbar(3);
		ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(15), InitGridItem);
	}

	protected override void OnBeforeShow()
	{
		ActivityId = SpringManorModel.Instance.ActivityData?.Id ?? 0;
		CaptionItem?.SetTitleByTextIdAndArgNew("PictureAlbum_ActivityName");
		CaptionItem?.SetHelpCallBack(OnClickMoreButton);
		InitBrochureData(EBrochureType.Character);
		InitBrochureData(EBrochureType.EasterEggBook);
		InitTabItem(TogCharacterTab, EBrochureType.Character);
		InitTabItem(TogEasterEggTab, EBrochureType.EasterEggBook);
		CheckDefaultParam();
		RefreshTabItem(CurTabType, needSort: true);
	}

	private void CheckDefaultParam()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		CurrentTaskItemIndex = 0;
		CurrentTaskItemCfgId = 0;
		CurTabType = (OpenParam as Params)?.OpenTab ?? EBrochureType.Character;
		int latestUnlockBookItemId = SpringManorController.Instance.LatestUnlockBookItemId;
		if (latestUnlockBookItemId > 0)
		{
			Nullable val = SpringManorConfig.Instance?.GetSpringManorBrochureById(SpringManorController.Instance.LatestUnlockBrochureId);
			if (val.HasValue)
			{
				Brochure value = val.Value;
				CurTabType = (EBrochureType)value.Type;
				CurrentTaskItemCfgId = latestUnlockBookItemId;
				return;
			}
		}
		foreach (KeyValuePair<EBrochureType, List<AlbumTaskData>> item in AlbumTaskDataMap)
		{
			List<AlbumTaskData> value2 = item.Value;
			if (value2 != null)
			{
				AlbumTaskData albumTaskData = value2?.Find((AlbumTaskData data) => data.State == EBrochureState.Unlock);
				if (albumTaskData != null)
				{
					CurrentTaskItemCfgId = albumTaskData.ConfigId;
					CurTabType = item.Key;
					break;
				}
			}
		}
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		switch (eventName)
		{
		case "Sequence_Switch_Top":
			RefreshTabItem(CurTabType, needSort: true);
			break;
		case "Sequence_Switch_List":
		{
			AlbumTaskData curBookItemData2 = GetCurBookItemData();
			if (curBookItemData2 != null)
			{
				SetDetailInfo(curBookItemData2);
			}
			break;
		}
		case "List_Sequence_In":
		{
			UUIInturnAnimController? animationController = AnimationController;
			if (animationController != null)
			{
				animationController.Play("Start", -1, false);
			}
			break;
		}
		case "Sequence_Start_Unlock":
		case "Sequence_Switch_Top_Unlock":
		case "Sequence_Switch_List_Unlock":
		{
			CheckPlayUnlockSequence();
			AlbumTaskData curBookItemData = GetCurBookItemData();
			if (curBookItemData != null)
			{
				SetDetailInfo(curBookItemData);
			}
			break;
		}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnBrochureBookItemStateUpdate, (Action)OnBrochureBookItemStateUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnBrochureBookItemStateUpdate, (Action)OnBrochureBookItemStateUpdate);
	}

	private void OnBrochureBookItemStateUpdate()
	{
		if (AlbumTaskDataMap.ContainsKey(CurTabType))
		{
			foreach (AlbumTaskData item in AlbumTaskDataMap[CurTabType])
			{
				item.State = SpringManorModel.Instance.ActivityData?.GetBookItemStateById(item.ConfigId) ?? EBrochureState.Lock;
			}
		}
		RefreshTabItem(CurTabType, needSort: false);
		RefreshTabItemProgress(TogCharacterTab, EBrochureType.Character);
		RefreshTabItemProgress(TogEasterEggTab, EBrochureType.EasterEggBook);
	}

	private void InitTabItem(SpringManorAlbumTabItem? tab, EBrochureType tabType)
	{
		if (tab != null)
		{
			RefreshTabItemProgress(tab, tabType);
		}
	}

	private SpringManorAlbumTaskItem InitDeTermItem()
	{
		SpringManorAlbumTaskItem springManorAlbumTaskItem = new SpringManorAlbumTaskItem();
		springManorAlbumTaskItem.SetToggleCallBack(ClickTaskItem);
		return springManorAlbumTaskItem;
	}

	private void OnClickMoreButton()
	{
		int helpId = ActivityModel.Instance.GetActivityById(ActivityId).GetHelpId();
		HelpController.Instance.OpenHelpById(helpId);
	}

	private void OnClickTogAlbum1(EToggleState state)
	{
		CurrentTaskItemIndex = 0;
		bool flag = CurTabType != EBrochureType.Character;
		CurTabType = EBrochureType.Character;
		if (flag)
		{
			SequencePlayer.PlayLevelSequenceByName("Switch_Top");
		}
	}

	private void OnClickTogAlbum2(EToggleState state)
	{
		CurrentTaskItemIndex = 0;
		bool flag = CurTabType != EBrochureType.EasterEggBook;
		CurTabType = EBrochureType.EasterEggBook;
		if (flag)
		{
			SequencePlayer.PlayLevelSequenceByName("Switch_Top");
		}
	}

	private void RefreshTabItem(EBrochureType targetType, bool needSort)
	{
		TogCharacterTab?.SetSelected(targetType == EBrochureType.Character);
		TogEasterEggTab?.SetSelected(targetType == EBrochureType.EasterEggBook);
		RefreshBrochureItem(needSort);
		AlbumTaskData curBookItemData = GetCurBookItemData();
		if (curBookItemData != null)
		{
			SetDetailInfo(curBookItemData);
		}
	}

	private void RefreshTabItemProgress(SpringManorAlbumTabItem? tab, EBrochureType tabType)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (tab == null)
		{
			return;
		}
		Nullable springManorBrochureByActivityAndType = SpringManorConfig.Instance.GetSpringManorBrochureByActivityAndType(ActivityId, tabType);
		int num;
		if (!springManorBrochureByActivityAndType.HasValue)
		{
			num = 0;
		}
		else
		{
			Brochure valueOrDefault = springManorBrochureByActivityAndType.GetValueOrDefault();
			num = valueOrDefault.BookItemIdsLength;
		}
		int maxNum = num;
		int num2 = 0;
		bool redDotActive = false;
		if (AlbumTaskDataMap.ContainsKey(tabType))
		{
			foreach (AlbumTaskData item in AlbumTaskDataMap[tabType])
			{
				if (item.State == EBrochureState.Rewarded)
				{
					num2++;
				}
				else if (item.State == EBrochureState.Unlock)
				{
					redDotActive = true;
				}
			}
		}
		tab.SetRedDotActive(redDotActive);
		tab.InitProgress(num2, maxNum);
	}

	private void OnClickPicAmplifier()
	{
		if (CacheInformationTexturePath != null && CacheInformationTexturePath.Length > 0)
		{
			InfoDisplayModel.Instance.SetCurrentOpenInformationTexture(CacheInformationTexturePath);
			InfoDisplayController.Instance.OpenInfoDisplayImgView();
		}
	}

	private AlbumTaskData? GetCurBookItemData()
	{
		if (AlbumTaskDataMap.ContainsKey(CurTabType))
		{
			List<AlbumTaskData> list = AlbumTaskDataMap[CurTabType];
			if (list != null && list.Count > 0 && CurrentTaskItemIndex >= 0)
			{
				return list[CurrentTaskItemIndex];
			}
		}
		return null;
	}

	private void OnClickBtnSecConfirmB()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		AlbumTaskData curBookItemData = GetCurBookItemData();
		if (curBookItemData == null)
		{
			return;
		}
		if (curBookItemData.State == EBrochureState.Unlock)
		{
			SpringManorController.Instance.RequestBrochureReward(ActivityId, CurTabType, curBookItemData.ConfigId);
			return;
		}
		Nullable springManorBookItemById = SpringManorConfig.Instance.GetSpringManorBookItemById(curBookItemData.ConfigId);
		if (!springManorBookItemById.HasValue)
		{
			return;
		}
		SpringManorModel instance = SpringManorModel.Instance;
		BookItem value = springManorBookItemById.Value;
		bool flag = instance.IsQuestTracking(value.ConditionGroup);
		SpringManorConfig instance2 = SpringManorConfig.Instance;
		value = springManorBookItemById.Value;
		int conditionGroupQuestId = instance2.GetConditionGroupQuestId(value.ConditionGroup);
		if (conditionGroupQuestId > 0)
		{
			SpringManorController.Instance?.RequestTrackQuest(conditionGroupQuestId, !flag);
			if (flag)
			{
				curBookItemData.IsFollowing = !flag;
				RefreshTabItem(CurTabType, needSort: false);
			}
			else
			{
				UiManager.Instance.ResetToBattleView();
			}
		}
	}

	public void ClickTaskItem(AlbumTaskData tabData, int index)
	{
		if (tabData != null)
		{
			CurrentTaskItemIndex = index;
			ScrollList?.SelectGridProxy(index);
		}
		SpringManorAlbumTaskItem springManorAlbumTaskItem = ScrollList?.GetScrollItemByIndex(index);
		if (springManorAlbumTaskItem != null)
		{
			UUIScrollViewWithScrollbarComponent? scrollViewComponent = ScrollViewComponent;
			if (scrollViewComponent != null)
			{
				scrollViewComponent.ScrollTo(springManorAlbumTaskItem.GetRootItem(), true);
			}
			UiNavigationNewController.Instance.SetNavigationFocusForView(springManorAlbumTaskItem.GetRootItem(), checkDirty: true);
		}
		SequencePlayer.PlayLevelSequenceByName("Switch_List");
	}

	private void InitBrochureData(EBrochureType tab)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (AlbumTaskDataMap.ContainsKey(tab))
		{
			return;
		}
		Nullable springManorBrochureByActivityAndType = SpringManorConfig.Instance.GetSpringManorBrochureByActivityAndType(ActivityId, tab);
		if (!springManorBrochureByActivityAndType.HasValue)
		{
			return;
		}
		List<AlbumTaskData> list = new List<AlbumTaskData>();
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		int num = 0;
		while (true)
		{
			int num2 = num;
			Brochure value = springManorBrochureByActivityAndType.Value;
			if (num2 >= value.BookItemIdsLength)
			{
				break;
			}
			value = springManorBrochureByActivityAndType.Value;
			int num3 = value.BookItemIds(num);
			Nullable springManorBookItemById = SpringManorConfig.Instance.GetSpringManorBookItemById(num3);
			if (springManorBookItemById.HasValue)
			{
				AlbumTaskData albumTaskData = new AlbumTaskData();
				albumTaskData.ConfigId = num3;
				SpringManorModel instance = SpringManorModel.Instance;
				BookItem value2 = springManorBookItemById.Value;
				albumTaskData.IsFollowing = instance.IsQuestTracking(value2.ConditionGroup);
				SpringManorConfig instance2 = SpringManorConfig.Instance;
				value2 = springManorBookItemById.Value;
				int conditionGroupQuestId = instance2.GetConditionGroupQuestId(value2.ConditionGroup);
				albumTaskData.IsMainQuest = conditionGroupQuestId > 0 && SpringManorModel.Instance.IsMainQuest(conditionGroupQuestId);
				albumTaskData.State = activityData.GetBookItemStateById(num3);
				list.Add(albumTaskData);
			}
			num++;
		}
		AlbumTaskDataMap.Add(tab, list);
	}

	private void RefreshBrochureItem(bool needSort)
	{
		if (!AlbumTaskDataMap.ContainsKey(CurTabType))
		{
			return;
		}
		AlbumTaskDataMap.TryGetValue(CurTabType, out List<AlbumTaskData> value);
		if (needSort)
		{
			value?.Sort(SortFunc);
		}
		if (CurrentTaskItemCfgId > 0)
		{
			int num = value?.FindIndex((AlbumTaskData data) => data.ConfigId == CurrentTaskItemCfgId) ?? 0;
			CurrentTaskItemIndex = ((num >= 0) ? num : 0);
			CurrentTaskItemCfgId = 0;
		}
		if (value == null)
		{
			return;
		}
		ScrollList?.RefreshByData(value, () =>
		{
			ScrollList?.SelectGridProxy(CurrentTaskItemIndex);
			if (needSort)
			{
				UUIInturnAnimController? animationController = AnimationController;
				if (animationController != null)
				{
					animationController.Play("Start", -1, false);
				}
				SpringManorAlbumTaskItem springManorAlbumTaskItem = ScrollList?.GetScrollItemByIndex(CurrentTaskItemIndex);
				if (springManorAlbumTaskItem != null)
				{
					UUIScrollViewWithScrollbarComponent? scrollViewComponent = ScrollViewComponent;
					if (scrollViewComponent != null)
					{
						scrollViewComponent.ScrollTo(springManorAlbumTaskItem.GetRootItem(), true);
					}
					UiNavigationNewController.Instance.SetNavigationFocusForView(springManorAlbumTaskItem.GetRootItem(), checkDirty: true);
				}
			}
		}, playGridAnim: true);
	}

	private int SortFunc(AlbumTaskData a, AlbumTaskData b)
	{
		if (a.IsFollowing || b.IsFollowing)
		{
			if (!a.IsFollowing)
			{
				return 1;
			}
			return -1;
		}
		if (a.State == b.State)
		{
			return a.ConfigId - b.ConfigId;
		}
		int stateSort = GetStateSort(b.State);
		int stateSort2 = GetStateSort(a.State);
		return stateSort - stateSort2;
	}

	private int GetStateSort(EBrochureState state)
	{
		return state switch
		{
			EBrochureState.Lock => 2, 
			EBrochureState.Unlock => 3, 
			EBrochureState.Rewarded => 1, 
			_ => 0, 
		};
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => IsRewarded
		};
	}

	private void SetDetailInfo(AlbumTaskData data)
	{
		CacheInformationTexturePath = null;
		EBrochureState showState = data.State;
		if (data.State == EBrochureState.Unlock && IsNeedPlayUnlockSequence(data.ConfigId))
		{
			showState = EBrochureState.Lock;
		}
		SetGenericDetailInfo(data.ConfigId, data.State);
		if (CurTabType == EBrochureType.Character)
		{
			SetCharacterDetailInfo(data, showState);
		}
		else
		{
			SetEasterEggDetailInfo(data, showState);
		}
	}

	private void SetEasterEggDetailInfo(AlbumTaskData data, EBrochureState showState)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		bool flag = showState == EBrochureState.Lock;
		bool flag2 = showState == EBrochureState.Unlock;
		bool uIActive = flag | flag2;
		UUITexture? texture = GetTexture(7);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!flag);
			}
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUITexture? texture2 = GetTexture(9);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(true);
		}
		Nullable val2 = SpringManorConfig.Instance?.GetSpringManorBookItemById(data.ConfigId);
		if (val2.HasValue)
		{
			string cacheInformationTexturePath;
			if (!flag)
			{
				BookItem value = val2.Value;
				cacheInformationTexturePath = value.PohtoPath;
			}
			else
			{
				cacheInformationTexturePath = CacheEasterEggLockTexturePath;
			}
			CacheInformationTexturePath = cacheInformationTexturePath;
			SetTextureByPath(CacheEasterEggLockTexturePath, GetTexture(17));
			SetTextureByPath(CacheInformationTexturePath ?? "", GetTexture(9));
		}
	}

	private void SetCharacterDetailInfo(AlbumTaskData data, EBrochureState showState)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		bool flag = showState == EBrochureState.Lock;
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!flag);
			}
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUITexture? texture = GetTexture(9);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!flag);
		}
		Nullable val2 = SpringManorConfig.Instance?.GetSpringManorBookItemById(data.ConfigId);
		if (val2.HasValue)
		{
			BookItem value;
			int num;
			if (flag)
			{
				value = val2.Value;
				num = ((!StringUtils.IsBlank(value.IllustrationPath)) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			bool flag2 = (byte)num != 0;
			UUITexture? texture2 = GetTexture(7);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(flag2);
			}
			string text;
			if (PlayerInfoModel.Instance.GetPlayerGender() != EPlayerGender.Male)
			{
				value = val2.Value;
				text = value.GirlPohtoPath;
			}
			else
			{
				value = val2.Value;
				text = value.PohtoPath;
			}
			string text2 = text;
			CacheInformationTexturePath = (flag ? null : text2);
			if (flag2)
			{
				value = val2.Value;
				SetTextureByPath(value.IllustrationPath, GetTexture(7));
			}
			SetTextureByPath(flag ? CacheCharacterLockTexturePath : text2, GetTexture(9));
			SetTextureByPath(CacheCharacterLockTexturePath, GetTexture(17));
		}
	}

	private void SetGenericDetailInfo(int cfgId, EBrochureState state)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		bool flag = state == EBrochureState.Lock;
		bool flag2 = state == EBrochureState.Unlock;
		bool flag3 = state == EBrochureState.Rewarded;
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(flag3);
		}
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBookItemById(cfgId);
		if (val.HasValue)
		{
			SpringManorAlbumConfirmItem? btnConfirmItem = BtnConfirmItem;
			BookItem value;
			if (btnConfirmItem != null)
			{
				value = val.Value;
				btnConfirmItem.SetState(state, value.ConditionGroup);
			}
			UUIText? text = GetText(10);
			if (text != null)
			{
				string text2;
				if (!flag)
				{
					value = val.Value;
					text2 = value.DescriptionText;
				}
				else
				{
					value = val.Value;
					text2 = value.GuideText;
				}
				text.ShowTextNew(text2);
			}
			SpringManorConfig instance = SpringManorConfig.Instance;
			value = val.Value;
			List<TItem> rewardItem = instance.GetRewardItem(value.DroptId);
			SetRewardItems(rewardItem, flag3);
		}
		if (CurTabType == EBrochureType.Character)
		{
			UUIItem val2 = ((ULGUIBehaviour)GetButton(11)).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag | flag2);
			}
			UUIItem? item2 = GetItem(13);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		else
		{
			UUIItem val3 = ((ULGUIBehaviour)GetButton(11)).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(flag2);
			}
			UUIItem? item3 = GetItem(13);
			if (item3 != null)
			{
				item3.SetUIActive(flag);
			}
		}
	}

	public void SetRewardItems(List<TItem>? rewardItems, bool isRewarded)
	{
		IsRewarded = isRewarded;
		bool flag = rewardItems != null && rewardItems.Count > 0;
		ItemLayout?.SetActive(flag);
		if (flag)
		{
			ItemLayout?.RefreshByData(rewardItems);
		}
	}

	private bool IsNeedPlayUnlockSequence(int configId)
	{
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.SpringManorBrochureUnlockSequencePlayed);
		if (player != null && player.Contains(configId))
		{
			return false;
		}
		return true;
	}

	public void CheckPlayUnlockSequence()
	{
		AlbumTaskData curBookItemData = GetCurBookItemData();
		if (curBookItemData != null && curBookItemData.State == EBrochureState.Unlock)
		{
			int configId = curBookItemData.ConfigId;
			HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.SpringManorBrochureUnlockSequencePlayed) ?? new HashSet<int>();
			if (hashSet == null || !hashSet.Contains(configId))
			{
				hashSet.Add(configId);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.SpringManorBrochureUnlockSequencePlayed, hashSet);
				SequencePlayer?.PlayLevelSequenceByName("Unlock", blockClick: true);
			}
		}
	}
}
