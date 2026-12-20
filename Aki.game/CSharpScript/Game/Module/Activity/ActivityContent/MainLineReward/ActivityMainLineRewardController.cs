using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MainLineReward;

[Controller(0)]
public class ActivityMainLineRewardController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendMainlineRewardTakeAllRequest_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public ActivityMainLineRewardController _003C_003E4__this;

		public RepeatedField<int> ids;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMainLineRewardController activityMainLineRewardController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MainlineRewardTakeAllRequest val = MainlineRewardTakeAllRequest.Create();
					val.ActivityId = activityId;
					activityMainLineRewardController.AddAllUnlockedItemIds(ids, val.RewardIds);
					val2 = Net.Instance.CallAsync((ERequestMessageId)15887, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendMainlineRewardTakeAllRequest_003Ed__8>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IMessage result = val2.GetResult();
				MainlineRewardTakeAllResponse val3 = (MainlineRewardTakeAllResponse)(object)((result is MainlineRewardTakeAllResponse) ? result : null);
				ErrorCodeController.Instance.CheckErrorCode((val3 != null) ? new Nullable(val3.ErrorCode) : ((Nullable)null), (EResponseMessageId)25096);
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

	private ActivityMainLineRewardData? ActivityMainLineRewardData;

	private static ActivityMainLineRewardController? _Instance;

	public static ActivityMainLineRewardController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17128, (Action<IMessage, CallbackStatus>)OnMainlineRewardTaskUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17128);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_MainReward";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityMainLineRewardSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityMainLineRewardData = new ActivityMainLineRewardData();
		return ActivityMainLineRewardData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CSendMainlineRewardTakeAllRequest_003Ed__8))]
	public UniTask SendMainlineRewardTakeAllRequest(int activityId, RepeatedField<int> ids)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSendMainlineRewardTakeAllRequest_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.ids = ids;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendMainlineRewardTakeAllRequest_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddAllUnlockedItemIds(RepeatedField<int> source, in RepeatedField<int> target)
	{
		foreach (int item in source)
		{
			target.Add(item);
		}
	}

	private void OnMainlineRewardTaskUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		MainlineRewardTaskUpdateNotify val = (MainlineRewardTaskUpdateNotify)(object)((msg is MainlineRewardTaskUpdateNotify) ? msg : null);
		ActivityMainLineRewardData?.RefreshConditionTasks((val != null) ? val.ConditionTasks : null);
	}

	public void LogReportGotoQuestLogEvent(int activityId, int questId, bool showDirectTrainConfirmBox)
	{
		MainLineRewardActivityGotoQuestLogEvent logData = new MainLineRewardActivityGotoQuestLogEvent
		{
			i_activity_id = activityId,
			i_activity_type = 130,
			i_quest_id = questId,
			i_trigger = (showDirectTrainConfirmBox ? 1 : 0)
		};
		LogReportController.Instance.LogReport(logData);
	}

	public void LogReportJumpResultLogEvent(int activityId, int questId, bool showDirectTrainConfirmBox, bool jumpResult)
	{
		MainLineRewardActivityJumpResultLogEvent logData = new MainLineRewardActivityJumpResultLogEvent
		{
			i_activity_id = activityId,
			i_activity_type = 130,
			i_quest_id = questId,
			i_trigger = (showDirectTrainConfirmBox ? 1 : 0),
			i_result = (jumpResult ? 1 : 0)
		};
		LogReportController.Instance.LogReport(logData);
	}

	public static ActivityMainLineRewardController GetOrCreateInstance()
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
		_Instance = new ActivityMainLineRewardController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMainLineRewardController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
