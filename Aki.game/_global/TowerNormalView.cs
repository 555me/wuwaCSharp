using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TowerNormalView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		TitleItem,
		TowerLayout,
		RewardBtn,
		ChangeTowerBtn,
		LowRiskToggle,
		HighRiskToggle,
		RedDotItem,
		LowFinishItem,
		HighFinishItem,
		RewardProgressSprite,
		ShopBtn,
		LowRiskRedDotItem,
		HighRiskRedDotItem,
		VariationRiskRedDotItem,
		RewardShowItem,
		RewardDownItem,
		RewardDownBgItem,
		RedTowerItem,
		OverLockToggle,
		WhiteTowerItem,
		OverLockFinishItem,
		OverLockTipsItem,
		OverLockRedDotItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBackToBattleView_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerNormalView _003C_003E4__this;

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
			TowerNormalView towerNormalView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (UiManager.Instance.GetViewByName(EUiViewName.TowerVariationView) == null)
					{
						goto IL_0087;
					}
					val = UiManager.Instance.CloseViewAsync(EUiViewName.TowerVariationView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CBackToBattleView_003Ed__12>(ref val, ref this);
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
				towerNormalView.CloseMe();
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

	private UUIExtendToggle? CurrentToggle;

	private GenericLayout<TowerAreaItem, int>? AreaLayout;

	private GenericLayout<TowerAreaItem, int>? RedAreaLayout;

	private bool IsLowRiskClear;

	private bool IsHighRiskClear;

	private bool IsVariationRiskClear;

	private TowerTitleItem? TitleItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private int CurrentDifficulty = 1;

	protected override void OnRegisterComponent()
	{
		int num = 23;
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
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 6;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickRewardBtn));
		num++;
		span2[num] = (3, new Action(OnClickChangeTowerBtn));
		num++;
		span2[num] = (10, new Action(OnClickShopBtn));
		num++;
		span2[num] = (4, new Action<EToggleState>(OnLowRiskChange));
		num++;
		span2[num] = (5, new Action<EToggleState>(OnHighRiskChange));
		num++;
		span2[num] = (18, new Action<EToggleState>(OnOverLockChange));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003CBackToBattleView_003Ed__12))]
	private UniTask BackToBattleView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBackToBattleView_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBackToBattleView_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnTowerRewardReceived, (Action)RefreshRewardProgress);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnTowerRewardReceived, (Action)RefreshRewardProgress);
	}

	protected override void OnStart()
	{
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		int? num = OpenParam as int?;
		if (TowerModel.Instance.CheckInTower())
		{
			TowerController.Instance.ClearAllHatredInTower();
		}
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		Func<TowerAreaItem> gridProxyCreateFunction = InitItem;
		AActor owner = ((UActorComponent)GetItem(19)).GetOwner();
		AreaLayout = new GenericLayout<TowerAreaItem, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIHorizontalLayout? horizontalLayout2 = GetHorizontalLayout(1);
		Func<TowerAreaItem> gridProxyCreateFunction2 = InitItem;
		AActor owner2 = ((UActorComponent)GetItem(17)).GetOwner();
		RedAreaLayout = new GenericLayout<TowerAreaItem, int>((UUILayoutBase)(object)horizontalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		IsLowRiskClear = TowerModel.Instance.GetDifficultyIsClear(1);
		IsHighRiskClear = TowerModel.Instance.GetDifficultyIsClear(2);
		IsVariationRiskClear = TowerModel.Instance.GetDifficultyIsClear(3);
		if (num.HasValue && num != 0)
		{
			ChangeDifficulty(num.Value);
			switch (num.Value)
			{
			case 1:
				CurrentToggle = GetExtendToggle(4);
				break;
			case 2:
				CurrentToggle = GetExtendToggle(5);
				break;
			case 4:
				CurrentToggle = GetExtendToggle(18);
				break;
			}
		}
		else if (IsLowRiskClear && !IsVariationRiskClear)
		{
			ChangeDifficulty(2);
			CurrentToggle = GetExtendToggle(5);
		}
		else if (!IsVariationRiskClear && !IsLowRiskClear)
		{
			ChangeDifficulty(1);
			CurrentToggle = GetExtendToggle(4);
		}
		else
		{
			ChangeDifficulty(4);
			CurrentToggle = GetExtendToggle(18);
		}
		UUIExtendToggle? currentToggle = CurrentToggle;
		if (currentToggle != null)
		{
			currentToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		GetItem(7).SetUIActive(IsLowRiskClear);
		GetItem(8).SetUIActive(TowerModel.Instance.GetDifficultyIsClear(2));
		GetItem(20).SetUIActive(TowerModel.Instance.GetDifficultyIsClear(4));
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
		RefreshRewardProgress();
		AddHomeBtnExtraCallback();
	}

	private void AddHomeBtnExtraCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__16_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__16_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__16_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	protected override void OnBeforeShow()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.TowerReward, GetItem(6));
		RedDotController.Instance.BindRedDot(ERedDotName.TowerRewardByDifficulties, GetItem(11), null, 1);
		RedDotController.Instance.BindRedDot(ERedDotName.TowerRewardByDifficulties, GetItem(12), null, 2);
		RedDotController.Instance.BindRedDot(ERedDotName.TowerRewardByDifficulties, GetItem(13), null, 3);
		RedDotController.Instance.BindRedDot(ERedDotName.TowerRewardByDifficulties, GetItem(22), null, 4);
		TowerModel.Instance.CurrentSelectDifficulties = CurrentDifficulty;
		EventSystem.Instance.Emit(EEventName.RedDotTowerReward);
		EventSystem.Instance.Emit(EEventName.RedDotTowerRewardByDifficulties, 1);
		EventSystem.Instance.Emit(EEventName.RedDotTowerRewardByDifficulties, 2);
		EventSystem.Instance.Emit(EEventName.RedDotTowerRewardByDifficulties, 3);
		EventSystem.Instance.Emit(EEventName.RedDotTowerRewardByDifficulties, 4);
	}

	protected override void OnBeforeDestroy()
	{
		InstanceDungeonEntranceController.Instance.RestoreDungeonEntranceEntity();
		if (AreaLayout != null)
		{
			AreaLayout = null;
		}
		CurrentToggle = null;
		TitleItem?.Destroy();
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		InstanceDungeonEntranceController.Instance.RestoreDungeonEntranceEntity();
	}

	protected override void OnAfterHide()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.TowerReward, GetItem(6));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.TowerRewardByDifficulties, GetItem(11), 1);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.TowerRewardByDifficulties, GetItem(12), 2);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.TowerRewardByDifficulties, GetItem(13), 3);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.TowerRewardByDifficulties, GetItem(22), 4);
	}

	private TowerAreaItem InitItem()
	{
		return new TowerAreaItem();
	}

	private void OnLowRiskChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			UUIExtendToggle? currentToggle = CurrentToggle;
			if (currentToggle != null)
			{
				currentToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			CurrentToggle = GetExtendToggle(4);
			LevelSequencePlayer.StopCurrentSequence();
			LevelSequencePlayer.PlaySequencePurely("Switch");
			ChangeDifficulty(1);
		}
	}

	private void OnHighRiskChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			UUIExtendToggle? currentToggle = CurrentToggle;
			if (currentToggle != null)
			{
				currentToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			CurrentToggle = GetExtendToggle(5);
			LevelSequencePlayer.StopCurrentSequence();
			LevelSequencePlayer.PlaySequencePurely("Switch");
			ChangeDifficulty(2);
		}
	}

	private void OnOverLockChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			UUIExtendToggle? currentToggle = CurrentToggle;
			if (currentToggle != null)
			{
				currentToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			CurrentToggle = GetExtendToggle(18);
			LevelSequencePlayer.StopCurrentSequence();
			LevelSequencePlayer.PlaySequencePurely("Switch");
			ChangeDifficulty(4);
		}
	}

	private void ChangeDifficulty(int difficulty)
	{
		TowerModel.Instance.CurrentSelectDifficulties = difficulty;
		CurrentDifficulty = difficulty;
		RefreshTowerLockState();
		int[] difficultyAllAreaFirstFloor = TowerModel.Instance.GetDifficultyAllAreaFirstFloor(difficulty);
		if (CurrentDifficulty == 4)
		{
			AreaLayout.RefreshByData(Array.Empty<int>());
			RedAreaLayout.RefreshByData(difficultyAllAreaFirstFloor);
			if (!TowerModel.Instance.CurrentTowerLock)
			{
				TowerModel.Instance.SetOverLockHasShow();
			}
		}
		else
		{
			RedAreaLayout.RefreshByData(Array.Empty<int>());
			AreaLayout.RefreshByData(difficultyAllAreaFirstFloor);
		}
		RefreshRewardProgress();
		EventSystem.Instance.Emit(EEventName.RedDotTowerReward);
		EventSystem.Instance.Emit(EEventName.RedDotTowerRewardByDifficulties, CurrentDifficulty);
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

	private void OnClickChangeTowerBtn()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (UiManager.Instance.GetViewByName(EUiViewName.TowerVariationView) != null)
		{
			CloseMe();
		}
		else
		{
			UiManager.Instance.OpenViewAsync(EUiViewName.TowerVariationView);
		}
	}

	private void OnClickShopBtn()
	{
		PayShopController.Instance.OpenPayShopViewWithTab(PayShopDefine.EPayShopTabType.ActivityShop, 0);
	}

	private void RefreshRewardProgress()
	{
		float? num = TowerModel.Instance?.GetDifficultyRewardProgress(TowerModel.Instance.CurrentSelectDifficulties);
		UUISprite? sprite = GetSprite(9);
		if (sprite != null)
		{
			sprite.SetFillAmount(num.Value);
		}
		if (num == 1f)
		{
			UUIItem? item = GetItem(15);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(16);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(15);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(16);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
	}

	private void RefreshTowerLockState()
	{
		switch (CurrentDifficulty)
		{
		case 1:
			TowerModel.Instance.CurrentTowerLock = false;
			GetItem(21).SetUIActive(false);
			break;
		case 2:
			TowerModel.Instance.CurrentTowerLock = !IsLowRiskClear;
			GetItem(21).SetUIActive(false);
			break;
		case 4:
			TowerModel.Instance.CurrentTowerLock = !IsHighRiskClear;
			GetItem(21).SetUIActive(TowerModel.Instance.CurrentTowerLock);
			break;
		default:
			Log.Instance.Error((ELogModule)174, (ELogAuthor)5, "逆境深塔选择难度时异常", new ReadOnlySpan<(string, object)>(("难度", (object)CurrentDifficulty)));
			break;
		}
	}
}
