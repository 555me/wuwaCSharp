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

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

[Controller(0)]
public class LineCrossActivityController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		public LineCrossActivityController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LineCrossActivityController lineCrossActivityController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (!(viewName == EUiViewName.LineCrossEntranceView))
					{
						goto IL_0080;
					}
					val = lineCrossActivityController.OpenLineCrossActivityView().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnOpenSubView_003Ed__11>(ref val, ref this);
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
				goto IL_0080;
				IL_0080:
				result = false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenLineCrossActivityView_003Ed__10 : IAsyncStateMachine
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
				LineCrossActivityData lineCrossActivityData = null;
				Dictionary<int, ActivityBaseData>.ValueCollection.Enumerator enumerator = allActivityMap.Values.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ActivityBaseData current = enumerator.Current;
						if ((int)current.Type == 61)
						{
							lineCrossActivityData = current as LineCrossActivityData;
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
				if (lineCrossActivityData != null)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.LineCrossEntranceView, lineCrossActivityData).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenLineCrossActivityView_003Ed__10>(ref val, ref this);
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

	private static LineCrossActivityController? _Instance;

	public static LineCrossActivityController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityCrossline";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new LineCrossSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new LineCrossActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27261, (Action<IMessage, CallbackStatus>)OnLineCrossUpdate);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27261);
	}

	private LineCrossActivityData? GetActivityDataById(int id)
	{
		if (ActivityModel.Instance.GetActivityById(id) == null)
		{
			return null;
		}
		return ActivityModel.Instance.GetActivityById(id) as LineCrossActivityData;
	}

	private void OnLineCrossUpdate(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		LineCrossActivityUpdateNotify val = (LineCrossActivityUpdateNotify)msg;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (LineCrossChallengeData challenge in val.Challenges)
		{
			LineCrossChallenge value = LineCrossConfig.Instance.GetLineCrossChallengeById(challenge.ChallengeId).Value;
			LineCrossActivityData activityDataById = GetActivityDataById(value.ActivityId);
			if (activityDataById != null)
			{
				activityDataById.OnChallengeDataUpdate(challenge);
				EventSystem.Instance.Emit(EEventName.RefreshLineCrossChallengeRedDot, challenge.ChallengeId);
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
			EventSystem.Instance.Emit(EEventName.RefreshLineCrossGroupRedDot, item2);
		}
	}

	public void RequestStartChallenge(int activityId, int challengeId)
	{
		LineCrossChallengeStartRequest val = LineCrossChallengeStartRequest.Create();
		val.Id = challengeId;
		LineCrossModel.Instance.CurrentChallengeFinishState = LineCrossModel.Instance.GetChallengeFinishState(activityId, challengeId);
		Net.Instance.Call((ERequestMessageId)26440, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			LineCrossChallengeStartResponse val2 = (LineCrossChallengeStartResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21987);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003COpenLineCrossActivityView_003Ed__10))]
	public UniTask<bool> OpenLineCrossActivityView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLineCrossActivityView_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLineCrossActivityView_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__11))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static LineCrossActivityController GetOrCreateInstance()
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
		_Instance = new LineCrossActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LineCrossActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
