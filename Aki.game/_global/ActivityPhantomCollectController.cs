using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class ActivityPhantomCollectController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPhantomCollectRewardReceiveRequest_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PhantomCollectReward> _003C_003Et__builder;

		public int taskType;

		public ActivityPhantomCollectController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Expected Obj, but got Unknown
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityPhantomCollectController activityPhantomCollectController = _003C_003E4__this;
			PhantomCollectReward result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomCollectReceiveRequest val = PhantomCollectReceiveRequest.Create();
					val.Type = (PhantomCollectRewardType)taskType;
					val.ActivityId = activityPhantomCollectController.ActivityId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)17024, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CPhantomCollectRewardReceiveRequest_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomCollectReceiveResponse val3 = (PhantomCollectReceiveResponse)val2.GetResult();
				if (val3 == null)
				{
					result = null;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 17024);
					result = null;
				}
				else
				{
					ActivityPhantomCollectData currentActivityDataById = activityPhantomCollectController.GetCurrentActivityDataById();
					if (currentActivityDataById == null)
					{
						result = null;
					}
					else
					{
						PhantomCollectReward phantomCollectRewardById = currentActivityDataById.GetPhantomCollectRewardById(taskType);
						if (phantomCollectRewardById == null)
						{
							result = null;
						}
						else
						{
							phantomCollectRewardById.State = (SignState)2;
							EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityPhantomCollectController.ActivityId);
							result = phantomCollectRewardById;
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

	public int ActivityId;

	private static ActivityPhantomCollectController? _Instance;

	public static ActivityPhantomCollectController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)26662, (Action<IMessage, CallbackStatus>)OnPhantomCollectUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26662);
	}

	protected void OnPhantomCollectUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		PhantomCollectUpdateNotify val = (PhantomCollectUpdateNotify)msg;
		ActivityId = val.ActivityId;
		ActivityPhantomCollectData currentActivityDataById = GetCurrentActivityDataById();
		if (currentActivityDataById == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)35, "声骇收集活动数据更新错误，没有活动数据:", new ReadOnlySpan<(string, object)>(("ActivityId:", (object)val.ActivityId)));
			return;
		}
		if (val.PhantomCollectReward == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)35, "声骇收集活动数据更新错误:", new ReadOnlySpan<(string, object)>(("ActivityId:", (object)val.ActivityId)));
			return;
		}
		currentActivityDataById.UpadatePhantomCollectReward(val.PhantomCollectReward);
		EventSystem.Instance.Emit<PhantomCollectRewardType>(EEventName.OnPhantomCollectUpdate, val.PhantomCollectReward.Type);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityPhantomCollect";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewPhantomCollect();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityPhantomCollectData();
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public ActivityPhantomCollectData GetCurrentActivityDataById()
	{
		if (!(ActivityModel.Instance.GetActivityById(ActivityId) is ActivityPhantomCollectData result))
		{
			return null;
		}
		return result;
	}

	[AsyncStateMachine(typeof(_003CPhantomCollectRewardReceiveRequest_003Ed__10))]
	public UniTask<PhantomCollectReward?> PhantomCollectRewardReceiveRequest(int taskType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPhantomCollectRewardReceiveRequest_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PhantomCollectReward>.Create();
		obj._003C_003E4__this = this;
		obj.taskType = taskType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhantomCollectRewardReceiveRequest_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static ActivityPhantomCollectController GetOrCreateInstance()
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
		_Instance = new ActivityPhantomCollectController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityPhantomCollectController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
