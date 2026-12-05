using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class TowerController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLeaveTower_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					TowerModel.Instance.CurrentTowerId = -1;
					val = InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLeaveTower_003Ed__23>(ref val, ref this);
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
	private struct _003COpenTowerView_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool openCurrentFloor;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_0094;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fa;
				}
				if (!OnlineModel.Instance.GetIsTeamModel())
				{
					val = Instance.RefreshTower().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenTowerView_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_0094;
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_600064_Text");
				result = false;
				goto end_IL_0007;
				IL_00fa:
				result = val.GetResult();
				goto end_IL_0007;
				IL_0094:
				val.GetResult();
				val = Instance.OpenTowerViewInternal(openCurrentFloor).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenTowerView_003Ed__28>(ref val, ref this);
					return;
				}
				goto IL_00fa;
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
	private struct _003COpenTowerViewInternal_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool openCurrentFloor;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					int num2 = 1;
					if (openCurrentFloor)
					{
						TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(TowerModel.Instance.CurrentTowerId).Value;
						num2 = value.Difficulty;
					}
					else
					{
						num2 = TowerModel.Instance.GetMaxDifficulty();
					}
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					if (num2 == 3)
					{
						UiManager.Instance.OpenView(EUiViewName.TowerVariationView, null, (bool isSuccess, int _) =>
						{
							TowerModel.Instance.OpenReviewView();
							customPromise.SetResult(isSuccess);
						});
					}
					else
					{
						UiManager.Instance.OpenView(EUiViewName.TowerNormalView, null, (bool isSuccess, int _) =>
						{
							TowerModel.Instance.OpenReviewView();
							customPromise.SetResult(isSuccess);
						});
					}
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenTowerViewInternal_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CRefreshTower_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int timeoutMs;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected Obj, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TowerSeasonUpdateRequest val = TowerSeasonUpdateRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)24072, (IMessage)(object)val, timeoutMs).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRefreshTower_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TowerSeasonUpdateResponse val3 = (TowerSeasonUpdateResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else
				{
					_ = val3.MaxUnlockDifficulty;
					if (val3.MaxUnlockDifficulty > 0)
					{
						TowerModel.Instance.MaxUnlockDifficulty = val3.MaxUnlockDifficulty;
						if (val3.MaxUnlockDifficulty == 4)
						{
							UiManager.Instance.OpenView(EUiViewName.TowerOverLockUnlockView, val3.MaxUnlockDifficulty);
						}
						else
						{
							UiManager.Instance.OpenView(EUiViewName.TowerUnlockView, val3.MaxUnlockDifficulty);
						}
					}
					if (val3.TowerInfo != null && val3.TowerInfo.CurrentSeason > 0 && val3.TowerInfo.CurrentSeason > 0)
					{
						TowerModel.Instance.SaveHandleData();
						TowerModel.Instance.NeedOpenReviveView = true;
						TowerModel.Instance.DeleteVariationTowerInfo();
						TowerModel.Instance.RefreshTowerInfo(val3.TowerInfo);
						EventSystem.Instance.Emit(EEventName.OnTowerRefreshStars);
					}
					result = true;
				}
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
	private struct _003CTowerFormationRecommendRequest_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int towerConfigId;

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
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Invalid comparison between Unknown and I4
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TowerFormationRecommendRequest val = TowerFormationRecommendRequest.Create();
					val.TowerConfigId = towerConfigId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)16303, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CTowerFormationRecommendRequest_003Ed__14>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TowerFormationRecommendResponse val3 = (TowerFormationRecommendResponse)val2.GetResult();
				if (val3 == null || (int)val3.ErrorCode != 0)
				{
					if (val3 != null && (int)val3.ErrorCode == 200256)
					{
						Instance.OpenSeasonUpdateConfirm();
					}
					else if (val3 != null)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 26594);
					}
				}
				else if (val3.Formations != null && val3.Formations.Count > 0)
				{
					TowerRecommendFormation[] array = new TowerRecommendFormation[val3.Formations.Count];
					val3.Formations.CopyTo(array, 0);
					TowerModel.Instance.RecommendFormation = array;
				}
				else
				{
					TowerModel.Instance.RecommendFormation = null;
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
	private struct _003CTowerStartRequest_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<int> formation;

		public bool checkCost;

		public int towerConfigId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Expected Obj, but got Unknown
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Invalid comparison between Unknown and I4
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				TowerStartRequest val = default;
				TowerStartResponse val3;
				if (num != 0)
				{
					val = TowerStartRequest.Create();
					List<TowerRolePb> list = new List<TowerRolePb>();
					List<int>.Enumerator enumerator = formation.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (!checkCost || TowerModel.Instance.IsRoleCostEnough(current))
							{
								TowerRolePb val2 = TowerRolePb.Create();
								val2.RoleId = current;
								val2.LeaveSkillId = 0;
								val2.SkillBranchId = RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(current);
								list.Add(val2);
								continue;
							}
							ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamCant");
							goto end_IL_0007;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					BlackScreenController.Instance.AddBlackScreen("None", "TowerStartRequest");
					val.Formation.AddRange((IEnumerable<TowerRolePb>)list);
					val.TowerConfigId = towerConfigId;
					val3 = null;
				}
				try
				{
					Awaiter<IMessage> val4;
					if (num != 0)
					{
						val4 = Net.Instance.CallAsync((ERequestMessageId)19933, (IMessage)(object)val, 0).GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CTowerStartRequest_003Ed__11>(ref val4, ref this);
							return;
						}
					}
					else
					{
						val4 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val3 = (TowerStartResponse)val4.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						BlackScreenController.Instance.RemoveBlackScreen("None", "TowerStartRequest");
					}
				}
				if (val3 == null || (int)val3.ErrorCode != 0)
				{
					if (val3 != null && (int)val3.ErrorCode == 200256)
					{
						Instance.OpenSeasonUpdateConfirm();
					}
					else if (val3 != null)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 27533);
					}
				}
				else
				{
					TowerModel.Instance.CurrentTowerId = towerConfigId;
					TowerModel.Instance.CurrentTowerFormation = formation;
					TowerModel.Instance.CurrentSelectFloor = -1;
					InstanceDungeonEntranceController.Instance.RestoreDungeonEntranceEntity();
				}
				end_IL_0007:;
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

	private const int TOWER_SUCCESS_NO_REWARD = 3008;

	private const int TOWER_FAIL = 3009;

	private static TowerController? _Instance;

	public static TowerController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		OnRegisterNetEvent();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		OnUnRegisterNetEvent();
		return true;
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)WorldDone);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)WorldDone);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27219, (Action<IMessage, CallbackStatus>)TowerInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)24752, (Action<IMessage, CallbackStatus>)TowerDifficultyUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)17128, (Action<IMessage, CallbackStatus>)TowerFloorUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)28183, (Action<IMessage, CallbackStatus>)TowerEndNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27219);
		Net.Instance.UnRegister((ENotifyMessageId)24752);
		Net.Instance.UnRegister((ENotifyMessageId)17128);
		Net.Instance.UnRegister((ENotifyMessageId)28183);
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if (functionType == EFunctionType.NewTower && isOpen)
		{
			TowerRequest();
		}
	}

	private void WorldDone()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		TowerModel.Instance.IsWaitTowerStart = false;
		TowerModel.Instance.IsWaitTowerSettlement = false;
		TowerRequest();
		if (TowerModel.Instance.NeedOpenConfirmView)
		{
			Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(TowerModel.Instance.NeedOpenConfirmViewTowerId);
			UiManager instance = UiManager.Instance;
			EUiViewName towerFloorView = EUiViewName.TowerFloorView;
			TowerConfig value = towerInfo.Value;
			instance.OpenView(towerFloorView, value.AreaNum);
		}
		if (TowerModel.Instance.CheckInTower())
		{
			UiTimeDilation.Instance.AddWaitSetTimeDilationTag("TowerGuide");
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTower_003Ed__10))]
	public UniTask<bool> RefreshTower(int timeoutMs = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTower_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.timeoutMs = timeoutMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTower_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTowerStartRequest_003Ed__11))]
	public UniTask TowerStartRequest(int towerConfigId, List<int> formation, bool checkCost = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTowerStartRequest_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.towerConfigId = towerConfigId;
		obj.formation = formation;
		obj.checkCost = checkCost;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTowerStartRequest_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TowerResetRequest(int towerConfigId)
	{
		TowerResetRequest val = TowerResetRequest.Create();
		val.TowerConfigId = towerConfigId;
		Net.Instance.Call((ERequestMessageId)27650, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			TowerResetResponse val2 = (TowerResetResponse)msg;
			if (val2 == null || (int)val2.ErrorCode != 0)
			{
				if (val2 != null && (int)val2.ErrorCode == 200256)
				{
					Instance.OpenSeasonUpdateConfirm();
				}
				else if (val2 != null)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26793);
				}
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnTowerRefresh);
				ScrollingTipsController.Instance.ShowTipsById("ResetConfirm");
			}
		}), 0);
	}

	public void TowerRewardRequest(int difficulty, int rewardIndex, List<int> rewardIndexList)
	{
		TowerRewardRequest val = TowerRewardRequest.Create();
		val.Difficulty = difficulty;
		val.RewardIndex = rewardIndex;
		val.RewardIndexList.AddRange((IEnumerable<int>)rewardIndexList);
		Net.Instance.Call((ERequestMessageId)27282, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			TowerRewardResponse val2 = (TowerRewardResponse)msg;
			if (val2 == null || (int)val2.ErrorCode != 0)
			{
				if (val2 != null && (int)val2.ErrorCode == 200256)
				{
					Instance.OpenSeasonUpdateConfirm();
				}
				else if (val2 != null)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16113);
				}
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnTowerRewardReceived);
				EventSystem.Instance.Emit(EEventName.RedDotTowerReward);
				EventSystem.Instance.Emit(EEventName.RedDotTowerRewardByDifficulties, difficulty);
				EventSystem.Instance.Emit(EEventName.RedDotTowerRewardByDifficulties, 5);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CTowerFormationRecommendRequest_003Ed__14))]
	public UniTask TowerFormationRecommendRequest(int towerConfigId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTowerFormationRecommendRequest_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.towerConfigId = towerConfigId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTowerFormationRecommendRequest_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TowerApplyFloorDataRequest(bool apply)
	{
		TowerApplyFloorDataRequest val = TowerApplyFloorDataRequest.Create();
		val.Apply = apply;
		Net.Instance.Call((ERequestMessageId)21733, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			TowerApplyFloorDataResponse val2 = (TowerApplyFloorDataResponse)msg;
			if (val2 == null || (int)val2.ErrorCode != 0)
			{
				if (val2 != null && (int)val2.ErrorCode == 200256)
				{
					Instance.OpenSeasonUpdateConfirm();
				}
				else if (val2 != null)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18513);
				}
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnTowerRefresh);
			}
		}), 0);
	}

	private void TowerInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TowerInfoUpdateNotify val = (TowerInfoUpdateNotify)msg;
		if (val.TowerInfo != null)
		{
			TowerModel.Instance.RefreshTowerInfo(val.TowerInfo);
		}
	}

	private void TowerFloorUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TowerFloorUpdateNotify val = (TowerFloorUpdateNotify)msg;
		TowerModel.Instance.RefreshTowerInfoByFloor((IList<TowerFloorPb>)val.TowerFloors);
	}

	private void TowerDifficultyUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TowerDifficultyUpdateNotify val = (TowerDifficultyUpdateNotify)msg;
		TowerModel.Instance.RefreshTowerInfoByDifficulty((IList<TowerDifficultyPb>)val.TowerDifficulties);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, 100300002);
	}

	private void TowerEndNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TowerEndNotify val = (TowerEndNotify)msg;
		if (val.NeedUpdateSeason && !TowerModel.Instance.GetIsInOnceTower())
		{
			Instance.OpenSeasonUpdateConfirm();
		}
		else
		{
			if (TowerModel.Instance.IsWaitTowerStart)
			{
				return;
			}
			TowerModel.Instance.IsWaitTowerSettlement = true;
			ConfirmBoxController.Instance.CloseConfirmBoxView();
			if (val.Success)
			{
				TowerFloorPb currentFloorData = val.CurrentFloorData;
				if (currentFloorData != null)
				{
					TowerModel.Instance.CurrentNotConfirmedFloor = new TowerFloorInfo(currentFloorData.TowerConfigId, currentFloorData.Star, new List<TowerRolePb>((IEnumerable<TowerRolePb>)currentFloorData.Formation), new List<int>((IEnumerable<int>)currentFloorData.StarIndex), currentFloorData.IsQuickPass);
				}
			}
			UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("TowerGuide");
			Instance.ClearAllHatredInTower();
			Instance.OpenTowerSettlementView(val.Success);
		}
	}

	private void TowerRequest()
	{
		TowerRequest val = TowerRequest.Create();
		Net.Instance.Call((ERequestMessageId)26406, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TowerResponse val2 = (TowerResponse)msg;
			if (val2 != null && val2.TowerInfo != null)
			{
				TowerModel.Instance.RefreshTowerInfo(val2.TowerInfo);
				WorldMapModel.Instance.UpdateActivityListItemData();
			}
		}), 0);
	}

	public void OpenTowerSettlementView(bool isSuccess)
	{
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Expected Obj, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Expected Obj, but got Unknown
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		TowerModel towerManager = TowerModel.Instance;
		int currentTowerId = towerManager.CurrentTowerId;
		bool haveChallengeFloorAndFormation = towerManager.GetHaveChallengeFloorAndFormation(currentTowerId);
		List<IRewardExploreConfirmButton> buttonList = new List<IRewardExploreConfirmButton>();
		int nextTowerFloor = TowerClimbConfig.Instance.GetNextFloorInArea(currentTowerId);
		buttonList.Add(new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_BackToTower_Text",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = (int _) =>
			{
				Instance.BackToTowerView();
			}
		});
		IRewardExploreToggle toggle = null;
		if (isSuccess & haveChallengeFloorAndFormation)
		{
			buttonList.RemoveAt(buttonList.Count - 1);
			buttonList.Add(new RewardExploreConfirmButtonData
			{
				ButtonTextId = "Text_ButtonTextConfirmResult_Text",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = true,
				OnClickedCallback = (int _) =>
				{
					Instance.ConfirmResult(isFormLeave: false, isSuccess);
				}
			});
		}
		else if (isSuccess && nextTowerFloor != 0 && !haveChallengeFloorAndFormation)
		{
			Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(nextTowerFloor);
			string towerAreaName = TowerClimbConfig.Instance.GetTowerAreaName(nextTowerFloor);
			if (towerInfo.HasValue && towerAreaName != null)
			{
				List<IRewardExploreConfirmButton> list = buttonList;
				RewardExploreConfirmButtonData rewardExploreConfirmButtonData = new RewardExploreConfirmButtonData
				{
					ButtonTextId = "Text_ButtonTextContinue_Text",
					DescriptionTextId = "Text_ButtonTextGoOnTower_Text"
				};
				int num = 2;
				List<object> list2 = new List<object>(num);
				CollectionsMarshal.SetCount(list2, num);
				Span<object> span = CollectionsMarshal.AsSpan(list2);
				int num2 = 0;
				span[num2] = towerAreaName;
				num2++;
				ref object reference = ref span[num2];
				TowerConfig value = towerInfo.Value;
				reference = value.Floor;
				rewardExploreConfirmButtonData.DescriptionArgs = list2;
				rewardExploreConfirmButtonData.IsTimeDownCloseView = false;
				rewardExploreConfirmButtonData.IsClickedCloseView = true;
				rewardExploreConfirmButtonData.OnClickedCallback = (int _) =>
				{
					Instance.OpenTowerFormation(nextTowerFloor);
				};
				list.Add(rewardExploreConfirmButtonData);
			}
		}
		else if (!isSuccess || nextTowerFloor == 0)
		{
			towerManager.NeedChangeFormation = false;
			buttonList.Add(new RewardExploreConfirmButtonData
			{
				ButtonTextId = "Text_ButtonTextChallengeOneMore_Text",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = true,
				OnClickedCallback = (int _) =>
				{
					if (TowerModel.Instance.NeedChangeFormation)
					{
						Instance.OpenTowerFormation();
					}
					else
					{
						Instance.ReChallengeTower();
					}
				}
			});
			toggle = new RewardExploreToggleData
			{
				DescriptionTextId = "Text_ChangeFormation_Text",
				OnToggleClick = (EToggleState state) =>
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_0008: Invalid comparison between Unknown and I4
					towerManager.NeedChangeFormation = (int)state == 1;
				}
			};
		}
		if (isSuccess)
		{
			List<IRewardExploreTargetReached> targetReached = new List<IRewardExploreTargetReached>();
			IReadOnlyList<int> floorTarget = TowerClimbConfig.Instance.GetFloorTarget(currentTowerId);
			if (floorTarget != null && TowerModel.Instance.CurrentNotConfirmedFloor != null)
			{
				List<int> starIndex = TowerModel.Instance.CurrentNotConfirmedFloor.StarIndex;
				for (int num3 = 0; num3 < 3; num3++)
				{
					if (num3 >= floorTarget.Count)
					{
						continue;
					}
					Nullable targetConfig = TowerClimbConfig.Instance.GetTargetConfig(floorTarget[num3]);
					if (!targetConfig.HasValue)
					{
						continue;
					}
					List<string> list3 = new List<string>();
					TowerTarget value2 = targetConfig.Value;
					if (value2.Params() != null)
					{
						value2 = targetConfig.Value;
						int[] array = value2.Params();
						foreach (int num4 in array)
						{
							list3.Add(num4.ToString());
						}
					}
					bool isReached = starIndex.Contains(num3);
					RewardExploreTargetReachedData rewardExploreTargetReachedData = new RewardExploreTargetReachedData
					{
						Target = list3
					};
					value2 = targetConfig.Value;
					rewardExploreTargetReachedData.DescriptionTextId = value2.DesText;
					rewardExploreTargetReachedData.IsReached = isReached;
					RewardExploreTargetReachedData item = rewardExploreTargetReachedData;
					targetReached.Add(item);
				}
			}
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				ItemRewardController.Instance.OpenExploreRewardView(3008, isSuccess, null, null, null, buttonList, targetReached, toggle);
			}), (float)TowerModel.Instance.TowerSettlementDelayTime, (Stat)null, (string)null, true, 1f);
			return;
		}
		List<IRewardExploreBar> barList = new List<IRewardExploreBar>();
		IReadOnlyList<TrainingData> trainingDataList = TrainingDegreeModel.Instance.GetTrainingDataList();
		if (trainingDataList == null)
		{
			return;
		}
		foreach (TrainingData item3 in trainingDataList)
		{
			RewardExploreBar item2 = new RewardExploreBar
			{
				TrainingData = item3
			};
			barList.Add(item2);
		}
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			ItemRewardController.Instance.OpenExploreRewardView(3009, isSuccess, null, null, barList, buttonList, null, toggle);
		}), (float)TowerModel.Instance.TowerSettlementDelayTime, (Stat)null, (string)null, true, 1f);
	}

	private void CloseTowerView()
	{
		UiManager.Instance.ResetToBattleView((bool _) =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (TowerModel.Instance.CheckInTower())
			{
				UniTaskExtensions.Forget(Instance.LeaveTower());
			}
		});
	}

	[AsyncStateMachine(typeof(_003CLeaveTower_003Ed__23))]
	public UniTask LeaveTower()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveTower_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveTower_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OpenTowerFormation(int? nextFloor = null)
	{
		TowerModel.Instance.OpenTowerFormationView(nextFloor ?? TowerModel.Instance.CurrentTowerId);
	}

	public void ReChallengeTower()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		TowerModel.Instance.IsWaitTowerStart = true;
		Instance.TowerStartRequest(TowerModel.Instance.CurrentTowerId, TowerModel.Instance.CurrentTowerFormation, checkCost: false);
	}

	private void ConfirmResult(bool isFormLeave, bool isSuccess)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (isSuccess)
		{
			TowerModel.Instance.SaveNeedOpenConfirmView();
		}
		if (!isFormLeave)
		{
			Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(TowerModel.Instance.NeedOpenConfirmViewTowerId);
			if (towerInfo.HasValue)
			{
				UiManager instance = UiManager.Instance;
				EUiViewName towerFloorView = EUiViewName.TowerFloorView;
				TowerConfig value = towerInfo.Value;
				instance.OpenView(towerFloorView, value.AreaNum);
			}
		}
	}

	public void BackToTowerView(Action? callBack = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(Instance.OpenTowerView(openCurrentFloor: true), (Action<bool>)((bool _) =>
		{
			callBack?.Invoke();
		}));
	}

	[AsyncStateMachine(typeof(_003COpenTowerView_003Ed__28))]
	public UniTask<bool> OpenTowerView(bool openCurrentFloor = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenTowerView_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.openCurrentFloor = openCurrentFloor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenTowerView_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenTowerViewInternal_003Ed__29))]
	private UniTask<bool> OpenTowerViewInternal(bool openCurrentFloor = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenTowerViewInternal_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.openCurrentFloor = openCurrentFloor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenTowerViewInternal_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenSeasonUpdateConfirm()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CycleTowerSeasonRefresh);
		Action value = () =>
		{
			Instance.CloseTowerView();
		};
		confirmBoxDataNew.FunctionMap.Add(1, value);
		confirmBoxDataNew.FunctionMap.Add(2, value);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void OpenTowerGuide()
	{
		UiManager.Instance.OpenView(EUiViewName.TowerGuideView);
	}

	public void ClearAllHatredInTower()
	{
		foreach (int item in FormationDataModel.Instance.PlayerAggroSet)
		{
			Entity val = EntitySystem.Instance.Get(item);
			if (val != null)
			{
				val.GetComponent<CharacterAiComponent>()?.AiController?.AiHateList?.ClearHatred(0);
			}
		}
	}

	public static TowerController GetOrCreateInstance()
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
		_Instance = new TowerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TowerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
