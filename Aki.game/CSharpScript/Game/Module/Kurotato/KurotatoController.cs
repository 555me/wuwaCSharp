using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Kurotato;

[Controller(0)]
public class KurotatoController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestKurotatoChestRewardSelect_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool willSold;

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
					KurotatoChestRewardSelectRequest val = KurotatoChestRewardSelectRequest.Create();
					val.WillSold = willSold;
					val2 = Net.Instance.CallAsync((ERequestMessageId)16737, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoChestRewardSelect_003Ed__13>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoChestRewardSelectResponse val3 = (KurotatoChestRewardSelectResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)17343);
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
	private struct _003CRequestKurotatoConditionGroupState_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<HashSet<int>> _003C_003Et__builder;

		public int conditionGroupId;

		private HashSet<int> _003CfinishedConditionIds_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Expected Obj, but got Unknown
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HashSet<int> result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003CfinishedConditionIds_003E5__2 = new HashSet<int>();
					ConditionGroupStateRequest val = ConditionGroupStateRequest.Create();
					val.ConditionModule = 135;
					val.ConditionGroupIds.Add(conditionGroupId);
					val2 = Net.Instance.CallAsync((ERequestMessageId)25166, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoConditionGroupState_003Ed__30>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ConditionGroupStateResponse val3 = (ConditionGroupStateResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)24103))
				{
					result = _003CfinishedConditionIds_003E5__2;
				}
				else
				{
					ConditionGroupFinishInfo val4 = null;
					IEnumerator<ConditionGroupFinishInfo> enumerator = val3.ConditionGroupFinishInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ConditionGroupFinishInfo current = enumerator.Current;
							if (current.ConditionGroupId == conditionGroupId)
							{
								val4 = current;
								break;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (val4 != null)
					{
						IEnumerator<int> enumerator2 = val4.FinishConditions.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								int current2 = enumerator2.Current;
								_003CfinishedConditionIds_003E5__2.Add(current2);
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator2?.Dispose();
							}
						}
					}
					result = _003CfinishedConditionIds_003E5__2;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfinishedConditionIds_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfinishedConditionIds_003E5__2 = null;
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
	private struct _003CRequestKurotatoEndShopStep_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isEndLess;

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
					KurotatoEndShopStepRequest val = KurotatoEndShopStepRequest.Create();
					val.IsEndLess = isEndLess;
					val2 = Net.Instance.CallAsync((ERequestMessageId)21674, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoEndShopStep_003Ed__19>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoEndShopStepResponse val3 = (KurotatoEndShopStepResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)29795);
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
	private struct _003CRequestKurotatoEndSpecialWaveCombat_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					KurotatoEndSpecialWaveCombatRequest val = KurotatoEndSpecialWaveCombatRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)25540, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoEndSpecialWaveCombat_003Ed__26>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoEndSpecialWaveCombatResponse val3 = (KurotatoEndSpecialWaveCombatResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)29565);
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
	private struct _003CRequestKurotatoGoldAdd_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int goldCount;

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
					KurotatoGoldAddRequest val = KurotatoGoldAddRequest.Create();
					val.GoldCount = goldCount;
					val2 = Net.Instance.CallAsync((ERequestMessageId)20202, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoGoldAdd_003Ed__28>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoGoldAddResponse val3 = (KurotatoGoldAddResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)25387, isShowTip: false);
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
	private struct _003CRequestKurotatoLevelRecordDelete_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int levelId;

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
					KurotatoLevelRecordDeleteRequest val = KurotatoLevelRecordDeleteRequest.Create();
					val.LevelId = levelId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)27518, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoLevelRecordDelete_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoLevelRecordDeleteResponse val3 = (KurotatoLevelRecordDeleteResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)29528);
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
	private struct _003CRequestKurotatoReChallenge_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isFromCurWave;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					KurotatoReChallengeRequest val = KurotatoReChallengeRequest.Create();
					val.IsFromCurWave = isFromCurWave;
					val2 = Net.Instance.CallAsync((ERequestMessageId)29257, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoReChallenge_003Ed__27>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoReChallengeResponse val3 = (KurotatoReChallengeResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)18400))
				{
					result = false;
				}
				else
				{
					KurotatoModel.Instance.ClearInGameData();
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
	private struct _003CRequestKurotatoRefineWeapon_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int weaponIncId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					KurotatoRefineWeaponRequest val = KurotatoRefineWeaponRequest.Create();
					val.WeaponIncId = weaponIncId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)29894, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoRefineWeapon_003Ed__23>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoRefineWeaponResponse val3 = (KurotatoRefineWeaponResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)27586))
				{
					result = false;
				}
				else
				{
					KurotatoModel.Instance.UpdateWeapon(val3.PanelPbData);
					ScrollingTipsController.Instance.ShowTipsByTextId("kurotato_weaponcombinsucceed");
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
	private struct _003CRequestKurotatoRoleRecord_003Ed__24 : IAsyncStateMachine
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
					KurotatoRoleRecordRequest val = KurotatoRoleRecordRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)17444, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoRoleRecord_003Ed__24>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoRoleRecordResponse val3 = (KurotatoRoleRecordResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)28587))
				{
					result = false;
				}
				else
				{
					KurotatoModel.Instance.SetRoleSaveState((KurotatoRoleSaveState)2);
					KurotatoModel.Instance.MarkNeedShowSaveTip();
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
	private struct _003CRequestKurotatoSellWeapon_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int weaponIncId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					KurotatoSellWeaponRequest val = KurotatoSellWeaponRequest.Create();
					val.WeaponIncId = weaponIncId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)26310, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoSellWeapon_003Ed__29>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoSellWeaponResponse val3 = (KurotatoSellWeaponResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)23900))
				{
					result = false;
				}
				else
				{
					KurotatoModel.Instance.UpdateWeapon(val3.PanelPbData);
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
	private struct _003CRequestKurotatoSettlement_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					KurotatoSettlementRequest val = KurotatoSettlementRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)22576, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoSettlement_003Ed__25>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoSettlementResponse val3 = (KurotatoSettlementResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)23404);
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
	private struct _003CRequestKurotatoShopProductSelect_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int selectionId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					KurotatoShopRewardSelectRequest val = KurotatoShopRewardSelectRequest.Create();
					val.SelectionId = selectionId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)16563, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoShopProductSelect_003Ed__16>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoShopRewardSelectResponse val3 = (KurotatoShopRewardSelectResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)19872))
				{
					result = false;
				}
				else
				{
					KurotatoModel.Instance.SetShopData(val3.PanelPbData);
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
	private struct _003CRequestKurotatoShopRewardLock_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int selectionId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					KurotatoShopRewardLockRequest val = KurotatoShopRewardLockRequest.Create();
					val.SelectionId = selectionId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)24575, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoShopRewardLock_003Ed__17>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoShopRewardLockResponse val3 = (KurotatoShopRewardLockResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)15163))
				{
					result = false;
				}
				else
				{
					KurotatoModel.Instance.SetShopData(val3.PanelPbData);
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
	private struct _003CRequestKurotatoShopRewardRefresh_003Ed__18 : IAsyncStateMachine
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
					KurotatoShopRewardRefreshRequest val = KurotatoShopRewardRefreshRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)20283, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoShopRewardRefresh_003Ed__18>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoShopRewardRefreshResponse val3 = (KurotatoShopRewardRefreshResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)27703))
				{
					result = false;
				}
				else
				{
					KurotatoModel.Instance.SetShopData(val3.PanelPbData);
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
	private struct _003CRequestKurotatoStepAdvance_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					KurotatoStepAdvanceRequest val = KurotatoStepAdvanceRequest.Create();
					val.EndStepPbData = KurotatoEndStepPbData.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)20531, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoStepAdvance_003Ed__20>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoStepAdvanceResponse val3 = (KurotatoStepAdvanceResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, (EResponseMessageId)15459);
					result = false;
				}
				else
				{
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
	private struct _003CRequestKurotatoUpgradeRewardRefresh_003Ed__15 : IAsyncStateMachine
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
					KurotatoUpgradeRewardRefreshRequest val = KurotatoUpgradeRewardRefreshRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)28100, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoUpgradeRewardRefresh_003Ed__15>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoUpgradeRewardRefreshResponse val3 = (KurotatoUpgradeRewardRefreshResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)28519))
				{
					result = false;
				}
				else
				{
					KurotatoModel.Instance.SetUpgradeRewardData(val3.PanelPbData);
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
	private struct _003CRequestKurotatoUpgradeRewardSelect_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int selectionId;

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
					KurotatoUpgradeRewardSelectRequest val = KurotatoUpgradeRewardSelectRequest.Create();
					val.SelectionId = selectionId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)27663, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestKurotatoUpgradeRewardSelect_003Ed__14>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoUpgradeRewardSelectResponse val3 = (KurotatoUpgradeRewardSelectResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)24706);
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

	private bool IsNeedShowMainViewInternal;

	private const string KUROTATO_BATTLE_MUSIC_PLAY = "play_ui_music_3_5_wuyinweiji";

	private const string KUROTATO_BATTLE_MUSIC_STOP = "stop_ui_music_3_5_wuyinweiji";

	private static KurotatoController? _Instance;

	public static KurotatoController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21250, (Action<IMessage, CallbackStatus>)OnKurotatoStepUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)22462, (Action<IMessage, CallbackStatus>)OnKurotatoChestRewardNotify);
		Net.Instance.Register((ENotifyMessageId)28212, (Action<IMessage, CallbackStatus>)OnKurotatoUpgradeRewardNotify);
		Net.Instance.Register((ENotifyMessageId)27388, (Action<IMessage, CallbackStatus>)OnKurotatoSystemInfoNotify);
		Net.Instance.Register((ENotifyMessageId)18658, (Action<IMessage, CallbackStatus>)OnKurotatoShopRewardNotify);
		Net.Instance.Register((ENotifyMessageId)19934, (Action<IMessage, CallbackStatus>)OnKurotatoItemUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)29252, (Action<IMessage, CallbackStatus>)OnKurotatoAllItemUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)22758, (Action<IMessage, CallbackStatus>)OnKurotatoWeaponUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)22577, (Action<IMessage, CallbackStatus>)OnKurotatoSettlementNotify);
		Net.Instance.Register((ENotifyMessageId)22095, (Action<IMessage, CallbackStatus>)OnKurotatoRoleRecordNotify);
		Net.Instance.Register((ENotifyMessageId)16852, (Action<IMessage, CallbackStatus>)OnKurotatoPropertyUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)18428, (Action<IMessage, CallbackStatus>)OnKurotatoRefineWeaponNotify);
		Net.Instance.Register((ENotifyMessageId)22592, (Action<IMessage, CallbackStatus>)OnKurotatoDieNotify);
		Net.Instance.Register((ENotifyMessageId)17705, (Action<IMessage, CallbackStatus>)OnKurotatoReChallengeCountNotify);
		Net.Instance.Register((ENotifyMessageId)17879, (Action<IMessage, CallbackStatus>)OnKurotatoNextWaveTypeNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21250);
		Net.Instance.UnRegister((ENotifyMessageId)22462);
		Net.Instance.UnRegister((ENotifyMessageId)28212);
		Net.Instance.UnRegister((ENotifyMessageId)27388);
		Net.Instance.UnRegister((ENotifyMessageId)18658);
		Net.Instance.UnRegister((ENotifyMessageId)19934);
		Net.Instance.UnRegister((ENotifyMessageId)29252);
		Net.Instance.UnRegister((ENotifyMessageId)22758);
		Net.Instance.UnRegister((ENotifyMessageId)22577);
		Net.Instance.UnRegister((ENotifyMessageId)22095);
		Net.Instance.UnRegister((ENotifyMessageId)16852);
		Net.Instance.UnRegister((ENotifyMessageId)18428);
		Net.Instance.UnRegister((ENotifyMessageId)22592);
		Net.Instance.UnRegister((ENotifyMessageId)17705);
		Net.Instance.UnRegister((ENotifyMessageId)17879);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.KurotatoPauseView)
		{
			ReconcileStepView();
		}
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.LevelUpView, CheckCanOpenLevelUpView, "KurotatoController.CheckCanOpenLevelUpView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.LevelUpView, CheckCanOpenLevelUpView);
	}

	public void RequestEnterInst(int levelId, int roleId, bool isContinue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		KurotatoCtx kurotatoCtx = new KurotatoCtx
		{
			Continue = isContinue,
			RoleId = roleId,
			LevelId = levelId
		};
		int kurotatoRoleId = roleId;
		if (roleId == 0)
		{
			KurotatoInstInfo? archivedData = KurotatoActivityController.Instance.GetActivityData().GetKurotatoLevelData(levelId).ArchivedData;
			kurotatoRoleId = ((archivedData != null) ? archivedData.RoleId : 0);
		}
		int dataId = KurotatoModel.Instance.GetRoleDataByKurotatoRoleId(kurotatoRoleId).GetDataId();
		InstanceDungeonModel.Instance.InstanceEnterContentText.KurotatoCtx = kurotatoCtx;
		UniTaskExtensions.Forget<bool>(InstanceDungeonController.Instance.PrewarTeamFightRequest(0, new List<int> { dataId }));
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoLevelRecordDelete_003Ed__12))]
	public UniTask<bool> RequestKurotatoLevelRecordDelete(int levelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoLevelRecordDelete_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.levelId = levelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoLevelRecordDelete_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoChestRewardSelect_003Ed__13))]
	public UniTask<bool> RequestKurotatoChestRewardSelect(bool willSold)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoChestRewardSelect_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.willSold = willSold;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoChestRewardSelect_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoUpgradeRewardSelect_003Ed__14))]
	public UniTask<bool> RequestKurotatoUpgradeRewardSelect(int selectionId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoUpgradeRewardSelect_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.selectionId = selectionId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoUpgradeRewardSelect_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoUpgradeRewardRefresh_003Ed__15))]
	public UniTask<bool> RequestKurotatoUpgradeRewardRefresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoUpgradeRewardRefresh_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoUpgradeRewardRefresh_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoShopProductSelect_003Ed__16))]
	public UniTask<bool> RequestKurotatoShopProductSelect(int selectionId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoShopProductSelect_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.selectionId = selectionId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoShopProductSelect_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoShopRewardLock_003Ed__17))]
	public UniTask<bool> RequestKurotatoShopRewardLock(int selectionId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoShopRewardLock_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.selectionId = selectionId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoShopRewardLock_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoShopRewardRefresh_003Ed__18))]
	public UniTask<bool> RequestKurotatoShopRewardRefresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoShopRewardRefresh_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoShopRewardRefresh_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoEndShopStep_003Ed__19))]
	public UniTask<bool> RequestKurotatoEndShopStep(bool isEndLess)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoEndShopStep_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.isEndLess = isEndLess;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoEndShopStep_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoStepAdvance_003Ed__20))]
	public UniTask<bool> RequestKurotatoStepAdvance()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoStepAdvance_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoStepAdvance_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckInKurotatoInstance()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 51)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckCanOpenLevelUpView(EUiViewName viewName, object param)
	{
		return !CheckInKurotatoInstance();
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoRefineWeapon_003Ed__23))]
	public UniTask<bool> RequestKurotatoRefineWeapon(int weaponIncId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoRefineWeapon_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.weaponIncId = weaponIncId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoRefineWeapon_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoRoleRecord_003Ed__24))]
	public UniTask<bool> RequestKurotatoRoleRecord()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoRoleRecord_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoRoleRecord_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoSettlement_003Ed__25))]
	public UniTask<bool> RequestKurotatoSettlement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoSettlement_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoSettlement_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoEndSpecialWaveCombat_003Ed__26))]
	public UniTask<bool> RequestKurotatoEndSpecialWaveCombat()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoEndSpecialWaveCombat_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoEndSpecialWaveCombat_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoReChallenge_003Ed__27))]
	public UniTask<bool> RequestKurotatoReChallenge(bool isFromCurWave)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoReChallenge_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.isFromCurWave = isFromCurWave;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoReChallenge_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoGoldAdd_003Ed__28))]
	public UniTask<bool> RequestKurotatoGoldAdd(int goldCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoGoldAdd_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.goldCount = goldCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoGoldAdd_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoSellWeapon_003Ed__29))]
	public UniTask<bool> RequestKurotatoSellWeapon(int weaponIncId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoSellWeapon_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.weaponIncId = weaponIncId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoSellWeapon_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestKurotatoConditionGroupState_003Ed__30))]
	public UniTask<HashSet<int>> RequestKurotatoConditionGroupState(int conditionGroupId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestKurotatoConditionGroupState_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<HashSet<int>>.Create();
		obj.conditionGroupId = conditionGroupId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestKurotatoConditionGroupState_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnKurotatoStepUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoStepUpdateNotify stepData = (KurotatoStepUpdateNotify)msg;
		KurotatoModel.Instance.SetStepData(stepData);
		EKurotatoStep step = KurotatoModel.Instance.GetStep();
		if (step == EKurotatoStep.Combat && !KurotatoModel.Instance.GetBattleMusicStarted())
		{
			KurotatoModel.Instance.SetBattleMusicStarted(value: true);
			AudioSystem.Instance.PostEvent("play_ui_music_3_5_wuyinweiji");
		}
		EKurotatoStep prevStep = KurotatoModel.Instance.GetPrevStep();
		if (step != EKurotatoStep.End && prevStep == EKurotatoStep.End && KurotatoModel.Instance.GetIsStepStart())
		{
			if (!UiManager.Instance.IsViewOpen(EUiViewName.KurotatoContentView))
			{
				UiManager.Instance.OpenView(EUiViewName.KurotatoContentView);
			}
		}
		else if (step == EKurotatoStep.Combat && UiManager.Instance.IsViewOpen(EUiViewName.KurotatoContentView))
		{
			UiManager.Instance.CloseView(EUiViewName.KurotatoContentView);
		}
		ReconcileStepView();
	}

	private void ReconcileStepView()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.KurotatoPauseView))
		{
			return;
		}
		KurotatoModel instance = KurotatoModel.Instance;
		EKurotatoStep step = instance.GetStep();
		EUiViewName? eUiViewName = null;
		bool isStepStart = instance.GetIsStepStart();
		if (isStepStart && step == EKurotatoStep.ChestReward && instance.GetChestItemId() > 0)
		{
			eUiViewName = EUiViewName.KurotatoBoxDropMainView;
		}
		else if (isStepStart && step == EKurotatoStep.UpgradeReward && instance.GetUpgradeRewardData().Count > 0)
		{
			eUiViewName = EUiViewName.KurotatoAttrSelectMainView;
		}
		else if (isStepStart && step == EKurotatoStep.Shop)
		{
			eUiViewName = EUiViewName.KurotatoShopMainView;
		}
		EUiViewName[] array = new EUiViewName[3]
		{
			EUiViewName.KurotatoBoxDropMainView,
			EUiViewName.KurotatoAttrSelectMainView,
			EUiViewName.KurotatoShopMainView
		};
		foreach (EUiViewName eUiViewName2 in array)
		{
			EUiViewName value = eUiViewName2;
			EUiViewName? eUiViewName3 = eUiViewName;
			if (value != eUiViewName3 && UiManager.Instance.IsViewOpen(eUiViewName2))
			{
				UiManager.Instance.CloseView(eUiViewName2);
			}
		}
		if (eUiViewName.HasValue && !UiManager.Instance.IsViewOpen(eUiViewName.Value))
		{
			UiManager.Instance.OpenView(eUiViewName.Value);
		}
	}

	private void OnKurotatoChestRewardNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoChestRewardNotify val = (KurotatoChestRewardNotify)msg;
		KurotatoModel.Instance.SetChestRewardData(val.ItemId, val.SoldPrice, val.RewardIndex, val.TotalRewardCount);
		ReconcileStepView();
	}

	private void OnKurotatoUpgradeRewardNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoUpgradeRewardNotify val = (KurotatoUpgradeRewardNotify)msg;
		KurotatoModel.Instance.SetUpgradeRewardData(val.PanelPbData);
		ReconcileStepView();
	}

	private void OnKurotatoSystemInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoSystemInfoNotify val = (KurotatoSystemInfoNotify)msg;
		KurotatoModel.Instance.SetCurLevelId(val.LevelId);
		KurotatoModel.Instance.SetRoleId(val.CharacterId);
		KurotatoModel.Instance.SetSystemPropertyValues((IDictionary<int, int>)val.PropertyValues, (IDictionary<int, int>)val.LockedPropertyValues);
		KurotatoModel.Instance.UpdateItemPanel(val.ItemPanelPbData);
		KurotatoModel.Instance.UpdateWeapon(val.WeaponPanelPbData);
		KurotatoModel.Instance.BattleData.SetBehaviorTreeVar((IDictionary<string, string>)val.VariableKeyNames);
		KuroSimpleCombatController.Instance.CurSubController?.OnSystemInfoNotify();
		EventSystem.Instance.Emit(EEventName.KurotatoOnSystemInfoUpdate);
	}

	private void OnKurotatoShopRewardNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoShopRewardNotify val = (KurotatoShopRewardNotify)msg;
		KurotatoModel.Instance.SetShopData(val.PanelPbData);
	}

	private void OnKurotatoItemUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoItemUpdateNotify val = (KurotatoItemUpdateNotify)msg;
		KurotatoModel.Instance.UpdateItem(new KurotatoItemData
		{
			ItemId = val.ItemPbData.ItemId,
			Count = val.ItemPbData.Count
		}, val.IsAdd);
	}

	private void OnKurotatoAllItemUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoAllItemUpdateNotify val = (KurotatoAllItemUpdateNotify)msg;
		KurotatoModel.Instance.UpdateItemPanel(val.PanelPbData);
	}

	private void OnKurotatoWeaponUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoWeaponUpdateNotify val = (KurotatoWeaponUpdateNotify)msg;
		KurotatoModel.Instance.UpdateWeapon(val.PanelPbData);
	}

	private void OnKurotatoSettlementNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoSettlementNotify settlementData = (KurotatoSettlementNotify)msg;
		StopBattleMusic();
		KurotatoModel.Instance.SetSettlementData(settlementData);
		UiManager.Instance.OpenView(EUiViewName.KurotatoSettleView);
	}

	private void OnKurotatoRoleRecordNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		KurotatoRoleRecordNotify val = (KurotatoRoleRecordNotify)msg;
		KurotatoModel.Instance.SetRoleSaveState(val.KurotatoRoleSaveState);
		KurotatoModel.Instance.SetRoleSaveIsPopView(val.IsPopView);
		KurotatoModel.Instance.SetRoleSaveInstInfos(new List<KurotatoInstInfo>((IEnumerable<KurotatoInstInfo>)val.InstInfos));
		EventSystem.Instance.Emit(EEventName.KurotatoOnRoleSaveStateUpdate);
		if (val.IsPopView)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.KurotatoSaveNotifyConfirm);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnWorldDone()
	{
		if (IsNeedShowMainViewInternal)
		{
			IsNeedShowMainViewInternal = false;
			AddMainViewSplashTask();
		}
	}

	private void AddMainViewSplashTask()
	{
		KurotatoActivityData activityData = KurotatoActivityController.Instance?.GetActivityData();
		if (activityData != null)
		{
			SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
			{
				UiManager.Instance.OpenView(EUiViewName.KurotatoMainView, activityData);
			});
			SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
		}
	}

	private void OnInstanceChange(int lastInstanceId, int newInstanceId)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((lastInstanceId > 0) ? InstanceDungeonConfig.Instance.GetConfig(lastInstanceId) : ((Nullable)null));
		Nullable val2 = ((newInstanceId > 0) ? InstanceDungeonConfig.Instance.GetConfig(newInstanceId) : ((Nullable)null));
		int num;
		InstanceDungeon valueOrDefault;
		if (!val2.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = val2.GetValueOrDefault();
			num = ((valueOrDefault.InstSubType == 51) ? 1 : 0);
		}
		bool flag = (byte)num != 0;
		if (flag)
		{
			SkillButtonUiController.Instance.AddEventInterface(KurotatoModel.Instance.BattleData);
		}
		else
		{
			SkillButtonUiController.Instance.RemoveEventInterface(KurotatoModel.Instance.BattleData);
		}
		int num2;
		if (!val.HasValue)
		{
			num2 = 0;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			num2 = ((valueOrDefault.InstSubType == 51) ? 1 : 0);
			if (num2 != 0 && !flag)
			{
				StopBattleMusic();
			}
		}
		if (num2 != 0)
		{
			KurotatoModel.Instance.ClearInGameData();
		}
	}

	private void OnKurotatoPropertyUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoPropertyUpdateNotify val = (KurotatoPropertyUpdateNotify)msg;
		EventSystem.Instance.Emit(EEventName.KurotatoOnPropertyUpdate, (IDictionary<int, int>)val.PropertyValues);
		KurotatoModel.Instance.UpdateSystemPropertyValues((IDictionary<int, int>)val.PropertyValues, (IDictionary<int, int>)val.LockedPropertyValues);
	}

	private void OnKurotatoRefineWeaponNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoRefineWeaponNotify val = (KurotatoRefineWeaponNotify)msg;
		ScrollingTipsController.Instance.ShowTipsByTextId("kurotato_weaponcombinsucceed");
		EventSystem.Instance.Emit(EEventName.KurotatoOnWeaponRefined, val.NewWeaponIncId);
	}

	private void OnKurotatoDieNotify(IMessage? msg, CallbackStatus? status)
	{
		StopBattleMusic();
		EventSystem.Instance.Emit(EEventName.KurotatoOnPlayerDie);
	}

	private void StopBattleMusic()
	{
		KurotatoModel instance = KurotatoModel.Instance;
		if (instance.GetBattleMusicStarted())
		{
			instance.SetBattleMusicStarted(value: false);
			AudioSystem.Instance.PostEvent("stop_ui_music_3_5_wuyinweiji");
		}
	}

	private void OnKurotatoReChallengeCountNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoReChallengeCountNotify val = (KurotatoReChallengeCountNotify)msg;
		KurotatoModel.Instance.SetReChallengeCount(val.MaxReChallengeCount, val.UsedReChallengeCount);
	}

	private void OnKurotatoNextWaveTypeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		KurotatoNextWaveTypeNotify val = (KurotatoNextWaveTypeNotify)msg;
		KurotatoModel.Instance.SetNextWaveType(val.NextWaveType, val.NextWaveId);
		EventSystem.Instance.Emit(EEventName.KurotatoOnNextWaveTypeUpdate);
	}

	public void LeaveInstanceDungeon()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		StopBattleMusic();
		KurotatoActivityData kurotatoActivityData = KurotatoActivityController.Instance?.GetActivityData();
		if (kurotatoActivityData != null && !kurotatoActivityData.CheckIfClose())
		{
			IsNeedShowMainViewInternal = true;
		}
		UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
	}

	public static KurotatoController GetOrCreateInstance()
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
		_Instance = new KurotatoController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KurotatoController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
