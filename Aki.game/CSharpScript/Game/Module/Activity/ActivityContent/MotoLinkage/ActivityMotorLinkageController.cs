using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;

[Controller(0)]
public class ActivityMotorLinkageController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReceiveAllRewardRequest_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int ipId;

		public ActivityMotorLinkageController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected Obj, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMotorLinkageController activityMotorLinkageController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MotorLinkTaskRequest val = MotorLinkTaskRequest.Create();
					val.MotorIp = ipId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)20523, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CReceiveAllRewardRequest_003Ed__13>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MotorLinkTaskResponse val3 = (MotorLinkTaskResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22427);
					}
					else
					{
						int[] array = new int[val3.Ids.Count];
						for (int i = 0; i < val3.Ids.Count; i++)
						{
							array[i] = val3.Ids[i];
						}
						activityMotorLinkageController.ActivityData?.OnRewardReceiveNotify(array);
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

	private int Id;

	private static ActivityMotorLinkageController? _Instance;

	public int ActivityId => Id;

	public ActivityMotorLinkageData? ActivityData => ActivityModel.Instance?.GetActivityById(Id) as ActivityMotorLinkageData;

	public static ActivityMotorLinkageController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityMotoLinkage";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityMotorLinkageSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		Id = data.Id;
		return new ActivityMotorLinkageData();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21933, (Action<IMessage, CallbackStatus>)HandleActivityDataNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21933);
	}

	private void HandleActivityDataNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorcycleTaskUpdateNotify notify = (MotorcycleTaskUpdateNotify)msg;
		ActivityData.OnQuestUpdateNotify(notify);
	}

	[AsyncStateMachine(typeof(_003CReceiveAllRewardRequest_003Ed__13))]
	public UniTask ReceiveAllRewardRequest(int ipId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CReceiveAllRewardRequest_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ipId = ipId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReceiveAllRewardRequest_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static ActivityMotorLinkageController GetOrCreateInstance()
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
		_Instance = new ActivityMotorLinkageController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMotorLinkageController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
