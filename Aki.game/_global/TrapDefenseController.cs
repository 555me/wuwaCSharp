using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

[Controller(0)]
public class TrapDefenseController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenTrapDefenseBossComingTips_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public Action callback;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					TrapDefenseBossComingTipsData param = new TrapDefenseBossComingTipsData
					{
						Callback = callback
					};
					val = UiManager.Instance.OpenViewAsync(EUiViewName.TrapDefenseEventBossComingTips, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenTrapDefenseBossComingTips_003Ed__30>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003COpenTrapDefenseTerrainChangeTips_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public Action callback;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					TrapDefenseTerrainChangeTipsData param = new TrapDefenseTerrainChangeTipsData
					{
						Callback = callback
					};
					val = UiManager.Instance.OpenViewAsync(EUiViewName.TrapDefenseEventTerrainChangeTips, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenTrapDefenseTerrainChangeTips_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003CRequestBdBuffRefresh_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrapDefenseRefreshGainingGroupRequest val = TrapDefenseRefreshGainingGroupRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)25671, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestBdBuffRefresh_003Ed__40>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseRefreshGainingGroupResponse val3 = (TrapDefenseRefreshGainingGroupResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)20307))
				{
					result = false;
				}
				else
				{
					TrapDefenseModel.Instance?.ProtoBdBuffRefreshResponse(val3);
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
	private struct _003CRequestBdBuffSelect_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int id;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrapDefenseSelectGainingGroupRequest val = TrapDefenseSelectGainingGroupRequest.Create();
					val.GainingGroupId = id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)18252, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestBdBuffSelect_003Ed__39>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseSelectGainingGroupResponse val3 = (TrapDefenseSelectGainingGroupResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)25867);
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
	private struct _003CRequestChallenge_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TrapDefenseLevelData data;

		public bool fromSaveStar;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					int instId = data.Config.InstId;
					List<int> collection = FormationModel.Instance.CurrentFormationData?.RoleIdList;
					TrapDefenseCtx val = TrapDefenseCtx.Create();
					val.ConfigId = data.Id;
					val.NewChallenge = !fromSaveStar;
					InstanceDungeonModel.Instance.InstanceEnterContentText.TrapDefenseCtx = val;
					TrapDefenseModel.Instance?.BattleData.SetHasStartAkEvent(value: false);
					val2 = InstanceDungeonController.Instance.PrewarTeamFightRequest(instId, new List<int>(collection)).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestChallenge_003Ed__41>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val2.GetResult();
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
	private struct _003CRequestTrapDefenseAuxiliaryBranch_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int typeId;

		public int branch;

		public int newId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrapDefenseAuxiliaryBranchRequest val = TrapDefenseAuxiliaryBranchRequest.Create();
					val.Id = typeId;
					val.Branch = branch;
					val2 = Net.Instance.CallAsync((ERequestMessageId)16263, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTrapDefenseAuxiliaryBranch_003Ed__24>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseAuxiliaryBranchResponse val3 = (TrapDefenseAuxiliaryBranchResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)27327))
				{
					result = false;
				}
				else
				{
					TrapDefenseModel.Instance.ViewModelBuildingDevelop.OnItemUpdate(newId);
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
	private struct _003CRequestTrapDefenseBuildingBranch_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int typeId;

		public int branch;

		public int newId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrapDefenseBuildingBranchRequest val = TrapDefenseBuildingBranchRequest.Create();
					val.Id = typeId;
					val.Branch = branch;
					val2 = Net.Instance.CallAsync((ERequestMessageId)17310, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTrapDefenseBuildingBranch_003Ed__23>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseBuildingBranchResponse val3 = (TrapDefenseBuildingBranchResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)16970))
				{
					result = false;
				}
				else
				{
					TrapDefenseModel.Instance.ViewModelBuildingDevelop.OnItemUpdate(newId);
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
	private struct _003CRequestTrapDefenseChallengeQuit_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool needSettle;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected Obj, but got Unknown
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrapDefenseChallengeQuitRequest val = TrapDefenseChallengeQuitRequest.Create();
					AudioSystem.Instance.ExecuteAction("play_2_6_tower_defence_music_ingame", (EAudioActionType)0, (Nullable)null);
					val.Settle = needSettle;
					val2 = Net.Instance.CallAsync((ERequestMessageId)24031, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTrapDefenseChallengeQuit_003Ed__42>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseChallengeQuitResponse val3 = (TrapDefenseChallengeQuitResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)27534);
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
	private struct _003CRequestTrapDefenseCurChallengeInfo_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			int result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrapDefenseCurChallengeInfoRequest val = TrapDefenseCurChallengeInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)19548, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTrapDefenseCurChallengeInfo_003Ed__44>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseCurChallengeInfoResponse val3 = (TrapDefenseCurChallengeInfoResponse)val2.GetResult();
				result = ((!ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)19452)) ? ((val3 == null) ? ((int?)null) : val3.Target?.Count).GetValueOrDefault() : 0);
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
	private struct _003CRequestTrapDefenseDevelopBranch_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int id;

		public TrapDefenseController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseController trapDefenseController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				}
				if (num != 1)
				{
					ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(id);
					if (trapDefenseMachineIdInfo.MachineType == ETrapDefenseMachineType.Auxiliary)
					{
						val = trapDefenseController.RequestTrapDefenseAuxiliaryBranch(trapDefenseMachineIdInfo.DataType, trapDefenseMachineIdInfo.Branch, id).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestTrapDefenseDevelopBranch_003Ed__22>(ref val, ref this);
							return;
						}
						goto IL_009f;
					}
					val = trapDefenseController.RequestTrapDefenseBuildingBranch(trapDefenseMachineIdInfo.DataType, trapDefenseMachineIdInfo.Branch, id).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestTrapDefenseDevelopBranch_003Ed__22>(ref val, ref this);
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
				goto end_IL_000e;
				IL_009f:
				result = val.GetResult();
				end_IL_000e:;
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
	private struct _003CRequestTrapDefenseRewardClaim_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IReadOnlyList<int> ids;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected Obj, but got Unknown
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrapDefenseGetRewardRequest val = TrapDefenseGetRewardRequest.Create();
					val.Ids.AddRange((IEnumerable<int>)ids);
					val2 = Net.Instance.CallAsync((ERequestMessageId)24481, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTrapDefenseRewardClaim_003Ed__46>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseGetRewardResponse val3 = (TrapDefenseGetRewardResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)26764);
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
	private struct _003CRequestTrapDefenseShopPurchase_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ETrapDefenseShopGoodsType type;

		public int id;

		public int count;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Expected Obj, but got Unknown
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrapDefenseBuyShopProductRequest val = TrapDefenseBuyShopProductRequest.Create();
					if (type == ETrapDefenseShopGoodsType.Item)
					{
						val.ItemConfigId = id;
						val.BuyCount = count;
					}
					else if (type == ETrapDefenseShopGoodsType.Buff)
					{
						val.BdGroupConfigId = id;
						val.BuyCount = 1;
					}
					val2 = Net.Instance.CallAsync((ERequestMessageId)17521, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTrapDefenseShopPurchase_003Ed__50>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseBuyShopProductResponse val3 = (TrapDefenseBuyShopProductResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)29351))
				{
					result = false;
				}
				else
				{
					if (val3 != null)
					{
						_ = val3.ErrorCode;
						TrapDefenseModel.Instance.ProtoShopPurchaseResponse(val3.ShopInfo, id);
						ScrollingTipsController.Instance.ShowTipsByTextId(ETrapDefenseTextKey.ShopPurchaseSuccess.ToString());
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
	private struct _003CRequestTrapDefenseShopRefresh_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Expected Obj, but got Unknown
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_008f;
				}
				if (TrapDefenseModel.Instance.ShopData.RemainingRefreshCount > 0)
				{
					TrapDefenseRefreshShopRequest val2 = TrapDefenseRefreshShopRequest.Create();
					val = Net.Instance.CallAsync((ERequestMessageId)17409, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTrapDefenseShopRefresh_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_008f;
				}
				result = false;
				goto end_IL_0007;
				IL_008f:
				TrapDefenseRefreshShopResponse val3 = (TrapDefenseRefreshShopResponse)val.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)29329))
				{
					result = false;
				}
				else
				{
					TrapDefenseModel.Instance.ProtoShopRefreshResponse(val3);
					ScrollingTipsController.Instance.ShowTipsByTextId(ETrapDefenseTextKey.ShopRefreshSuccess.ToString());
					result = true;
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
	private struct _003CRequestTrapDefenseSlotUpdate_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<TrapDefenseSlot> slotList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected Obj, but got Unknown
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrapDefenseSlotUpdateRequest val = TrapDefenseSlotUpdateRequest.Create();
					val.Slot.Add((IEnumerable<TrapDefenseSlot>)slotList);
					val2 = Net.Instance.CallAsync((ERequestMessageId)28106, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTrapDefenseSlotUpdate_003Ed__43>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseSlotUpdateResponse val3 = (TrapDefenseSlotUpdateResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)20401);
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
	private struct _003CRequestTrapDefenseSpecialRewardClaim_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int id;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected Obj, but got Unknown
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TrapDefenseGetSpecialRewardRequest val = TrapDefenseGetSpecialRewardRequest.Create();
					val.Ids.Add(id);
					val2 = Net.Instance.CallAsync((ERequestMessageId)18758, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTrapDefenseSpecialRewardClaim_003Ed__47>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseGetSpecialRewardResponse val3 = (TrapDefenseGetSpecialRewardResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)27113);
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
	private struct _003CRequestTrapDefenseTechUnlock_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int id;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Expected Obj, but got Unknown
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00bc;
				}
				if (TrapDefenseModel.Instance.TalentTreeData.NodeIdMap.TryGetValue(id, out TrapDefenseTalentTreeNodeData value) && TrapDefenseModel.Instance.TalentTreeData.CanNodeAfford(value))
				{
					TrapDefenseTechUnlockRequest val2 = TrapDefenseTechUnlockRequest.Create();
					val2.Id = id;
					val = Net.Instance.CallAsync((ERequestMessageId)21102, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTrapDefenseTechUnlock_003Ed__48>(ref val, ref this);
						return;
					}
					goto IL_00bc;
				}
				result = false;
				goto end_IL_0007;
				IL_00bc:
				TrapDefenseTechUnlockResponse val3 = (TrapDefenseTechUnlockResponse)val.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)19615))
				{
					result = false;
				}
				else
				{
					GenericPromptController.Instance.ShowPromptByCode("TrapDefenseTalentNodeUpgradeTips");
					result = true;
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
	private struct _003CStartChallengeBatchTips_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseController trapDefenseController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource customPromise = new UniTaskCompletionSource();
					int batch = TrapDefenseModel.Instance.BattleData.GetBatch();
					trapDefenseController.OpenTrapDefenseRoundTips(batch, () =>
					{
						customPromise.TrySetResult();
					});
					UniTask task = customPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartChallengeBatchTips_003Ed__34>(ref val, ref this);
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
				Log.Instance.Info((ELogModule)280, (ELogAuthor)10, "波次提醒结束", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CStartChallengeCountDown_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseController _003C_003E4__this;

		public float countDownTime;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected Obj, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseController trapDefenseController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource customPromise = new UniTaskCompletionSource();
					trapDefenseController.OpenTrapDefenseCountDownTips(countDownTime, () =>
					{
						customPromise.TrySetResult();
					});
					UniTask task = customPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartChallengeCountDown_003Ed__33>(ref val, ref this);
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
				Log.Instance.Info((ELogModule)280, (ELogAuthor)10, "挑战倒计时结束", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CStartChallengeRoundTips_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseController trapDefenseController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					float previewCountDown = TrapDefenseModel.Instance.BattleData.PreviewCountDown;
					UniTask val = trapDefenseController.StartRoundTips(previewCountDown);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartChallengeRoundTips_003Ed__36>(ref val2, ref this);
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
	private struct _003CStartRoundTips_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseController _003C_003E4__this;

		public float countDownTime;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseController trapDefenseController = _003C_003E4__this;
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
						goto IL_00d0;
					}
					val2 = trapDefenseController.StartChallengeCountDown(countDownTime);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartRoundTips_003Ed__35>(ref val, ref this);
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
				val2 = trapDefenseController.StartChallengeBatchTips();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartRoundTips_003Ed__35>(ref val, ref this);
					return;
				}
				goto IL_00d0;
				IL_00d0:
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

	public TrapDefenseChallengeResultNotify? ResultNotifyCache;

	public bool IsActivityInited;

	private static TrapDefenseController? _Instance;

	public static TrapDefenseController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23974, (Action<IMessage, CallbackStatus>)OnTrapDefenseSystemInfoNotify);
		Net.Instance.Register((ENotifyMessageId)25763, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TrapDefenseSyncGainingGroupsNotify response = (TrapDefenseSyncGainingGroupsNotify)msg;
			TrapDefenseModel.Instance?.ProtoBdBuffAllUpdateNotify(response);
		}));
		Net.Instance.Register((ENotifyMessageId)22298, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TrapDefenseRewardGainingGroupsNotify response = (TrapDefenseRewardGainingGroupsNotify)msg;
			TrapDefenseModel.Instance?.ProtoBdBuffSelectUpdateNotify(response);
		}));
		Net.Instance.Register((ENotifyMessageId)21410, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TrapDefenseGainingGroupUpdateNotify response = (TrapDefenseGainingGroupUpdateNotify)msg;
			TrapDefenseModel.Instance?.ProtoBdBuffGetUpdateNotify(response);
		}));
		Net.Instance.Register((ENotifyMessageId)19577, (Action<IMessage, CallbackStatus>)OnMonsterConsecutiveKillsNotify);
		Net.Instance.Register((ENotifyMessageId)26815, (Action<IMessage, CallbackStatus>)OnSpawnMonsterWaveEndNotify);
		Net.Instance.Register((ENotifyMessageId)16748, (Action<IMessage, CallbackStatus>)OnTrapDefenseDevelopInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)27045, (Action<IMessage, CallbackStatus>)OnTrapDefenseChallengeResultNotify);
		Net.Instance.Register((ENotifyMessageId)26436, (Action<IMessage, CallbackStatus>)OnTrapDefenseItemUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)18546, (Action<IMessage, CallbackStatus>)OnTrapDefenseSystemInfoUpdateNotify);
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.TrapDefenseBuildingDevelopMainView, CanOpenDevelopView, "TrapDefenseController.CanOpenDevelopView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.TrapDefenseBuildingDevelopMainView, CanOpenDevelopView);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23974);
		Net.Instance.UnRegister((ENotifyMessageId)25763);
		Net.Instance.UnRegister((ENotifyMessageId)22298);
		Net.Instance.UnRegister((ENotifyMessageId)19577);
		Net.Instance.UnRegister((ENotifyMessageId)26815);
		Net.Instance.UnRegister((ENotifyMessageId)16748);
		Net.Instance.UnRegister((ENotifyMessageId)27045);
		Net.Instance.UnRegister((ENotifyMessageId)26436);
		Net.Instance.UnRegister((ENotifyMessageId)18546);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
		EventSystem.Instance.Add(EEventName.TrapDefenseInventoryDataUpdate, (Action)OnTrapDefenseInventoryDataUpdate);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
		EventSystem.Instance.Remove(EEventName.TrapDefenseInventoryDataUpdate, (Action)OnTrapDefenseInventoryDataUpdate);
	}

	public void RequestTrapDefenseUseItem(int itemId)
	{
		TrapDefenseUseItemRequest val = TrapDefenseUseItemRequest.Create();
		val.ItemConfigId = itemId;
		Net.Instance.Call((ERequestMessageId)16123, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			TrapDefenseUseItemResponse val2 = (TrapDefenseUseItemResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 2200174)
				{
					Log.Instance.Info((ELogModule)280, (ELogAuthor)10, "塔防尝试使用道具不足", new ReadOnlySpan<(string, object)>(("ItemId", (object)itemId)));
				}
				else if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28819);
				}
				else
				{
					TrapDefenseBattleItemData trapDefenseBattleItemData = TrapDefenseModel.Instance?.BattleInventoryData.GetItemData(itemId);
					if (trapDefenseBattleItemData != null && trapDefenseBattleItemData.IsUseSkill)
					{
						TowerDefensePlayerController.PlayerDoSkill(trapDefenseBattleItemData.SkillIndex);
						TrapDefenseModel.Instance?.BattleData.RefreshExploreSkillData();
					}
				}
			}
		}), 0);
	}

	private void OnTrapDefenseItemUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TrapDefenseItemUpdateNotify val = (TrapDefenseItemUpdateNotify)msg;
		TrapDefenseModel.Instance?.BattleInventoryData.UpdateItemData((IReadOnlyList<TrapDefenseItemPbData>)val.ItemDatas);
	}

	private bool CanOpenDevelopView(EUiViewName viewName, object? param)
	{
		if (!((ITrapDefenseDevelopOpenParam)param).IsInDungeon)
		{
			return true;
		}
		return TrapDefenseModel.Instance.BattleData.IsCanBuildMachine;
	}

	public void OpenOrganDevelop(bool isInDungeon, UiViewBase? parentView, int index = 0, TrapDefenseLevelData? levelData = null)
	{
		TrapDefenseDevelopOpenParam param = new TrapDefenseDevelopOpenParam
		{
			IsInDungeon = isInDungeon,
			SelectedIndex = index,
			LevelData = levelData
		};
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseBuildingDevelopMainView, param, (bool success, int viewId) =>
		{
			if (success && parentView != null)
			{
				parentView.AddChildViewById(viewId);
			}
		});
	}

	private void OnTrapDefenseDevelopInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TrapDefenseDevelopInfoUpdateNotify data = (TrapDefenseDevelopInfoUpdateNotify)msg;
		TrapDefenseModel.Instance.ViewModelBuildingDevelop.UpdateDevelopInfo(data);
	}

	public void OpenDefenseChallengeResultView(TrapDefenseChallengeResultNotify data, bool needShowViewAnim)
	{
		TrapDefenseResultViewInfo param = new TrapDefenseResultViewInfo
		{
			Notify = data,
			NeedShowViewAnim = needShowViewAnim
		};
		AudioSystem.Instance.ExecuteAction("play_2_6_tower_defence_music_ingame", (EAudioActionType)0, (Nullable)null);
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseResultView, param);
	}

	private void OnTrapDefenseChallengeResultNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TrapDefenseChallengeResultNotify val = (TrapDefenseChallengeResultNotify)msg;
		if (!IsActivityInited)
		{
			ResultNotifyCache = val;
		}
		else
		{
			OpenDefenseChallengeResultView(val, needShowViewAnim: false);
		}
	}

	public void RequestTrapDefenseDevelopReset()
	{
		TrapDefenseDevelopResetRequest val = TrapDefenseDevelopResetRequest.Create();
		val.ActivityId = TrapDefenseModel.Instance.GetActivityId();
		Net.Instance.Call((ERequestMessageId)21084, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TrapDefenseDevelopResetResponse val2 = (TrapDefenseDevelopResetResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24446);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("TrapDefense_Building_Reset_Text");
				TrapDefenseModel.Instance.ViewModelBuildingDevelop.ResetAllOrgan();
				EventSystem.Instance.Emit(EEventName.TrapDefenseOnDevelopResetAll);
			}
		}), 0);
	}

	public void RequestTrapDefenseDevelopLevelUp(int id)
	{
		ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(id);
		ITrapDefenseMachineIdInfo info = new ITrapDefenseMachineIdInfo
		{
			MachineType = trapDefenseMachineIdInfo.MachineType,
			DataType = trapDefenseMachineIdInfo.DataType,
			Level = trapDefenseMachineIdInfo.Level + 1,
			Branch = trapDefenseMachineIdInfo.Branch
		};
		int newId = TrapDefenseModel.Instance.ComposeMachineId(info);
		if (trapDefenseMachineIdInfo.MachineType == ETrapDefenseMachineType.Auxiliary)
		{
			RequestTrapDefenseAuxiliaryLevelUp(trapDefenseMachineIdInfo.DataType, newId);
		}
		else
		{
			RequestTrapDefenseBuildingLevelUp(trapDefenseMachineIdInfo.DataType, newId);
		}
	}

	private void RequestTrapDefenseBuildingLevelUp(int typeId, int newId)
	{
		TrapDefenseBuildingLevelUpRequest val = TrapDefenseBuildingLevelUpRequest.Create();
		val.Id = typeId;
		Net.Instance.Call((ERequestMessageId)18133, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TrapDefenseBuildingLevelUpResponse val2 = (TrapDefenseBuildingLevelUpResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21393);
			}
			else
			{
				TrapDefenseModel.Instance.ViewModelBuildingDevelop.OnItemUpdate(newId);
				ScrollingTipsController.Instance.ShowTipsByTextId("TowerDefense_Building_LevelUp");
			}
		}), 0);
	}

	private void RequestTrapDefenseAuxiliaryLevelUp(int typeId, int newId)
	{
		TrapDefenseAuxiliaryLevelUpRequest val = TrapDefenseAuxiliaryLevelUpRequest.Create();
		val.Id = typeId;
		Net.Instance.Call((ERequestMessageId)20936, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TrapDefenseAuxiliaryLevelUpResponse val2 = (TrapDefenseAuxiliaryLevelUpResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24981);
			}
			else
			{
				TrapDefenseModel.Instance.ViewModelBuildingDevelop.OnItemUpdate(newId);
				ScrollingTipsController.Instance.ShowTipsByTextId("TowerDefense_Building_LevelUp");
			}
		}), 0);
	}

	public void RequestTrapDefenseDevelopResetOne(int id)
	{
		ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(id);
		ITrapDefenseMachineIdInfo info = new ITrapDefenseMachineIdInfo
		{
			MachineType = trapDefenseMachineIdInfo.MachineType,
			DataType = trapDefenseMachineIdInfo.DataType,
			Level = 1,
			Branch = 0
		};
		int newId = TrapDefenseModel.Instance.ComposeMachineId(info);
		if (trapDefenseMachineIdInfo.MachineType == ETrapDefenseMachineType.Auxiliary)
		{
			RequestTrapDefenseAuxiliaryReset(trapDefenseMachineIdInfo.DataType, newId);
		}
		else
		{
			RequestTrapDefenseBuildingReset(trapDefenseMachineIdInfo.DataType, newId);
		}
	}

	private void RequestTrapDefenseBuildingReset(int typeId, int newId)
	{
		TrapDefenseBuildingResetRequest val = TrapDefenseBuildingResetRequest.Create();
		val.Id = typeId;
		Net.Instance.Call((ERequestMessageId)18594, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TrapDefenseBuildingResetResponse val2 = (TrapDefenseBuildingResetResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20421);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("TrapDefense_Building_Reset_Text");
				TrapDefenseModel.Instance.ViewModelBuildingDevelop.OnItemUpdate(newId);
			}
		}), 0);
	}

	private void RequestTrapDefenseAuxiliaryReset(int typeId, int newId)
	{
		TrapDefenseAuxiliaryResetRequest val = TrapDefenseAuxiliaryResetRequest.Create();
		val.Id = typeId;
		Net.Instance.Call((ERequestMessageId)26508, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TrapDefenseAuxiliaryResetResponse val2 = (TrapDefenseAuxiliaryResetResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29607);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("TrapDefense_Building_Reset_Text");
				TrapDefenseModel.Instance.ViewModelBuildingDevelop.OnItemUpdate(newId);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestTrapDefenseDevelopBranch_003Ed__22))]
	public UniTask<bool> RequestTrapDefenseDevelopBranch(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTrapDefenseDevelopBranch_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTrapDefenseDevelopBranch_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTrapDefenseBuildingBranch_003Ed__23))]
	private UniTask<bool> RequestTrapDefenseBuildingBranch(int typeId, int branch, int newId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTrapDefenseBuildingBranch_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.typeId = typeId;
		obj.branch = branch;
		obj.newId = newId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTrapDefenseBuildingBranch_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTrapDefenseAuxiliaryBranch_003Ed__24))]
	private UniTask<bool> RequestTrapDefenseAuxiliaryBranch(int typeId, int branch, int newId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTrapDefenseAuxiliaryBranch_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.typeId = typeId;
		obj.branch = branch;
		obj.newId = newId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTrapDefenseAuxiliaryBranch_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnMonsterConsecutiveKillsNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TrapDefenseMonsterConsecutiveKillsNotify val = (TrapDefenseMonsterConsecutiveKillsNotify)msg;
		Log.Instance.Info((ELogModule)281, (ELogAuthor)10, "怪物连击通知", new ReadOnlySpan<(string, object)>(("连击数", (object)val.ConsecutiveKillCount)));
		TrapDefenseModel.Instance.BattleData.SetComboNum(val.ConsecutiveKillCount);
	}

	private void OnSpawnMonsterWaveEndNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseSpawnMonsterWaveEndNotify val = (TrapDefenseSpawnMonsterWaveEndNotify)msg;
		Log.Instance.Info((ELogModule)281, (ELogAuthor)10, "怪物波次结束通知", new ReadOnlySpan<(string, object)>(("倒计时", (object)val.CountdownSecond)));
		StartRoundTips(val.CountdownSecond);
	}

	public void OpenPauseView()
	{
		UiManager.Instance.OpenView(EUiViewName.TrapDefensePauseView);
	}

	public void OpenTrapDefenseShopOpenTips(Action? callback = null)
	{
		TrapDefenseShopTipsData param = new TrapDefenseShopTipsData
		{
			Callback = callback
		};
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseEventShopOpenTips, param);
	}

	[AsyncStateMachine(typeof(_003COpenTrapDefenseTerrainChangeTips_003Ed__29))]
	public UniTask<bool> OpenTrapDefenseTerrainChangeTips(Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenTrapDefenseTerrainChangeTips_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenTrapDefenseTerrainChangeTips_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenTrapDefenseBossComingTips_003Ed__30))]
	public UniTask<bool> OpenTrapDefenseBossComingTips(Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenTrapDefenseBossComingTips_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenTrapDefenseBossComingTips_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenTrapDefenseRoundTips(int round, Action? callback = null)
	{
		TrapDefenseRoundTipsData param = new TrapDefenseRoundTipsData
		{
			Round = round,
			Callback = callback
		};
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseRoundTips, param);
	}

	public void OpenTrapDefenseCountDownTips(float countDownTime, Action? callback = null)
	{
		TrapDefenseCountDownTipsData param = new TrapDefenseCountDownTipsData
		{
			CountDownTime = countDownTime,
			Callback = callback
		};
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseCountDownTips, param);
	}

	[AsyncStateMachine(typeof(_003CStartChallengeCountDown_003Ed__33))]
	private UniTask StartChallengeCountDown(float countDownTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartChallengeCountDown_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.countDownTime = countDownTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartChallengeCountDown_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartChallengeBatchTips_003Ed__34))]
	private UniTask StartChallengeBatchTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartChallengeBatchTips_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartChallengeBatchTips_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartRoundTips_003Ed__35))]
	private UniTask StartRoundTips(float countDownTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartRoundTips_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.countDownTime = countDownTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartRoundTips_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartChallengeRoundTips_003Ed__36))]
	public UniTask StartChallengeRoundTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartChallengeRoundTips_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartChallengeRoundTips_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshTrapDefenseMainView()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.CommonGameMainView);
		if (viewByName != null && viewByName.OpenParam is TrapDefenseMainViewProxy trapDefenseMainViewProxy)
		{
			trapDefenseMainViewProxy.RefreshSelectPanel();
		}
	}

	private void OnTrapDefenseSystemInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TrapDefenseSystemInfoNotify val = (TrapDefenseSystemInfoNotify)msg;
		TrapDefenseModel.Instance?.BattleData.SetBehaviorTreeVar(new Dictionary<string, string>((IDictionary<string, string>)val.VariableKeyNames));
		TrapDefenseModel.Instance?.BattleData.SetTechParamMapVar((val.TechParams == null) ? null : new Dictionary<int, int>((IDictionary<int, int>)val.TechParams.Params));
		TrapDefenseModel.Instance?.ViewModelBuildingDevelop.InitInBattle(val);
		TrapDefenseModel.Instance?.BattleInventoryData.UpdateItemData((IReadOnlyList<TrapDefenseItemPbData>)val.ItemDatas);
		if (val.ChangedMiniMap != 0)
		{
			ChangeMap(val.ChangedMiniMap);
		}
		EventSystem.Instance.Emit(EEventName.TrapDefenseOnSystemInfoNotify);
	}

	[AsyncStateMachine(typeof(_003CRequestBdBuffSelect_003Ed__39))]
	public UniTask<bool> RequestBdBuffSelect(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestBdBuffSelect_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestBdBuffSelect_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestBdBuffRefresh_003Ed__40))]
	public UniTask<bool> RequestBdBuffRefresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestBdBuffRefresh_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestBdBuffRefresh_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestChallenge_003Ed__41))]
	public UniTask<bool> RequestChallenge(TrapDefenseLevelData data, bool fromSaveStar = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestChallenge_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.data = data;
		obj.fromSaveStar = fromSaveStar;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestChallenge_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTrapDefenseChallengeQuit_003Ed__42))]
	public UniTask<bool> RequestTrapDefenseChallengeQuit(bool needSettle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTrapDefenseChallengeQuit_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.needSettle = needSettle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTrapDefenseChallengeQuit_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTrapDefenseSlotUpdate_003Ed__43))]
	public UniTask<bool> RequestTrapDefenseSlotUpdate(List<TrapDefenseSlot> slotList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTrapDefenseSlotUpdate_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.slotList = slotList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTrapDefenseSlotUpdate_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTrapDefenseCurChallengeInfo_003Ed__44))]
	public UniTask<int> RequestTrapDefenseCurChallengeInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTrapDefenseCurChallengeInfo_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTrapDefenseCurChallengeInfo_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTrapDefenseSystemInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<TrapDefenseSlot> slots = ((TrapDefenseSystemInfoUpdateNotify)msg).Slots;
		TrapDefenseModel.Instance.ViewModelBuildingDevelop.UploadSlotChangeByNotify(new List<TrapDefenseSlot>((IEnumerable<TrapDefenseSlot>)slots));
	}

	[AsyncStateMachine(typeof(_003CRequestTrapDefenseRewardClaim_003Ed__46))]
	public UniTask<bool> RequestTrapDefenseRewardClaim(IReadOnlyList<int> ids)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTrapDefenseRewardClaim_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.ids = ids;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTrapDefenseRewardClaim_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTrapDefenseSpecialRewardClaim_003Ed__47))]
	public UniTask<bool> RequestTrapDefenseSpecialRewardClaim(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTrapDefenseSpecialRewardClaim_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTrapDefenseSpecialRewardClaim_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTrapDefenseTechUnlock_003Ed__48))]
	public UniTask<bool> RequestTrapDefenseTechUnlock(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTrapDefenseTechUnlock_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTrapDefenseTechUnlock_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTrapDefenseShopRefresh_003Ed__49))]
	public UniTask<bool> RequestTrapDefenseShopRefresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTrapDefenseShopRefresh_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTrapDefenseShopRefresh_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTrapDefenseShopPurchase_003Ed__50))]
	public UniTask<bool> RequestTrapDefenseShopPurchase(int id, ETrapDefenseShopGoodsType type, int count = 1)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTrapDefenseShopPurchase_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.id = id;
		obj.type = type;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTrapDefenseShopPurchase_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateEnemyPositions()
	{
		FKSC_MiniMapContext[] entityPositions = KuroSimpleCombatController.Instance.GetEntityPositions();
		if (entityPositions != null)
		{
			TrapDefenseModel.Instance.MapData.UpdateEnemyPositions(new List<FKSC_MiniMapContext>(entityPositions));
		}
	}

	public void ChangeMap(int mapId)
	{
		TrapDefenseModel.Instance.MapData.ChangeMap(mapId);
		EventSystem.Instance.Emit(EEventName.TrapDefenseMapChanged, mapId);
	}

	private void OnInstanceChange(int lastInstanceId, int newInstanceId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(newInstanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 37)
			{
				SkillButtonUiController.Instance.AddEventInterface(TrapDefenseModel.Instance.BattleData);
				return;
			}
		}
		SkillButtonUiController.Instance.RemoveEventInterface(TrapDefenseModel.Instance.BattleData);
	}

	private void OnTrapDefenseInventoryDataUpdate()
	{
		TrapDefenseModel.Instance.BattleData.RefreshExploreSkillData();
	}

	public static TrapDefenseController GetOrCreateInstance()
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
		_Instance = new TrapDefenseController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TrapDefenseController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
