using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;

public class ExchangeRewardController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestExchangeData_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ExchangeRewardInfoRequest val = new ExchangeRewardInfoRequest();
					val2 = Net.Instance.CallAsync((ERequestMessageId)16638, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestExchangeData_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ExchangeRewardInfoResponse message = (ExchangeRewardInfoResponse)val2.GetResult();
				ExchangeRewardModel.Instance.Phrase(message);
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

	private static ExchangeRewardController? _Instance;

	public static ExchangeRewardController Instance => _Instance;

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
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23955, (Action<IMessage, CallbackStatus>)OnExchangeRewardInfoNotify);
		Net.Instance.Register((ENotifyMessageId)16727, (Action<IMessage, CallbackStatus>)OnExchangeSharedInfoNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23955);
		Net.Instance.UnRegister((ENotifyMessageId)16727);
	}

	private void OnExchangeRewardInfoNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ExchangeRewardInfoNotify message = (ExchangeRewardInfoNotify)msg;
		ExchangeRewardModel.Instance.OnExchangeRewardNotify(message);
	}

	private void OnExchangeSharedInfoNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ExchangeSharedInfoNotify message = (ExchangeSharedInfoNotify)msg;
		ExchangeRewardModel.Instance.OnShareInfoNotify(message);
	}

	private void OnLoadingNetDataDone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RequestExchangeData());
	}

	[AsyncStateMachine(typeof(_003CRequestExchangeData_003Ed__9))]
	public UniTask RequestExchangeData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestExchangeData_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestExchangeData_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static ExchangeRewardController GetOrCreateInstance()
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
		_Instance = new ExchangeRewardController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExchangeRewardController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
