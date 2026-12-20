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

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

[Controller(0)]
public class RoverlikeActivityController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_0087;
				}
				if (viewName == EUiViewName.RoverlikeMainView)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.RoverlikeMainView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0087;
				}
				result = false;
				goto end_IL_0007;
				IL_0087:
				result = val.GetResult() > 0;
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

	private static RoverlikeActivityController? _Instance;

	public static RoverlikeActivityController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.RoverlikeMainView, data);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_RoverlikeActivity";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewRoverlike();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new RoverlikeActivityData();
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__4))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		foreach (EUiViewName item in new List<EUiViewName>
		{
			EUiViewName.RoverlikeMainView,
			EUiViewName.RoverlikeLevelSelectView,
			EUiViewName.RoverlikeQuestRewardView,
			EUiViewName.RoverlikeShopView,
			EUiViewName.RoverlikeHandBookView,
			EUiViewName.RoverlikeTalentTreeView
		})
		{
			if (UiManager.Instance.IsViewOpen(item))
			{
				return true;
			}
		}
		return false;
	}

	public RoverlikeActivityData? GetCurrentActivityData()
	{
		List<ActivityBaseData> list = ActivityModel.Instance?.GetActivitiesByType(112);
		RoverlikeActivityData result = null;
		if (list != null)
		{
			foreach (ActivityBaseData item in list)
			{
				result = item as RoverlikeActivityData;
			}
		}
		return result;
	}

	public int? GetCurrentActivityId()
	{
		return GetCurrentActivityData()?.Id;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21563, (Action<IMessage, CallbackStatus>)OnRoverRogueTaskUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21563);
	}

	private void OnRoverRogueTaskUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoverRogueTaskUpdateNotify val = (RoverRogueTaskUpdateNotify)msg;
		RoverlikeActivityData currentActivityData = GetCurrentActivityData();
		if (currentActivityData != null && val != null)
		{
			currentActivityData.QuestData.UpdateTasks((IReadOnlyList<ConditionTask>)val.Tasks);
			EventSystem.Instance.Emit(EEventName.RoverlikeQuestTaskUpdate);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, currentActivityData.Id);
		}
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.RoverlikeUnlockTipView);
	}

	public static RoverlikeActivityController GetOrCreateInstance()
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
		_Instance = new RoverlikeActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoverlikeActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
