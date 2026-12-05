using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Map.Controller;

public class AreaAssistant : ControllerAssistantBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestUnlockedAreaInfo_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MapUnlockFieldInfoRequest val = MapUnlockFieldInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)15442, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestUnlockedAreaInfo_003Ed__7>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MapUnlockFieldInfoResponse val3 = (MapUnlockFieldInfoResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 19902);
					}
					else
					{
						MapModel.Instance.FullUpdateUnlockedFogs(val3.FieldId);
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

	protected override void OnDestroy()
	{
	}

	public override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)22762, (Action<IMessage, CallbackStatus>)OnMapUnlockFieldNotify);
		Net.Instance.Register((ENotifyMessageId)20261, (Action<IMessage, CallbackStatus>)OnMultiMapInfoNotify);
		Net.Instance.Register((ENotifyMessageId)15704, (Action<IMessage, CallbackStatus>)OnUnlockMapBlockNotify);
		Net.Instance.Register((ENotifyMessageId)29531, (Action<IMessage, CallbackStatus>)OnUnlockMultiMapNotify);
	}

	public override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22762);
		Net.Instance.UnRegister((ENotifyMessageId)20261);
		Net.Instance.UnRegister((ENotifyMessageId)15704);
		Net.Instance.UnRegister((ENotifyMessageId)29531);
	}

	private void OnUnlockMultiMapNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		UnlockMultiMapNotify val = (UnlockMultiMapNotify)msg;
		MapModel.Instance.AddUnlockMultiMapIds((IEnumerable<int>)val.UnlockMultiMapId);
	}

	private void OnUnlockMapBlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		UnlockMapBlockNotify val = (UnlockMapBlockNotify)msg;
		MapModel.Instance.AddUnlockMapBlockIds((IEnumerable<int>)val.UnlockBlockId);
	}

	private void OnMultiMapInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MultiMapInfoNotify val = (MultiMapInfoNotify)msg;
		MapModel.Instance.SetUnlockMultiMapIds(new List<int>((IEnumerable<int>)val.UnlockMultiMapId));
		MapModel.Instance.SetUnlockMapBlockIds(new List<int>((IEnumerable<int>)val.UnlockBlockId));
	}

	private void OnMapUnlockFieldNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MapUnlockFieldNotify val = (MapUnlockFieldNotify)msg;
		MapModel.Instance.AddUnlockedFogs(val.FieldId);
	}

	[AsyncStateMachine(typeof(_003CRequestUnlockedAreaInfo_003Ed__7))]
	public UniTask RequestUnlockedAreaInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestUnlockedAreaInfo_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestUnlockedAreaInfo_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
