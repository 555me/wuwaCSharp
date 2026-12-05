using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class ActivityBeginnerBookController : ActivityControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public ActivityBeginnerBookData activityData;

		internal int _003CNewJourneyRequest_003Eb__0(int a, int b)
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = ((activityData.FinishBeginnerMap.ContainsKey(a) && activityData.FinishBeginnerMap[a]) ? 1 : 0);
			int num2 = ((activityData.FinishBeginnerMap.ContainsKey(b) && activityData.FinishBeginnerMap[b]) ? 1 : 0);
			if (num == num2)
			{
				WorldNewJourney activityBeginnerConfig = ActivityBeginnerBookConfig.Instance.GetActivityBeginnerConfig(a);
				WorldNewJourney activityBeginnerConfig2 = ActivityBeginnerBookConfig.Instance.GetActivityBeginnerConfig(b);
				return activityBeginnerConfig.Sort - activityBeginnerConfig2.Sort;
			}
			return num - num2;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewJourneyRequest_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityBeginnerBookController _003C_003E4__this;

		private _003C_003Ec__DisplayClass6_0 _003C_003E8__1;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityBeginnerBookController activityBeginnerBookController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass6_0();
					_003C_003E8__1.activityData = ActivityModel.Instance.GetActivityById(activityBeginnerBookController.DataId) as ActivityBeginnerBookData;
					NewJourneyRequest val = NewJourneyRequest.Create();
					val.TaskIds.AddRange((IEnumerable<int>)_003C_003E8__1.activityData.AllBeginnerTargetList);
					val2 = Net.Instance.CallAsync((ERequestMessageId)21748, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CNewJourneyRequest_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IEnumerator<NewJourneyTask> enumerator = ((NewJourneyResponse)val2.GetResult()).NewJourneyTask.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						NewJourneyTask current = enumerator.Current;
						_003C_003E8__1.activityData.UnLockBeginnerMap[current.TaskIdx] = current.CanJump;
						_003C_003E8__1.activityData.FinishBeginnerMap[current.TaskIdx] = current.Complete;
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
				}
				_003C_003E8__1.activityData.AllBeginnerTargetList.Sort((int a, int b) =>
				{
					//IL_0060: Unknown result type (might be due to invalid IL or missing references)
					//IL_0065: Unknown result type (might be due to invalid IL or missing references)
					//IL_006c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0071: Unknown result type (might be due to invalid IL or missing references)
					int num2 = ((_003C_003E8__1.activityData.FinishBeginnerMap.ContainsKey(a) && _003C_003E8__1.activityData.FinishBeginnerMap[a]) ? 1 : 0);
					int num3 = ((_003C_003E8__1.activityData.FinishBeginnerMap.ContainsKey(b) && _003C_003E8__1.activityData.FinishBeginnerMap[b]) ? 1 : 0);
					if (num2 == num3)
					{
						WorldNewJourney activityBeginnerConfig = ActivityBeginnerBookConfig.Instance.GetActivityBeginnerConfig(a);
						WorldNewJourney activityBeginnerConfig2 = ActivityBeginnerBookConfig.Instance.GetActivityBeginnerConfig(b);
						return activityBeginnerConfig.Sort - activityBeginnerConfig2.Sort;
					}
					return num2 - num3;
				});
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private int DataId;

	private static ActivityBeginnerBookController? _Instance;

	public static ActivityBeginnerBookController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_BeginnerBook";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewBeginnerBook();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		DataId = data.Id;
		return new ActivityBeginnerBookData();
	}

	[AsyncStateMachine(typeof(_003CNewJourneyRequest_003Ed__6))]
	public UniTask NewJourneyRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewJourneyRequest_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewJourneyRequest_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public static ActivityBeginnerBookController GetOrCreateInstance()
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
		_Instance = new ActivityBeginnerBookController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityBeginnerBookController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
