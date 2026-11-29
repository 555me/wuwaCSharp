using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay;

[Controller(0)]
public class DropCatchGameplayController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestHistoryScore_003Ed__11 : IAsyncStateMachine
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
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					DropCatchInfoRequest val = DropCatchInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)25984, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestHistoryScore_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DropCatchInfoResponse val3 = (DropCatchInfoResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 20610);
					}
					else
					{
						IEnumerator<DropCatchLevelInfo> enumerator = val3.Infos.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								DropCatchLevelInfo current = enumerator.Current;
								DropCatchModel.Instance.AddGameplayScoreRecord(current.DropCatchId, current.Score);
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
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

	private bool EnableDebugInternal;

	private DropCatchGameplayProxy? GameplayProxy;

	private static DropCatchGameplayController? _Instance;

	public bool EnableDebug
	{
		get
		{
			return false;
		}
		set
		{
			EnableDebugInternal = value;
		}
	}

	public static DropCatchGameplayController Instance => _Instance;

	public void StartGameplay(int gameplayId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (GameplayProxy == null)
		{
			GameplayProxy = new DropCatchGameplayProxy();
		}
		GameplayProxy.StartGameplay(gameplayId);
	}

	public int GetCurrentGameplayId()
	{
		return (GameplayProxy?.GetGameplayViewModel()?.GetCurGameplayId()).GetValueOrDefault();
	}

	public void SettleGameplay(IDropCatchSettleGameplay @params, Action successCallback)
	{
		DropCatchLevelFinishRequest val = DropCatchLevelFinishRequest.Create();
		val.DropCatchId = @params.GameplayId;
		val.Score = (int)MathUtils.Instance.Clamp(@params.Score, 0f, 2.1474836E+09f);
		Net.Instance.Call((ERequestMessageId)29223, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			DropCatchLevelFinishResponse val2 = (DropCatchLevelFinishResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.Error != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Error, 29223);
				}
				successCallback();
			}
		}), 0);
	}

	public void EndGameplay()
	{
		GameplayProxy?.EndGameplay();
		GameplayProxy = null;
	}

	public override bool Clear()
	{
		EndGameplay();
		return base.Clear();
	}

	public void ExecuteCommand(string command)
	{
		CommandData commandData = Json.Parse<CommandData>(command, (JsonSerializerOptions)null);
		if (commandData != null)
		{
			GameplayProxy?.GetGameplayLogic()?.GetGameplayCommandMgr().ExecuteCommand(commandData.CommandName, commandData.Params);
		}
	}

	[AsyncStateMachine(typeof(_003CRequestHistoryScore_003Ed__11))]
	public UniTask RequestHistoryScore()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestHistoryScore_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestHistoryScore_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static DropCatchGameplayController GetOrCreateInstance()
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
		_Instance = new DropCatchGameplayController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DropCatchGameplayController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
