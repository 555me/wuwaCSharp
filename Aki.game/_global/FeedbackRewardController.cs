using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class FeedbackRewardController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGivebackInfoRequest_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeedbackRewardController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FeedbackRewardController feedbackRewardController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					GivebackInfoRequest val = GivebackInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)19514, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CGivebackInfoRequest_003Ed__8>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				GivebackInfoResponse response = (GivebackInfoResponse)val2.GetResult();
				feedbackRewardController.GivebackInfoResponse(response, null);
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
	private struct _003CGivebackRewardRequest_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeedbackRewardController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Expected Obj, but got Unknown
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FeedbackRewardController feedbackRewardController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				}
				List<int> canClaimRewardIds = FeedbackRewardModel.Instance.GetCanClaimRewardIds();
				if (canClaimRewardIds.Count > 0)
				{
					GivebackRewardRequest val2 = GivebackRewardRequest.Create();
					val2.RwdId.AddRange((IEnumerable<int>)canClaimRewardIds);
					val = Net.Instance.CallAsync((ERequestMessageId)20294, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CGivebackRewardRequest_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_009f;
				}
				goto end_IL_000e;
				IL_009f:
				GivebackRewardResponse response = (GivebackRewardResponse)val.GetResult();
				feedbackRewardController.GivebackRewardResponse(response, null);
				end_IL_000e:;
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

	private bool HaveShowFeedbackRewardStartView;

	private static FeedbackRewardController? _Instance;

	public static FeedbackRewardController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)22937, (Action<IMessage, CallbackStatus>)GivebackInfoUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22937);
	}

	protected override void OnAddEvents()
	{
		base.OnAddEvents();
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)WorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)WorldDone);
		base.OnRemoveEvents();
	}

	private void OnLoadingNetDataDone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(GivebackInfoRequest());
	}

	private void WorldDone()
	{
		TryPushSplashScreenTask();
	}

	private void TryPushSplashScreenTask(bool isInstantly = false)
	{
		if (HaveShowFeedbackRewardStartView || GameModeController.Instance.IsInInstance())
		{
			return;
		}
		List<int> canClaimRewardIds = FeedbackRewardModel.Instance.GetCanClaimRewardIds();
		if (canClaimRewardIds == null || canClaimRewardIds.Count <= 0)
		{
			return;
		}
		SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.FeedbackReward, ESplashScreenType.Config, () =>
		{
			HaveShowFeedbackRewardStartView = true;
			List<int> canClaimRewardIds2 = FeedbackRewardModel.Instance.GetCanClaimRewardIds();
			if (canClaimRewardIds2 != null && canClaimRewardIds2.Count > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.FeedbackRewardStartView);
			}
		});
		SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask, isInstantly);
	}

	[AsyncStateMachine(typeof(_003CGivebackInfoRequest_003Ed__8))]
	public UniTask GivebackInfoRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGivebackInfoRequest_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGivebackInfoRequest_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void GivebackInfoResponse(GivebackInfoResponse? response, CallbackStatus? _)
	{
	}

	[AsyncStateMachine(typeof(_003CGivebackRewardRequest_003Ed__10))]
	public UniTask GivebackRewardRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGivebackRewardRequest_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGivebackRewardRequest_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void GivebackRewardResponse(GivebackRewardResponse? response, CallbackStatus? _)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (response != null && (int)response.ErrorCode != 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 20645);
		}
	}

	private void GivebackInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		GivebackInfoPb givebackInfo = ((GivebackInfoUpdateNotify)msg).GivebackInfo;
		if (givebackInfo != null)
		{
			FeedbackRewardModel.Instance.CurrentPointCount = givebackInfo.TotalScore;
			FeedbackRewardModel.Instance.CurrentLoginDayCount = givebackInfo.ActiveDay;
			int[] array = new int[givebackInfo.RewardedIds.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = givebackInfo.RewardedIds[i];
			}
			FeedbackRewardModel.Instance.RefreshFeedBackRewardMapState(array);
			FeedbackRewardModel.Instance.RefreshFeedBackTask((IReadOnlyList<GivebackTaskPb>)givebackInfo.Task);
			EventSystem.Instance.Emit(EEventName.FeedbackRewardRefresh);
			TryPushSplashScreenTask(isInstantly: true);
		}
	}

	public static FeedbackRewardController GetOrCreateInstance()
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
		_Instance = new FeedbackRewardController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FeedbackRewardController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
