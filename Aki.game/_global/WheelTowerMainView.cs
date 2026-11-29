using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerMainView : UiTickViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerMainView _003C_003E4__this;

		private WheelTowerData _003CactivityData_003E5__2;

		private Awaiter<NewTowerCycleRecordPb?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_033e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_034b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0325: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerMainView wheelTowerMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<NewTowerCycleRecordPb> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_035a;
					}
					val2 = WheelTowerController.Instance.RequestLastCycleReviewInfo().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<NewTowerCycleRecordPb>, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				NewTowerCycleRecordPb result = val2.GetResult();
				bool flag = false;
				if (result != null)
				{
					for (int i = 0; i < result.NewTowerLevelRecordPbs.Count; i++)
					{
						NewTowerLevelRecordPb val3 = result.NewTowerLevelRecordPbs[i];
						for (int j = 0; j < val3.NewTowerTeamRecordPbs.Count; j++)
						{
							if (val3.NewTowerTeamRecordPbs[j].Score > 0)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
				}
				if ((result != null) & flag)
				{
					WheelTowerReviewViewData param = new WheelTowerReviewViewData
					{
						RecordInfo = result,
						OnClose = wheelTowerMainView.TryTriggerSeasonReview
					};
					UiManager.Instance.OpenView(EUiViewName.WheelTowerReviewView, param);
				}
				else
				{
					wheelTowerMainView.TryTriggerSeasonReview();
				}
				wheelTowerMainView.CaptionItem = new PopupCaptionItem(wheelTowerMainView.GetItem(0));
				wheelTowerMainView.CaptionItem.SetCloseCallBack(wheelTowerMainView.OnCloseBtnClick);
				wheelTowerMainView.SeasonRewardButton = new ActivityCircleButtonItem();
				wheelTowerMainView.SeasonRewardButton.SetOnClick(wheelTowerMainView.OnSeasonRewardBtnClick);
				wheelTowerMainView.RewardButton = new ActivityCircleButtonItem();
				wheelTowerMainView.RewardButton.SetOnClick(wheelTowerMainView.OnRewardBtnClick);
				wheelTowerMainView.BossHandBookButton = new ActivityCircleButtonItem();
				wheelTowerMainView.BossHandBookButton.SetOnClick(wheelTowerMainView.OnBossHandBookBtnClick);
				wheelTowerMainView.RoleButton = new ActivityCircleButtonItem();
				wheelTowerMainView.RoleButton.SetOnClick(wheelTowerMainView.OnRoleBtnClick);
				wheelTowerMainView.NormalModeBtn = new WheelTowerNormalModeBtn();
				wheelTowerMainView.EndlessModeBtn = new WheelTowerEndlessModeBtn();
				List<UniTask> list = new List<UniTask>
				{
					wheelTowerMainView.SeasonRewardButton.CreateThenShowByActorAsync(((UActorComponent)wheelTowerMainView.GetItem(2)).GetOwner()),
					wheelTowerMainView.RewardButton.CreateThenShowByActorAsync(((UActorComponent)wheelTowerMainView.GetItem(4)).GetOwner()),
					wheelTowerMainView.BossHandBookButton.CreateThenShowByActorAsync(((UActorComponent)wheelTowerMainView.GetItem(8)).GetOwner()),
					wheelTowerMainView.RoleButton.CreateThenShowByActorAsync(((UActorComponent)wheelTowerMainView.GetItem(9)).GetOwner()),
					wheelTowerMainView.NormalModeBtn.CreateThenShowByActorAsync(((UActorComponent)wheelTowerMainView.GetItem(6)).GetOwner()),
					wheelTowerMainView.EndlessModeBtn.CreateThenShowByActorAsync(((UActorComponent)wheelTowerMainView.GetItem(7)).GetOwner())
				};
				_003CactivityData_003E5__2 = WheelTowerModel.Instance.ActivityData;
				if (_003CactivityData_003E5__2.IsLevelUnlocked(endless: false) || _003CactivityData_003E5__2.IsLevelUnlocked(endless: true))
				{
					list.Add(WheelTowerController.Instance.RequestRoleEnergyUpdate());
				}
				list.Add(WheelTowerController.Instance.RequestMedalInfo());
				UniTask val4 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_035a;
				IL_035a:
				val.GetResult();
				wheelTowerMainView.AddHomeBtnExtraCallback();
				_003CactivityData_003E5__2.ReadRedDot();
				wheelTowerMainView.BgSequencePlayer = new UiSequencePlayer(wheelTowerMainView.GetItem(15));
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactivityData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactivityData_003E5__2 = null;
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

	private ActivityCircleButtonItem? SeasonRewardButton;

	private ActivityCircleButtonItem? RewardButton;

	private ActivityCircleButtonItem? BossHandBookButton;

	private ActivityCircleButtonItem? RoleButton;

	private WheelTowerNormalModeBtn? NormalModeBtn;

	private WheelTowerEndlessModeBtn? EndlessModeBtn;

	private UiSequencePlayer? BgSequencePlayer;

	public WheelTowerMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnSeasonTipsBtnClick));
		num++;
		span2[num] = (13, new Action(OnSeasonMedalsBtnClick));
		BtnBindInfo = list2;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRedDotRefresh));
	}

	protected override void OnStart()
	{
		BgSequencePlayer?.PlayOrReplaySequenceByName("SpineStart");
	}

	protected override void OnBeforeShow()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		WheelTowerModel instance = WheelTowerModel.Instance;
		WheelTowerData activityData = instance.ActivityData;
		RefreshRewardBtn();
		NewTowerParam towerConfig = instance.GetTowerConfig();
		LguiUtil.Instance.SetLocalTextNew(GetText(5), towerConfig.CycleName);
		if (activityData.SeasonId != 0)
		{
			Nullable seasonConfig = WheelTowerConfig.Instance.GetSeasonConfig(activityData.SeasonId);
			if (seasonConfig.HasValue)
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text = GetText(10);
				NewTowerSeason value = seasonConfig.Value;
				instance2.SetLocalTextNew(text, value.Name);
				LguiUtil instance3 = LguiUtil.Instance;
				UUIText? text2 = GetText(11);
				value = seasonConfig.Value;
				instance3.SetLocalTextNew(text2, "WheelTower_SeasonReward_EndVersion", new _003C_003Ez__ReadOnlySingleElementList<object>(value.EndVersionId));
				value = seasonConfig.Value;
				SetTextureByPath(value.VersionIconMain, GetTexture(1));
				UUIButtonComponent? button = GetButton(12);
				if (button != null)
				{
					UUIItem rootComponent = ((ULGUIBehaviour)button).GetRootComponent();
					if (rootComponent != null)
					{
						value = seasonConfig.Value;
						rootComponent.SetUIActive(value.InfoDisplayId != 0);
					}
				}
			}
		}
		BossHandBookButton?.SetRedDotVisible(activityData.HasBossHandBookRedDot());
		RoleButton?.SetRedDotVisible(value: false);
		NormalModeBtn?.Refresh();
		EndlessModeBtn?.Refresh();
		RefreshSeasonMedalRedDot();
	}

	private void RefreshSeasonMedalRedDot()
	{
		int seasonId = WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0;
		bool uIActive = WheelTowerModel.Instance.HasUnreadSeasonMedalRedDot(seasonId);
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	protected override void OnTick(float delta)
	{
		WheelTowerData activityData = WheelTowerModel.Instance.ActivityData;
		string text = ConfigMultiTextLang.GetLocalTextNew("WheelTower_CycleReward_RemainTime", (string)null) ?? "";
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(activityData.EndShowTime, text);
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(remainTimeText, true);
		}
	}

	private void RefreshRewardBtn()
	{
		WheelTowerData activityData = WheelTowerModel.Instance.ActivityData;
		int count = activityData.GetReceivedSeasonRewardIds().Count;
		int count2 = activityData.GetSeasonTaskList().Count;
		SeasonRewardButton?.SetSubText($"{count}/{count2}");
		SeasonRewardButton?.SetRedDotVisible(activityData.ShouldShowSeasonRewardRedDot());
		int currentRewardProgress = activityData.GetCurrentRewardProgress();
		int totalRewardProgress = activityData.GetTotalRewardProgress();
		RewardButton?.SetSubText($"{currentRewardProgress}/{totalRewardProgress}");
		RewardButton?.SetRedDotVisible(activityData.ShouldShowRewardRedDot());
	}

	private void OnSeasonRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerSeasonRewardView, null, (bool success, int viewId) =>
		{
			if (success)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void OnRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerLimitRewardView, null, (bool success, int viewId) =>
		{
			if (success)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (WheelTowerModel.Instance.CheckInInstanceDungeon())
		{
			InstanceDungeonController.Instance.OnClickInstanceDungeonExitButton();
		}
		else
		{
			CloseMe();
		}
	}

	private void OnBossHandBookBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerBossHandBookView);
		WheelTowerModel.Instance.ActivityData.RecordOpenBossHandBook();
	}

	private void OnRoleBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerEnhanceRoleView);
	}

	private void OnSeasonTipsBtnClick()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int seasonId = WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0;
		Nullable seasonConfig = WheelTowerConfig.Instance.GetSeasonConfig(seasonId);
		if (seasonConfig.HasValue)
		{
			HelpController instance = HelpController.Instance;
			NewTowerSeason value = seasonConfig.Value;
			instance.OpenHelpById(value.InfoDisplayId);
		}
	}

	private void OnSeasonMedalsBtnClick()
	{
		WheelTowerController.Instance.OpenSeasonMedalView();
	}

	private void OnRedDotRefresh(int activityId)
	{
		if (activityId == WheelTowerModel.Instance.ActivityData.Id)
		{
			RefreshRewardBtn();
			RefreshSeasonMedalRedDot();
		}
	}

	private void AddHomeBtnExtraCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__26_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__26_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__26_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	private void TryTriggerSeasonReview()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (IsDestroyOrDestroying)
		{
			return;
		}
		int num = WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0;
		if (num == 0)
		{
			return;
		}
		IReadOnlyList<NewTowerSeason> allSeasonConfigs = WheelTowerConfig.Instance.GetAllSeasonConfigs();
		if (allSeasonConfigs == null)
		{
			return;
		}
		int num2 = 0;
		foreach (NewTowerSeason item in allSeasonConfigs)
		{
			NewTowerSeason current = item;
			if (current.Id < num && current.Id > num2)
			{
				num2 = current.Id;
			}
		}
		if (num2 != 0)
		{
			bool flag = WheelTowerModel.Instance.GetSeasonMedalGroupList(num2, EWheelTowerMedalType.Season).Count > 0;
			bool flag2 = false;
			if ((flag || flag2) && ServerStorageModel.Instance.Get((EClientStorageSystemIdType)56) is ServerStorageMap serverStorageMap && serverStorageMap.Get(0) != num2)
			{
				WheelTowerSeasonReviewViewData param = new WheelTowerSeasonReviewViewData
				{
					SeasonId = num2
				};
				UiManager.Instance.OpenView(EUiViewName.WheelTowerSeasonReviewView, param);
				serverStorageMap.Set(0, num2);
				WheelTowerModel.Instance.CleanOldSeasonMedalsStorage(num);
			}
		}
	}
}
