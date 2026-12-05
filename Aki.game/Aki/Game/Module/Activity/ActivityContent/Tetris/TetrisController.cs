using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

[Controller(0)]
public class TetrisController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenEndlessTetris_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int challengeId;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.TetrisLoadingView, challengeId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenEndlessTetris_003Ed__3>(ref val, ref this);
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

	private long EntityId;

	private long HighestScore;

	private static TetrisController? _Instance;

	public static TetrisController Instance => _Instance;

	public void OpenActivityTetris(int challengeId)
	{
		UiManager.Instance.OpenView(EUiViewName.TetrisPlayView, challengeId);
	}

	[AsyncStateMachine(typeof(_003COpenEndlessTetris_003Ed__3))]
	public UniTask OpenEndlessTetris(int challengeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenEndlessTetris_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.challengeId = challengeId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenEndlessTetris_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public long GetEntityId()
	{
		return EntityId;
	}

	public void SetEntityId(long entityId)
	{
		EntityId = entityId;
	}

	public long GetHighestScore()
	{
		return HighestScore;
	}

	public void SetHighestScore(long score)
	{
		HighestScore = score;
	}

	public void SendCompleteRequest(TetrisFinishRequest request, Action? callback = null)
	{
		Net.Instance.Call((ERequestMessageId)15095, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			TetrisFinishResponse val = (TetrisFinishResponse)(object)((msg is TetrisFinishResponse) ? msg : null);
			if (val != null)
			{
				if ((int)val.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 16139);
				}
				callback?.Invoke();
			}
		}), 0);
	}

	public static TetrisController GetOrCreateInstance()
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
		_Instance = new TetrisController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TetrisController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
