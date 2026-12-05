using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class MowingTowerController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenDefaultMowingTowerView_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Dictionary<int, ActivityBaseData>.ValueCollection.Enumerator _003C_003E7__wrap1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num != 0)
				{
					Dictionary<int, ActivityBaseData> allActivityMap = ActivityModel.Instance.GetAllActivityMap();
					_003C_003E7__wrap1 = allActivityMap.Values.GetEnumerator();
				}
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00b0;
					}
					while (_003C_003E7__wrap1.MoveNext())
					{
						if (!(_003C_003E7__wrap1.Current is MowingTowerData mowingTowerData) || !mowingTowerData.CheckIfInOpenTime())
						{
							continue;
						}
						val = Instance.OpenMowingTowerView(mowingTowerData.Id).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenDefaultMowingTowerView_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_00b0;
					}
					goto end_IL_0027;
					IL_00b0:
					result = val.GetResult();
					goto end_IL_0007;
					end_IL_0027:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
				Log.Instance.Info((ELogModule)199, (ELogAuthor)5, "找不到MowingTower活动", default(ReadOnlySpan<(string, object)>));
				result = false;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COpenMowingTowerView_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				}
				if (ActivityModel.Instance.GetActivityById(activityId) is MowingTowerData mowingTowerData)
				{
					mowingTowerData.CacheCurrentOpenBossNum();
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, mowingTowerData.Id);
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					UiManager.Instance.OpenView(EUiViewName.MowingTowerMainView, activityId, (bool isSuccess, int viewId) =>
					{
						customPromise.SetResult(isSuccess);
					});
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenMowingTowerView_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00dd;
				}
				result = false;
				goto end_IL_0007;
				IL_00dd:
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private const int SENDCD = 1000;

	private const string BUFF_IS_NOT_VAILD = "ErrorCode_2500057_Text";

	private float LastRequestMowingTowerTime;

	private static MowingTowerController? _Instance;

	public static MowingTowerController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityMowingTower";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new MowingTowerSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new MowingTowerData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override bool OnInit()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.MowingTowerMainView, CheckCanOpen, "MowingTowerController.CheckCanOpen");
		return true;
	}

	protected override bool OnClear()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.MowingTowerMainView, CheckCanOpen);
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17664, (Action<IMessage, CallbackStatus>)OnChallengeEndNotify);
		Net.Instance.Register((ENotifyMessageId)16031, (Action<IMessage, CallbackStatus>)OnMowingTowerLevelInfoNotify);
		Net.Instance.Register((ENotifyMessageId)28712, (Action<IMessage, CallbackStatus>)OnMowTowerFirstScoreNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17664);
		Net.Instance.UnRegister((ENotifyMessageId)16031);
		Net.Instance.UnRegister((ENotifyMessageId)28712);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeonConfirm, (Action)OnLeaveInstanceDungeonConfirm);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeonConfirm, (Action)OnLeaveInstanceDungeonConfirm);
	}

	private void OnLeaveInstanceDungeonConfirm()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 24)
			{
				Instance.RequestSettlement();
			}
		}
	}

	private void OnMowingTowerLevelInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		MowTowerLevelsInfoUpdateNotify val = (MowTowerLevelsInfoUpdateNotify)msg;
		MowTowerLevelsRe value = MowingTowerConfig.Instance.GetBossMowingTowerConfigById(val.MowTowerLevelsInfos[0].LevelsId).Value;
		int activityId = value.ActivityId;
		if (ActivityModel.Instance.GetActivityById(activityId) is MowingTowerData mowingTowerData)
		{
			mowingTowerData.PhraseLevelInfo((IEnumerable<MowTowerLevelsInfo>)val.MowTowerLevelsInfos);
			mowingTowerData.PhraseRewardInfo((IEnumerable<MowTowerLevelsInfo>)val.MowTowerLevelsInfos);
			mowingTowerData.CheckIfNewMowingTowerOpen();
			EventSystem.Instance.Emit(EEventName.RefreshMowingTowerData);
			EventSystem.Instance.Emit(EEventName.RefreshMowingTowerRewardRedDot, activityId);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
		}
	}

	protected void OnMowTowerFirstScoreNotify(IMessage? msg, CallbackStatus? _2)
	{
	}

	private void OnChallengeEndNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		MowTowerResultNotify val = (MowTowerResultNotify)msg;
		bool isSuccess = true;
		RewardData<IExploreRewardInfo> rewardData = CreateExploreData(3016, isSuccess, null, val);
		Nullable bossMowingTowerConfigById = MowingTowerConfig.Instance.GetBossMowingTowerConfigById(val.LevelsId);
		bool? flag;
		if (!bossMowingTowerConfigById.HasValue)
		{
			flag = null;
		}
		else
		{
			MowTowerLevelsRe valueOrDefault = bossMowingTowerConfigById.GetValueOrDefault();
			flag = valueOrDefault.IsInfinite;
		}
		List<IRewardExploreScoreBelongHalfAreaItem> list = new List<IRewardExploreScoreBelongHalfAreaItem>();
		RewardExploreScoreBelongHalfAreaItem item = new RewardExploreScoreBelongHalfAreaItem
		{
			Target = val.FirstKilMonsterScore.ToString(),
			DescriptionTextId = "BossRushMonsterScoreTips",
			Belong = ETeamBelong.FirstPart
		};
		list.Add(item);
		if (flag == false)
		{
			RewardExploreScoreBelongHalfAreaItem item2 = new RewardExploreScoreBelongHalfAreaItem
			{
				Target = val.FirstTimerScore.ToString(),
				DescriptionTextId = "BossRushTimeScoreTips",
				Belong = ETeamBelong.FirstPart
			};
			list.Add(item2);
		}
		RewardExploreScoreBelongHalfAreaItem item3 = new RewardExploreScoreBelongHalfAreaItem
		{
			Target = val.SecondKilMonsterScore.ToString(),
			DescriptionTextId = "BossRushMonsterScoreTips",
			Belong = ETeamBelong.LowPart
		};
		list.Add(item3);
		if (flag == false)
		{
			RewardExploreScoreBelongHalfAreaItem item4 = new RewardExploreScoreBelongHalfAreaItem
			{
				Target = val.SecondTimerScore.ToString(),
				DescriptionTextId = "BossRushTimeScoreTips",
				Belong = ETeamBelong.LowPart
			};
			list.Add(item4);
		}
		int num = val.FirstKilMonsterScore + val.FirstTimerScore + val.SecondKilMonsterScore + val.SecondTimerScore;
		bool ifNewRecord = num > val.HighScore;
		RewardExploreScoreBelongHalfArea halfAreaData = new RewardExploreScoreBelongHalfArea
		{
			ItemList = list,
			IfNewRecord = ifNewRecord,
			FullScore = num
		};
		rewardData.SetHalfAreaData(halfAreaData);
		ItemRewardController.Instance.Open(rewardData);
	}

	private RewardData<IExploreRewardInfo>? CreateExploreData(int configId, bool isSuccess, Action onCloseCallback, MowTowerResultNotify notify)
	{
		List<IRewardExploreConfirmButton> list = new List<IRewardExploreConfirmButton>();
		list.Add(new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_ButtonTextConfirmResult_Text",
			DescriptionTextId = null,
			IsTimeDownCloseView = true,
			IsClickedCloseView = false,
			OnClickedCallback = (int _) =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.ContinueWith<bool>(Instance.OpenDefaultMowingTowerView(), (Action<bool>)((bool flag2) =>
				{
					//IL_0008: Unknown result type (might be due to invalid IL or missing references)
					if (!flag2)
					{
						InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
					}
				}));
			}
		});
		bool flag = notify.HighScore > 0;
		list.Add(new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_ButtonTextChallengeOneMore_Text",
			DescriptionTextId = (flag ? "BossRushCurrentHighScore" : null),
			DescriptionArgs = new List<object> { notify.HighScore },
			IsTimeDownCloseView = false,
			IsClickedCloseView = false,
			OnClickedCallback = (int _) =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				MowTowerLevelsRe value = MowingTowerConfig.Instance.GetBossMowingTowerConfigById(notify.LevelsId).Value;
				int activityId = value.ActivityId;
				if (ActivityModel.Instance.GetActivityById(activityId) is MowingTowerData mowingTowerData)
				{
					MowingTowerLevelDetailInfo mowingTowerLevelDetailInfoById = mowingTowerData.GetMowingTowerLevelDetailInfoById(notify.LevelsId);
					if (mowingTowerLevelDetailInfoById != null)
					{
						Instance.RequestStartMowingTowerByTeamData(mowingTowerLevelDetailInfoById.ConvertToTeamInfo());
					}
				}
			}
		});
		ItemRewardModel.Instance.ClearCurrentRewardData();
		return ItemRewardModel.Instance.RefreshExploreRewardDataFromConfig(configId, isSuccess, null, null, null, list, null, null, onCloseCallback);
	}

	public void RequestStartMowingTowerByTeamData(MowingTowerTeamInfo data)
	{
		List<BuffSelection> list = new List<BuffSelection>();
		foreach (MowingTowerBuffInfo item in data.GetPrepareSelectBuff())
		{
			BuffSelection val = BuffSelection.Create();
			val.BuffId = item.BuffId;
			val.Slot = item.Slot;
			list.Add(val);
		}
		(List<int>, List<int>) currentTeamMembers = data.GetCurrentTeamMembers();
		int[] firstPartRole = currentTeamMembers.Item1.ToArray();
		int[] lowPartRole = currentTeamMembers.Item2.ToArray();
		int activityId = data.ActivityId;
		Instance.RequestStartMowingTower(activityId, data.GetCurrentSelectLevel().GetInstanceDungeonId(), data.GetCurrentSelectLevel().GetId(), list.ToArray(), firstPartRole, lowPartRole);
	}

	public void RequestStartMowingTower(int id, int instanceDungeonId, int configId, BuffSelection[] buff, int[] firstPartRole, int[] lowPartRole)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (LastRequestMowingTowerTime != 0f && Time.Instance.Now - (double)LastRequestMowingTowerTime <= 1000.0)
		{
			return;
		}
		LastRequestMowingTowerTime = (float)Time.Instance.Now;
		List<int> list = new List<int>();
		foreach (BuffSelection val in buff)
		{
			if (val.BuffId == 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_2500057_Text");
				return;
			}
			list.Add(val.BuffId);
		}
		List<int> list2 = new List<int>();
		foreach (int num in lowPartRole)
		{
			if (num != 0)
			{
				list2.Add(num);
			}
		}
		MowTowerCtx val2 = MowTowerCtx.Create();
		val2.SelectBuff.AddRange((IEnumerable<int>)list);
		val2.LevelsId = configId;
		val2.SecondRoles.AddRange((IEnumerable<int>)list2);
		InstanceDungeonModel.Instance.InstanceEnterContentText.MowTowerCtx = val2;
		InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceDungeonId, new List<int>(firstPartRole));
	}

	public void RequestSettlement()
	{
		MowTowerSettlementRequest val = MowTowerSettlementRequest.Create();
		Net.Instance.Call((ERequestMessageId)26061, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			MowTowerSettlementResponse val2 = (MowTowerSettlementResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27490);
			}
		}), 0);
	}

	public bool CheckCanOpen(EUiViewName _, object _1)
	{
		GameModeModel instance = GameModeModel.Instance;
		if (instance != null && instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsById("MowingTowerMultiTips");
			return false;
		}
		return true;
	}

	public void RequestGetMowingTowerLevelReward(int activityId, int configId, int levelId, int index)
	{
		MowTowerLevelsRewardRequest val = MowTowerLevelsRewardRequest.Create();
		val.RewardId = configId;
		Net.Instance.Call((ERequestMessageId)16582, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			MowTowerLevelsRewardResponse val2 = (MowTowerLevelsRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17233);
			}
			if (ActivityModel.Instance.GetActivityById(activityId) is MowingTowerData mowingTowerData)
			{
				mowingTowerData.SetRewardStateClaimed(levelId, index);
				EventSystem.Instance.Emit(EEventName.RefreshMowingTowerReward);
				EventSystem.Instance.Emit(EEventName.RefreshMowingTowerRewardRedDot, activityId);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003COpenDefaultMowingTowerView_003Ed__24))]
	public UniTask<bool> OpenDefaultMowingTowerView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenDefaultMowingTowerView_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenDefaultMowingTowerView_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenMowingTowerView_003Ed__25))]
	public UniTask<bool> OpenMowingTowerView(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenMowingTowerView_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenMowingTowerView_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static MowingTowerController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MowingTowerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MowingTowerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
