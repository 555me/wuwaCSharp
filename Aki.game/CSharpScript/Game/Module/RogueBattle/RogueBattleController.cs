using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Weather;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.RogueBattle;

[Controller(0)]
public class RogueBattleController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeFormationAllListRequest_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<int> roleIdList;

		public int formationIndex;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Expected Obj, but got Unknown
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Invalid comparison between Unknown and I4
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueResChangeFormationRequest val = RogueResChangeFormationRequest.Create();
					val.RogueResFormation = RogueResFormation.Create();
					List<int>.Enumerator enumerator = roleIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (current != 0)
							{
								val.RogueResFormation.RoleId.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val.Index = formationIndex;
					val2 = Net.Instance.CallAsync((ERequestMessageId)25778, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CChangeFormationAllListRequest_003Ed__13>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueResChangeFormationResponse val3 = (RogueResChangeFormationResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0 && (int)val3.ErrorCode != 1500154)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)22126);
					}
					else
					{
						RogueBattleModel.Instance.UpdateFormationData(formationIndex, val3.RogueResFormation);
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
	private struct _003CChangeFormationRequest_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int formationIndex;

		public int position;

		public int roleId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Expected Obj, but got Unknown
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Invalid comparison between Unknown and I4
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0205;
				}
				RogueResChangeFormationRequest val2 = RogueResChangeFormationRequest.Create();
				RogueResFormation formationDataByIndex = RogueBattleModel.Instance.GetFormationDataByIndex(formationIndex);
				if (formationDataByIndex != null)
				{
					if (formationDataByIndex.RoleId[position] == roleId)
					{
						formationDataByIndex.RoleId[position] = 0;
					}
					else
					{
						formationDataByIndex.RoleId[position] = roleId;
					}
					List<int> list = new List<int>();
					IEnumerator<int> enumerator = formationDataByIndex.RoleId.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (current != 0)
							{
								list.Add(current);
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
					enumerator = formationDataByIndex.RoleId.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current2 = enumerator.Current;
							if (current2 == 0)
							{
								list.Add(current2);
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
					formationDataByIndex.RoleId.Clear();
					formationDataByIndex.RoleId.AddRange((IEnumerable<int>)list);
					val2.RogueResFormation = RogueResFormation.Create();
					enumerator = formationDataByIndex.RoleId.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current3 = enumerator.Current;
							if (current3 != 0)
							{
								val2.RogueResFormation.RoleId.Add(current3);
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
					val2.Index = formationIndex;
					val = Net.Instance.CallAsync((ERequestMessageId)25778, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CChangeFormationRequest_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0205;
				}
				Log.Instance.Error((ELogModule)221, (ELogAuthor)35, "没有找到阵型数据", new ReadOnlySpan<(string, object)>(("Index:", (object)formationIndex)));
				goto end_IL_0007;
				IL_0205:
				RogueResChangeFormationResponse val3 = (RogueResChangeFormationResponse)val.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0 && (int)val3.ErrorCode != 1500154)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)22126);
					}
					else
					{
						RogueBattleModel.Instance.UpdateFormationData(formationIndex, val3.RogueResFormation);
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
	private struct _003CGotoNextRoomRequest_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueResGotoNextRoomRequest val = RogueResGotoNextRoomRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)21785, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CGotoNextRoomRequest_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueResGotoNextRoomResponse val3 = (RogueResGotoNextRoomResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)18543);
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
	private struct _003COpenBuffSelectViewById_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int bindId;

		public RogueBattleController _003C_003E4__this;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleController rogueBattleController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014f;
				}
				RogueResOption optionDataById = RogueBattleModel.Instance.GetOptionDataById(bindId);
				if (optionDataById == null)
				{
					Log.Instance.Error((ELogModule)221, (ELogAuthor)35, "没有肉鸽界面数据!", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					EUiViewName? viewNameByGainType = rogueBattleController.GetViewNameByGainType(optionDataById.RogueResDataType);
					if (!UiManager.Instance.IsViewOpen(viewNameByGainType.Value))
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("BindId:", bindId);
						buffer[1] = ("Data:", optionDataById);
						instance.Info((ELogModule)221, (ELogAuthor)35, "肉鸽选择界面数据:", (ReadOnlySpan<(string, object)>)buffer);
						val = UiManager.Instance.OpenViewAsync(viewNameByGainType.Value, bindId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenBuffSelectViewById_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_014f;
					}
					result = true;
				}
				goto end_IL_000e;
				IL_014f:
				result = val.GetResult().HasValue;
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
	private struct _003CSelectTokenRequest_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int index;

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
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueResOpDoneRequest val = RogueResOpDoneRequest.Create();
					val.ClientSelectId = index;
					val2 = Net.Instance.CallAsync((ERequestMessageId)22248, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSelectTokenRequest_003Ed__15>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueResOpDoneResponse val3 = (RogueResOpDoneResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, (EResponseMessageId)17798);
					}
					EventSystem.Instance.Emit(EEventName.RogueBattleSelectOption);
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
	private struct _003CSwitchFormationRequest_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int index;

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
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Invalid comparison between Unknown and I4
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueResSwitchFormationRequest val = RogueResSwitchFormationRequest.Create();
					val.Index = index;
					val2 = Net.Instance.CallAsync((ERequestMessageId)16834, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSwitchFormationRequest_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueResSwitchFormationResponse val3 = (RogueResSwitchFormationResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode != 0 && (int)val3.ErrorCode != 1500154)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)15509);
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

	private static RogueBattleController? _Instance;

	public static RogueBattleController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17621, (Action<IMessage, CallbackStatus>)OnRogueRoomInfoNotify);
		Net.Instance.Register((ENotifyMessageId)22593, (Action<IMessage, CallbackStatus>)OnRogueResInstOptionsUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)19168, (Action<IMessage, CallbackStatus>)OnRogueResGainDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)25962, (Action<IMessage, CallbackStatus>)OnRogueResElementUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)26110, (Action<IMessage, CallbackStatus>)OnRogueResRoleBondUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)21662, (Action<IMessage, CallbackStatus>)OnRogueResFormationUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17621);
		Net.Instance.UnRegister((ENotifyMessageId)22593);
		Net.Instance.UnRegister((ENotifyMessageId)19168);
		Net.Instance.UnRegister((ENotifyMessageId)25962);
		Net.Instance.UnRegister((ENotifyMessageId)26110);
		Net.Instance.UnRegister((ENotifyMessageId)21662);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeon, (Action)OnLeaveInstanceDungeon);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeon, (Action)OnLeaveInstanceDungeon);
	}

	protected void OnLeaveInstanceDungeon()
	{
		RogueBattleModel.Instance.ClearData();
	}

	protected void OnRogueResRoleBondUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResRoleBondUpdateNotify notify = (RogueResRoleBondUpdateNotify)msg;
		RogueBattleModel.Instance.UpdateFetterData(notify);
	}

	protected void OnRogueResElementUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResElementUpdateNotify notify = (RogueResElementUpdateNotify)msg;
		RogueBattleModel.Instance.UpdateElementData(notify);
	}

	protected void OnRogueResGainDataUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResGainDataUpdateNotify data = (RogueResGainDataUpdateNotify)msg;
		RogueBattleModel.Instance.UpdateGainData(data);
	}

	protected void OnRogueRoomInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		RogueResRoomInfoNotify val = (RogueResRoomInfoNotify)msg;
		Nullable roomPoolConfig = RogueBattleConfig.Instance.GetRoomPoolConfig(val.RoguelikeRoomId);
		RogueResRoomType value = RogueBattleConfig.Instance.GetRogueRoomType(val.RoguelikeRoomTypeId).Value;
		RogueBattleModel.Instance.CurrentRoomTypeId = value.RoomType;
		RogueBattleModel.Instance.CurrentRoomId = val.RoguelikeRoomId;
		if (roomPoolConfig.HasValue)
		{
			RogueResRoomPool value2 = roomPoolConfig.Value;
			if (!StringUtils.IsEmpty(value2.RoomsMusicState))
			{
				RogueBattleModel instance = RogueBattleModel.Instance;
				value2 = roomPoolConfig.Value;
				instance.CurrentRoomMusicState = value2.RoomsMusicState;
				goto IL_009f;
			}
		}
		RogueBattleModel.Instance.CurrentRoomMusicState = value.RoomsMusicState;
		goto IL_009f;
		IL_009f:
		if (val.SkyBoxId != 0)
		{
			WeatherModel.Instance.GetWorldWeatherActor().ChangeWeather(val.SkyBoxId, 0f);
		}
		else
		{
			WeatherController.Instance.StopWeather();
		}
	}

	protected void OnRogueResInstOptionsUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResInstOptionsUpdateNotify data = (RogueResInstOptionsUpdateNotify)msg;
		RogueBattleModel.Instance.UpdateOptionData(data);
	}

	protected void OnRogueResFormationUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResFormationUpdateNotify val = (RogueResFormationUpdateNotify)msg;
		for (int i = 0; i < val.RogueResFormations.Count; i++)
		{
			RogueBattleModel.Instance.UpdateFormationData(i, val.RogueResFormations[i]);
		}
	}

	[AsyncStateMachine(typeof(_003CGotoNextRoomRequest_003Ed__11))]
	public UniTask GotoNextRoomRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGotoNextRoomRequest_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGotoNextRoomRequest_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSwitchFormationRequest_003Ed__12))]
	public UniTask SwitchFormationRequest(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchFormationRequest_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchFormationRequest_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CChangeFormationAllListRequest_003Ed__13))]
	public UniTask ChangeFormationAllListRequest(int formationIndex, List<int> roleIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeFormationAllListRequest_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.formationIndex = formationIndex;
		obj.roleIdList = roleIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeFormationAllListRequest_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CChangeFormationRequest_003Ed__14))]
	public UniTask ChangeFormationRequest(int formationIndex, int position, int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeFormationRequest_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.formationIndex = formationIndex;
		obj.position = position;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeFormationRequest_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSelectTokenRequest_003Ed__15))]
	public UniTask SelectTokenRequest(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectTokenRequest_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectTokenRequest_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenBuffSelectViewById_003Ed__16))]
	public UniTask<bool> OpenBuffSelectViewById(int bindId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBuffSelectViewById_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.bindId = bindId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBuffSelectViewById_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public EUiViewName? GetViewNameByGainType(RogueResDataType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		switch (type - 1)
		{
		case 0:
			return EUiViewName.RogueBattleSelectTokenView;
		case 5:
			return EUiViewName.RogueBattleRandomEventView;
		case 1:
			return EUiViewName.RogueBattleShopView;
		case 2:
			return EUiViewName.RogueBattlePhantomSelectView;
		default:
			Log.Instance.Error((ELogModule)221, (ELogAuthor)35, "当前增益类型没有对应的界面数据", new ReadOnlySpan<(string, object)>(("type", (object)((object)type/*cast due to constrained. prefix*/).ToString())));
			return null;
		}
	}

	public static RogueBattleController GetOrCreateInstance()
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
		_Instance = new RogueBattleController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RogueBattleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
