using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;
using CSharpScript.Game.Module.Activity.View.InstanceEntrance;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FarmGoldInstanceEntranceView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		CaptionItem,
		TabScroll,
		RewardItem,
		LockItem,
		LockText,
		InstanceNameText,
		TextContent,
		InstanceDescText,
		RecommendTagRoot,
		RecommendTagLayout,
		RecommendTagItem,
		BuffItem,
		BuffText,
		BottomItem,
		DropDownItem,
		TipsItem,
		TipsText,
		BtnRoot,
		MutipleGoBtn,
		SingleGoBtn,
		TabItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FarmGoldInstanceEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FarmGoldInstanceEntranceView farmGoldInstanceEntranceView = _003C_003E4__this;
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
						goto IL_01a3;
					}
					farmGoldInstanceEntranceView.ActivityData = (FarmGoldData)farmGoldInstanceEntranceView.OpenParam;
					UUILoopScrollViewComponent? loopScrollViewComponent = farmGoldInstanceEntranceView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)farmGoldInstanceEntranceView.GetItem(20)).GetOwner();
					farmGoldInstanceEntranceView.TabScrollView = new LoopScrollView<FarmGoldInstanceTabItem, FarmGoldLevelData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), farmGoldInstanceEntranceView.InitTabItem);
					farmGoldInstanceEntranceView.TagLayout = new GenericLayout<FarmGoldRecommandTagItem, FarmGoldRecommendTag>((UUILayoutBase)(object)farmGoldInstanceEntranceView.GetMultiTemplateLayout(9), () => new FarmGoldRecommandTagItem());
					farmGoldInstanceEntranceView.DropDownItem = new FarmGoldDropDownRoot();
					farmGoldInstanceEntranceView.DropDownItem.SetActivityData(farmGoldInstanceEntranceView.ActivityData);
					val2 = farmGoldInstanceEntranceView.DropDownItem.CreateThenShowByActorAsync(((UActorComponent)farmGoldInstanceEntranceView.GetItem(14)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				farmGoldInstanceEntranceView.ScoreItem = new FarmGoldInstanceEntranceScoreItem();
				farmGoldInstanceEntranceView.ScoreItem.SetActivityData(farmGoldInstanceEntranceView.ActivityData);
				val2 = farmGoldInstanceEntranceView.ScoreItem.CreateThenShowByActorAsync(((UActorComponent)farmGoldInstanceEntranceView.GetItem(2)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_01a3;
				IL_01a3:
				val.GetResult();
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

	private LoopScrollView<FarmGoldInstanceTabItem, FarmGoldLevelData>? TabScrollView;

	private GenericLayout<FarmGoldRecommandTagItem, FarmGoldRecommendTag>? TagLayout;

	private FarmGoldDropDownRoot? DropDownItem;

	private FarmGoldInstanceEntranceScoreItem? ScoreItem;

	private FarmGoldData? ActivityData;

	private int SelectLevelIndex = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(7, typeof(UUIText)),
			(9, typeof(UUIMultiTemplateLayout)),
			(20, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText)),
			(19, typeof(UUIButtonComponent)),
			(18, typeof(UUIButtonComponent)),
			(11, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		int num = 1;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (19, new Action(OnClickGoBtn));
		BtnBindInfo = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FarmGoldInstanceTabItem InitTabItem()
	{
		FarmGoldInstanceTabItem farmGoldInstanceTabItem = new FarmGoldInstanceTabItem();
		farmGoldInstanceTabItem.SetClickCallback(OnClickTabItem);
		return farmGoldInstanceTabItem;
	}

	private void OnClickTabItem(FarmGoldLevelData data, int index)
	{
		if (SelectLevelIndex != index)
		{
			SelectLevelIndex = index;
			TabScrollView.SelectGridProxy(index);
			data.SaveOpenState();
			RefreshRightView();
			FarmGoldController.Instance.RequestSetDifficulty(ActivityData.Id, data.GetInstId(), data.GetSelectDifficult());
		}
	}

	protected override void OnStart()
	{
		InitCaptionItem();
		InitTabLayout();
		ScoreItem.RefreshView();
		((ULGUIBehaviour)GetButton(18)).GetRootComponent().SetUIActive(false);
		AddHomeBtnExtraCallback();
	}

	private void OnClickGoBtn()
	{
		FarmGoldLevelData levelDataByIndex = ActivityData.GetLevelDataByIndex(SelectLevelIndex);
		if (levelDataByIndex != null)
		{
			FarmGoldController.Instance.HandleDoubleConfirmSoloEnterDungeon(levelDataByIndex);
		}
	}

	private void InitCaptionItem()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		string farmGoldEntranceName = FarmGoldConfig.Instance.GetFarmGoldEntranceName();
		CaptionItem.SetCloseCallBack(OnClickBtnClose);
		CaptionItem?.SetUiActive(visibility: true);
		CaptionItem?.SetTitleByTextIdAndArgNew(farmGoldEntranceName);
		string farmGoldEntranceSpritePath = FarmGoldConfig.Instance.GetFarmGoldEntranceSpritePath();
		if (!string.IsNullOrEmpty(farmGoldEntranceSpritePath))
		{
			CaptionItem.SetTitleIconVisible(bVisible: true);
			CaptionItem.SetTitleIcon(farmGoldEntranceSpritePath);
		}
		else
		{
			CaptionItem.SetTitleIconVisible(bVisible: false);
		}
		int helpId = FarmGoldConfig.Instance.GetFarmGoldEntranceHelpId();
		CaptionItem.SetHelpBtnActive(helpId != 0);
		CaptionItem.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(helpId);
		});
		CaptionItem.SetHomeBtnShowState(!GameModeController.Instance.IsInInstance());
	}

	private void OnClickBtnClose()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (FarmGoldController.Instance.IfLeaveInstanceDungeonWhenMainViewClose)
		{
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
			FarmGoldController.Instance.IfLeaveInstanceDungeonWhenMainViewClose = false;
		}
		else
		{
			CloseMe();
		}
	}

	private void AddHomeBtnExtraCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__17_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__17_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__17_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	private void InitTabLayout()
	{
		SelectLevelIndex = FarmGoldController.Instance.InitLevelIndex;
		FarmGoldLevelData levelDataByIndex = ActivityData.GetLevelDataByIndex(SelectLevelIndex);
		levelDataByIndex.SaveOpenState();
		FarmGoldController.Instance.RequestSetDifficulty(ActivityData.Id, levelDataByIndex.GetInstId(), levelDataByIndex.GetSelectDifficult());
		List<FarmGoldLevelData> allLevelData = ActivityData.GetAllLevelData();
		TabScrollView.RefreshByData(allLevelData, keepContentPosition: false, () =>
		{
			SelectLevelIndex = FarmGoldController.Instance.InitLevelIndex;
			TabScrollView.SelectGridProxy(SelectLevelIndex);
			RefreshRightView();
		});
	}

	private void RefreshRightView()
	{
		FarmGoldLevelData levelDataByIndex = ActivityData.GetLevelDataByIndex(SelectLevelIndex);
		if (levelDataByIndex != null)
		{
			GetText(5).SetText(levelDataByIndex.GetNameText(), true);
			GetText(7).SetText(levelDataByIndex.GetDescText(), true);
			List<FarmGoldRecommendTag> recommendTagConfigList = levelDataByIndex.GetRecommendTagConfigList();
			TagLayout.RefreshByData(recommendTagConfigList);
			GetText(12).SetText(levelDataByIndex.GetMonsterTips(), true);
			DropDownItem.RefreshLevelData(levelDataByIndex);
			RefreshRecommendLevel();
			RefreshLockItem();
		}
	}

	private void RefreshRecommendLevel()
	{
		int levelRecommendLevelByIndex = ActivityData.GetLevelRecommendLevelByIndex(SelectLevelIndex);
		LguiUtil.Instance.SetLocalTextNew(GetText(16), "RecommendLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(levelRecommendLevelByIndex));
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshInstancedRecommendLevel, (Action)OnRefreshInstancedRecommendLevel);
		EventSystem.Instance.Add(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshInstancedRecommendLevel, (Action)OnRefreshInstancedRecommendLevel);
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	private void OnRefreshCommonActivityRedDot(int activityId)
	{
		if (activityId == ActivityData.Id)
		{
			List<FarmGoldLevelData> allLevelData = ActivityData.GetAllLevelData();
			TabScrollView.RefreshByData(allLevelData);
		}
	}

	private void OnRefreshInstancedRecommendLevel()
	{
		RefreshRecommendLevel();
		FarmGoldLevelData levelDataByIndex = ActivityData.GetLevelDataByIndex(SelectLevelIndex);
		DropDownItem.RefreshLevelData(levelDataByIndex);
	}

	private void RefreshLockItem()
	{
		bool levelLockStateByIndex = ActivityData.GetLevelLockStateByIndex(SelectLevelIndex);
		GetItem(3).SetUIActive(levelLockStateByIndex);
		GetItem(13).SetUIActive(!levelLockStateByIndex);
		GetItem(11).SetUIActive(!levelLockStateByIndex);
		GetItem(8).SetUIActive(!levelLockStateByIndex);
		if (levelLockStateByIndex)
		{
			GetText(4).SetText(ActivityData.GetLevelUnlockTextByIndex(SelectLevelIndex), true);
		}
	}
}
