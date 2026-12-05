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

namespace CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;

[Controller(0)]
public class ActivityFeiXuePreheatController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityFeiXuePreheatController _003C_003E4__this;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFeiXuePreheatController activityFeiXuePreheatController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				ActivityFeiXuePreheatData activityData = activityFeiXuePreheatController.GetActivityData();
				if (activityData == null)
				{
					result = false;
				}
				else
				{
					if (viewName == EUiViewName.FeiXuePreheatMainView)
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.FeiXuePreheatMainView, activityData).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_00a0;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00a0:
				result = val.GetResult().HasValue;
				end_IL_000e:;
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

	private static ActivityFeiXuePreheatController? _Instance;

	public static ActivityFeiXuePreheatController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_FeixueMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewFeiXuePreheat();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityFeiXuePreheatData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21876, (Action<IMessage, CallbackStatus>)OnFeiXuePreheatInfoUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21876);
	}

	public ActivityFeiXuePreheatData? GetActivityData()
	{
		if (!(ActivityModel.Instance.GetActivityById(ActivityId) is ActivityFeiXuePreheatData result))
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)44, "飞雪预热活动数据更新错误，没有活动数据:", new ReadOnlySpan<(string, object)>(("ActivityId:", (object)ActivityId)));
			return null;
		}
		return result;
	}

	protected void OnFeiXuePreheatInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FeiXuePreheatInfoUpdateNotify val = (FeiXuePreheatInfoUpdateNotify)msg;
		ActivityFeiXuePreheatData activityData = GetActivityData();
		if (activityData == null)
		{
			return;
		}
		foreach (FeiXuePreheatInfo feiXuePreheatInfo in val.FeiXuePreheatInfos)
		{
			activityData.UpdateFeiXuePreheatInfo(feiXuePreheatInfo);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
	}

	public void RequestTaskReward(int actId, Action? callback = null)
	{
		ActivityFeiXuePreheatData activityData = GetActivityData();
		if (activityData == null)
		{
			return;
		}
		FeiXuePreheatInfoRewardRequest val = FeiXuePreheatInfoRewardRequest.Create();
		val.ActivityId = actId;
		List<int> claimableTaskIdList = activityData.GetClaimableTaskIdList();
		val.FeiXuePreheatInfoIds.AddRange((IEnumerable<int>)claimableTaskIdList);
		Net.Instance.Call((ERequestMessageId)17951, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FeiXuePreheatInfoRewardResponse val2 = (FeiXuePreheatInfoRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26680);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
					callback?.Invoke();
				}
			}
		}), 0);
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

	public static ActivityFeiXuePreheatController GetOrCreateInstance()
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
		_Instance = new ActivityFeiXuePreheatController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityFeiXuePreheatController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
