using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

public sealed class DiceGameEntryController : IStaticVariableResetter
{
	private enum EUnfinishedMatchDecision
	{
		Dismissed,
		AbandonAndPrepare,
		Reconnect
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBuildReconnectEntryContextAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DiceGameEntryContext> _003C_003Et__builder;

		public int unfinishedInstanceId;

		public int fallbackActivityId;

		public int generation;

		public int lossFunds;

		private DiceGameDungeon _003CdungeonConfig_003E5__2;

		private DiceGameDungeonGroup _003CmatchedGroup_003E5__3;

		private int _003CresolvedActivityId_003E5__4;

		private int _003CnpcId_003E5__5;

		private DiceGameViewData _003Csnapshot_003E5__6;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameEntryContext result;
			try
			{
				Awaiter<DiceGameViewData> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0171;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0211;
				}
				if (TryResolveDungeonOwnership(unfinishedInstanceId, fallbackActivityId, out _003CdungeonConfig_003E5__2, out _003CmatchedGroup_003E5__3, out _003CresolvedActivityId_003E5__4, out _003CnpcId_003E5__5))
				{
					_003Csnapshot_003E5__6 = DiceGameModel.Instance.GetViewData(_003CresolvedActivityId_003E5__4);
					if (_003Csnapshot_003E5__6 == null)
					{
						val = RefreshActivityAsync(_003CresolvedActivityId_003E5__4).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CBuildReconnectEntryContextAsync_003Ed__29>(ref val, ref this);
							return;
						}
						goto IL_0171;
					}
					goto IL_0180;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("InstanceId", unfinishedInstanceId);
				buffer[1] = ("ActivityId", _003CresolvedActivityId_003E5__4);
				buffer[2] = ("NpcId", _003CnpcId_003E5__5);
				instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] reconnect failed because dungeon config or group owner is unavailable", (ReadOnlySpan<(string, object)>)buffer);
				ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("DiceGame_ConfigUnavailable", (string)null) ?? string.Empty);
				result = null;
				goto end_IL_0007;
				IL_0211:
				DiceGameViewData result2 = val.GetResult();
				if (generation == Generation)
				{
					if (result2 != null)
					{
						_003Csnapshot_003E5__6 = result2;
					}
					goto IL_0237;
				}
				result = null;
				goto end_IL_0007;
				IL_0237:
				result = BuildEntryContext(_003CresolvedActivityId_003E5__4, _003CnpcId_003E5__5, unfinishedInstanceId, _003CdungeonConfig_003E5__2, _003CmatchedGroup_003E5__3, _003Csnapshot_003E5__6, lossFunds);
				goto end_IL_0007;
				IL_0180:
				if (generation == Generation && _003Csnapshot_003E5__6 != null)
				{
					if (_003Csnapshot_003E5__6.NpcList.Count == 0)
					{
						val = RefreshNpcListAsync(_003CresolvedActivityId_003E5__4).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CBuildReconnectEntryContextAsync_003Ed__29>(ref val, ref this);
							return;
						}
						goto IL_0211;
					}
					goto IL_0237;
				}
				result = null;
				goto end_IL_0007;
				IL_0171:
				DiceGameViewData result3 = val.GetResult();
				_003Csnapshot_003E5__6 = result3;
				goto IL_0180;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdungeonConfig_003E5__2 = default;
				_003CmatchedGroup_003E5__3 = default;
				_003Csnapshot_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdungeonConfig_003E5__2 = default;
			_003CmatchedGroup_003E5__3 = default;
			_003Csnapshot_003E5__6 = null;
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
	private struct _003CEnterAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiceGameEntryContext context;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_016e;
				}
				if (EnterPending)
				{
					result = false;
				}
				else
				{
					DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(context.ActivityId);
					if (activityData == null || !activityData.CheckIfInOpenTime() || !activityData.IsUnLock())
					{
						result = false;
					}
					else
					{
						DiceGamePrepareView diceGamePrepareView = new DiceGamePrepareView();
						diceGamePrepareView.Initialize(DiceGameModel.Instance.GetViewData(context.ActivityId), new DiceGamePrepareOpenParam
						{
							ActivityId = context.ActivityId,
							NpcId = context.NpcId,
							InstanceId = context.InstanceId,
							LoadoutIndex = context.LoadoutIndex,
							BetAmount = context.BetAmount
						});
						DiceGameEntryContext diceGameEntryContext = diceGamePrepareView.CreateEntryContext();
						if (diceGameEntryContext != null && diceGameEntryContext.InstanceId == context.InstanceId && diceGameEntryContext.BetAmount == context.BetAmount && diceGameEntryContext.LoadoutIndex == context.LoadoutIndex)
						{
							val = ExecuteEnterDungeonAsync(diceGameEntryContext, activityData).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterAsync_003Ed__34>(ref val, ref this);
								return;
							}
							goto IL_016e;
						}
						result = false;
					}
				}
				goto end_IL_0007;
				IL_016e:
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
	private struct _003CEnterReconnectAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public int unfinishedInstanceId;

		public int lossFunds;

		private int _003Cgeneration_003E5__2;

		private Awaiter<DiceGameEntryContext?> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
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
				Awaiter<DiceGameEntryContext> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013c;
				}
				if (!EnterPending)
				{
					_003Cgeneration_003E5__2 = Generation;
					val = BuildReconnectEntryContextAsync(activityId, unfinishedInstanceId, lossFunds, _003Cgeneration_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameEntryContext>, _003CEnterReconnectAsync_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_009c;
				}
				result = false;
				goto end_IL_0007;
				IL_013c:
				result = val2.GetResult();
				goto end_IL_0007;
				IL_009c:
				DiceGameEntryContext result2 = val.GetResult();
				if (_003Cgeneration_003E5__2 != Generation || result2 == null)
				{
					result = false;
				}
				else
				{
					DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(result2.ActivityId);
					if (activityData != null && activityData.CheckIfInOpenTime() && activityData.IsUnLock())
					{
						val2 = ExecuteEnterDungeonAsync(result2, activityData).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterReconnectAsync_003Ed__28>(ref val2, ref this);
							return;
						}
						goto IL_013c;
					}
					result = false;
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
	private struct _003CExecuteEnterDungeonAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiceGameEntryContext context;

		public DiceGameActivityData owner;

		private int _003Cgeneration_003E5__2;

		private DiceGameEntryContext _003Cprevious_003E5__3;

		private bool _003Caccepted_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Expected Obj, but got Unknown
			//IL_0130: Expected Obj, but got Unknown
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_008e;
				}
				List<int> list = default;
				if (EnterPending)
				{
					result = false;
				}
				else
				{
					list = FormationModel.Instance?.CurrentFormationData?.RoleIdList;
					if (list != null && list.Count != 0)
					{
						EnterPending = true;
						_003Cgeneration_003E5__2 = Generation;
						_003Cprevious_003E5__3 = DiceGameEntryState.Current;
						_003Caccepted_003E5__4 = false;
						goto IL_008e;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] current formation is empty", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				goto end_IL_0007;
				IL_008e:
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a6;
					}
					DiceGameEntryState.Current = context;
					if (_003Cgeneration_003E5__2 == Generation && DiceGameController.Instance.GetActivityData(context.ActivityId) == owner && owner.CheckIfInOpenTime() && owner.IsUnLock())
					{
						DiceGameMatchController.Instance.ResetForNewMatch();
						InstanceDungeonModel.Instance.InstanceEnterContentText = new EnterInstContext
						{
							DiceGameInsCtx = new DiceGameInstanceContext
							{
								BetAmount = context.BetAmount,
								LoadoutIndex = context.LoadoutIndex
							}
						};
						val = InstanceDungeonController.Instance.PrewarTeamFightRequest(context.InstanceId, new List<int>(list)).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteEnterDungeonAsync_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_01a6;
					}
					result = false;
					goto end_IL_008e;
					IL_01a6:
					bool result2 = val.GetResult();
					_003Caccepted_003E5__4 = result2;
					if (_003Cgeneration_003E5__2 != Generation)
					{
						result = false;
					}
					else
					{
						if (_003Caccepted_003E5__4)
						{
							UiManager.Instance.CloseView(EUiViewName.DiceGamePrepareWarView);
							UiManager.Instance.CloseView(EUiViewName.DiceGameNpcSelectView);
							UiManager.Instance.CloseView(EUiViewName.DiceGameLoadoutSelectView);
						}
						result = _003Caccepted_003E5__4;
					}
					end_IL_008e:;
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] enter battle failed instance={context.InstanceId} error={ex.Message}", default(ReadOnlySpan<(string, object)>));
					ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("DiceGame_EnterFailed", (string)null) ?? string.Empty);
					result = false;
				}
				finally
				{
					if (num < 0 && _003Cgeneration_003E5__2 == Generation)
					{
						EnterPending = false;
						if (!_003Caccepted_003E5__4)
						{
							DiceGameEntryState.Current = _003Cprevious_003E5__3;
							InstanceDungeonModel.Instance?.ClearInstanceEnterContentText();
						}
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cprevious_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cprevious_003E5__3 = null;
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
	private struct _003CHydrateFallbackEntryContextAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public int generation;

		public DiceGameEntryContext initialContext;

		public int npcId;

		public int instanceId;

		public DiceGameDungeon dungeonConfig;

		public DiceGameDungeonGroup matchedGroup;

		private DiceGameViewData _003Csnapshot_003E5__2;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<DiceGameViewData> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0132;
					}
					_003Csnapshot_003E5__2 = DiceGameModel.Instance.GetViewData(activityId);
					if (_003Csnapshot_003E5__2 != null)
					{
						goto IL_009a;
					}
					val = RefreshActivityAsync(activityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CHydrateFallbackEntryContextAsync_003Ed__17>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DiceGameViewData result = val.GetResult();
				_003Csnapshot_003E5__2 = result;
				goto IL_009a;
				IL_009a:
				if (generation == Generation && DiceGameEntryState.Current == initialContext && _003Csnapshot_003E5__2 != null)
				{
					if (_003Csnapshot_003E5__2.NpcList.Count == 0)
					{
						val = RefreshNpcListAsync(activityId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CHydrateFallbackEntryContextAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_0132;
					}
					goto IL_0163;
				}
				goto end_IL_0007;
				IL_0132:
				DiceGameViewData result2 = val.GetResult();
				if (generation == Generation && DiceGameEntryState.Current == initialContext)
				{
					if (result2 != null)
					{
						_003Csnapshot_003E5__2 = result2;
					}
					goto IL_0163;
				}
				goto end_IL_0007;
				IL_0163:
				DiceGameEntryState.Current = BuildEntryContext(activityId, npcId, instanceId, dungeonConfig, matchedGroup, _003Csnapshot_003E5__2, _003Csnapshot_003E5__2.LossFunds);
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csnapshot_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csnapshot_003E5__2 = null;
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
	private struct _003CQuitUnfinishedMatchOutsideAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public int unfinishedInstanceId;

		public int generation;

		private DiceGameActivityData _003CactivityOwner_003E5__2;

		private Awaiter<IMessage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected Obj, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b2;
				}
				_003CactivityOwner_003E5__2 = DiceGameController.Instance.GetActivityData(activityId);
				if (_003CactivityOwner_003E5__2 != null && unfinishedInstanceId > 0)
				{
					val = WaitForEntryResponseAsync((ERequestMessageId)28578, (IMessage)new DiceGameMatchOutSideQuitRequest
					{
						InsId = unfinishedInstanceId
					}, generation).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CQuitUnfinishedMatchOutsideAsync_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_00b2;
				}
				result = false;
				goto end_IL_0007;
				IL_00b2:
				IMessage result2 = val.GetResult();
				DiceGameMatchOutSideQuitResponse val2 = (DiceGameMatchOutSideQuitResponse)(object)((result2 is DiceGameMatchOutSideQuitResponse) ? result2 : null);
				if (generation != Generation || DiceGameController.Instance.GetActivityData(activityId) != _003CactivityOwner_003E5__2)
				{
					result = false;
				}
				else if (val2 == null || (int)val2.ErrorCode != 0)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] outside quit unfinished match failed activity={activityId} instance={unfinishedInstanceId} code={((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null))}", default(ReadOnlySpan<(string, object)>));
					if (val2 != null && (int)val2.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)20160);
						UniTaskExtensions.Forget<DiceGameViewData>(RefreshActivityAsync(activityId));
					}
					result = false;
				}
				else
				{
					DiceGameViewData viewData = _003CactivityOwner_003E5__2.GetViewData();
					if (viewData != null)
					{
						_003CactivityOwner_003E5__2.SetViewData(viewData.WithUnfinishedMatch(0, 0));
					}
					result = true;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactivityOwner_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactivityOwner_003E5__2 = null;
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
	private struct _003CRefreshActivityAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DiceGameViewData> _003C_003Et__builder;

		public int activityId;

		private DiceGameActivityData _003Cowner_003E5__2;

		private int _003Cgeneration_003E5__3;

		private int _003CrequestSerial_003E5__4;

		private Awaiter<IMessage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Expected Obj, but got Unknown
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameViewData result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cc;
				}
				_003Cowner_003E5__2 = DiceGameController.Instance.GetActivityData(activityId);
				if (activityId > 0 && _003Cowner_003E5__2 != null)
				{
					_003Cgeneration_003E5__3 = Generation;
					_003CrequestSerial_003E5__4 = ++RefreshSerial;
					val = WaitForEntryResponseAsync((ERequestMessageId)23711, (IMessage)new DiceGameActivityDataRequest
					{
						ActivityId = activityId
					}, _003Cgeneration_003E5__3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRefreshActivityAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00cc;
				}
				result = null;
				goto end_IL_0007;
				IL_00cc:
				IMessage result2 = val.GetResult();
				DiceGameActivityDataResponse val2 = (DiceGameActivityDataResponse)(object)((result2 is DiceGameActivityDataResponse) ? result2 : null);
				if (_003Cgeneration_003E5__3 != Generation || _003CrequestSerial_003E5__4 != RefreshSerial || DiceGameController.Instance.GetActivityData(activityId) != _003Cowner_003E5__2)
				{
					result = null;
				}
				else if (val2 == null || (int)val2.ErrorCode != 0 || val2.Data == null || val2.Data.ActivityId != activityId)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] activity refresh failed activity={activityId} code={((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null))}", default(ReadOnlySpan<(string, object)>));
					if (val2 != null && (int)val2.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)27911);
					}
					result = null;
				}
				else
				{
					_003Cowner_003E5__2.ApplyActivityInfo(val2.Data);
					result = _003Cowner_003E5__2.GetViewData();
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cowner_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cowner_003E5__2 = null;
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
	private struct _003CRefreshNpcListAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DiceGameViewData> _003C_003Et__builder;

		public int activityId;

		private DiceGameActivityData _003Cowner_003E5__2;

		private int _003Cgeneration_003E5__3;

		private int _003CrequestSerial_003E5__4;

		private Awaiter<IMessage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Expected Obj, but got Unknown
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameViewData result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				}
				_003Cowner_003E5__2 = DiceGameController.Instance.GetActivityData(activityId);
				if (activityId > 0 && _003Cowner_003E5__2 != null)
				{
					_003Cgeneration_003E5__3 = Generation;
					_003CrequestSerial_003E5__4 = ++NpcListSerial;
					val = WaitForEntryResponseAsync((ERequestMessageId)21069, (IMessage)new DiceGameNpcListRequest
					{
						ActivityId = activityId
					}, _003Cgeneration_003E5__3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRefreshNpcListAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00cf;
				}
				result = null;
				goto end_IL_0007;
				IL_00cf:
				IMessage result2 = val.GetResult();
				DiceGameNpcListResponse val2 = (DiceGameNpcListResponse)(object)((result2 is DiceGameNpcListResponse) ? result2 : null);
				if (_003Cgeneration_003E5__3 != Generation || _003CrequestSerial_003E5__4 != NpcListSerial || DiceGameController.Instance.GetActivityData(activityId) != _003Cowner_003E5__2)
				{
					result = null;
				}
				else if (val2 == null || (int)val2.ErrorCode != 0)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] npc list refresh failed activity={activityId} code={((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null))}", default(ReadOnlySpan<(string, object)>));
					if (val2 != null && (int)val2.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)18161);
					}
					result = null;
				}
				else
				{
					DiceGameViewData viewData = _003Cowner_003E5__2.GetViewData();
					if (viewData == null)
					{
						result = null;
					}
					else
					{
						DiceGameViewData diceGameViewData = viewData.WithNpcList((IEnumerable<DiceGameNpcEntry>)val2.NpcList);
						_003Cowner_003E5__2.SetViewData(diceGameViewData);
						result = diceGameViewData;
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cowner_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cowner_003E5__2 = null;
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
	private struct _003CShowUnfinishedMatchConfirmAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EUnfinishedMatchDecision> _003C_003Et__builder;

		public int lossFunds;

		public int activityId;

		public int unfinishedInstanceId;

		public int generation;

		private Awaiter<EUnfinishedMatchDecision> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EUnfinishedMatchDecision result;
			try
			{
				Awaiter<EUnfinishedMatchDecision> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016f;
				}
				EConfirmBoxConfigId configId = ((lossFunds <= 0) ? EConfirmBoxConfigId.DiceGameReconnectNormalConfirm : EConfirmBoxConfigId.DiceGameReconnectBetConfirm);
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(configId)
				{
					IsEscViewTriggerCallBack = false
				};
				if (lossFunds > 0)
				{
					string unfinishedMatchCurrencyIconTag = GetUnfinishedMatchCurrencyIconTag(activityId, unfinishedInstanceId);
					confirmBoxDataNew.SetTextArgs(unfinishedMatchCurrencyIconTag, lossFunds.ToString());
				}
				UniTaskCompletionSource<EUnfinishedMatchDecision> decisionSource = new UniTaskCompletionSource<EUnfinishedMatchDecision>();
				confirmBoxDataNew.FunctionMap[1] = () =>
				{
					decisionSource.TrySetResult(EUnfinishedMatchDecision.AbandonAndPrepare);
				};
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					decisionSource.TrySetResult(EUnfinishedMatchDecision.Reconnect);
				};
				confirmBoxDataNew.DestroyFunction = () =>
				{
					decisionSource.TrySetResult(EUnfinishedMatchDecision.Dismissed);
				};
				if (ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
				{
					LevelLoadingModel instance = LevelLoadingModel.Instance;
					if (instance != null && instance.GetPerformByReason(ELoadingReason.Common).HasValue)
					{
						LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "OpenSystem");
					}
					val = decisionSource.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EUnfinishedMatchDecision>, _003CShowUnfinishedMatchConfirmAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_016f;
				}
				result = EUnfinishedMatchDecision.Dismissed;
				goto end_IL_0007;
				IL_016f:
				EUnfinishedMatchDecision result2 = val.GetResult();
				result = ((generation == Generation) ? result2 : EUnfinishedMatchDecision.Dismissed);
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
	private struct _003CStartDirectBattleEntryAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public int generation;

		public int npcId;

		public int instanceId;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				Awaiter<DiceGameViewData> val;
				if (num != 0)
				{
					val = RefreshNpcListAsync(activityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CStartDirectBattleEntryAsync_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DiceGameViewData result = val.GetResult();
				if (generation != Generation || result == null)
				{
					result2 = false;
				}
				else
				{
					DiceGamePrepareView diceGamePrepareView = new DiceGamePrepareView();
					diceGamePrepareView.Initialize(result, new DiceGamePrepareOpenParam
					{
						ActivityId = activityId,
						NpcId = npcId,
						InstanceId = instanceId,
						LoadoutIndex = result.CurLoadoutIndex
					});
					DiceGameEntryContext diceGameEntryContext = diceGamePrepareView.CreateEntryContext();
					if (diceGameEntryContext == null)
					{
						ScrollingTipsController.Instance.ShowTipsByText(diceGamePrepareView.ValidationMessage);
						result2 = false;
					}
					else
					{
						UniTaskExtensions.Forget<bool>(EnterAsync(diceGameEntryContext));
						result2 = true;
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
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CSwitchLoadoutAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public int loadoutIndex;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = DiceGameOutgameController.SwitchLoadoutAsync(activityId, loadoutIndex).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSwitchLoadoutAsync_003Ed__21>(ref val, ref this);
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
	private struct _003CTryEnterFromSystemBoardAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public int npcId;

		public int instanceId;

		private int _003Cgeneration_003E5__2;

		private int _003CunfinishedInstanceId_003E5__3;

		private int _003ClossFunds_003E5__4;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private Awaiter<EUnfinishedMatchDecision> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if ((uint)num <= 5u)
				{
					goto IL_0088;
				}
				if (!CheckActivityId(activityId, "TryEnterFromSystemBoardAsync") || npcId <= 0 || instanceId <= 0)
				{
					result = false;
				}
				else if (EnterPending || NpcPrepareCheckPending)
				{
					result = false;
				}
				else
				{
					DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(activityId);
					if (activityData != null && activityData.CheckIfInOpenTime() && activityData.IsUnLock())
					{
						NpcPrepareCheckPending = true;
						_003Cgeneration_003E5__2 = Generation;
						goto IL_0088;
					}
					result = false;
				}
				goto end_IL_0007;
				IL_0088:
				try
				{
					Awaiter<DiceGameViewData> val3;
					Awaiter<EUnfinishedMatchDecision> val2;
					Awaiter<bool> val;
					DiceGameViewData result2;
					EUnfinishedMatchDecision result3;
					switch (num)
					{
					default:
						val3 = RefreshActivityAsync(activityId).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CTryEnterFromSystemBoardAsync_003Ed__24>(ref val3, ref this);
							return;
						}
						goto IL_0106;
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0106;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ac;
					case 2:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_023d;
					case 3:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02cb;
					case 4:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_034e;
					case 5:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_03da;
						}
						IL_01ac:
						result = val.GetResult();
						break;
						IL_0106:
						result2 = val3.GetResult();
						if (_003Cgeneration_003E5__2 != Generation || result2 == null)
						{
							result = false;
							break;
						}
						_003CunfinishedInstanceId_003E5__3 = result2.UnfinishedMatchInsId;
						if (_003CunfinishedInstanceId_003E5__3 <= 0)
						{
							val = StartDirectBattleEntryAsync(activityId, npcId, instanceId, _003Cgeneration_003E5__2).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryEnterFromSystemBoardAsync_003Ed__24>(ref val, ref this);
								return;
							}
							goto IL_01ac;
						}
						_003ClossFunds_003E5__4 = Math.Max(0, result2.LossFunds);
						val2 = ShowUnfinishedMatchConfirmAsync(activityId, _003CunfinishedInstanceId_003E5__3, _003ClossFunds_003E5__4, _003Cgeneration_003E5__2).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EUnfinishedMatchDecision>, _003CTryEnterFromSystemBoardAsync_003Ed__24>(ref val2, ref this);
							return;
						}
						goto IL_023d;
						IL_034e:
						if (!val.GetResult() || _003Cgeneration_003E5__2 != Generation)
						{
							result = false;
							break;
						}
						val = StartDirectBattleEntryAsync(activityId, npcId, instanceId, _003Cgeneration_003E5__2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryEnterFromSystemBoardAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_03da;
						IL_023d:
						result3 = val2.GetResult();
						if (_003Cgeneration_003E5__2 != Generation)
						{
							result = false;
							break;
						}
						if (result3 == EUnfinishedMatchDecision.Reconnect)
						{
							val = EnterReconnectAsync(activityId, _003CunfinishedInstanceId_003E5__3, _003ClossFunds_003E5__4).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryEnterFromSystemBoardAsync_003Ed__24>(ref val, ref this);
								return;
							}
							goto IL_02cb;
						}
						if (result3 == EUnfinishedMatchDecision.AbandonAndPrepare)
						{
							val = QuitUnfinishedMatchOutsideAsync(activityId, _003CunfinishedInstanceId_003E5__3, _003Cgeneration_003E5__2).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryEnterFromSystemBoardAsync_003Ed__24>(ref val, ref this);
								return;
							}
							goto IL_034e;
						}
						result = false;
						break;
						IL_02cb:
						val.GetResult();
						result = false;
						break;
						IL_03da:
						result = val.GetResult();
						break;
					}
				}
				finally
				{
					if (num < 0 && _003Cgeneration_003E5__2 == Generation)
					{
						NpcPrepareCheckPending = false;
					}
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
	private struct _003CTryOpenPrepareFromNpcAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public int npcId;

		private int _003Cgeneration_003E5__2;

		private int _003CunfinishedInstanceId_003E5__3;

		private int _003ClossFunds_003E5__4;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private Awaiter<EUnfinishedMatchDecision> _003C_003Eu__2;

		private Awaiter<bool> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if ((uint)num <= 3u)
				{
					goto IL_0076;
				}
				if (!CheckActivityId(activityId, "TryOpenPrepareFromNpcAsync"))
				{
					result = false;
				}
				else if (EnterPending || NpcPrepareCheckPending)
				{
					result = false;
				}
				else
				{
					DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(activityId);
					if (activityData != null && activityData.CheckIfInOpenTime() && activityData.IsUnLock())
					{
						NpcPrepareCheckPending = true;
						_003Cgeneration_003E5__2 = Generation;
						goto IL_0076;
					}
					result = false;
				}
				goto end_IL_0007;
				IL_0076:
				try
				{
					Awaiter<DiceGameViewData> val3;
					Awaiter<EUnfinishedMatchDecision> val2;
					Awaiter<bool> val;
					DiceGameViewData result2;
					EUnfinishedMatchDecision result3;
					switch (num)
					{
					default:
						val3 = RefreshActivityAsync(activityId).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CTryOpenPrepareFromNpcAsync_003Ed__23>(ref val3, ref this);
							return;
						}
						goto IL_00ec;
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ec;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01bd;
					case 2:
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_024b;
					case 3:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02ce;
						}
						IL_024b:
						val.GetResult();
						result = false;
						break;
						IL_00ec:
						result2 = val3.GetResult();
						if (_003Cgeneration_003E5__2 != Generation || result2 == null)
						{
							result = false;
							break;
						}
						_003CunfinishedInstanceId_003E5__3 = result2.UnfinishedMatchInsId;
						if (_003CunfinishedInstanceId_003E5__3 <= 0)
						{
							OpenPrepare(activityId, npcId);
							result = true;
							break;
						}
						_003ClossFunds_003E5__4 = Math.Max(0, result2.LossFunds);
						val2 = ShowUnfinishedMatchConfirmAsync(activityId, _003CunfinishedInstanceId_003E5__3, _003ClossFunds_003E5__4, _003Cgeneration_003E5__2).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EUnfinishedMatchDecision>, _003CTryOpenPrepareFromNpcAsync_003Ed__23>(ref val2, ref this);
							return;
						}
						goto IL_01bd;
						IL_02ce:
						if (!val.GetResult() || _003Cgeneration_003E5__2 != Generation)
						{
							result = false;
							break;
						}
						OpenPrepare(activityId, npcId);
						result = true;
						break;
						IL_01bd:
						result3 = val2.GetResult();
						if (_003Cgeneration_003E5__2 != Generation)
						{
							result = false;
							break;
						}
						if (result3 == EUnfinishedMatchDecision.Reconnect)
						{
							val = EnterReconnectAsync(activityId, _003CunfinishedInstanceId_003E5__3, _003ClossFunds_003E5__4).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryOpenPrepareFromNpcAsync_003Ed__23>(ref val, ref this);
								return;
							}
							goto IL_024b;
						}
						if (result3 == EUnfinishedMatchDecision.AbandonAndPrepare)
						{
							val = QuitUnfinishedMatchOutsideAsync(activityId, _003CunfinishedInstanceId_003E5__3, _003Cgeneration_003E5__2).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__3 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryOpenPrepareFromNpcAsync_003Ed__23>(ref val, ref this);
								return;
							}
							goto IL_02ce;
						}
						result = false;
						break;
					}
				}
				finally
				{
					if (num < 0 && _003Cgeneration_003E5__2 == Generation)
					{
						NpcPrepareCheckPending = false;
					}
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
	private struct _003CWaitForEntryResponseAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IMessage> _003C_003Et__builder;

		public ERequestMessageId requestId;

		public IMessage request;

		public int generation;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IMessage result2;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					val = Net.Instance.CallAsync(requestId, request, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CWaitForEntryResponseAsync_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IMessage result = val.GetResult();
				result2 = ((generation == Generation) ? result : null);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	private static bool EnterPending;

	private static bool NpcPrepareCheckPending;

	private static int Generation;

	private static int RefreshSerial;

	private static int NpcListSerial;

	public static bool IsEntering => EnterPending;

	static DiceGameEntryController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		EnterPending = false;
		NpcPrepareCheckPending = false;
		Generation = 0;
		RefreshSerial = 0;
		NpcListSerial = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		EnterPending = false;
		NpcPrepareCheckPending = false;
		Generation++;
		RefreshSerial++;
		NpcListSerial++;
	}

	public static void Reset()
	{
		Generation++;
		EnterPending = false;
		NpcPrepareCheckPending = false;
	}

	public static bool CheckActivityId(int activityId, string source)
	{
		if (activityId > 0)
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Source", source);
		buffer[1] = ("ActivityId", activityId);
		instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] 缺少活动Id", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	public static void OpenPrepare(int activityId, int npcId = 0, int instanceId = 0)
	{
		if (CheckActivityId(activityId, "OpenPrepare"))
		{
			DiceGameEntryContext current = DiceGameEntryState.Current;
			UiManager.Instance.OpenView(EUiViewName.DiceGamePrepareWarView, new DiceGamePrepareOpenParam
			{
				ActivityId = activityId,
				NpcId = npcId,
				InstanceId = instanceId,
				BetAmount = ((current != null && current.ActivityId == activityId && current.NpcId == npcId) ? new int?(current.BetAmount) : ((int?)null))
			});
		}
	}

	public static void OpenNextOpponent(DiceGameEntryContext? context)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (context == null)
		{
			context = EnsureEntryContextForInstance(CreatureModel.Instance?.GetInstanceId() ?? 0);
		}
		if (context == null || !CheckActivityId(context.ActivityId, "OpenNextOpponent"))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] open next opponent missing entry context, falling back to leave instance", default(ReadOnlySpan<(string, object)>));
			UniTaskExtensions.Forget<bool>(DiceGameMatchController.Instance.LeaveSettlementAsync(DiceGameSettlementDestination.World));
		}
		else
		{
			OpenNpcMap(context.ActivityId, 0, EDiceGameMapOpenSource.InstanceSettlement);
		}
	}

	public static void OpenRetryPrepare(DiceGameEntryContext? context)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (context == null)
		{
			context = EnsureEntryContextForInstance(CreatureModel.Instance?.GetInstanceId() ?? 0);
		}
		if (context == null || !CheckActivityId(context.ActivityId, "OpenRetryPrepare"))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] open retry prepare missing entry context, falling back to leave instance", default(ReadOnlySpan<(string, object)>));
			UniTaskExtensions.Forget<bool>(DiceGameMatchController.Instance.LeaveSettlementAsync(DiceGameSettlementDestination.World));
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.DiceGamePrepareWarView, new DiceGamePrepareOpenParam
		{
			ActivityId = context.ActivityId,
			NpcId = context.NpcId,
			InstanceId = context.InstanceId,
			LoadoutIndex = context.LoadoutIndex,
			BetAmount = context.BetAmount,
			LeaveInstanceOnClose = true
		});
	}

	public static DiceGameEntryContext? EnsureEntryContextForInstance(int instanceId)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		DiceGameEntryContext current = DiceGameEntryState.Current;
		if (instanceId <= 0)
		{
			return current;
		}
		if (current != null && current.InstanceId == instanceId && current.ActivityId > 0)
		{
			return current;
		}
		if (!TryResolveDungeonOwnership(instanceId, 0, out var dungeonConfig, out var matchedGroup, out var resolvedActivityId, out var npcId))
		{
			Log.Instance.Warn((ELogModule)202, (ELogAuthor)59, "[DiceGame] unable to synthesize entry context for instance", new ReadOnlySpan<(string, object)>(("InstanceId", (object)instanceId)));
			return current;
		}
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(resolvedActivityId);
		DiceGameEntryContext diceGameEntryContext = (DiceGameEntryState.Current = BuildEntryContext(resolvedActivityId, npcId, instanceId, dungeonConfig, matchedGroup, viewData, viewData?.LossFunds ?? 0));
		if (viewData == null || viewData.NpcList.Count == 0)
		{
			UniTaskExtensions.Forget(HydrateFallbackEntryContextAsync(resolvedActivityId, npcId, instanceId, dungeonConfig, matchedGroup, diceGameEntryContext, Generation));
		}
		return diceGameEntryContext;
	}

	[AsyncStateMachine(typeof(_003CHydrateFallbackEntryContextAsync_003Ed__17))]
	private static UniTask HydrateFallbackEntryContextAsync(int activityId, int npcId, int instanceId, DiceGameDungeon dungeonConfig, DiceGameDungeonGroup matchedGroup, DiceGameEntryContext initialContext, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CHydrateFallbackEntryContextAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj.npcId = npcId;
		obj.instanceId = instanceId;
		obj.dungeonConfig = dungeonConfig;
		obj.matchedGroup = matchedGroup;
		obj.initialContext = initialContext;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHydrateFallbackEntryContextAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void OpenNpcMap(int activityId, int npcId, EDiceGameMapOpenSource source, Nullable challengeType = null)
	{
		if (!CheckActivityId(activityId, "OpenNpcMap"))
		{
			return;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.WorldMapView);
		if (viewByName == null || viewByName.IsShowOrShowing || viewByName.IsHideOrHiding)
		{
			DiceGameMapNpcData defaultMapNpc = DiceGameModel.Instance.GetDefaultMapNpc(activityId, npcId);
			DiceGameMapEntrancePanelParam diceGameMapEntrancePanelParam = new DiceGameMapEntrancePanelParam
			{
				ActivityId = activityId,
				NpcId = npcId,
				Source = source,
				ChallengeType = challengeType
			};
			int mapId = DiceGameMapUtil.GetMapId(defaultMapNpc, DiceGameConfig.Instance.GetNpcParams());
			WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams
			{
				MarkId = (defaultMapNpc?.MarkId ?? 0),
				MarkType = EMarkType.DiceGameNpc,
				MapId = mapId,
				IsNotFocal = true,
				IsNotFocusTween = true,
				SkipToExtraUiName = EWorldMapExtraUiPanelName.DiceGameMap,
				SkipToExtraUiParam = diceGameMapEntrancePanelParam
			};
			if (defaultMapNpc == null || defaultMapNpc.MarkId == 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ActivityId", activityId);
				buffer[1] = ("NpcId", npcId);
				instance.Error((ELogModule)202, (ELogAuthor)59, "骰子地图找不到可用的NPC标记", (ReadOnlySpan<(string, object)>)buffer);
				WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, worldMapViewOpenParams);
			}
			else
			{
				WorldMapController.Instance.OpenExtraUi(EWorldMapExtraUiPanelName.DiceGameMap, worldMapViewOpenParams, diceGameMapEntrancePanelParam);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshActivityAsync_003Ed__19))]
	public static UniTask<DiceGameViewData?> RefreshActivityAsync(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshActivityAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DiceGameViewData>.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshActivityAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshNpcListAsync_003Ed__20))]
	public static UniTask<DiceGameViewData?> RefreshNpcListAsync(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNpcListAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DiceGameViewData>.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNpcListAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSwitchLoadoutAsync_003Ed__21))]
	public static UniTask<bool> SwitchLoadoutAsync(int activityId, int loadoutIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchLoadoutAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj.loadoutIndex = loadoutIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchLoadoutAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForEntryResponseAsync_003Ed__22))]
	private static UniTask<IMessage?> WaitForEntryResponseAsync(ERequestMessageId requestId, IMessage request, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForEntryResponseAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IMessage>.Create();
		obj.requestId = requestId;
		obj.request = request;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForEntryResponseAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryOpenPrepareFromNpcAsync_003Ed__23))]
	public static UniTask<bool> TryOpenPrepareFromNpcAsync(int activityId, int npcId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryOpenPrepareFromNpcAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj.npcId = npcId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryOpenPrepareFromNpcAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryEnterFromSystemBoardAsync_003Ed__24))]
	public static UniTask<bool> TryEnterFromSystemBoardAsync(int activityId, int npcId, int instanceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTryEnterFromSystemBoardAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj.npcId = npcId;
		obj.instanceId = instanceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryEnterFromSystemBoardAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartDirectBattleEntryAsync_003Ed__25))]
	private static UniTask<bool> StartDirectBattleEntryAsync(int activityId, int npcId, int instanceId, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CStartDirectBattleEntryAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj.npcId = npcId;
		obj.instanceId = instanceId;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartDirectBattleEntryAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowUnfinishedMatchConfirmAsync_003Ed__26))]
	private static UniTask<EUnfinishedMatchDecision> ShowUnfinishedMatchConfirmAsync(int activityId, int unfinishedInstanceId, int lossFunds, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowUnfinishedMatchConfirmAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EUnfinishedMatchDecision>.Create();
		obj.activityId = activityId;
		obj.unfinishedInstanceId = unfinishedInstanceId;
		obj.lossFunds = lossFunds;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowUnfinishedMatchConfirmAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CQuitUnfinishedMatchOutsideAsync_003Ed__27))]
	private static UniTask<bool> QuitUnfinishedMatchOutsideAsync(int activityId, int unfinishedInstanceId, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CQuitUnfinishedMatchOutsideAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj.unfinishedInstanceId = unfinishedInstanceId;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQuitUnfinishedMatchOutsideAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnterReconnectAsync_003Ed__28))]
	public static UniTask<bool> EnterReconnectAsync(int activityId, int unfinishedInstanceId, int lossFunds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterReconnectAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj.unfinishedInstanceId = unfinishedInstanceId;
		obj.lossFunds = lossFunds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterReconnectAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBuildReconnectEntryContextAsync_003Ed__29))]
	private static UniTask<DiceGameEntryContext?> BuildReconnectEntryContextAsync(int fallbackActivityId, int unfinishedInstanceId, int lossFunds, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CBuildReconnectEntryContextAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DiceGameEntryContext>.Create();
		obj.fallbackActivityId = fallbackActivityId;
		obj.unfinishedInstanceId = unfinishedInstanceId;
		obj.lossFunds = lossFunds;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBuildReconnectEntryContextAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static bool TryResolveDungeonOwnership(int instanceId, int fallbackActivityId, out DiceGameDungeon dungeonConfig, out DiceGameDungeonGroup matchedGroup, out int resolvedActivityId, out int npcId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		dungeonConfig = default;
		matchedGroup = default;
		resolvedActivityId = fallbackActivityId;
		npcId = 0;
		Nullable dungeon = DiceGameConfig.Instance.GetDungeon(instanceId);
		if (instanceId <= 0 || !dungeon.HasValue)
		{
			return false;
		}
		dungeonConfig = dungeon.Value;
		bool flag = false;
		foreach (DiceGameDungeonGroup dungeonGroup in DiceGameConfig.Instance.GetDungeonGroups())
		{
			DiceGameDungeonGroup current = dungeonGroup;
			for (int i = 0; i < current.InsListLength; i++)
			{
				if (current.InsList(i) != instanceId)
				{
					continue;
				}
				matchedGroup = current;
				flag = true;
				npcId = current.NpcId;
				int num;
				if (current.ActivityId <= 0)
				{
					Nullable npc = DiceGameConfig.Instance.GetNpc(npcId);
					if (!npc.HasValue)
					{
						num = 0;
					}
					else
					{
						DiceGameNpc valueOrDefault = npc.GetValueOrDefault();
						num = valueOrDefault.ActivityId;
					}
				}
				else
				{
					num = current.ActivityId;
				}
				int num2 = num;
				if (num2 > 0)
				{
					resolvedActivityId = num2;
				}
				break;
			}
			if (flag)
			{
				break;
			}
		}
		if (flag && resolvedActivityId > 0)
		{
			return npcId > 0;
		}
		return false;
	}

	private static DiceGameEntryContext BuildEntryContext(int activityId, int npcId, int instanceId, DiceGameDungeon dungeonConfig, DiceGameDungeonGroup matchedGroup, DiceGameViewData? snapshot, int betAmount)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Invalid comparison between Unknown and I4
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Invalid comparison between Unknown and I4
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		DiceGameNpcSnapshot diceGameNpcSnapshot = null;
		if (snapshot != null)
		{
			foreach (DiceGameNpcSnapshot npc2 in snapshot.NpcList)
			{
				if (npc2.NpcId == npcId)
				{
					diceGameNpcSnapshot = npc2;
					break;
				}
			}
		}
		DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot = null;
		if (diceGameNpcSnapshot != null)
		{
			foreach (DiceGameNpcDungeonSnapshot item in diceGameNpcSnapshot.DungeonInfo)
			{
				if (ResolveInstanceId(npcId, item) == instanceId || item.Id == instanceId)
				{
					diceGameNpcDungeonSnapshot = item;
					break;
				}
			}
		}
		DiceGameChallengeType val = (DiceGameChallengeType)((diceGameNpcDungeonSnapshot == null) ? matchedGroup.ChallengeType : ((int)diceGameNpcDungeonSnapshot.ChallengeType));
		int valueOrDefault = (snapshot?.RankInfo?.RankLevel).GetValueOrDefault();
		int num = dungeonConfig.Rank;
		if (num <= 0 && (int)val == 2 && diceGameNpcDungeonSnapshot != null)
		{
			num = GetSparringRankLevel(npcId, diceGameNpcDungeonSnapshot, valueOrDefault);
		}
		int num2 = 0;
		DiceGameLoadoutSnapshot selfLoadout = null;
		if (snapshot != null && snapshot.CurLoadoutIndex >= 0 && snapshot.CurLoadoutIndex < snapshot.Loadouts.Count)
		{
			num2 = snapshot.CurLoadoutIndex;
			selfLoadout = snapshot.Loadouts[num2];
		}
		else if (snapshot != null && snapshot.Loadouts.Count > 0)
		{
			num2 = 0;
			selfLoadout = snapshot.Loadouts[0];
		}
		int costItemId = ResolveCurrencyItemId(activityId, instanceId, matchedGroup);
		Nullable npc = DiceGameConfig.Instance.GetNpc(npcId);
		int num3;
		if (!npc.HasValue)
		{
			num3 = 0;
		}
		else
		{
			DiceGameNpc valueOrDefault2 = npc.GetValueOrDefault();
			num3 = (valueOrDefault2.IsBoss ? 1 : 0);
		}
		bool isBoss = (byte)num3 != 0;
		bool isFirstClear = diceGameNpcDungeonSnapshot != null && (int)diceGameNpcDungeonSnapshot.ChallengeStatus != 1;
		return new DiceGameEntryContext
		{
			ActivityId = activityId,
			NpcId = npcId,
			InstanceId = instanceId,
			DungeonGroupId = matchedGroup.Id,
			ChallengeType = val,
			RankLevel = valueOrDefault,
			NpcRankLevel = num,
			BetAmount = Math.Max(0, betAmount),
			LoadoutIndex = num2,
			SelfLoadout = selfLoadout,
			NpcLoadout = diceGameNpcDungeonSnapshot?.Loadout,
			RewardPool = (diceGameNpcDungeonSnapshot?.RewardPool ?? 0),
			WeatherId = dungeonConfig.WeatherId,
			CostItemId = costItemId,
			IsBoss = isBoss,
			IsFirstClear = isFirstClear
		};
	}

	private static int ResolveCurrencyItemId(int activityId, int instanceId, Nullable dungeonGroup)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		Nullable dungeon = DiceGameConfig.Instance.GetDungeon(instanceId);
		int num;
		if (!dungeon.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameDungeon valueOrDefault = dungeon.GetValueOrDefault();
			num = valueOrDefault.ChallengeCostItemId;
		}
		int num2 = num;
		if (num2 > 0)
		{
			return num2;
		}
		if (dungeonGroup.HasValue)
		{
			DiceGameDungeonGroup value = dungeonGroup.Value;
			if (value.ChallengeCostItemId > 0)
			{
				value = dungeonGroup.Value;
				return value.ChallengeCostItemId;
			}
		}
		foreach (DiceGameDungeonGroup dungeonGroup2 in DiceGameConfig.Instance.GetDungeonGroups())
		{
			DiceGameDungeonGroup current = dungeonGroup2;
			if (current.ChallengeCostItemId <= 0)
			{
				continue;
			}
			int num3;
			if (current.ActivityId <= 0)
			{
				Nullable npc = DiceGameConfig.Instance.GetNpc(current.NpcId);
				if (!npc.HasValue)
				{
					num3 = 0;
				}
				else
				{
					DiceGameNpc valueOrDefault2 = npc.GetValueOrDefault();
					num3 = valueOrDefault2.ActivityId;
				}
			}
			else
			{
				num3 = current.ActivityId;
			}
			if (num3 == activityId)
			{
				return current.ChallengeCostItemId;
			}
		}
		return 0;
	}

	private static string GetUnfinishedMatchCurrencyIconTag(int activityId, int instanceId)
	{
		int num = ResolveCurrencyItemId(activityId, instanceId, null);
		if (num <= 0)
		{
			return string.Empty;
		}
		string text = InventoryConfig.Instance.GetItemConfigData(num)?.IconSmall;
		if (string.IsNullOrEmpty(text))
		{
			text = DiceGameUtil.GetRewardItemIcon(num);
		}
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		return "<texture=" + text + "/>";
	}

	[AsyncStateMachine(typeof(_003CEnterAsync_003Ed__34))]
	public static UniTask<bool> EnterAsync(DiceGameEntryContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteEnterDungeonAsync_003Ed__35))]
	private static UniTask<bool> ExecuteEnterDungeonAsync(DiceGameEntryContext context, DiceGameActivityData owner)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteEnterDungeonAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.context = context;
		obj.owner = owner;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteEnterDungeonAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static Nullable GetChallengeGroup(int npcId, DiceGameNpcDungeonSnapshot challenge)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between I4 and Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		foreach (DiceGameDungeonGroup dungeonGroup in DiceGameConfig.Instance.GetDungeonGroups())
		{
			DiceGameDungeonGroup current = dungeonGroup;
			if (current.NpcId == npcId && current.ChallengeType == (int)challenge.ChallengeType)
			{
				return current;
			}
		}
		return null;
	}

	public static int ResolveInstanceId(int npcId, DiceGameNpcDungeonSnapshot challenge)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Nullable challengeGroup = GetChallengeGroup(npcId, challenge);
		if (!challengeGroup.HasValue)
		{
			return 0;
		}
		int num = 0;
		DiceGameDungeonGroup value;
		while (true)
		{
			int num2 = num;
			value = challengeGroup.Value;
			if (num2 >= value.InsListLength)
			{
				break;
			}
			value = challengeGroup.Value;
			int num3 = value.InsList(num);
			if (num3 == challenge.Id || num3 == challenge.RankLevel)
			{
				return num3;
			}
			num++;
		}
		value = challengeGroup.Value;
		if (value.InsListLength == 1)
		{
			value = challengeGroup.Value;
			return value.InsList(0);
		}
		return 0;
	}

	public static int GetSparringRankLevel(int npcId, DiceGameNpcDungeonSnapshot challenge, int playerRank)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		int num = ((playerRank > 1) ? (playerRank - 1) : playerRank);
		Nullable challengeGroup = GetChallengeGroup(npcId, challenge);
		if (!challengeGroup.HasValue)
		{
			return num;
		}
		int num2 = int.MaxValue;
		int num3 = 0;
		while (true)
		{
			int num4 = num3;
			DiceGameDungeonGroup value = challengeGroup.Value;
			if (num4 >= value.InsListLength)
			{
				break;
			}
			DiceGameConfig instance = DiceGameConfig.Instance;
			value = challengeGroup.Value;
			Nullable dungeon = instance.GetDungeon(value.InsList(num3));
			int num5;
			if (!dungeon.HasValue)
			{
				num5 = 0;
			}
			else
			{
				DiceGameDungeon valueOrDefault = dungeon.GetValueOrDefault();
				num5 = valueOrDefault.Rank;
			}
			int num6 = num5;
			if (num6 > 0)
			{
				num2 = Math.Min(num2, num6);
			}
			num3++;
		}
		if (num2 != int.MaxValue)
		{
			return Math.Max(num2, num);
		}
		return num;
	}

	public static int GetUnlockedBadgeSlots(int activityId, int rankLevel)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Nullable activity = DiceGameConfig.Instance.GetActivity(activityId);
		int num;
		if (!activity.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
			num = valueOrDefault.BadgeEquipMaxCount;
		}
		int num2 = num;
		if (num2 <= 0)
		{
			return 0;
		}
		int val = 1;
		foreach (DiceGameRank rank in DiceGameConfig.Instance.GetRanks(activityId))
		{
			DiceGameRank current = rank;
			if (current.Obtainable && current.RankLevel <= rankLevel)
			{
				val = Math.Max(val, current.UnlockBadgeSlot);
			}
		}
		return Math.Min(val, num2);
	}

	public static Nullable GetRankConfig(int activityId, int rankLevel)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		foreach (DiceGameRank rank in DiceGameConfig.Instance.GetRanks(activityId))
		{
			DiceGameRank current = rank;
			if (current.RankLevel == rankLevel)
			{
				return current;
			}
		}
		return null;
	}

	public static string GetChallengeName(DiceGameChallengeType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)type switch
		{
			0 => ConfigMultiTextLang.GetLocalTextNew("FateDice_Preparation_Easy", (string)null) ?? string.Empty, 
			1 => ConfigMultiTextLang.GetLocalTextNew("FateDice_Preparation_Hard", (string)null) ?? string.Empty, 
			2 => ConfigMultiTextLang.GetLocalTextNew("FateDice_Preparation_Sparring", (string)null) ?? string.Empty, 
			_ => ConfigMultiTextLang.GetLocalTextNew("DiceGame_Challenge", (string)null) ?? string.Empty, 
		};
	}

	public static bool IsRankChallenge(bool isBoss, Nullable type, bool firstClear)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return (isBoss && type == (Nullable)0) & firstClear;
	}

	public static string GetNpcName(int npcId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable npc = DiceGameConfig.Instance.GetNpc(npcId);
		object obj;
		if (!npc.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameNpc valueOrDefault = npc.GetValueOrDefault();
			obj = valueOrDefault.NpcName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null) ?? string.Empty;
	}
}
