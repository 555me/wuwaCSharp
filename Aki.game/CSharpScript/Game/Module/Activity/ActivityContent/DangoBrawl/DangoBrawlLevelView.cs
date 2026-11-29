using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlLevelView : UiViewBase
{
	private enum EComponent
	{
		CaptionItem,
		BgItem,
		LevelScrollView,
		LevelScrollViewMid,
		LevelItem,
		TxtLevelName,
		TxtLevelNameDesc,
		TxtCondition,
		TxtMaxRetryCount,
		EnvirItem,
		TxtEnvir,
		FirstDropRewardScroll,
		FirstDropRewardItem,
		BtnConfirm,
		BgLockTips,
		UnlockRoleItem,
		HeartLayout,
		HeartItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlLevelView _003C_003E4__this;

		private List<DangoBrawlLevelData> _003ClevelDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlLevelView dangoBrawlLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (dangoBrawlLevelView.OpenParam is DangoBrawlLevelViewOpenData dangoBrawlLevelViewOpenData)
					{
						dangoBrawlLevelView.SelectedLevelId = dangoBrawlLevelViewOpenData.LevelId.GetValueOrDefault();
						dangoBrawlLevelView.IsNormalMode = dangoBrawlLevelViewOpenData.IsNormalMode == true;
						dangoBrawlLevelView.IfReturnToMainView = dangoBrawlLevelViewOpenData.IfReturnToMainView;
						if (dangoBrawlLevelViewOpenData.LevelId.HasValue && !dangoBrawlLevelViewOpenData.IsNormalMode.HasValue)
						{
							DangoBrawlLevelData levelData = dangoBrawlLevelView.OutGameData.GetLevelData(dangoBrawlLevelViewOpenData.LevelId.Value);
							if (levelData != null)
							{
								dangoBrawlLevelView.IsNormalMode = levelData.IsNormalMode;
							}
						}
					}
					dangoBrawlLevelView.CaptionItem = new PopupCaptionItem(dangoBrawlLevelView.GetItem(0));
					dangoBrawlLevelView.CaptionItem.SetCloseCallBack(dangoBrawlLevelView.OnCloseBtnClick);
					dangoBrawlLevelView.CaptionItem.SetTitleLocalText(dangoBrawlLevelView.IsNormalMode ? "DangoBrawlGeneral_1024" : "DangoBrawlGeneral_1025");
					dangoBrawlLevelView.LevelScroll = new GenericScrollViewNew<DangoBrawlLevelItem, DangoBrawlLevelData>(dangoBrawlLevelView.GetScrollViewWithScrollbar(2), dangoBrawlLevelView.InitLevelItem);
					dangoBrawlLevelView.LevelEasyBgItem = new DangoBrawlLevelBgItem();
					dangoBrawlLevelView.LevelNormalBgItem = new DangoBrawlLevelBgItem();
					dangoBrawlLevelView.LevelAdventureBgItem = new DangoBrawlAdventureLevelBgItem();
					dangoBrawlLevelView.FirstRewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(dangoBrawlLevelView.GetScrollViewWithScrollbar(11), dangoBrawlLevelView.InitFirstRewardItem);
					dangoBrawlLevelView.LockTipsItem = new FunctionalPanelConditionLock();
					dangoBrawlLevelView.UnlockRoleItem = new DangoBrawlLevelRoleItem();
					dangoBrawlLevelView.HeartLayout = new SimpleGenericLayout((UUILayoutBase)(object)dangoBrawlLevelView.GetHorizontalLayout(16));
					_003ClevelDataList_003E5__2 = dangoBrawlLevelView.OutGameData.GetLevelDataList(dangoBrawlLevelView.IsNormalMode);
					dangoBrawlLevelView.SyncLevelIsNew(_003ClevelDataList_003E5__2);
					UniTask val = UniTask.WhenAll(new UniTask[7]
					{
						dangoBrawlLevelView.CaptionItem.CreateCaptionStateItem(dangoBrawlLevelView.OnArchiveBtnClick),
						dangoBrawlLevelView.LockTipsItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlLevelView.GetItem(14)).GetOwner()),
						dangoBrawlLevelView.UnlockRoleItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlLevelView.GetItem(15)).GetOwner()),
						dangoBrawlLevelView.LevelEasyBgItem.CreateThenShowByResourceIdAsync("UiItem_DangoBrawlLevelBgA", dangoBrawlLevelView.GetItem(1)),
						dangoBrawlLevelView.LevelNormalBgItem.CreateThenShowByResourceIdAsync("UiItem_DangoBrawlLevelBgB", dangoBrawlLevelView.GetItem(1)),
						dangoBrawlLevelView.LevelAdventureBgItem.CreateThenShowByResourceIdAsync("UiItem_DangoBrawlLevelBgC", dangoBrawlLevelView.GetItem(1)),
						dangoBrawlLevelView.LevelScroll.RefreshByDataAsync(_003ClevelDataList_003E5__2)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val2, ref this);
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
				dangoBrawlLevelView.CaptionItem.SetHelpCallBack(dangoBrawlLevelView.OnHelpBtnClick);
				DangoBrawlLevelData dangoBrawlLevelData = null;
				for (int i = 0; i < _003ClevelDataList_003E5__2.Count; i++)
				{
					if (_003ClevelDataList_003E5__2[i].Id == dangoBrawlLevelView.SelectedLevelId)
					{
						dangoBrawlLevelData = _003ClevelDataList_003E5__2[i];
						break;
					}
				}
				DangoBrawlLevelData dangoBrawlLevelData2 = ((dangoBrawlLevelView.SelectedLevelId > 0 && dangoBrawlLevelData != null && !dangoBrawlLevelData.IsPassed) ? dangoBrawlLevelData : dangoBrawlLevelView.ResolveAutoSelectLevel(_003ClevelDataList_003E5__2));
				if (dangoBrawlLevelData2 != null)
				{
					int num2 = _003ClevelDataList_003E5__2.IndexOf(dangoBrawlLevelData2);
					dangoBrawlLevelView.LevelScroll.SelectGridProxy(num2);
					dangoBrawlLevelView.RefreshLevelInfoView(dangoBrawlLevelData2);
					dangoBrawlLevelView.RefreshLevelOther(dangoBrawlLevelData2);
					DangoBrawlLevelItem scrollItemByIndex = dangoBrawlLevelView.LevelScroll.GetScrollItemByIndex(num2);
					if (scrollItemByIndex != null)
					{
						dangoBrawlLevelView.MarkLevelItemRead(scrollItemByIndex);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClevelDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClevelDataList_003E5__2 = null;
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

	private const float SPINE_ANIM_DELAY_SWITCH = 0.28f;

	private const float SPINE_ANIM_DELAY_START = 0.52f;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<DangoBrawlLevelItem, DangoBrawlLevelData>? LevelScroll;

	private DangoBrawlLevelRoleItem? UnlockRoleItem;

	private DangoBrawlLevelBgItem? LevelEasyBgItem;

	private DangoBrawlLevelBgItem? LevelNormalBgItem;

	private DangoBrawlAdventureLevelBgItem? LevelAdventureBgItem;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? FirstRewardScroll;

	private FunctionalPanelConditionLock? LockTipsItem;

	private SimpleGenericLayout? HeartLayout;

	private DangoBrawlLevelData? LevelData;

	private int SelectedLevelId;

	private bool IsNormalMode;

	private bool IfReturnToMainView;

	private ActivityDangoBrawlData ActivityData => ActivityDangoBrawlController.Instance.MyActivityData;

	private DangoBrawlOutGameData OutGameData => ActivityData.GetOutGameData();

	public DangoBrawlLevelView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (13, new Action(OnConfirmBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DangoBrawlLevelData? ResolveAutoSelectLevel(List<DangoBrawlLevelData> levelDataList)
	{
		if (levelDataList.Count == 0)
		{
			return null;
		}
		DangoBrawlLevelData dangoBrawlLevelData = null;
		for (int i = 0; i < levelDataList.Count; i++)
		{
			DangoBrawlLevelData dangoBrawlLevelData2 = levelDataList[i];
			if (!dangoBrawlLevelData2.IsLocked && !dangoBrawlLevelData2.IsPassed)
			{
				dangoBrawlLevelData = dangoBrawlLevelData2;
				break;
			}
		}
		if (dangoBrawlLevelData != null)
		{
			return dangoBrawlLevelData;
		}
		for (int num = levelDataList.Count - 1; num >= 0; num--)
		{
			if (!levelDataList[num].IsLocked)
			{
				return levelDataList[num];
			}
		}
		return levelDataList[levelDataList.Count - 1];
	}

	protected override void OnStart()
	{
		UiViewSequence?.AddSequenceStartEvent("Start", OnViewStartSequence);
		UiViewSequence?.AddSequenceStartEvent("Close", OnViewCloseSequence);
	}

	protected override void OnBeforeShow()
	{
		RefreshArchiveItem();
		ActivityDangoBrawlController.Instance.TryPlayRoleUnlockQueue();
	}

	protected override void OnBeforeDestroy()
	{
		ActivityDangoBrawlController.Instance.UnRegisterTermHyperlink(GetText(10));
	}

	private void OnViewStartSequence(string _)
	{
		PlayCurrentBgSequenceThenSpine("Start", 0.52f);
	}

	private void OnViewCloseSequence(string _)
	{
		PlayCurrentBgSequence("Close");
	}

	private void PlayCurrentBgSequence(string sequenceName)
	{
		EDangoBrawlLevelBgStyle? eDangoBrawlLevelBgStyle = LevelData?.BgStyle;
		if (eDangoBrawlLevelBgStyle.HasValue)
		{
			switch (eDangoBrawlLevelBgStyle.GetValueOrDefault())
			{
			case EDangoBrawlLevelBgStyle.Easy:
				LevelEasyBgItem?.PlaySequence(sequenceName);
				break;
			case EDangoBrawlLevelBgStyle.Normal:
				LevelNormalBgItem?.PlaySequence(sequenceName);
				break;
			case EDangoBrawlLevelBgStyle.Adventure:
				LevelAdventureBgItem?.PlaySequence(sequenceName);
				break;
			}
		}
	}

	private void PlayCurrentBgSequenceThenSpine(string sequenceName, float delayTime)
	{
		EDangoBrawlLevelBgStyle? eDangoBrawlLevelBgStyle = LevelData?.BgStyle;
		if (eDangoBrawlLevelBgStyle.HasValue)
		{
			switch (eDangoBrawlLevelBgStyle.GetValueOrDefault())
			{
			case EDangoBrawlLevelBgStyle.Easy:
				LevelEasyBgItem?.PlaySequenceThenSpine(sequenceName, delayTime);
				break;
			case EDangoBrawlLevelBgStyle.Normal:
				LevelNormalBgItem?.PlaySequenceThenSpine(sequenceName, delayTime);
				break;
			case EDangoBrawlLevelBgStyle.Adventure:
				LevelAdventureBgItem?.PlaySequenceThenSpine(sequenceName, delayTime);
				break;
			}
		}
	}

	private DangoBrawlLevelItem InitLevelItem()
	{
		return new DangoBrawlLevelItem
		{
			OnClickToggleBack = OnClickLevelItem
		};
	}

	private CommonItemSmallItemGrid InitFirstRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = OnShowRewardReceivedCallBack
		};
	}

	private void RefreshLevelOther(DangoBrawlLevelData data)
	{
		EDangoBrawlLevelBgStyle bgStyle = data.BgStyle;
		LevelEasyBgItem?.SetUiActive(bgStyle == EDangoBrawlLevelBgStyle.Easy);
		LevelNormalBgItem?.SetUiActive(bgStyle == EDangoBrawlLevelBgStyle.Normal);
		LevelAdventureBgItem?.SetUiActive(bgStyle == EDangoBrawlLevelBgStyle.Adventure);
		switch (bgStyle)
		{
		case EDangoBrawlLevelBgStyle.Easy:
			LevelEasyBgItem?.Refresh(data);
			break;
		case EDangoBrawlLevelBgStyle.Normal:
			LevelNormalBgItem?.Refresh(data);
			break;
		case EDangoBrawlLevelBgStyle.Adventure:
			LevelAdventureBgItem?.Refresh(data);
			break;
		}
		UnlockRoleItem?.SetUiActive(data.FirstUnlockRoleId > 0);
		if (data.FirstUnlockRoleId > 0)
		{
			UnlockRoleItem?.Refresh(new DangoBrawlRoleData
			{
				RoleId = data.FirstUnlockRoleId,
				IsUnlocked = OutGameData.IsRoleUnlocked(data.FirstUnlockRoleId)
			});
		}
	}

	private void RefreshLevelInfoView(DangoBrawlLevelData data)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		LevelData = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), data.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), data.Desc);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), data.PassConditionDesc);
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.SetText(data.MaxRetryCount.ToString(), true);
		}
		HeartLayout?.RebuildLayout(data.MaxRetryCount);
		bool flag = data.BgStyle == EDangoBrawlLevelBgStyle.Adventure;
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			ActivityDangoBrawlController.Instance.RegisterTermHyperlink(GetText(10));
			LguiUtil.Instance.SetLocalTextNew(GetText(10), data.EnvironmentDesc);
		}
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(data.FirstClearDropId);
		FirstRewardScroll?.RefreshByData(dropPackagePreviewItemList);
		UUIButtonComponent? button = GetButton(13);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!data.IsLocked);
			}
		}
		LockTipsItem?.SetUiActive(data.IsLocked);
		LockTipsItem?.SetTextByTextId(data.UnlockConditionDesc);
	}

	private void RefreshArchiveItem()
	{
		bool flag = OutGameData.HasSaveData();
		CaptionItem?.SetCaptionStateActive(active: true);
		CaptionItem?.SetCaptionStateTip(flag ? "Kurotato_Has_Archive" : "Kurotato_Can_Archive");
		CaptionItem?.SetCaptionChangeColor(flag);
	}

	private void SyncLevelIsNew(List<DangoBrawlLevelData> levelDataList)
	{
		for (int i = 0; i < levelDataList.Count; i++)
		{
			DangoBrawlLevelData dangoBrawlLevelData = levelDataList[i];
			dangoBrawlLevelData.IsNew = ActivityData.HasNewLevelRedDot(dangoBrawlLevelData.Id);
			dangoBrawlLevelData.IsLast = i == levelDataList.Count - 1;
		}
	}

	private void MarkLevelItemRead(DangoBrawlLevelItem item)
	{
		DangoBrawlLevelData levelData = item.LevelData;
		if (levelData != null && levelData.IsNew)
		{
			ActivityData.MarkNewLevelRead(levelData.Id);
			levelData.IsNew = false;
			item.SetRedDotVisible(isNew: false);
		}
	}

	private void OnClickLevelItem(DangoBrawlLevelItem item)
	{
		DangoBrawlLevelData levelData = item.LevelData;
		if (levelData != null)
		{
			LevelScroll?.SelectGridProxy(item.GridIndex);
			RefreshLevelInfoView(levelData);
			RefreshLevelOther(levelData);
			PlayCurrentBgSequenceThenSpine("Switch", 0.28f);
			MarkLevelItemRead(item);
			UiViewSequence?.PlaySequence("Switch", blockClick: true);
		}
	}

	private bool OnShowRewardReceivedCallBack(TItem _)
	{
		return LevelData?.IsPassed ?? false;
	}

	private void OnHelpBtnClick()
	{
		HelpController.Instance.OpenHelpById(652);
	}

	private void OnArchiveBtnClick()
	{
		HelpController.Instance.OpenHelpById(678);
	}

	private void OnConfirmBtnClick()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (LevelData != null)
		{
			if (LevelData.DefaultRoleId > 0)
			{
				bool isEnterSave = OutGameData.GetIsEnterSave();
				int id = LevelData.Id;
				UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestEnterInstanceDungeon(id, isEnterSave));
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.DangoBrawlRoleView, new DangoBrawlRoleViewOpenData
				{
					LevelId = LevelData.Id
				});
			}
		}
	}

	private void OnCloseBtnClick()
	{
		if (IfReturnToMainView)
		{
			TOpenViewCallBack finishCallback = (bool _, int _) =>
			{
				CloseMe();
			};
			UiManager.Instance.OpenView(EUiViewName.DangoBrawlMainView, null, finishCallback);
		}
		else
		{
			CloseMe();
		}
	}
}
