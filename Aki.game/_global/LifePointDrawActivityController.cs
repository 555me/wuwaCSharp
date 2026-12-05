using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class LifePointDrawActivityController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenLifePointDrawActivityView_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Invalid comparison between Unknown and I4
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d0;
				}
				Dictionary<int, ActivityBaseData> allActivityMap = ActivityModel.Instance.GetAllActivityMap();
				LifePointDrawActivityData lifePointDrawActivityData = null;
				Dictionary<int, ActivityBaseData>.ValueCollection.Enumerator enumerator = allActivityMap.Values.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ActivityBaseData current = enumerator.Current;
						if ((int)current.Type == 56)
						{
							lifePointDrawActivityData = current as LifePointDrawActivityData;
							break;
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (lifePointDrawActivityData != null)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.LifePointDrawEntranceView, lifePointDrawActivityData).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenLifePointDrawActivityView_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00d0;
				}
				result = false;
				goto end_IL_0007;
				IL_00d0:
				result = val.GetResult().HasValue;
				end_IL_0007:;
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

	private static LifePointDrawActivityController? _Instance;

	public static LifePointDrawActivityController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityColorfulMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new LifePointSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new LifePointDrawActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21262, (Action<IMessage, CallbackStatus>)OnLifePointUpdate);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21262);
	}

	private LifePointDrawActivityData? GetActivityDataById(int id)
	{
		if (ActivityModel.Instance.GetActivityById(id) == null)
		{
			return null;
		}
		return ActivityModel.Instance.GetActivityById(id) as LifePointDrawActivityData;
	}

	private void OnLifePointUpdate(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		LifePointChallengeUpdateNotify val = (LifePointChallengeUpdateNotify)msg;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (LifePointChallengeData challenge in val.Challenges)
		{
			LifePointChallenge value = LifePointDrawConfig.Instance.GetLifePointChallengeById(challenge.ChallengeId).Value;
			LifePointDrawActivityData activityDataById = GetActivityDataById(value.ActivityId);
			if (activityDataById != null)
			{
				activityDataById.OnLifePointChallengeDataUpdate(challenge);
				EventSystem.Instance.Emit(EEventName.RefreshLifePointDrawChallengeRedDot, challenge.ChallengeId);
			}
			if (!list2.Contains(value.GroupId))
			{
				list2.Add(value.GroupId);
			}
			if (!list.Contains(value.ActivityId))
			{
				list.Add(value.ActivityId);
			}
		}
		foreach (int item in list)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, item);
		}
		foreach (int item2 in list2)
		{
			EventSystem.Instance.Emit(EEventName.RefreshLifePointDrawGroupRedDot, item2);
		}
	}

	public void RequestStartChallenge(int activityId, int challengeId)
	{
		LifePointChallengeStartRequest val = LifePointChallengeStartRequest.Create();
		val.Id = challengeId;
		LifePointDrawModel.Instance.CurrentChallengeFinishState = LifePointDrawModel.Instance.GetChallengeFinishState(activityId, challengeId);
		Net.Instance.Call((ERequestMessageId)17900, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			LifePointChallengeStartResponse val2 = (LifePointChallengeStartResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22206);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003COpenLifePointDrawActivityView_003Ed__10))]
	public UniTask<bool> OpenLifePointDrawActivityView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLifePointDrawActivityView_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLifePointDrawActivityView_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static LifePointDrawActivityController GetOrCreateInstance()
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
		_Instance = new LifePointDrawActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LifePointDrawActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
