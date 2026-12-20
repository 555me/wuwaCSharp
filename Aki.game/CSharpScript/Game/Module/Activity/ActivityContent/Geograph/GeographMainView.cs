using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographMainView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMainView CS_0024_003C_003E8__locals36 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_028c;
					}
					val2 = ((UiPanelBase)CS_0024_003C_003E8__locals36).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals36.GetLoopScrollViewComponent(6);
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals36.GetItem(7)).GetOwner();
				CS_0024_003C_003E8__locals36._levelScrollView = new LoopScrollView<GeographLevelItem, ActivityGeographDefine.GeographLevelSnapshot>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals36.CreateLevelItem);
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = CS_0024_003C_003E8__locals36.GetScrollViewWithScrollbar(17);
				Func<ActivitySmallItemGrid> gridProxyCreateFunction = () => new ActivitySmallItemGrid();
				UUIItem? item = CS_0024_003C_003E8__locals36.GetItem(18);
				AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				CS_0024_003C_003E8__locals36._rewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
				CS_0024_003C_003E8__locals36._caption = new PopupCaptionItem(CS_0024_003C_003E8__locals36.GetItem(23));
				CS_0024_003C_003E8__locals36._caption.SetCloseCallBack(() =>
				{
					ActivityGeographController.Instance.ExitActivityOrMap();
				});
				CS_0024_003C_003E8__locals36._challengeButtonItem = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)CS_0024_003C_003E8__locals36.GetButton(19)).RootUIComp));
				CS_0024_003C_003E8__locals36._challengeButtonItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals36.OnClickChallenge();
				});
				CS_0024_003C_003E8__locals36._unlockConditionPanel = new FunctionalPanelConditionLock();
				CS_0024_003C_003E8__locals36._normalTabItem = new GeographDifficultyTabItem();
				CS_0024_003C_003E8__locals36._hardTabItem = new GeographDifficultyTabItem();
				CS_0024_003C_003E8__locals36._centerCardInfoItem = new GeographCardInfoItem();
				CS_0024_003C_003E8__locals36._rightCardInfoItem = new GeographCardInfoItem();
				val2 = UniTask.WhenAll(new UniTask[5]
				{
					CS_0024_003C_003E8__locals36._centerCardInfoItem.BindAsync(CS_0024_003C_003E8__locals36.GetItem(4)),
					CS_0024_003C_003E8__locals36._rightCardInfoItem.BindAsync(CS_0024_003C_003E8__locals36.GetItem(14)),
					CS_0024_003C_003E8__locals36._unlockConditionPanel.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals36.GetItem(24)).GetOwner()),
					CS_0024_003C_003E8__locals36._normalTabItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals36.GetExtendToggle(8)).GetOwner()),
					CS_0024_003C_003E8__locals36._hardTabItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals36.GetExtendToggle(9)).GetOwner())
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__29>(ref val, ref this);
					return;
				}
				goto IL_028c;
				IL_028c:
				val.GetResult();
				CS_0024_003C_003E8__locals36._undoneRewardText = GeographUiUtil.FindComponentInChildren<UUIText>(CS_0024_003C_003E8__locals36.GetItem(21), (string?)null);
				UUIButtonComponent? button = CS_0024_003C_003E8__locals36.GetButton(22);
				CS_0024_003C_003E8__locals36._receivedRewardText = GeographUiUtil.FindComponentInChildren<UUIText>((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null, (string?)null);
				CS_0024_003C_003E8__locals36._doneRewardText = GeographUiUtil.FindComponentInChildren<UUIText>(CS_0024_003C_003E8__locals36.GetItem(20), (string?)null);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CResetDifficultyToggleHandledAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMainView geographMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.NextFrame();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetDifficultyToggleHandledAsync_003Ed__52>(ref val2, ref this);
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
				geographMainView._isDifficultyToggleHandled = false;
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

	private bool _isHard;

	private bool _isCenterPicShown;

	private bool? _pendingDifficulty;

	private bool _isDifficultyToggleHandled;

	private LoopScrollView<GeographLevelItem, ActivityGeographDefine.GeographLevelSnapshot>? _levelScrollView;

	private int _selectedLevelId;

	private bool _isChallengeLocked;

	private bool _isTimeCountdownActive;

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? _rewardScrollView;

	private PopupCaptionItem? _caption;

	private ButtonItem? _challengeButtonItem;

	private GeographDifficultyTabItem? _normalTabItem;

	private GeographDifficultyTabItem? _hardTabItem;

	private FunctionalPanelConditionLock? _unlockConditionPanel;

	private GeographCardInfoItem? _centerCardInfoItem;

	private GeographCardInfoItem? _rightCardInfoItem;

	private UUIText? _undoneRewardText;

	private UUIText? _receivedRewardText;

	private UUIText? _doneRewardText;

	public GeographMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 26;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action<EToggleState>(OnToggleNormalDifficulty));
		num++;
		span2[num] = (9, new Action<EToggleState>(OnToggleHardDifficulty));
		num++;
		span2[num] = (22, new Action(OnClickReceiveReward));
		num++;
		span2[num] = (25, new Action(OnClickSwitchDifficultyButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		}
	}

	protected override void OnBeforeShow()
	{
		ActivityController.Instance.RegisterRefreshTimerDelegate(OnRefreshTimer);
		EventSystem.Instance.Add<int>(EEventName.GeographLevelUpdate, OnLevelUpdate);
		EventSystem.Instance.Add(EEventName.GeographActivityDataRefresh, (Action)OnActivityDataRefresh);
		int num = (OpenParam as ActivityGeographDefine.GeographMainViewOpenParam)?.SelectLevelId ?? 0;
		if (num != 0)
		{
			SwitchDifficultyWithoutRefresh(ActivityGeographConfig.Instance.GetDifficulty(num) == EGeographDifficulty.Hard);
		}
		else
		{
			SwitchDifficultyWithoutRefresh(isHard: false);
		}
		RefreshLevelList(num);
	}

	protected override void OnAfterHide()
	{
		ActivityController.Instance.UnregisterRefreshTimerDelegate(OnRefreshTimer);
		EventSystem.Instance.Remove<int>(EEventName.GeographLevelUpdate, OnLevelUpdate);
		EventSystem.Instance.Remove(EEventName.GeographActivityDataRefresh, (Action)OnActivityDataRefresh);
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		_centerCardInfoItem?.Destroy();
		_centerCardInfoItem = null;
		_rightCardInfoItem?.Destroy();
		_rightCardInfoItem = null;
		_undoneRewardText = null;
		_receivedRewardText = null;
		_doneRewardText = null;
	}

	protected override void OnAfterPlayStartSequence()
	{
		PlaySequenceIfExist("Loop");
	}

	protected override string OnGetBgm()
	{
		return "play_bgm_ui_4_0_diliqiandao_main";
	}

	protected override void OnBeforePlayCloseSequence()
	{
		UiViewSequence?.StopSequenceByKey("Loop");
	}

	private void OnActivityDataRefresh()
	{
		RefreshLevelList(_selectedLevelId);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__29))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private GeographLevelItem CreateLevelItem()
	{
		return new GeographLevelItem
		{
			OnClickLevelCallBack = OnClickLevelGrid
		};
	}

	private void RefreshLevelList(int preferLevelId = 0)
	{
		EGeographDifficulty difficulty = (_isHard ? EGeographDifficulty.Hard : EGeographDifficulty.Normal);
		List<ActivityGeographDefine.GeographLevelSnapshot> snapshots = ActivityGeographModel.Instance.GetLevelSnapshots(difficulty);
		int num = ((preferLevelId != 0 && snapshots.Exists((ActivityGeographDefine.GeographLevelSnapshot s) => s.LevelId == preferLevelId)) ? preferLevelId : ActivityGeographModel.Instance.GetDefaultSelectLevelId(difficulty));
		if (num != 0)
		{
			_selectedLevelId = num;
		}
		_levelScrollView?.DeselectCurrentGridProxy();
		_levelScrollView?.RefreshByData(snapshots, keepContentPosition: false, () =>
		{
			int num2 = snapshots.FindIndex((ActivityGeographDefine.GeographLevelSnapshot s) => s.LevelId == _selectedLevelId);
			if (num2 >= 0)
			{
				_levelScrollView?.SelectGridProxy(num2);
			}
		});
		RefreshDifficultyTabProgress();
		SelectLevel(num);
	}

	private void RefreshDifficultyTabProgress()
	{
		(int, int) progressByDifficulty = ActivityGeographModel.Instance.GetProgressByDifficulty(EGeographDifficulty.Normal);
		_normalTabItem?.SetProgress(progressByDifficulty.Item1, progressByDifficulty.Item2);
		(int, int) progressByDifficulty2 = ActivityGeographModel.Instance.GetProgressByDifficulty(EGeographDifficulty.Hard);
		_hardTabItem?.SetProgress(progressByDifficulty2.Item1, progressByDifficulty2.Item2);
		_normalTabItem?.SetRedDotVisible(ActivityGeographModel.Instance.HasRedDotByDifficulty(EGeographDifficulty.Normal));
		_hardTabItem?.SetRedDotVisible(ActivityGeographModel.Instance.HasRedDotByDifficulty(EGeographDifficulty.Hard));
	}

	private void OnClickLevelGrid(int gridIndex)
	{
		GeographLevelItem geographLevelItem = _levelScrollView?.UnsafeGetGridProxy(gridIndex);
		if (geographLevelItem != null)
		{
			_levelScrollView?.SelectGridProxy(gridIndex);
			_levelScrollView?.RefreshAllGridProxies();
			if (geographLevelItem.LevelId != _selectedLevelId)
			{
				bool isCenterPicShown = _isCenterPicShown;
				SelectLevel(geographLevelItem.LevelId);
				PlayCenterSwitchSequence(isCenterPicShown);
			}
		}
	}

	private void SelectLevel(int levelId)
	{
		if (levelId != 0)
		{
			_selectedLevelId = levelId;
			if (ActivityGeographModel.Instance.MarkLevelViewed(levelId))
			{
				RefreshLevelListIfVisible(levelId);
				RefreshDifficultyTabProgress();
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityGeographModel.Instance.ActivityId);
			}
			RefreshLevelInfo(levelId);
			RefreshCenterArea(levelId);
			RefreshReward(levelId);
			RefreshChallengeArea(levelId);
			RefreshRewardState(levelId);
			RefreshRightPic(levelId);
		}
	}

	private void RefreshLevelInfo(int levelId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(10);
		LguiUtil.Instance.TrySetLocalTextNew(text, ActivityGeographConfig.Instance.GetTitleTextId(levelId));
		bool flag = ActivityGeographConfig.Instance.GetDifficulty(levelId) == EGeographDifficulty.Hard;
		if (text != null)
		{
			((UUIItem)text).SetColor(flag ? ActivityGeographDefine.HardTitleColor : ActivityGeographDefine.NormalTitleColor);
		}
		UUIText text2 = GetText(16);
		LguiUtil.Instance.TrySetLocalTextNew(text2, ActivityGeographConfig.Instance.GetDescriptionTextId(levelId));
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(!ActivityGeographModel.Instance.IsPhotoCompleted(levelId));
		}
		_centerCardInfoItem?.Refresh(levelId);
		_rightCardInfoItem?.Refresh(levelId);
	}

	private void RefreshCenterArea(int levelId)
	{
		bool flag = ActivityGeographModel.Instance.GetDisplayState(levelId) == EGeographDisplayState.Exploring;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		_isCenterPicShown = flag;
		if (!flag)
		{
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		UUITexture texture = GetTexture(5);
		if (texture != null)
		{
			TrySetTextureByPath(ActivityGeographConfig.Instance.GetTargetPhotoPath(levelId), texture);
		}
		int chapter = ActivityGeographConfig.Instance.GetChapter(levelId);
		TrySetSpriteByPath(ActivityGeographDefine.GetCenterNumSpritePath(chapter), GetSprite(3), setSize: false);
	}

	private void RefreshRightPic(int levelId)
	{
		bool flag = ActivityGeographModel.Instance.IsPhotoCompleted(levelId);
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (!flag)
		{
			UUISprite? sprite = GetSprite(13);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		else
		{
			TrySetTextureByPath(ActivityGeographConfig.Instance.GetTargetPhotoPath(levelId), GetTexture(12));
			int chapter = ActivityGeographConfig.Instance.GetChapter(levelId);
			TrySetSpriteByPath(ActivityGeographDefine.GetGotNumSpritePath(chapter), GetSprite(13), setSize: false);
		}
	}

	private void RefreshReward(int levelId)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (_rewardScrollView == null)
		{
			return;
		}
		int rewardDrop = ActivityGeographConfig.Instance.GetRewardDrop(levelId);
		List<IItemGridData> list = new List<IItemGridData>();
		if (rewardDrop != 0)
		{
			bool hasClaimed = ActivityGeographModel.Instance.GetRewardState(levelId) == EGeographRewardState.Received;
			foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(rewardDrop))
			{
				list.Add(new ItemGridData
				{
					Item = dropPackagePreviewItem,
					HasClaimed = hasClaimed
				});
			}
		}
		_rewardScrollView.RefreshByData(list);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(17);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(list.Count > 0);
			}
		}
	}

	private void RefreshChallengeArea(int levelId)
	{
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		bool flag = instance.IsLevelPlayable(levelId);
		_isChallengeLocked = !flag;
		_isTimeCountdownActive = false;
		_challengeButtonItem?.SetUiActive(flag);
		RefreshChallengeButtonText(levelId);
		UUIItem? item = GetItem(24);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		if (!flag)
		{
			if (!instance.IsLevelTimeUnlocked(levelId))
			{
				_isTimeCountdownActive = true;
				RefreshCountdownText(levelId);
				return;
			}
			ActivityGeographConfig instance2 = ActivityGeographConfig.Instance;
			int levelId2 = ((instance2.GetDifficulty(levelId) == EGeographDifficulty.Normal) ? instance.GetPrevNormalLevelId(levelId) : instance2.GetLevelIdByChapter(instance.ActivityId, instance2.GetChapter(levelId), EGeographDifficulty.Normal));
			string multiText = TextConfig.Instance.GetMultiText(instance2.GetTitleTextId(levelId2));
			_unlockConditionPanel?.SetTextByTextId("GeographLevel_UnlockCondition_Level", multiText);
		}
	}

	private void RefreshCountdownText(int levelId)
	{
		long endTime = ActivityGeographModel.Instance.GetLevel(levelId)?.UnlockTime ?? 0;
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(endTime, "{0}");
		_unlockConditionPanel?.SetTextByTextId("GeographLevel_UnlockCondition_Time", remainTimeText);
	}

	private void RefreshChallengeButtonText(int levelId)
	{
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		string textId;
		if (instance.IsPhotoCompleted(levelId))
		{
			textId = "Geograph_Level_Result";
		}
		else
		{
			textId = ((!instance.HasExploredLevel(levelId)) ? "Geograph_Level_Enter" : "Geograph_Level_Continue");
		}
		_challengeButtonItem?.TrySetLocalTextNew(textId);
	}

	private void RefreshRewardState(int levelId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		EGeographRewardState rewardState = ActivityGeographModel.Instance.GetRewardState(levelId);
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(rewardState == EGeographRewardState.InProgress);
		}
		UUIButtonComponent? button = GetButton(22);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(rewardState == EGeographRewardState.CanReceive);
		}
		UUIItem? item2 = GetItem(20);
		if (item2 != null)
		{
			item2.SetUIActive(rewardState == EGeographRewardState.Received);
		}
		SetRewardStateText(_undoneRewardText, "Geograph_Reward_Progress");
		SetRewardStateText(_receivedRewardText, "Geograph_Reward_Gain");
		SetRewardStateText(_doneRewardText, "Geograph_Reward_Finish");
	}

	private static void SetRewardStateText(UUIText? text, string textId)
	{
		if (text != null)
		{
			LguiUtil.Instance.TrySetLocalTextNew(text, textId);
		}
	}

	private void OnRefreshTimer(float _)
	{
		if (_selectedLevelId != 0 && _isTimeCountdownActive)
		{
			if (ActivityGeographModel.Instance.IsLevelTimeUnlocked(_selectedLevelId))
			{
				EventSystem.Instance.Emit(EEventName.GeographLevelUpdate, _selectedLevelId);
			}
			else
			{
				RefreshCountdownText(_selectedLevelId);
			}
		}
	}

	private void OnLevelUpdate(int levelId)
	{
		RefreshLevelListIfVisible(levelId);
		RefreshDifficultyTabProgress();
		if (levelId != _selectedLevelId)
		{
			FocusLevelIfExternallyRequested(levelId);
			return;
		}
		RefreshLevelInfo(levelId);
		RefreshCenterArea(levelId);
		RefreshReward(levelId);
		RefreshChallengeArea(levelId);
		RefreshRewardState(levelId);
		RefreshRightPic(levelId);
	}

	private void FocusLevelIfExternallyRequested(int levelId)
	{
		if (levelId != 0 && ActivityGeographModel.Instance.CurrentSelectLevelId == levelId)
		{
			bool flag = ActivityGeographConfig.Instance.GetDifficulty(levelId) == EGeographDifficulty.Hard;
			if (flag != _isHard)
			{
				SwitchDifficultyWithoutRefresh(flag);
			}
			RefreshLevelList(levelId);
		}
	}

	private void RefreshLevelListIfVisible(int levelId)
	{
		EGeographDifficulty eGeographDifficulty = (_isHard ? EGeographDifficulty.Hard : EGeographDifficulty.Normal);
		if (ActivityGeographConfig.Instance.GetDifficulty(levelId) != eGeographDifficulty)
		{
			return;
		}
		List<ActivityGeographDefine.GeographLevelSnapshot> snapshots = ActivityGeographModel.Instance.GetLevelSnapshots(eGeographDifficulty);
		_levelScrollView?.RefreshByData(snapshots, keepContentPosition: false, () =>
		{
			int num = snapshots.FindIndex((ActivityGeographDefine.GeographLevelSnapshot s) => s.LevelId == _selectedLevelId);
			if (num >= 0)
			{
				_levelScrollView?.SelectGridProxy(num);
			}
		});
	}

	private void OnToggleNormalDifficulty(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnSwitchDifficulty(difficulty: false);
		}
	}

	private void OnToggleHardDifficulty(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnSwitchDifficulty(difficulty: true);
		}
	}

	private void OnClickSwitchDifficultyButton()
	{
		OnToggleOtherDifficulty();
	}

	private void OnToggleOtherDifficulty()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!_isDifficultyToggleHandled)
		{
			_isDifficultyToggleHandled = true;
			UniTaskExtensions.Forget(ResetDifficultyToggleHandledAsync());
			bool difficulty = !(_pendingDifficulty ?? _isHard);
			OnSwitchDifficulty(difficulty);
		}
	}

	[AsyncStateMachine(typeof(_003CResetDifficultyToggleHandledAsync_003Ed__52))]
	private UniTask ResetDifficultyToggleHandledAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CResetDifficultyToggleHandledAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetDifficultyToggleHandledAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSwitchDifficulty(bool difficulty)
	{
		if (_pendingDifficulty != difficulty && (_pendingDifficulty.HasValue || _isHard != difficulty))
		{
			string difficultySwitchSequence = GetDifficultySwitchSequence(difficulty);
			if (!HasSequence(difficultySwitchSequence))
			{
				RefreshDifficultyLevelList(difficulty);
				return;
			}
			UiViewSequence?.StopSequenceByKey(difficulty ? "SimpSwitch" : "DiffSwitch");
			_pendingDifficulty = difficulty;
			RefreshDifficultyToggleState(difficulty);
			PlayOrReplaySequence(difficultySwitchSequence);
		}
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		bool? flag = GetSwitchTarget(eventName) ?? GetSwitchTarget(sequenceName);
		if (flag.HasValue && _pendingDifficulty == flag)
		{
			RefreshDifficultyLevelList(flag.Value);
		}
	}

	private void RefreshDifficultyLevelList(bool isHard)
	{
		bool isCenterPicShown = _isCenterPicShown;
		ActivityGeographConfig instance = ActivityGeographConfig.Instance;
		EGeographDifficulty difficulty = (isHard ? EGeographDifficulty.Hard : EGeographDifficulty.Normal);
		int levelIdByChapter = instance.GetLevelIdByChapter(ActivityGeographModel.Instance.ActivityId, instance.GetChapter(_selectedLevelId), difficulty);
		SwitchDifficultyWithoutRefresh(isHard);
		RefreshLevelList(levelIdByChapter);
		PlayCenterSwitchSequence(isCenterPicShown);
	}

	private void PlayCenterSwitchSequence(bool wasCenterPicShown)
	{
		bool flag = wasCenterPicShown != _isCenterPicShown;
		UiViewSequence?.StopSequenceByKey(flag ? "Switch02" : "Switch");
		PlaySequenceIfExist(flag ? "Switch" : "Switch02");
	}

	private static bool? GetSwitchTarget(string value)
	{
		if (!(value == "Diff"))
		{
			if (value == "Simp")
			{
				return false;
			}
			return null;
		}
		return true;
	}

	private static string GetDifficultySwitchSequence(bool isHard)
	{
		if (!isHard)
		{
			return "SimpSwitch";
		}
		return "DiffSwitch";
	}

	private bool HasSequence(string sequenceName)
	{
		UUIItem rootItem = GetRootItem();
		if (rootItem != null && rootItem.LevelSequences != null)
		{
			return rootItem.LevelSequences.Contains(sequenceName);
		}
		return false;
	}

	private void PlaySequenceIfExist(string sequenceName)
	{
		if (HasSequence(sequenceName))
		{
			PlayOrReplaySequence(sequenceName);
		}
	}

	private void SwitchDifficultyWithoutRefresh(bool isHard)
	{
		_pendingDifficulty = null;
		_isHard = isHard;
		RefreshDifficultyToggleState(isHard);
	}

	private void RefreshDifficultyToggleState(bool isHard)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(8);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(!isHard), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(9);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState((EToggleState)(isHard ? 1 : 0), false, false, false);
		}
	}

	private void OnClickChallenge()
	{
		if (_selectedLevelId != 0 && !_isChallengeLocked && !ActivityGeographController.Instance.TryBlockInMultiplayer())
		{
			ActivityGeographModel instance = ActivityGeographModel.Instance;
			if (!instance.HasExploredLevel(_selectedLevelId))
			{
				instance.SetCurrentSelectLevelId(_selectedLevelId);
				UiManager.Instance.OpenView(EUiViewName.GeographLevelFirstOpenView);
			}
			else
			{
				ActivityGeographController.Instance.OpenGeographMap(_selectedLevelId);
			}
		}
	}

	private void OnClickReceiveReward()
	{
		ActivityGeographController.Instance.TakeAllReward((List<int> levelIds) =>
		{
			foreach (int levelId in levelIds)
			{
				EventSystem.Instance.Emit(EEventName.GeographLevelUpdate, levelId);
			}
		});
	}
}
