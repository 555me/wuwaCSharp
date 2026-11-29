using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TowerVariationView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		TitleItem,
		TowerLayout,
		RewardBtn,
		ChangeTowerBtn,
		RemainTimeText,
		RedDotItem,
		RewardProgressSprite,
		ShopBtn,
		LowAndHighRiskRedDotItem,
		RewardShowItem,
		RewardDownItem,
		RewardDownBgItem,
		ShareBtnItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBackToBattleView_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerVariationView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerVariationView towerVariationView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (UiManager.Instance.GetViewByName(EUiViewName.TowerNormalView) == null)
					{
						goto IL_0087;
					}
					val = UiManager.Instance.CloseViewAsync(EUiViewName.TowerNormalView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CBackToBattleView_003Ed__13>(ref val, ref this);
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
				goto IL_0087;
				IL_0087:
				towerVariationView.CloseMe();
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerVariationView _003C_003E4__this;

		private int[] _003CfloorArray_003E5__2;

		private TWeakObjectPtr<UUIItem> _003CparentItem_003E5__3;

		private int _003Cindex_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerVariationView towerVariationView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (num != 1)
					{
						_003CfloorArray_003E5__2 = TowerModel.Instance.GetDifficultyAllAreaFirstFloor(3);
						_003CparentItem_003E5__3 = ((ULGUIBehaviour)towerVariationView.GetHorizontalLayout(1)).RootUIComp;
						_003Cindex_003E5__4 = 0;
						goto IL_00ef;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0176;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00d6;
				IL_00ef:
				UniTask val2;
				if (_003Cindex_003E5__4 < _003CfloorArray_003E5__2.Length)
				{
					TowerAreaItem towerAreaItem = new TowerAreaItem();
					towerVariationView.TowerAreaList.Add(towerAreaItem);
					val2 = towerAreaItem.CreateThenShowByResourceIdAsync((_003Cindex_003E5__4 == 1) ? "UiItem_DailyTowerLevelRedItem" : "UiItem_DailyTowerLevelItem", TWeakObjectPtr<UUIItem>.op_Implicit(_003CparentItem_003E5__3));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00d6;
				}
				towerVariationView.ShareBtnItem = new ShareBtnItem();
				val2 = towerVariationView.ShareBtnItem.CreateThenShowByActorAsync(((UActorComponent)towerVariationView.GetItem(12)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0176;
				IL_00d6:
				val.GetResult();
				_003Cindex_003E5__4++;
				goto IL_00ef;
				IL_0176:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfloorArray_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfloorArray_003E5__2 = null;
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

	private bool IsHighRiskClear;

	private bool NeedTick = true;

	private string? CountDownString;

	private TowerTitleItem? TitleItem;

	private ShareBtnItem? ShareBtnItem;

	private readonly List<TowerAreaItem> TowerAreaList = new List<TowerAreaItem>();

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickRewardBtn));
		num++;
		span2[num] = (3, new Action(OnClickChangeTowerBtn));
		num++;
		span2[num] = (7, new Action(OnClickShopBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnTowerRewardReceived, (Action)RefreshRewardProgress);
		EventSystem.Instance.Add(EEventName.OnTowerReviewGoToReward, (Action)OnTowerReviewGoToReward);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnTowerRewardReceived, (Action)RefreshRewardProgress);
		EventSystem.Instance.Remove(EEventName.OnTowerReviewGoToReward, (Action)OnTowerReviewGoToReward);
	}

	protected override void OnBeforeShow()
	{
		TowerModel.Instance.CurrentSelectDifficulties = 3;
		RedDotController.Instance.BindRedDot(ERedDotName.TowerReward, GetItem(5));
		RedDotController.Instance.BindRedDot(ERedDotName.TowerRewardByDifficulties, GetItem(8), null, 5);
		RefreshRewardProgress();
		EventSystem.Instance.Emit(EEventName.RedDotTowerReward);
		EventSystem.Instance.Emit(EEventName.RedDotTowerRewardByDifficulties, 5);
		bool flag = !TowerModel.Instance.GetOverLockHasShow();
		bool difficultyIsClear = TowerModel.Instance.GetDifficultyIsClear(3);
		if (flag & difficultyIsClear)
		{
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		UpdateShareBtnItem();
	}

	protected override void OnBeforeDestroy()
	{
		TitleItem.Destroy();
		TitleItem = null;
		InstanceDungeonEntranceController.Instance.RestoreDungeonEntranceEntity();
	}

	[AsyncStateMachine(typeof(_003CBackToBattleView_003Ed__13))]
	private UniTask BackToBattleView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBackToBattleView_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBackToBattleView_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TowerModel.Instance.SetLoopTowerIsClickSeason(TowerModel.Instance.CurrentSeason);
		bool hasRedPointAfter = (ActivityModel.Instance.GetActivityById(100300002) as ActivityLoopTowerData)?.RedPointShowState ?? false;
		AdventureGuideModel.Instance?.ReportPeriodicActivityRedClear(EDungeonSubType.LoopTower, hasRedPointAfter);
		if (TowerModel.Instance.CheckInTower())
		{
			TowerController.Instance.ClearAllHatredInTower();
		}
		IsHighRiskClear = TowerModel.Instance.GetDifficultyIsClear(2);
		TowerModel.Instance.CurrentSelectDifficulties = 3;
		TitleItem = new TowerTitleItem(GetItem(0), () =>
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			if (TowerModel.Instance.CheckInTower())
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.LeaveTowerOnTowerView)
				{
					FunctionMap = { 
					{
						2,
						(Action)(() =>
						{
							//IL_0005: Unknown result type (might be due to invalid IL or missing references)
							TowerController.Instance.LeaveTower();
						})
					} }
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				BackToBattleView();
			}
		});
		TitleItem.RefreshText("InstanceDungeonTitle_31_CommonText");
		ICountDown seasonCountDownData = TowerModel.Instance.GetSeasonCountDownData();
		GetText(4).SetText(seasonCountDownData.CountDownText, true);
		EventSystem.Instance.Emit(EEventName.RedDotTowerRewardByDifficulties, 3);
		TowerModel.Instance.CurrentTowerLock = !IsHighRiskClear;
		int[] difficultyAllAreaFirstFloor = TowerModel.Instance.GetDifficultyAllAreaFirstFloor(3);
		for (int num = 0; num < TowerAreaList.Count; num++)
		{
			TowerAreaList[num].Refresh(difficultyAllAreaFirstFloor[num], isSelected: false, num);
		}
		AddHomeBtnExtraCallback();
	}

	private void UpdateShareBtnItem()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (ShareBtnItem == null)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		int[] array = new int[2] { 0, 2 };
		int[] difficultyAllAreaFirstFloor = TowerModel.Instance.GetDifficultyAllAreaFirstFloor(3);
		int[] array2 = array;
		foreach (int num2 in array2)
		{
			if (difficultyAllAreaFirstFloor.Length > num2)
			{
				Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(difficultyAllAreaFirstFloor[num2]);
				TowerModel instance = TowerModel.Instance;
				TowerConfig value = towerInfo.Value;
				int difficulty = value.Difficulty;
				value = towerInfo.Value;
				int areaAllStars = instance.GetAreaAllStars(difficulty, value.AreaNum);
				TowerModel instance2 = TowerModel.Instance;
				value = towerInfo.Value;
				int difficulty2 = value.Difficulty;
				value = towerInfo.Value;
				num = ((instance2.GetAreaStars(difficulty2, value.AreaNum) >= areaAllStars) ? (num + 1) : num);
			}
		}
		flag = num >= array.Length;
		ShareBtnItem?.SetUiActive(flag);
		if (flag)
		{
			ShareBtnItem.SetShareActionId(EShareActionId.TowerVariation);
			ShareBtnItem.SetClickCallBack(() =>
			{
				PhotoSaveViewParam param = new PhotoSaveViewParam
				{
					ScreenShot = false,
					IsHiddenBattleView = false,
					ShareId = 14
				};
				UiManager.Instance.OpenView(EUiViewName.PhotoSaveView, param);
			});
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

	protected override void OnBeforeHide()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.TowerReward, GetItem(5));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.TowerRewardByDifficulties, GetItem(8), 5);
	}

	private void OnClickRewardBtn()
	{
		if (TowerModel.Instance?.GetDifficultyRewardProgress(TowerModel.Instance.CurrentSelectDifficulties) == 1f)
		{
			ScrollingTipsController.Instance.ShowTipsById("HaveAllReward");
		}
		UiManager.Instance.OpenView(EUiViewName.TowerRewardView, null, (bool success, int viewId) =>
		{
			AddChildViewById(viewId);
		});
	}

	private void OnTowerReviewGoToReward()
	{
		OnClickRewardBtn();
	}

	private void OnClickChangeTowerBtn()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (UiManager.Instance.GetViewByName(EUiViewName.TowerNormalView) != null)
		{
			CloseMe();
		}
		else
		{
			UiManager.Instance.OpenViewAsync(EUiViewName.TowerNormalView);
		}
	}

	private void OnClickShopBtn()
	{
		PayShopController.Instance.OpenPayShopViewWithTab(PayShopDefine.EPayShopTabType.ActivityShop, 0);
	}

	protected override void OnTick(float deltaTime)
	{
		if (NeedTick)
		{
			RefreshCountDown();
		}
	}

	private void RefreshCountDown()
	{
		string countDownText = TowerModel.Instance.GetSeasonCountDownData().CountDownText;
		if (CountDownString != countDownText)
		{
			CountDownString = countDownText;
			GetText(4).SetText(countDownText, true);
		}
		if (!((double)TowerModel.Instance.TowerEndTime.GetValueOrDefault() - TimeUtil.Instance.GetServerTime() <= 1.0))
		{
			return;
		}
		NeedTick = false;
		UiManager.Instance.ResetToBattleView((bool _) =>
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CycleTowerSeasonRefresh);
			Action value = () =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				if (TowerModel.Instance.CheckInTower())
				{
					InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
				}
			};
			confirmBoxDataNew.FunctionMap.Add(1, value);
			confirmBoxDataNew.FunctionMap.Add(2, value);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		});
	}

	private void RefreshRewardProgress()
	{
		float? num = TowerModel.Instance?.GetDifficultyRewardProgress(3);
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			sprite.SetFillAmount(num.Value);
		}
		if (num == 1f)
		{
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(11);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(10);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(11);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
	}
}
