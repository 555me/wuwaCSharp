using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

public class CdKeyInputController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestCdKey_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Nullable> _003C_003Et__builder;

		public string cdKeyString;

		public CdKeyInputController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Expected Obj, but got Unknown
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CdKeyInputController cdKeyInputController = _003C_003E4__this;
			Nullable result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					CdKeyVerifyRequest val = CdKeyVerifyRequest.Create();
					val.CdKey = cdKeyString;
					Log.Instance.Info((ELogModule)50, (ELogAuthor)38, "请求CdKey兑换", new ReadOnlySpan<(string, object)>(("CdKey", (object)cdKeyString)));
					cdKeyInputController.StartCdKeyUseCoolDown();
					val2 = Net.Instance.CallAsync((ERequestMessageId)26546, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestCdKey_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CdKeyVerifyResponse val3 = (CdKeyVerifyResponse)val2.GetResult();
				result = ((val3 != null) ? new Nullable(val3.ErrorCode) : ((Nullable)null));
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

	private const int CDKEY_USE_INTERVAL = 5000;

	private TimerHandle? CdKeyCdTimerId;

	private bool CdKeyCdFlag;

	private float CdKeyCdCountTime;

	private static CdKeyInputController? _Instance;

	public static CdKeyInputController Instance => _Instance;

	private void StartCdKeyUseCoolDown()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		CdKeyCdFlag = true;
		CdKeyCdCountTime = 0f;
		CdKeyCdTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnCdKeyUseCdRefresh, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	private void OnCdKeyUseCdRefresh(float delta)
	{
		CdKeyCdCountTime += delta;
		if (CdKeyCdCountTime >= 5000f)
		{
			ResetCdKeyUseTimer();
		}
	}

	private void ResetCdKeyUseTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(CdKeyCdTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(CdKeyCdTimerId);
		}
		CdKeyCdFlag = false;
		CdKeyCdCountTime = 0f;
		CdKeyCdTimerId = null;
	}

	protected override bool OnClear()
	{
		ResetCdKeyUseTimer();
		return true;
	}

	public bool CheckInCdKeyUseCd()
	{
		return CdKeyCdFlag;
	}

	public static int GetCdKeyUseCd()
	{
		double val = Math.Ceiling((5000f - Instance.CdKeyCdCountTime) / (float)TimeUtil.Instance.InverseMillisecond);
		return (int)Math.Max(1.0, val);
	}

	[AsyncStateMachine(typeof(_003CRequestCdKey_003Ed__10))]
	public UniTask<Nullable> RequestCdKey(string cdKeyString)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestCdKey_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Nullable>.Create();
		obj._003C_003E4__this = this;
		obj.cdKeyString = cdKeyString;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestCdKey_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static CdKeyInputController GetOrCreateInstance()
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
		_Instance = new CdKeyInputController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CdKeyInputController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
