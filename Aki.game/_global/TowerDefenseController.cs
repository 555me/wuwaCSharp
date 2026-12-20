using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.TowerDefence;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class TowerDefenseController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterTowerDefense_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_013c;
				}
				InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
				BattleTeamModel instance2 = BattleTeamModel.Instance;
				int instanceId = instance.InstanceId;
				if (instanceId != 0)
				{
					List<int> item = instance2.OwnRoleConfigIdList.Item1;
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("instanceId", instanceId);
					buffer[1] = ("RoleIdList", item);
					instance3.Info((ELogModule)175, (ELogAuthor)10, "进入塔防副本", (ReadOnlySpan<(string, object)>)buffer);
					val = InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceId, item, instance.EntranceId, 0, null, TowerDefenseModel.Instance.GetProtocolPhantomIdList(item)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterTowerDefense_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_013c;
				}
				Log.Instance.Error((ELogModule)175, (ELogAuthor)65, "进入副本失败，副本Id不存在", new ReadOnlySpan<(string, object)>(("instanceId", (object)instanceId)));
				result = false;
				goto end_IL_0007;
				IL_013c:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00fe;
				}
				if (viewName != EUiViewName.TowerDefenseLevelView)
				{
					result = false;
				}
				else if (UiManager.Instance.IsViewOpen(EUiViewName.TowerDefenseLevelView))
				{
					result = true;
				}
				else if (TowerDefenseModel.Instance.GetOrCreateParsedTowerDefenseMsg().CheckIfClose())
				{
					result = false;
				}
				else
				{
					Nullable towerDefenseConfigByActivityId = InstanceDungeonConfig.Instance.GetTowerDefenseConfigByActivityId(TowerDefenseModel.Instance.PhantomMessageCache.Id);
					if (towerDefenseConfigByActivityId.HasValue)
					{
						TowerDefenseConfig value = towerDefenseConfigByActivityId.Value;
						if (value.EntranceId != 0)
						{
							InstanceDungeonEntranceController instance = InstanceDungeonEntranceController.Instance;
							value = towerDefenseConfigByActivityId.Value;
							val = instance.EnterEntrance(value.EntranceId).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnOpenSubView_003Ed__5>(ref val, ref this);
								return;
							}
							goto IL_00fe;
						}
					}
					result = false;
				}
				goto end_IL_0007;
				IL_00fe:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestRankList_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int levelId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Invalid comparison between Unknown and I4
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TowerDefenceRandListRequest val = TowerDefenceRandListRequest.Create();
					val.Id = levelId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)23544, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRankList_003Ed__44>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TowerDefenceRandListResponse val3 = (TowerDefenceRandListResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode == 200554)
					{
						TowerDefenseModel.Instance.RankData.SetSelfServerData((IReadOnlyList<OneTowerDefencePassInfo>)val3.SelfPassData);
						TowerDefenseModel.Instance.RankData.SetIsOpenAnonymousName(!val3.ShowName);
					}
					else if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15681);
					}
					else
					{
						TowerDefenseModel.Instance.RankData.SetFriendServerData((IReadOnlyList<OneTowerDefencePassInfo>)val3.FriendPassData);
						TowerDefenseModel.Instance.RankData.SetSelfServerData((IReadOnlyList<OneTowerDefencePassInfo>)val3.SelfPassData);
						TowerDefenseModel.Instance.RankData.SetIsOpenAnonymousName(!val3.ShowName);
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestSelfRankData_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TowerDefenceSelfPassRequest val = TowerDefenceSelfPassRequest.Create();
					val.Id = activityId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)17579, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSelfRankData_003Ed__43>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TowerDefenceSelfPassResponse val3 = (TowerDefenceSelfPassResponse)val2.GetResult();
				if (val3 != null)
				{
					TowerDefenseModel.Instance.RankData.SetSelfServerData((IReadOnlyList<OneTowerDefencePassInfo>)val3.SelfPassData);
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

	private static TowerDefenseController? _Instance;

	public static TowerDefenseController Instance => _Instance;

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return TowerDefenseModel.Instance.GetOrCreateParsedTowerDefenseMsg();
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new TowerDefenseSubView();
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_LordGymMainA";
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return UiManager.Instance.IsViewOpen(EUiViewName.TowerDefenseLevelView);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!data.GetPreGuideQuestFinishState())
		{
			int unFinishPreGuideQuestId = data.GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			return;
		}
		Nullable towerDefenseConfigByActivityId = InstanceDungeonConfig.Instance.GetTowerDefenseConfigByActivityId(data.Id);
		TowerDefenseConfig value = towerDefenseConfigByActivityId.Value;
		if (value.EntranceId != 0)
		{
			InstanceDungeonEntranceController instance = InstanceDungeonEntranceController.Instance;
			value = towerDefenseConfigByActivityId.Value;
			instance.EnterEntrance(value.EntranceId);
		}
		else
		{
			WorldMapViewOpenParams data2 = new WorldMapViewOpenParams
			{
				MarkId = Instance.GetMarkIdByActivityId(data.Id),
				MarkType = EMarkType.None,
				OpenFogId = 0
			};
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data2);
		}
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__5))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshBattleRoleSlot, (Delegate)new Action<ERefreshRoleSlotReason>(HandleOnRefreshEditBattleRoleSlotData));
		EventSystem.Instance.Add(EEventName.TowerDefenseBeforeConfirmQuickRoleSelect, (Action)HandleBeforeConfirmQuickRoleSelect);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, HandleOnChangeRole);
		EventSystem.Instance.Add(EEventName.EnterInstanceDungeon, (Action)HandleEnterInstanceDungeon);
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeon, (Action)HandleLeaveInstanceDungeon);
		EventSystem.Instance.Add(EEventName.LeaveInstanceExternalConfirm, (Action)HandleLeaveInstanceExternalConfirm);
		EventSystem.Instance.Add<int, int>(EEventName.BattleScoreChanged, HandleBattleScoreChanged);
		EventSystem.Instance.Add(EEventName.OnBeforeDestroyInstanceDungeonEntranceView, (Action)HandleOnBeforeDestroyInstanceDungeonEntranceView);
		EventSystem.Instance.Add(EEventName.TowerDefenseSelfPhantomConfirm, (Delegate)new Action<int>(HandleTowerDefenseSelfPhantomConfirm));
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)HandleWorldDoneAndCloseLoading);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, HandleCloseView);
		EventSystem.Instance.Add(EEventName.OnSelectInstanceIdChallenge, (Delegate)new Action<int>(OnSelectInstanceIdChallenge));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshBattleRoleSlot, (Delegate)new Action<ERefreshRoleSlotReason>(HandleOnRefreshEditBattleRoleSlotData));
		EventSystem.Instance.Remove(EEventName.TowerDefenseBeforeConfirmQuickRoleSelect, (Action)HandleBeforeConfirmQuickRoleSelect);
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(HandleOnChangeRole));
		EventSystem.Instance.Remove(EEventName.EnterInstanceDungeon, (Action)HandleEnterInstanceDungeon);
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeon, (Action)HandleLeaveInstanceDungeon);
		EventSystem.Instance.Remove(EEventName.LeaveInstanceExternalConfirm, (Action)HandleLeaveInstanceExternalConfirm);
		EventSystem.Instance.Remove(EEventName.BattleScoreChanged, (Delegate)new Action<int, int>(HandleBattleScoreChanged));
		EventSystem.Instance.Remove(EEventName.OnBeforeDestroyInstanceDungeonEntranceView, (Action)HandleOnBeforeDestroyInstanceDungeonEntranceView);
		EventSystem.Instance.Remove(EEventName.TowerDefenseSelfPhantomConfirm, (Delegate)new Action<int>(HandleTowerDefenseSelfPhantomConfirm));
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)HandleWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(HandleCloseView));
		EventSystem.Instance.Remove(EEventName.OnSelectInstanceIdChallenge, (Delegate)new Action<int>(OnSelectInstanceIdChallenge));
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)22074, (Action<IMessage, CallbackStatus>)OnActivityInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)27362, (Action<IMessage, CallbackStatus>)OnInstanceInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)29007, (Action<IMessage, CallbackStatus>)OnPhantomInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20624, (Action<IMessage, CallbackStatus>)OnTowerDefenseBattleEndNotify);
		Net.Instance.Register((ENotifyMessageId)25133, (Action<IMessage, CallbackStatus>)OnEnterInstNotify);
		Net.Instance.Register((ENotifyMessageId)22951, (Action<IMessage, CallbackStatus>)OnRoleReviveNotify);
		Net.Instance.Register((ENotifyMessageId)26009, (Action<IMessage, CallbackStatus>)OnPlayerReviveNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22074);
		Net.Instance.UnRegister((ENotifyMessageId)27362);
		Net.Instance.UnRegister((ENotifyMessageId)29007);
		Net.Instance.UnRegister((ENotifyMessageId)20624);
		Net.Instance.UnRegister((ENotifyMessageId)25133);
		Net.Instance.UnRegister((ENotifyMessageId)22951);
		Net.Instance.UnRegister((ENotifyMessageId)26009);
	}

	public override bool GetActivityLevelUnlockState(int levelId)
	{
		return CheckIsInstanceUnlock(levelId);
	}

	public TowerDefencePhantomIconItem BuildPhantomIconItem()
	{
		return new TowerDefencePhantomIconItem();
	}

	public TowerDefensePhantomSkillItem BuildPhantomSkillItem()
	{
		return new TowerDefensePhantomSkillItem();
	}

	public TowerDefenseInBattleInfoItem BuildPhantomSkillInBattleItem()
	{
		return new TowerDefenseInBattleInfoItem();
	}

	public List<PhantomSmallItemGrid> BuildPhantomIconScrollData()
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomSmallItemGrid> list = new List<PhantomSmallItemGrid>();
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		List<ITowerDefensePhantomConfig> sortedPhantomConfigCache = instance.SortedPhantomConfigCache;
		InstanceDungeonEntranceModel instance2 = InstanceDungeonEntranceModel.Instance;
		Dictionary<long, EMultiPlayerSlot> dictionary = null;
		if (CheckIsInMatch())
		{
			dictionary = new Dictionary<long, EMultiPlayerSlot>();
			foreach (PrewarFormationData prewarFormationData in InstanceDungeonModel.Instance.GetPrewarFormationDataList())
			{
				dictionary[prewarFormationData.GetPlayerId()] = (EMultiPlayerSlot)prewarFormationData.GetOnlineNumber();
			}
		}
		foreach (ITowerDefensePhantomConfig item2 in sortedPhantomConfigCache)
		{
			if (!instance.CheckPhantomAvailableInActivityByActivityId(item2.ActivityId))
			{
				continue;
			}
			Nullable config = ConfigPhantomItemByItemId.GetConfig(item2.PhantomItemId, true);
			int num = (CheckIsInMatch() ? instance2.GetMatchingId() : instance2.SelectInstanceId);
			Nullable config2 = ConfigTowerDefenceInstanceByInstanceId.GetConfig(num, true);
			if (!config2.HasValue)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)65, "副本ID配置错误，无法在塔防副本配置中找到，请检查联机塔防表和副本表", new ReadOnlySpan<(string, object)>(("选中的副本ID", (object)num)));
			}
			int num2;
			if (config2.HasValue)
			{
				TowerDefenceInstance value = config2.Value;
				num2 = ((Array.IndexOf(value.OptionalBuff(), item2.Id) < 0) ? 1 : 0);
			}
			else
			{
				num2 = 1;
			}
			bool flag = (byte)num2 != 0;
			TowerDefensePhantomIconItemData data = new TowerDefensePhantomIconItemData
			{
				ConfigId = item2.Id,
				HexColorPath = (UiResourceConfig.Instance?.GetResourcePath(item2.MarkResourceId) ?? ""),
				IsLocked = flag,
				IsChosen = false,
				IsOccupied = instance.CheckPhantomIsOccupied(item2.Id)
			};
			SmallItemMultiPlayer multiPlayer = null;
			if (dictionary != null)
			{
				Dictionary<EMultiPlayerSlot, bool> dictionary2 = new Dictionary<EMultiPlayerSlot, bool>();
				foreach (ITowerDefensePhantomDataOwner phantomOwnerData in instance.PhantomOwnerDataList)
				{
					if (phantomOwnerData.PhantomId != 0 && phantomOwnerData.PhantomId == item2.Id && dictionary.TryGetValue(phantomOwnerData.PlayerId, out var value2))
					{
						dictionary2[value2] = phantomOwnerData.IsSelf || (dictionary2.TryGetValue(value2, out var value3) & value3);
					}
				}
				if (dictionary2.Count > 0)
				{
					List<SmallItemMultiPlayerSlot> list2 = new List<SmallItemMultiPlayerSlot>();
					foreach (KeyValuePair<EMultiPlayerSlot, bool> item3 in dictionary2)
					{
						list2.Add(new SmallItemMultiPlayerSlot
						{
							Seat = item3.Key,
							IsSelf = item3.Value
						});
					}
					list2.Sort((SmallItemMultiPlayerSlot a, SmallItemMultiPlayerSlot b) => a.Seat - b.Seat);
					multiPlayer = new SmallItemMultiPlayer
					{
						Players = list2
					};
				}
			}
			PhantomSmallItemGrid phantomSmallItemGrid = new PhantomSmallItemGrid
			{
				Data = data,
				PhantomId = item2.PhantomItemId
			};
			PhantomItem value4 = config.Value;
			phantomSmallItemGrid.QualityId = value4.QualityId;
			phantomSmallItemGrid.IsLockVisibleBlack = flag || !instance.IsPhantomViewOpened;
			phantomSmallItemGrid.MultiPlayer = multiPlayer;
			PhantomSmallItemGrid item = phantomSmallItemGrid;
			list.Add(item);
		}
		list.Sort(PhantomIconSorter);
		return list;
	}

	public void MarkPhantomIconScrollDataChosen(List<PhantomSmallItemGrid> data, bool isFirstTime, int roleCfgId)
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		int value = PlayerInfoModel.Instance.GetId().Value;
		ITowerDefensePhantomDataOwner ownerData = instance.GetOwnerData(value, roleCfgId);
		if (isFirstTime)
		{
			if (ownerData == null || ownerData.PhantomId == 0)
			{
				foreach (PhantomSmallItemGrid datum in data)
				{
					ITowerDefensePhantomIconItemData towerDefensePhantomIconItemData = datum.Data as ITowerDefensePhantomIconItemData;
					if (!towerDefensePhantomIconItemData.IsOccupied && !towerDefensePhantomIconItemData.IsLocked)
					{
						instance.CurrentSelfPhantomIdInUiTemp = towerDefensePhantomIconItemData.ConfigId;
						break;
					}
				}
			}
			else
			{
				instance.CurrentSelfPhantomIdInUiTemp = ownerData.PhantomId;
			}
		}
		foreach (PhantomSmallItemGrid datum2 in data)
		{
			ITowerDefensePhantomIconItemData towerDefensePhantomIconItemData2 = datum2.Data as ITowerDefensePhantomIconItemData;
			towerDefensePhantomIconItemData2.IsChosen = instance.CurrentSelfPhantomIdInUiTemp == towerDefensePhantomIconItemData2.ConfigId;
		}
	}

	public bool CheckSelfPhantomCancelAble(int roleCfgId)
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		int value = PlayerInfoModel.Instance.GetId().Value;
		ITowerDefensePhantomDataOwner ownerData = instance.GetOwnerData(value, roleCfgId);
		if (ownerData != null && ownerData.PhantomId != 0)
		{
			return instance.CurrentSelfPhantomIdInUiTemp == ownerData.PhantomId;
		}
		return false;
	}

	public List<ITowerDefensePhantomSkillItemData> BuildPhantomSkillLayoutData()
	{
		List<ITowerDefensePhantomSkillItemData> list = new List<ITowerDefensePhantomSkillItemData>();
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		ITowerDefensePhantomConfig towerDefensePhantomConfig = instance.PhantomConfigCache[instance.CurrentSelfPhantomIdInUiTemp];
		for (int i = 0; i < towerDefensePhantomConfig.SkillDataList.Count; i++)
		{
			ITowerDefensePhantomConfigSkillData towerDefensePhantomConfigSkillData = towerDefensePhantomConfig.SkillDataList[i];
			list.Add(new TowerDefensePhantomSkillItemData
			{
				SkillTextId = towerDefensePhantomConfigSkillData.Name,
				DescriptionTextId = towerDefensePhantomConfigSkillData.Description,
				DescriptionArgs = new List<string>(PhantomBattleConfig.Instance.GetPhantomSkillDescExByPhantomSkillIdAndQuality(towerDefensePhantomConfigSkillData.PhantomSkill, 5)),
				Level = (i + 1).ToString()
			});
		}
		return list;
	}

	public ITowerDefensePhantomOtherData BuildPhantomOtherData()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		InstanceDungeonEntranceModel instance2 = InstanceDungeonEntranceModel.Instance;
		ITowerDefensePhantomConfig towerDefensePhantomConfig = instance.PhantomConfigCache[instance.CurrentSelfPhantomIdInUiTemp];
		if (towerDefensePhantomConfig == null)
		{
			return null;
		}
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(CheckIsInMatch() ? instance2.GetMatchingId() : instance2.SelectInstanceId, true);
		TowerDefensePhantomOtherData towerDefensePhantomOtherData = new TowerDefensePhantomOtherData
		{
			NameTextId = towerDefensePhantomConfig.PhantomNameTextId,
			TypeIconPath = towerDefensePhantomConfig.TypeIconPath,
			TypeTextId = towerDefensePhantomConfig.PhantomTypeTextId
		};
		int isLocked;
		if (config.HasValue)
		{
			TowerDefenceInstance value = config.Value;
			isLocked = ((Array.IndexOf(value.OptionalBuff(), instance.CurrentSelfPhantomIdInUiTemp) < 0) ? 1 : 0);
		}
		else
		{
			isLocked = 1;
		}
		towerDefensePhantomOtherData.IsLocked = (byte)isLocked != 0;
		return towerDefensePhantomOtherData;
	}

	public PhantomSmallItemGrid BuildPhantomIconInBattleData()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefencePhantomById.GetConfig(TowerDefenseModel.Instance.GetCurrentPhantomIdInBattle(), true);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			TowerDefencePhantom valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.PhantomItemId;
		}
		int? num2 = num;
		return new PhantomSmallItemGrid
		{
			Data = num2,
			PhantomId = num2
		};
	}

	public List<ITowerDefensePhantomSkillItemInBattleData> BuildPhantomSkillInBattleLayoutData()
	{
		List<ITowerDefensePhantomSkillItemInBattleData> list = new List<ITowerDefensePhantomSkillItemInBattleData>();
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		List<ITowerDefensePhantomConfigSkillData> currentPhantomSkillCfgListInBattle = instance.GetCurrentPhantomSkillCfgListInBattle();
		int currentPhantomLevelInBattle = instance.GetCurrentPhantomLevelInBattle();
		int num = currentPhantomLevelInBattle - 1;
		bool flag = CheckInBossRushInstance();
		bool flag2 = currentPhantomLevelInBattle >= currentPhantomSkillCfgListInBattle.Count;
		for (int i = 0; i < currentPhantomSkillCfgListInBattle.Count; i++)
		{
			if (!(!flag | flag2) || i == num)
			{
				ITowerDefensePhantomConfigSkillData towerDefensePhantomConfigSkillData = currentPhantomSkillCfgListInBattle[i];
				list.Add(new TowerDefensePhantomSkillItemInBattleData
				{
					Skill = towerDefensePhantomConfigSkillData.Name,
					Description = towerDefensePhantomConfigSkillData.Description,
					DescriptionArgs = new List<string>(PhantomBattleConfig.Instance.GetPhantomSkillDescExByPhantomSkillIdAndQuality(towerDefensePhantomConfigSkillData.PhantomSkill, 5)),
					IsUnlock = (currentPhantomLevelInBattle > i),
					IsCurrent = (i == num)
				});
			}
		}
		return list;
	}

	public int GetCurrentPhantomItemIdInBattle()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefencePhantomById.GetConfig(TowerDefenseModel.Instance.GetCurrentPhantomIdInBattle(), true);
		if (!config.HasValue)
		{
			return 0;
		}
		TowerDefencePhantom valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.PhantomItemId;
	}

	public string GetCurrentPhantomQualitySpritePathInBattle()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomItemByItemId.GetConfig(GetCurrentPhantomItemIdInBattle(), true);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			PhantomItem valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.QualityId;
		}
		InventoryDefine.EQuality key = (InventoryDefine.EQuality)num;
		if (!TowerDefenceDefine.inBattleQualitySpriteKey.TryGetValue(key, out string value))
		{
			return "";
		}
		return UiResourceConfig.Instance?.GetResourcePath(value) ?? "";
	}

	public string? GetNextLevelUnlockDescriptionInBattle()
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		List<ITowerDefensePhantomConfigSkillData> currentPhantomSkillCfgListInBattle = instance.GetCurrentPhantomSkillCfgListInBattle();
		int currentPhantomLevelInBattle = instance.GetCurrentPhantomLevelInBattle();
		if (currentPhantomLevelInBattle < 0 || currentPhantomLevelInBattle >= currentPhantomSkillCfgListInBattle.Count)
		{
			return null;
		}
		return currentPhantomSkillCfgListInBattle[currentPhantomLevelInBattle].UnlockDescription;
	}

	public string BuildCurrentPhantomNameTextIdInBattle()
	{
		return TowerDefenseModel.Instance.GetCurrentPhantomNameTextId();
	}

	public IActivityRewardViewData BuildPreviewRewardData()
	{
		return TowerDefenseModel.Instance.GetPreviewRewardData();
	}

	public List<TItem> BuildPhantomForInstanceDungeonEntranceData(int instanceId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(instanceId, true);
		if (!config.HasValue)
		{
			return list;
		}
		TowerDefenceInstance value = config.Value;
		int[] array = value.OptionalBuff();
		for (int i = 0; i < array.Length; i++)
		{
			Nullable config2 = ConfigTowerDefencePhantomById.GetConfig(array[i], true);
			if (config2.HasValue)
			{
				TowerDefencePhantom value2 = config2.Value;
				InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(value2.PhantomItemId, 0);
				list.Add(new TItem(itemData, 0));
			}
		}
		return list;
	}

	public TowerDefenseRecommendLevel BuildRecommendLevelForInstanceDungeonEntranceData(int instanceId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenseRecommendLevel towerDefenseRecommendLevel = new TowerDefenseRecommendLevel
		{
			TextId = "RecommendLevel"
		};
		Nullable config = ConfigInstanceDungeonById.GetConfig(instanceId, true);
		int level;
		if (!config.HasValue)
		{
			level = 0;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			level = valueOrDefault.RecommendLevel().GetValueOrDefault(1, 0);
		}
		towerDefenseRecommendLevel.Level = level;
		return towerDefenseRecommendLevel;
	}

	public string BuildTotalScoreContent()
	{
		int totalScore = TowerDefenseModel.Instance.PhantomMessageCache.TotalScore;
		return totalScore.ToString();
	}

	public ITowerDefenseTipsContentInBattle BuildPhantomTipsInBattleData()
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		List<ITowerDefensePhantomConfigSkillData> currentPhantomSkillCfgListInBattle = instance.GetCurrentPhantomSkillCfgListInBattle();
		int currentPhantomLevelInBattle = instance.GetCurrentPhantomLevelInBattle();
		ITowerDefensePhantomConfigSkillData towerDefensePhantomConfigSkillData = currentPhantomSkillCfgListInBattle[currentPhantomLevelInBattle - 1];
		return new TowerDefenseTipsContentInBattle
		{
			TitleTextId = towerDefensePhantomConfigSkillData.Name,
			PhantomTextId = towerDefensePhantomConfigSkillData.Name,
			Level = currentPhantomLevelInBattle,
			DescTextId = towerDefensePhantomConfigSkillData.Description,
			DescArgs = instance.GetCurrentPhantomSkillDescriptionArgsInBattle()
		};
	}

	public string BuildTeamPhantomIconData(int playerId, int roleCfgId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ITowerDefensePhantomDataOwner ownerData = TowerDefenseModel.Instance.GetOwnerData(playerId, roleCfgId);
		if (ownerData == null)
		{
			return null;
		}
		int phantomId = ownerData.PhantomId;
		if (phantomId <= 0)
		{
			return null;
		}
		Nullable config = ConfigTowerDefencePhantomById.GetConfig(phantomId, true);
		if (!config.HasValue)
		{
			return null;
		}
		TowerDefencePhantom value = config.Value;
		Nullable config2 = ConfigPhantomItemByItemId.GetConfig(value.PhantomItemId, true);
		if (!config2.HasValue)
		{
			return null;
		}
		PhantomItem valueOrDefault = config2.GetValueOrDefault();
		return valueOrDefault.IconMiddle;
	}

	private List<IRewardExploreConfirmButton> BuildRewardButtonList(int recordScore)
	{
		RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_ButtonTextExit_Text",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = false,
			OnClickedCallback = RewardViewLeftClickCallback
		};
		RewardExploreConfirmButtonData rewardExploreConfirmButtonData = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "TowerDefence_Restart",
			DescriptionTextId = "TowerDefence_GPint"
		};
		int num = 1;
		List<object> list = new List<object>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<object> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = recordScore;
		rewardExploreConfirmButtonData.DescriptionArgs = list;
		rewardExploreConfirmButtonData.IsTimeDownCloseView = false;
		rewardExploreConfirmButtonData.IsClickedCloseView = false;
		rewardExploreConfirmButtonData.OnClickedCallback = RewardViewRightClickCallback;
		RewardExploreConfirmButtonData item2 = rewardExploreConfirmButtonData;
		return new List<IRewardExploreConfirmButton> { item, item2 };
	}

	public List<int> BuildPhantomIdListByOwnRoleCfgIdList(List<int> roleCfgIdList)
	{
		List<int> list = new List<int>();
		if (CheckInUiFlow())
		{
			TowerDefenseModel instance = TowerDefenseModel.Instance;
			int value = PlayerInfoModel.Instance.GetId().Value;
			foreach (int roleCfgId in roleCfgIdList)
			{
				ITowerDefensePhantomDataOwner ownerData = instance.GetOwnerData(value, roleCfgId);
				int item = 0;
				if (ownerData != null)
				{
					item = ownerData.PhantomId;
				}
				list.Add(item);
			}
		}
		return list;
	}

	public string? BuildInstanceCountDownTextParam(int instanceId)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(instanceId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)175, (ELogAuthor)65, "副本ID与塔防副本表不对应", new ReadOnlySpan<(string, object)>(("InstanceId", (object)instanceId)));
			return null;
		}
		Dictionary<int, ITowerDefenseParsedStageMessage> stageMapCache = instance.PhantomMessageCache.StageMapCache;
		TowerDefenceInstance value = config.Value;
		stageMapCache.TryGetValue(value.Id, out ITowerDefenseParsedStageMessage value2);
		if (value2 == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("InstanceId", instanceId);
			ref(string, object) reference = ref buffer[1];
			value = config.Value;
			reference = ("TowerDefenseInstanceId", value.Id);
			instance2.Error((ELogModule)175, (ELogAuthor)65, "指定塔防副本协议数据不存在", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		double num = (double)value2.UnlockTime * TimeUtil.Instance.Millisecond - TimeUtil.Instance.GetServerTime();
		if (num <= 0.0)
		{
			return "";
		}
		double num2 = Math.Max(num, TimeUtil.Instance.Minute);
		ETimeType value3 = (ETimeType)1;
		ETimeType value4 = (ETimeType)1;
		if (num2 > 86400.0)
		{
			value3 = (ETimeType)3;
			value4 = (ETimeType)3;
		}
		else if (num > 3600.0)
		{
			value3 = (ETimeType)2;
			value4 = (ETimeType)2;
		}
		return TimeUtil.Instance.GetCountDownDataFormat2(num2, value3, value4).CountDownText ?? "";
	}

	public string BuildInstanceCountDownText(int instanceId)
	{
		string text = BuildInstanceCountDownTextParam(instanceId);
		if (text == null)
		{
			return null;
		}
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("ActivityMowing_UnlockCondition", (string)null), new string[1] { text });
	}

	private int PhantomIconSorter(PhantomSmallItemGrid a, PhantomSmallItemGrid b)
	{
		ITowerDefensePhantomIconItemData towerDefensePhantomIconItemData = a.Data as ITowerDefensePhantomIconItemData;
		ITowerDefensePhantomIconItemData towerDefensePhantomIconItemData2 = b.Data as ITowerDefensePhantomIconItemData;
		if (towerDefensePhantomIconItemData.IsLocked == towerDefensePhantomIconItemData2.IsLocked)
		{
			return towerDefensePhantomIconItemData.ConfigId - towerDefensePhantomIconItemData2.ConfigId;
		}
		if (!towerDefensePhantomIconItemData.IsLocked)
		{
			return -1;
		}
		return 1;
	}

	public double GetTotalScoreProgress()
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		int maxScoreRewardThreshold = instance.GetMaxScoreRewardThreshold();
		if (maxScoreRewardThreshold <= 0)
		{
			return 0.0;
		}
		double val = (double)instance.PhantomMessageCache.TotalScore / (double)maxScoreRewardThreshold;
		return Math.Min(1.0, Math.Max(0.0, val));
	}

	private void SyncMatchingPhantomId()
	{
		if (!CheckInUiFlow() || !CheckIsInMatch())
		{
			return;
		}
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		MatchTeamInfo matchTeamInfo = InstanceDungeonModel.Instance.GetMatchTeamInfo();
		if (matchTeamInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (MatchPlayerInfo playerInfo in matchTeamInfo.PlayerInfos)
		{
			int playerId = playerInfo.PlayerId;
			foreach (MatchRoleInfo item in playerInfo.RoleInfo)
			{
				int roleId = item.RoleId;
				int towerDefencePhantomId = item.TowerDefencePhantomId;
				bool flag = CheckIsSelf(playerId);
				ITowerDefensePhantomDataOwner towerDefensePhantomDataOwner = instance.PhantomOwnerDataList[num++];
				towerDefensePhantomDataOwner.PlayerId = playerId;
				towerDefensePhantomDataOwner.IsSelf = flag;
				towerDefensePhantomDataOwner.RoleCfgId = roleId;
				towerDefensePhantomDataOwner.RoleSkinId = item.RoleSkinId;
				towerDefensePhantomDataOwner.PhantomId = towerDefencePhantomId;
				if (flag)
				{
					instance.RoleCfgId2PhantomIdMapCache[roleId] = towerDefencePhantomId;
				}
			}
		}
		for (int i = num; i < 3; i++)
		{
			instance.ResetPhantomOwnerDataByIndex(i);
			Log.Instance.Error((ELogModule)175, (ELogAuthor)65, "同步匹配数据时，队伍不足3人，所以将不足的数据重置", new ReadOnlySpan<(string, object)>(("第几个角色是空缺", (object)i)));
		}
	}

	private void SyncEditBattleTeamModelToOwnerData()
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		BattleTeamModel instance2 = BattleTeamModel.Instance;
		for (int i = 0; i < 3; i++)
		{
			BattleRoleSlotData slot = instance2.GetSlot(i + 1);
			if (slot != null)
			{
				BattleRoleData roleData = slot.RoleData;
				ITowerDefensePhantomDataOwner towerDefensePhantomDataOwner = instance.PhantomOwnerDataList[i];
				if (roleData != null)
				{
					towerDefensePhantomDataOwner.PlayerId = roleData.PlayerId;
					towerDefensePhantomDataOwner.IsSelf = roleData.IsSelf;
					towerDefensePhantomDataOwner.RoleCfgId = roleData.ConfigId;
					towerDefensePhantomDataOwner.RoleSkinId = roleData.SkinId;
					towerDefensePhantomDataOwner.PhantomId = instance.RoleCfgId2PhantomIdMapCache.GetValueOrDefault(roleData.ConfigId, 0);
					continue;
				}
			}
			instance.ResetPhantomOwnerDataByIndex(i);
		}
	}

	private void OpenInBattleTipImplement()
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		bool flag = CollectionExtensions.GetValueOrDefault(key: instance.GetCurrentPhantomIdInBattle(), dictionary: instance.PhantomMessageCache.OwnPhantomInBattleNewLevelUpFlagCache, defaultValue: false);
		if (!UiManager.Instance.IsViewOpen(EUiViewName.TowerDefenseInBattleTips) & flag)
		{
			UiManager.Instance.OpenView(EUiViewName.TowerDefenseInBattleTips);
		}
	}

	[AsyncStateMachine(typeof(_003CEnterTowerDefense_003Ed__40))]
	public UniTask<bool> EnterTowerDefense()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterTowerDefense_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterTowerDefense_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestScoreReward(IReadOnlyList<int> rewardIds)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (rewardIds.Count == 0)
		{
			return;
		}
		TowerDefenceScoreRewardRequest val = TowerDefenceScoreRewardRequest.Create();
		TowerDefenseModel model = TowerDefenseModel.Instance;
		foreach (int rewardId in rewardIds)
		{
			val.Ids.Add(rewardId);
		}
		UniTaskExtensions.ContinueWith<IMessage>(Net.Instance.CallAsync((ERequestMessageId)27446, (IMessage)(object)val, 0), (Action<IMessage>)((IMessage msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			TowerDefenceScoreRewardResponse val2 = (TowerDefenceScoreRewardResponse)msg;
			if (val2 != null && (int)val2.ErrorCode == 0)
			{
				foreach (int rewardId2 in rewardIds)
				{
					model.PhantomMessageCache.UpdateByScoreRewardRequest(rewardId2);
				}
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, model.GetPreviewRewardData());
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, model.PhantomMessageCache.Id);
			}
		}));
	}

	public void RequestInstanceReward(IReadOnlyList<int> instanceIds)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (instanceIds.Count == 0)
		{
			return;
		}
		TowerDefenceInstanceRewardRequest val = TowerDefenceInstanceRewardRequest.Create();
		TowerDefenseModel model = TowerDefenseModel.Instance;
		foreach (int instanceId in instanceIds)
		{
			val.Ids.Add(instanceId);
		}
		UniTaskExtensions.ContinueWith<IMessage>(Net.Instance.CallAsync((ERequestMessageId)21808, (IMessage)(object)val, 0), (Action<IMessage>)((IMessage msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			TowerDefenceInstanceRewardResponse val2 = (TowerDefenceInstanceRewardResponse)msg;
			if (val2 != null && (int)val2.ErrorCode == 0)
			{
				foreach (int instanceId2 in instanceIds)
				{
					model.PhantomMessageCache.UpdateByInstanceRewardRequest(instanceId2);
				}
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, model.GetPreviewRewardData());
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, model.PhantomMessageCache.Id);
			}
		}));
	}

	[AsyncStateMachine(typeof(_003CRequestSelfRankData_003Ed__43))]
	public UniTask RequestSelfRankData(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSelfRankData_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSelfRankData_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRankList_003Ed__44))]
	public UniTask RequestRankList(int levelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRankList_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.levelId = levelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRankList_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestRankShowName(bool isShowName, Action callback = null)
	{
		TowerDefenceRankShowNameRequest val = TowerDefenceRankShowNameRequest.Create();
		val.ShowName = isShowName;
		Net.Instance.Call((ERequestMessageId)29068, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			TowerDefenceRankShowNameResponse val2 = (TowerDefenceRankShowNameResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15681);
				}
				else
				{
					callback?.Invoke();
				}
			}
		}), 0);
	}

	private void OnActivityInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TowerDefenceInfoUpdateNotify val = (TowerDefenceInfoUpdateNotify)msg;
		if (val.ActivityInfo != null)
		{
			TowerDefenseModel instance = TowerDefenseModel.Instance;
			instance.PhantomMessageCache.ParseTowerDefenseActivityData(val.ActivityInfo);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, instance.PhantomMessageCache.Id);
			EventSystem.Instance.Emit(EEventName.TowerDefenseOnActivityInfoUpdateNotify);
		}
	}

	private void OnInstanceInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TowerDefenceInstanceInfoUpdateNotify val = (TowerDefenceInstanceInfoUpdateNotify)msg;
		TowerDefenseModel.Instance.PhantomMessageCache.ParseTowerDefenseInstanceDataList((IEnumerable<TowerDefenceInstanceInfo>)val.InstanceInfos, isFull: false);
		EventSystem.Instance.Emit(EEventName.TowerDefenseOnInstanceInfoUpdateNotify);
	}

	private void OnPhantomInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TowerDefencePhantomInfoUpdateNotify val = (TowerDefencePhantomInfoUpdateNotify)msg;
		TowerDefenseModel.Instance.PhantomMessageCache.ParseTowerDefenseOwnPhantomDataList((IEnumerable<TowerDefencePhantomInfo>)val.Phantoms);
		EventSystem.Instance.Emit(EEventName.TowerDefenseOnPhantomInfoUpdateNotify);
		OpenInBattleTipImplement();
	}

	private void OnTowerDefenseBattleEndNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TowerDefenceEndNotify val = (TowerDefenceEndNotify)msg;
		if (GameModeModel.Instance.WorldDoneAndLoadingClosed)
		{
			HandleEndNotifyImplement(val);
		}
		else
		{
			TowerDefenseModel.Instance.DelayedEndNotify = val;
		}
	}

	private void OnEnterInstNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TowerDefenceEnterInstNotify val = (TowerDefenceEnterInstNotify)msg;
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		instance.ResetPhantomOwnerDataList();
		for (int i = 0; i < val.RoleList.Count; i++)
		{
			TowerDefenceRoleInfo val2 = val.RoleList[i];
			ITowerDefensePhantomDataOwner towerDefensePhantomDataOwner = instance.PhantomOwnerDataList[i];
			TowerDefencePhantomInfo phantom = val2.Phantom;
			int id = phantom.Id;
			towerDefensePhantomDataOwner.RoleCfgId = val2.RoleId;
			towerDefensePhantomDataOwner.PhantomId = id;
			instance.PhantomMessageCache.OwnPhantomInBattleDataCache[id] = phantom;
		}
		BattleUiModel.Instance.RegisterTopPanelHook(new TowerDefenseTopHudHook());
	}

	private void OnRoleReviveNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		TowerDefenceRoleReviveNotify notify = (TowerDefenceRoleReviveNotify)msg;
		long targetTime = notify.ReviveTime;
		double serverStopTimeStamp = TimeUtil.Instance.GetServerStopTimeStamp();
		double total = TimeUtil.Instance.SetTimeSecond((double)targetTime - serverStopTimeStamp);
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(total + 0.5);
		if (!string.IsNullOrEmpty(remainTimeDataFormat.CountDownText))
		{
			if (CheckIsSelf(notify.PlayerId))
			{
				GenericPromptController.Instance.ShowPromptByCode("TowerDefenceRoleDie", remainTimeDataFormat.CountDownText);
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("TowerDefencePlayerDie", remainTimeDataFormat.CountDownText);
			}
		}
		TowerDefenseModel model = TowerDefenseModel.Instance;
		TimerHandle handle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float num) =>
		{
			double serverStopTimeStamp2 = TimeUtil.Instance.GetServerStopTimeStamp();
			if (serverStopTimeStamp2 >= (double)targetTime)
			{
				EventSystem.Instance.Emit<int, int, float?, float?>(EEventName.OnRefreshFormationCooldownExternalInBattleView, notify.PlayerId, notify.RoleId, null, null);
				model.TryRemoveTimerInBattle(notify.PlayerId, notify.RoleId);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnRefreshFormationCooldownExternalInBattleView, notify.PlayerId, notify.RoleId, (float?)(float)TimeUtil.Instance.SetTimeSecond((double)targetTime - serverStopTimeStamp2), (float?)(float)total);
			}
		}), 100f, 1f, (Stat)null, (string)null, true);
		model.TryAddTimerInBattle(handle, notify.PlayerId, notify.RoleId);
	}

	private void OnPlayerReviveNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected Obj, but got Unknown
		TowerDefencePlayerReviveNotify notify = (TowerDefencePlayerReviveNotify)msg;
		long targetTime = MathUtils.Instance.LongToNumber(notify.ReviveTime);
		double serverStopTimeStamp = TimeUtil.Instance.GetServerStopTimeStamp();
		double total = TimeUtil.Instance.SetTimeSecond((double)targetTime - serverStopTimeStamp);
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(0.5 + TimeUtil.Instance.SetTimeSecond((double)targetTime - serverStopTimeStamp));
		if (CheckIsSelf(notify.PlayerId))
		{
			TowerDefenseModel.Instance.SelfReviveTargetTimestampForUi = MathUtils.Instance.LongToNumber(notify.ReviveTime);
		}
		else if (!string.IsNullOrEmpty(remainTimeDataFormat.CountDownText))
		{
			int num = OnlineModel.Instance.GetCurrentTeamListById(notify.PlayerId)?.PlayerNumber ?? 0;
			GenericPromptController.Instance.ShowPromptByCode("TowerDefencePlayerRoleDie", num, remainTimeDataFormat.CountDownText);
		}
		TowerDefenseModel model = TowerDefenseModel.Instance;
		model.TryRemoveTimerInBattle(notify.PlayerId);
		Dictionary<int, FormationItemData> dictionary = BattleUiModel.Instance.FormationPanelData?.PositionItemMap;
		if (dictionary == null)
		{
			return;
		}
		foreach (FormationItemData itemData in dictionary.Values)
		{
			if (itemData.PlayerId != notify.PlayerId)
			{
				continue;
			}
			TimerHandle handle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float num2) =>
			{
				double serverStopTimeStamp2 = TimeUtil.Instance.GetServerStopTimeStamp();
				if (serverStopTimeStamp2 >= (double)targetTime)
				{
					EventSystem.Instance.Emit<int, int, float?, float?>(EEventName.OnRefreshFormationCooldownExternalInBattleView, notify.PlayerId, 0, null, null);
					model.TryRemoveTimerInBattle(notify.PlayerId, itemData.RoleId);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.OnRefreshFormationCooldownExternalInBattleView, notify.PlayerId, 0, (float?)(float)TimeUtil.Instance.SetTimeSecond((double)targetTime - serverStopTimeStamp2), (float?)(float)total);
				}
			}), 100f, 1f, (Stat)null, (string)null, true);
			model.TryAddTimerInBattle(handle, notify.PlayerId, itemData.RoleId);
		}
	}

	public void HandleOnClickReward()
	{
		UiManager.Instance.OpenView(EUiViewName.TowerDefenseRewardView, TowerDefenseModel.Instance.GetPreviewRewardData(), (bool success, int viewId) =>
		{
			EUiViewName viewName = (UiManager.Instance.IsViewOpen(EUiViewName.TowerDefenseLevelView) ? EUiViewName.TowerDefenseLevelView : EUiViewName.CommonActivityView);
			if (UiManager.Instance.IsViewOpen(viewName))
			{
				UiManager.Instance.GetViewByName(viewName)?.AddChildViewById(viewId);
			}
		});
	}

	private void HandleBeforeConfirmQuickRoleSelect()
	{
		if (CheckInUiFlow())
		{
			SyncEditBattleTeamModelToOwnerData();
			EventSystem.Instance.Emit(EEventName.TowerDefensePhantomChanged);
		}
	}

	private void HandleOnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
	}

	private void HandleEnterInstanceDungeon()
	{
		if (CheckInInstanceDungeon())
		{
			EventSystem.Instance.Emit(EEventName.TowerDefenseShowInBattleView, p1: true);
		}
	}

	private void HandleLeaveInstanceDungeon()
	{
		TowerDefenseModel.Instance.ResetTimerCacheInBattle();
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.BattleView);
		if (viewByName != null)
		{
			(viewByName as BattleView).ResetFormationCooldownExternal();
		}
		EventSystem.Instance.Emit(EEventName.TowerDefenseShowInBattleView, p1: false);
	}

	private void HandleLeaveInstanceExternalConfirm()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckInInstanceDungeon())
		{
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), (Action<bool>)((bool task) =>
		{
			if (UiManager.Instance.IsViewShow(EUiViewName.ExploreRewardView))
			{
				UiManager.Instance.CloseView(EUiViewName.ExploreRewardView);
			}
			TowerDefenseModel instance = TowerDefenseModel.Instance;
			instance.IsNeedShowMainView = true;
			instance.ResetAllCache();
		}));
	}

	private void RewardViewLeftClickCallback(int buttonIndex)
	{
		RequestChallengeQuit();
	}

	private void RewardViewRightClickCallback(int buttonIndex)
	{
		HandleSettleViewRestart(buttonIndex);
	}

	public void HandleSettleViewExit()
	{
		TowerDefenseModel.Instance.IsNeedShowMainView = true;
		InstanceDungeonModel.Instance.LastEnterRoleList = null;
		if (UiManager.Instance.IsViewShow(EUiViewName.ExploreRewardView))
		{
			UiManager.Instance.CloseView(EUiViewName.ExploreRewardView);
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.TowerDefenseSettleView))
		{
			UiManager.Instance.CloseView(EUiViewName.TowerDefenseSettleView);
		}
		TowerDefenseModel.Instance.ResetAllCache();
	}

	public void RequestChallengeQuit()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenceChallengeQuitRequest val = TowerDefenceChallengeQuitRequest.Create();
		UniTaskExtensions.ContinueWith<IMessage>(Net.Instance.CallAsync((ERequestMessageId)17582, (IMessage)(object)val, 0), (Action<IMessage>)((IMessage msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			TowerDefenceChallengeQuitResponse val2 = (TowerDefenceChallengeQuitResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26714);
				}
				else
				{
					HandleSettleViewExit();
				}
			}
		}));
	}

	public void HandleSettleViewRestart(int buttonIndex = 0)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (TowerDefenseModel.Instance.GetOrCreateParsedTowerDefenseMsg().CheckIfClose())
		{
			GenericPromptController.Instance.ShowPromptByCode("TowerDefenceActivityEnd");
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			InstanceDungeonEntranceController.Instance.SettleViewButtonSuccessOnMultiCallBack(buttonIndex);
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon(), (Action<bool>)((bool task) =>
		{
			if (UiManager.Instance.IsViewShow(EUiViewName.ExploreRewardView))
			{
				UiManager.Instance.CloseView(EUiViewName.ExploreRewardView);
			}
		}));
	}

	private void HandleBattleScoreChanged(int scoreId, int scoreValue)
	{
		CheckInInstanceDungeon();
	}

	private void HandleOnBeforeDestroyInstanceDungeonEntranceView()
	{
		CheckInUiFlow();
		SetIsUiFlowOpen(value: false);
	}

	private void HandleOnRefreshEditBattleRoleSlotData(ERefreshRoleSlotReason reason)
	{
		if (!CheckInUiFlow())
		{
			return;
		}
		if (CheckIsInMatch())
		{
			SyncMatchingPhantomId();
		}
		else
		{
			if (reason == ERefreshRoleSlotReason.ChangeTeamOffline)
			{
				TowerDefenseModel.Instance.RoleCfgId2PhantomIdMapCache.Clear();
			}
			SyncEditBattleTeamModelToOwnerData();
		}
		EventSystem.Instance.Emit(EEventName.TowerDefensePhantomChanged);
	}

	private void HandleTowerDefenseSelfPhantomConfirm(int roleCfgId)
	{
		SyncSelfTowerDefensePhantomId(roleCfgId);
		ResetCurrentTowerDefensePhantomIdInUiTemp();
	}

	private void HandleWorldDoneAndCloseLoading()
	{
		TryReopenLevelViewOnWorldReturn();
		if (CheckInInstanceDungeon())
		{
			TowerDefenseModel instance = TowerDefenseModel.Instance;
			if (instance.DelayedEndNotify != null)
			{
				HandleEndNotifyImplement(instance.DelayedEndNotify);
				instance.DelayedEndNotify = null;
			}
		}
	}

	private void TryReopenLevelViewOnWorldReturn()
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		if (!instance.IsNeedShowMainView)
		{
			return;
		}
		instance.IsNeedShowMainView = false;
		if (!instance.GetOrCreateParsedTowerDefenseMsg().CheckIfClose())
		{
			SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
			{
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				InstanceDungeonEntranceController.Instance.EnterEntrance(InstanceDungeonEntranceModel.Instance.EntranceId);
			});
			SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
		}
	}

	private void HandleCloseView(EUiViewName viewName, int ViewId)
	{
		if (CheckInUiFlow() && viewName == EUiViewName.BattleTeam2DView)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.TowerDefensePhantomView))
			{
				UiManager.Instance.CloseView(EUiViewName.TowerDefensePhantomView);
			}
			TowerDefenseModel.Instance.RoleCfgId2PhantomIdMapCache.Clear();
			if (!CheckActivityUnlockByMulti())
			{
				SetIsUiFlowOpen(value: false);
			}
		}
	}

	private void OnSelectInstanceIdChallenge(int instanceId)
	{
		TowerDefenseModel.Instance.SetLevelHasClickByInstanceId(instanceId);
	}

	public void SetCurrentTowerDefensePhantomIdInUiTemp(int id)
	{
		TowerDefenseModel.Instance.CurrentSelfPhantomIdInUiTemp = id;
	}

	public void ResetCurrentTowerDefensePhantomIdInUiTemp()
	{
		TowerDefenseModel.Instance.ResetCurrentPhantomIdInUiTempToFirstAvailable();
	}

	public void ToggleInBattleView()
	{
		EventSystem.Instance.Emit(EEventName.BattleUiToggleTowerDefenseInfoView);
	}

	public void ResetCurrentPhantomLevelUpFlag(int level)
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		int currentPhantomIdInBattle = instance.GetCurrentPhantomIdInBattle();
		int currentPhantomLevelInBattle = instance.GetCurrentPhantomLevelInBattle();
		instance.PhantomMessageCache.OwnPhantomInBattleNewLevelUpFlagCache[currentPhantomIdInBattle] = currentPhantomLevelInBattle > level;
	}

	public void TryReopenInBattleTip()
	{
		OpenInBattleTipImplement();
	}

	public void TryOpenPhantomViewByPlayerIdAndRoleId(int playerId, int roleId)
	{
		if (CheckIsSelf(playerId))
		{
			if (InstanceDungeonModel.Instance.GetPrewarPlayerReadyState(playerId))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("TowerDefence_PhantasmTips");
				return;
			}
			TowerDefensePhantomViewArgs param = new TowerDefensePhantomViewArgs
			{
				RoleCfgId = roleId
			};
			UiManager.Instance.OpenView(EUiViewName.TowerDefensePhantomView, param);
		}
	}

	public void SyncSelfTowerDefensePhantomId(int roleCfgId)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		int value = PlayerInfoModel.Instance.GetId().Value;
		ITowerDefensePhantomDataOwner ownerData = instance.GetOwnerData(value, roleCfgId);
		if (ownerData == null)
		{
			Log.Instance.Error((ELogModule)175, (ELogAuthor)65, "自己选择声骸后，找不到自己的OwnerData，声骸ID不进行同步", new ReadOnlySpan<(string, object)>(("roleCfgId", (object)roleCfgId)));
			return;
		}
		ownerData.PhantomId = instance.CurrentSelfPhantomIdInUiTemp;
		instance.RoleCfgId2PhantomIdMapCache[roleCfgId] = instance.CurrentSelfPhantomIdInUiTemp;
		if (CheckIsInMatch())
		{
			BattleTeamModel instance2 = BattleTeamModel.Instance;
			UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.MatchChangeRoleRequest(instance2.OwnRoleConfigIdList.Item1), (Action<bool>)((bool bSuccess) =>
			{
				if (bSuccess)
				{
					EventSystem.Instance.Emit(EEventName.TowerDefensePhantomChanged);
				}
			}));
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.TowerDefensePhantomChanged);
		}
	}

	private void HandleEndNotifyImplement(TowerDefenceEndNotify notify)
	{
		if (GameModeController.Instance.IsInInstance())
		{
			if (notify.Success && GameModeModel.Instance.IsMulti)
			{
				OpenTowerDefenseSuccessSettleView(notify);
			}
			else
			{
				OpenTowerDefenseSettleView(notify);
			}
			if (UiManager.Instance.IsViewOpen(EUiViewName.TowerDefenseInBattleTips))
			{
				UiManager.Instance.CloseView(EUiViewName.TowerDefenseInBattleTips);
			}
			EventSystem.Instance.Emit(EEventName.TowerDefenseOnTowerDefenseBattleEndNotify);
		}
	}

	public void OpenTowerDefenseResultView(TowerDefenceEndNotify notify)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefenceInstanceById.GetConfig(notify.InstId, true);
		if (!config.HasValue)
		{
			return;
		}
		TowerDefenceInstance value = config.Value;
		bool isDifficult = value.IsDifficult;
		string empty = string.Empty;
		string empty2 = string.Empty;
		int? recordRollingTo = null;
		List<IRewardExploreConfirmButton> list = BuildRewardButtonList(notify.MaxScore);
		if (isDifficult)
		{
			if (notify.Success)
			{
				empty = "TowerDefenceWinTime";
				empty2 = TimeUtil.Instance.GetTimeString(notify.PassTime);
			}
			else
			{
				empty = "TowerDefencelose";
				empty2 = string.Empty;
			}
			list[1].DescriptionTextId = "TowerDefenceBestTime";
			IRewardExploreConfirmButton rewardExploreConfirmButton = list[1];
			int num = 1;
			List<object> list2 = new List<object>(num);
			CollectionsMarshal.SetCount(list2, num);
			Span<object> span = CollectionsMarshal.AsSpan(list2);
			int index = 0;
			span[index] = TimeUtil.Instance.GetTimeString(notify.MinPassTime);
			rewardExploreConfirmButton.DescriptionArgs = list2;
		}
		else if (notify.Success)
		{
			empty = "MowingCurrentPoint";
			empty2 = string.Empty;
			recordRollingTo = notify.Score;
		}
		else
		{
			empty = "TowerDefencelose";
			empty2 = string.Empty;
		}
		ExploreRewardViewData data = new ExploreRewardViewData
		{
			ConfigId = (notify.Success ? 3018 : 3017),
			IsSuccess = notify.Success,
			ExploreRecordInfo = new RewardExploreRecordData
			{
				TitleTextId = empty,
				Record = empty2,
				RecordRollingTo = recordRollingTo,
				IsNewRecord = ((!isDifficult) ? (notify.Score >= notify.MaxScore && notify.Score != 0) : (notify.PassTime != 0 && notify.MinPassTime >= notify.PassTime))
			},
			ButtonInfoList = list
		};
		ItemRewardController.Instance.OpenExploreRewardViewNew(data);
	}

	public void OpenTowerDefenseSettleView(TowerDefenceEndNotify notify)
	{
		UiManager.Instance.OpenView(EUiViewName.TowerDefenseSettleView, notify);
	}

	private void OpenTowerDefenseSuccessSettleView(TowerDefenceEndNotify notify)
	{
		List<ISolarSpeedRolePanelData> list = new List<ISolarSpeedRolePanelData>();
		List<int> list2 = new List<int>();
		foreach (TowerDefenceRoleScoreInfo item3 in notify.BattleInfo)
		{
			int playerId = item3.PlayerId;
			int num = list2.IndexOf(playerId);
			int index;
			if (num != -1)
			{
				index = num;
			}
			else
			{
				index = list2.Count;
				list2.Add(playerId);
			}
			OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(playerId);
			bool flag = currentTeamListById?.IsSelf ?? false;
			List<ITowerDefenseRoleDescData> list3 = new List<ITowerDefenseRoleDescData>();
			foreach (TowerDefenceBattleScoreInfo score in item3.ScoreList)
			{
				TowerDefenseRoleDescData item = new TowerDefenseRoleDescData
				{
					Title = score.Id,
					Count = score.Score
				};
				list3.Add(item);
			}
			TowerDefenseRolePanelData item2 = new TowerDefenseRolePanelData
			{
				Rank = 0,
				PlayerId = playerId,
				IsAddButtonAvailable = (!flag && !FriendModel.Instance.IsMyFriend(playerId)),
				IsSelf = flag,
				BgPath = SolarSpeedDefine.rankBgPathMap[0],
				MedalColorHex = SolarSpeedDefine.medalColorHex[0],
				FxColorHex = SolarSpeedDefine.fxColorHex[0],
				PlayerIndexIconPath = (flag ? SolarSpeedDefine.playerIndexSelfIconMap[index] : SolarSpeedDefine.playerIndexIconMap[index]),
				NameText = (currentTeamListById?.PlayerName ?? string.Empty),
				IconData = new SolarSpeedRoleIconPanelData
				{
					IconPath = ((currentTeamListById == null) ? string.Empty : PersonalModel.Instance.GetPlayerHeadData(currentTeamListById.HeadId, needLog: false).GetRoleHeadIconCircle())
				},
				BestTitle = item3.Title,
				DescDataList = list3
			};
			list.Add(item2);
		}
		SolarSpeedResultViewData param = new SolarSpeedResultViewData
		{
			TitleId = "TowerDefenceSettlement01",
			RoleDataList = list,
			PanelType = () => new TowerDefenseRolePanel(),
			ConfirmClick = () =>
			{
				OpenTowerDefenseSettleView(notify);
			}
		};
		UiManager.Instance.OpenView(EUiViewName.SolarSpeedResultView, param);
	}

	public int GetLevelInBattle()
	{
		return TowerDefenseModel.Instance.GetCurrentPhantomLevelInBattle();
	}

	public string GetLevelContentInBattle()
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		if (instance.CheckCurrentActivityShowDifferent())
		{
			return ConfigMultiTextLang.GetLocalTextNew("TowerDefencewenhao", (string)null) ?? string.Empty;
		}
		return instance.GetCurrentPhantomLevelInBattle().ToString();
	}

	public ITowerDefensePhantomExp? GetExpDataInBattle()
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		if (instance.CheckCurrentActivityShowDifferent())
		{
			return null;
		}
		return instance.GetCurrentPhantomExpPairInBattle();
	}

	public float GetProgressInBattle()
	{
		ITowerDefensePhantomExp currentPhantomExpPairInBattle = TowerDefenseModel.Instance.GetCurrentPhantomExpPairInBattle();
		if (currentPhantomExpPairInBattle.Exp == 0.0)
		{
			return 0f;
		}
		if (currentPhantomExpPairInBattle.Threshold == 0.0)
		{
			return 1f;
		}
		return (float)(currentPhantomExpPairInBattle.Exp / currentPhantomExpPairInBattle.Threshold);
	}

	public bool GetIsFirstOpen()
	{
		return TowerDefenseModel.Instance.GetOrCreateParsedTowerDefenseMsg().GetIfFirstOpen();
	}

	public string GetActivitySubViewTitle()
	{
		return TowerDefenseModel.Instance.GetOrCreateParsedTowerDefenseMsg().GetTitle();
	}

	public Activity GetActivityCfg()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return TowerDefenseModel.Instance.GetOrCreateParsedTowerDefenseMsg().LocalConfig.Value;
	}

	public List<TItem> GetActivityPreviewReward()
	{
		return TowerDefenseModel.Instance.GetOrCreateParsedTowerDefenseMsg().GetPreviewReward();
	}

	public EUiViewName? TryGetReviveViewName()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.ExploreRewardView))
		{
			return null;
		}
		return EUiViewName.TowerDefenceReviveView;
	}

	public SceneTeamItem GetCurrentSceneTeamItem()
	{
		return SceneTeamModel.Instance.GetCurrentTeamItem;
	}

	public List<SceneTeamItem> GetAllOwnSceneTeamItems()
	{
		return SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true);
	}

	public int GetSuitableStageId()
	{
		return TowerDefenseModel.Instance.PhantomMessageCache.GetSuitableStageId();
	}

	public bool CheckStageUnlockById(int id)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(id);
		if (!towerDefenseConfigById.HasValue)
		{
			return false;
		}
		TowerDefenceInstance value = towerDefenseConfigById.Value;
		if (value.BossRush)
		{
			return CheckAllPrerequisiteStagesPassed();
		}
		if (!IsStageTimeReachedById(id))
		{
			return false;
		}
		value = towerDefenseConfigById.Value;
		if (value.Difficulty == 1)
		{
			return true;
		}
		value = towerDefenseConfigById.Value;
		int sameGroupNormalStageId = GetSameGroupNormalStageId(value.GroupId);
		if (sameGroupNormalStageId <= 0)
		{
			return true;
		}
		return CheckStagePassedById(sameGroupNormalStageId);
	}

	public bool IsStageTimeReachedById(int id)
	{
		return TowerDefenseModel.Instance.PhantomMessageCache.IsStageUnlockedByTowerDefenseInstanceId(id);
	}

	public bool CheckStageSelectableById(int id)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(id);
		if (!towerDefenseConfigById.HasValue)
		{
			return false;
		}
		TowerDefenceInstance value = towerDefenseConfigById.Value;
		if (value.BossRush)
		{
			return CheckStageUnlockById(id);
		}
		value = towerDefenseConfigById.Value;
		int sameGroupNormalStageId = GetSameGroupNormalStageId(value.GroupId);
		if (sameGroupNormalStageId <= 0)
		{
			return IsStageTimeReachedById(id);
		}
		return IsStageTimeReachedById(sameGroupNormalStageId);
	}

	public int GetSameGroupNormalStageId(int groupId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		List<ITowerDefenseParsedStageMessage> stageListCache = TowerDefenseModel.Instance.PhantomMessageCache.StageListCache;
		if (stageListCache == null)
		{
			return 0;
		}
		foreach (ITowerDefenseParsedStageMessage item in stageListCache)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(item.Id);
			if (!towerDefenseConfigById.HasValue)
			{
				continue;
			}
			TowerDefenceInstance value = towerDefenseConfigById.Value;
			if (value.BossRush)
			{
				continue;
			}
			value = towerDefenseConfigById.Value;
			if (value.GroupId == groupId)
			{
				value = towerDefenseConfigById.Value;
				if (value.Difficulty == 1)
				{
					return item.Id;
				}
			}
		}
		return 0;
	}

	public bool CheckAllPrerequisiteStagesPassed()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		List<ITowerDefenseParsedStageMessage> stageListCache = TowerDefenseModel.Instance.PhantomMessageCache.StageListCache;
		if (stageListCache == null)
		{
			return false;
		}
		foreach (ITowerDefenseParsedStageMessage item in stageListCache)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(item.Id);
			if (!towerDefenseConfigById.HasValue)
			{
				continue;
			}
			TowerDefenceInstance value = towerDefenseConfigById.Value;
			if (!value.BossRush)
			{
				value = towerDefenseConfigById.Value;
				if (value.Difficulty == 1 && !CheckStagePassedById(item.Id))
				{
					return false;
				}
			}
		}
		return true;
	}

	public int GetSameGroupHardStageId(int groupId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		List<ITowerDefenseParsedStageMessage> stageListCache = TowerDefenseModel.Instance.PhantomMessageCache.StageListCache;
		if (stageListCache == null)
		{
			return 0;
		}
		foreach (ITowerDefenseParsedStageMessage item in stageListCache)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(item.Id);
			if (!towerDefenseConfigById.HasValue)
			{
				continue;
			}
			TowerDefenceInstance value = towerDefenseConfigById.Value;
			if (value.BossRush)
			{
				continue;
			}
			value = towerDefenseConfigById.Value;
			if (value.GroupId == groupId)
			{
				value = towerDefenseConfigById.Value;
				if (value.Difficulty != 1)
				{
					return item.Id;
				}
			}
		}
		return 0;
	}

	public int GetLatestUnlockedGroupId()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		List<ITowerDefenseParsedStageMessage> stageListCache = TowerDefenseModel.Instance.PhantomMessageCache.StageListCache;
		if (stageListCache == null)
		{
			return 0;
		}
		int result = 0;
		foreach (ITowerDefenseParsedStageMessage item in stageListCache)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(item.Id);
			if (!towerDefenseConfigById.HasValue)
			{
				continue;
			}
			TowerDefenceInstance value = towerDefenseConfigById.Value;
			if (!value.BossRush)
			{
				value = towerDefenseConfigById.Value;
				if (value.Difficulty == 1 && IsStageTimeReachedById(item.Id))
				{
					value = towerDefenseConfigById.Value;
					result = value.GroupId;
				}
			}
		}
		return result;
	}

	public int GetLastBossRushStageId()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		List<ITowerDefenseParsedStageMessage> stageListCache = TowerDefenseModel.Instance.PhantomMessageCache.StageListCache;
		if (stageListCache == null)
		{
			return 0;
		}
		int result = 0;
		foreach (ITowerDefenseParsedStageMessage item in stageListCache)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(item.Id);
			if (towerDefenseConfigById.HasValue)
			{
				TowerDefenceInstance value = towerDefenseConfigById.Value;
				if (value.BossRush)
				{
					result = item.Id;
				}
			}
		}
		return result;
	}

	public int GetDefaultSelectStageId()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		List<ITowerDefenseParsedStageMessage> stageListCache = TowerDefenseModel.Instance.PhantomMessageCache.StageListCache;
		if (stageListCache == null)
		{
			return 0;
		}
		foreach (ITowerDefenseParsedStageMessage item in stageListCache)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(item.Id);
			if (towerDefenseConfigById.HasValue)
			{
				TowerDefenceInstance value = towerDefenseConfigById.Value;
				if (!value.BossRush && CheckStageUnlockById(item.Id) && !CheckStagePassedById(item.Id))
				{
					return item.Id;
				}
			}
		}
		int lastBossRushStageId = GetLastBossRushStageId();
		if (lastBossRushStageId > 0 && CheckStageUnlockById(lastBossRushStageId))
		{
			return lastBossRushStageId;
		}
		int latestUnlockedGroupId = GetLatestUnlockedGroupId();
		if (latestUnlockedGroupId <= 0)
		{
			return 0;
		}
		int sameGroupHardStageId = GetSameGroupHardStageId(latestUnlockedGroupId);
		if (sameGroupHardStageId <= 0)
		{
			return GetSameGroupNormalStageId(latestUnlockedGroupId);
		}
		return sameGroupHardStageId;
	}

	public ITowerDefenseLockedHint? BuildStageLockedHintById(int id)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(id);
		if (!towerDefenseConfigById.HasValue)
		{
			return null;
		}
		TowerDefenceInstance value = towerDefenseConfigById.Value;
		if (value.BossRush)
		{
			return new TowerDefenseLockedHint
			{
				TextId = "TowerDefence_Lcok_TipsText"
			};
		}
		if (!IsStageTimeReachedById(id))
		{
			value = towerDefenseConfigById.Value;
			string text = BuildInstanceCountDownTextParam(value.InstanceId);
			if (!string.IsNullOrEmpty(text))
			{
				TowerDefenseLockedHint towerDefenseLockedHint = new TowerDefenseLockedHint();
				towerDefenseLockedHint.TextId = "ActivityMowing_UnlockCondition";
				towerDefenseLockedHint.Args = new string[1] { text };
				return towerDefenseLockedHint;
			}
			return null;
		}
		return new TowerDefenseLockedHint
		{
			TextId = "OnlineGymnasium_LevelRst"
		};
	}

	public bool CheckStagePassedById(int id)
	{
		if (TowerDefenseModel.Instance.PhantomMessageCache.StageMapCache.TryGetValue(id, out ITowerDefenseParsedStageMessage value))
		{
			return value.Passed;
		}
		return false;
	}

	public int GetRecordByStageId(int id)
	{
		if (!TowerDefenseModel.Instance.PhantomMessageCache.StageMapCache.TryGetValue(id, out ITowerDefenseParsedStageMessage value))
		{
			return 0;
		}
		return value.Record;
	}

	public int GetRecordByInstanceId(int instanceId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(instanceId, true);
		if (!config.HasValue)
		{
			return 0;
		}
		Dictionary<int, ITowerDefenseParsedStageMessage> stageMapCache = instance.PhantomMessageCache.StageMapCache;
		TowerDefenceInstance value = config.Value;
		if (stageMapCache.TryGetValue(value.Id, out ITowerDefenseParsedStageMessage value2))
		{
			return value2.Record;
		}
		return 0;
	}

	public string GetPassTimeContentByInstanceId(int instanceId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(instanceId, true);
		double second = 0.0;
		if (config.HasValue)
		{
			Dictionary<int, ITowerDefenseParsedStageMessage> stageMapCache = instance.PhantomMessageCache.StageMapCache;
			TowerDefenceInstance value = config.Value;
			if (stageMapCache.TryGetValue(value.Id, out ITowerDefenseParsedStageMessage value2))
			{
				second = (value2.Passed ? value2.PassTime : 0.0);
			}
		}
		return TimeUtil.Instance.GetTimeString(second);
	}

	public int GetTotalScoreLimitByInstanceId(int instanceId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(instanceId, true);
		if (!config.HasValue)
		{
			return 0;
		}
		TowerDefenceInstance value = config.Value;
		return value.UnlockScoreLimit;
	}

	public int GetCurrentScoreLimit()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		int num = 0;
		foreach (int key in instance.PhantomMessageCache.StageMapCache.Keys)
		{
			Nullable config = ConfigTowerDefenceInstanceById.GetConfig(key, true);
			if (config.HasValue && instance.PhantomMessageCache.IsStageUnlockedByTowerDefenseInstanceId(key))
			{
				TowerDefenceInstance value = config.Value;
				int num2;
				if (value.UnlockScoreLimit <= num)
				{
					num2 = num;
				}
				else
				{
					value = config.Value;
					num2 = value.UnlockScoreLimit;
				}
				num = num2;
			}
		}
		return num;
	}

	public int GetMarkIdByActivityId(int activityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefenceMapMarkByActivityId.GetConfig(activityId, true);
		if (!config.HasValue)
		{
			return 0;
		}
		TowerDefenceMapMark value = config.Value;
		return value.MarkId;
	}

	public int GetSuitableInstanceId()
	{
		return TowerDefenseModel.Instance.PhantomMessageCache.GetSuitableInstanceId();
	}

	public string[]? GetPhantomSkillDescriptionArgsByPhantomId(int id)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		if (!instance.CheckCurrentActivityShowDifferent())
		{
			return null;
		}
		PhantomItem value = ConfigPhantomItemByItemId.GetConfig(instance.PhantomConfigCache[id].PhantomItemId, true).Value;
		int skillId = value.SkillId;
		return PhantomBattleConfig.Instance.GetPhantomSkillDescExByPhantomSkillIdAndQuality(skillId, 5);
	}

	public bool CheckActivityUnlockByCondition()
	{
		return TowerDefenseModel.Instance.GetOrCreateParsedTowerDefenseMsg().IsUnLock();
	}

	public bool CheckInInstanceDungeon()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			int instanceId = CreatureModel.Instance.GetInstanceId();
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
			if (!config.HasValue)
			{
				return false;
			}
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.InstSubType == 21;
		}
		return false;
	}

	public bool CheckInBossRushInstance()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(CreatureModel.Instance.GetInstanceId(), true);
		if (!config.HasValue)
		{
			return false;
		}
		TowerDefenceInstance valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.BossRush;
	}

	public bool CheckIsInstanceUnlock(int instanceId)
	{
		return TowerDefenseModel.Instance.PhantomMessageCache.IsStageUnLocked(instanceId);
	}

	public bool CheckIsInstanceSingle()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		if (GameModeController.Instance.IsInInstance())
		{
			int instanceId = CreatureModel.Instance.GetInstanceId();
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
			if (!config.HasValue)
			{
				return false;
			}
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			return (int)valueOrDefault.OnlineType == 1;
		}
		return false;
	}

	public bool CheckHasReward()
	{
		return TowerDefenseModel.Instance.CheckHasReward();
	}

	public bool CheckHasNewStage()
	{
		return TowerDefenseModel.Instance.HasNotClickNewLevel();
	}

	public bool CheckIsSelf(int playerId)
	{
		return PlayerInfoModel.Instance.GetId() == playerId;
	}

	public bool CheckActivityUnlockByMulti()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			return PlayerInfoModel.Instance.GetId() == OnlineModel.Instance.OwnerId;
		}
		return true;
	}

	public bool CheckInUiFlow()
	{
		return TowerDefenseModel.Instance.IsUiFlowOpen;
	}

	public bool CheckIsSelfEntrance(int entranceId)
	{
		return TowerDefenceDefine.entranceSet.Contains(entranceId);
	}

	public bool CheckIsPhantomViewOpened()
	{
		return TowerDefenseModel.Instance.IsPhantomViewOpened;
	}

	public bool CheckAllPhantomsReady()
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		int? id = PlayerInfoModel.Instance.GetId();
		foreach (ITowerDefensePhantomDataOwner phantomOwnerData in instance.PhantomOwnerDataList)
		{
			if (id == phantomOwnerData.PlayerId && phantomOwnerData.RoleCfgId > 0 && phantomOwnerData.PhantomId <= 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckHasSurvivalPhantom()
	{
		return TowerDefenseModel.Instance.CheckHasSurvivalPhantom();
	}

	public bool CheckSelectStageIsBossRush()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(CheckIsInMatch() ? instance.GetMatchingId() : instance.SelectInstanceId, true);
		if (!config.HasValue)
		{
			return false;
		}
		TowerDefenceInstance valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.BossRush;
	}

	public bool CheckNeedSurvivalWarning()
	{
		if (CheckSelectStageIsBossRush())
		{
			return !CheckHasSurvivalPhantom();
		}
		return false;
	}

	public bool CheckIsTowerEntity(ITrackData trackData)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckInInstanceDungeon())
		{
			return false;
		}
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(CreatureModel.Instance.GetInstanceId(), true);
		if (config.HasValue)
		{
			if (trackData.TrackTarget is TTrackTarget_Int tTrackTarget_Int)
			{
				TowerDefenceInstance value = config.Value;
				return value.BaseEntityId == tTrackTarget_Int.Value;
			}
			return false;
		}
		return false;
	}

	private bool CheckIsInMatch()
	{
		return InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Default;
	}

	public bool CheckIsChallengeInstanceByInstanceId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(id, true);
		if (!config.HasValue)
		{
			return false;
		}
		TowerDefenceInstance value = config.Value;
		return value.IsDifficult;
	}

	public bool CheckInstancePassedByInstanceId(int id)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(id, true);
		if (!config.HasValue)
		{
			return false;
		}
		Dictionary<int, ITowerDefenseParsedStageMessage> stageMapCache = instance.PhantomMessageCache.StageMapCache;
		TowerDefenceInstance value = config.Value;
		if (stageMapCache.TryGetValue(value.Id, out ITowerDefenseParsedStageMessage value2))
		{
			return value2.Passed;
		}
		return false;
	}

	public bool CheckCurrentPhantomIsOccupiedInUi()
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		return instance.CheckPhantomIsOccupied(instance.CurrentSelfPhantomIdInUiTemp);
	}

	public void SetIsUiFlowOpen(bool value)
	{
		TowerDefenseModel instance = TowerDefenseModel.Instance;
		instance.IsUiFlowOpen = value;
		instance.IsPhantomViewOpened = false;
	}

	public void SetPhantomViewOpened(bool value)
	{
		TowerDefenseModel.Instance.IsPhantomViewOpened = value;
	}

	public static TowerDefenseController GetOrCreateInstance()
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
		_Instance = new TowerDefenseController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TowerDefenseController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
