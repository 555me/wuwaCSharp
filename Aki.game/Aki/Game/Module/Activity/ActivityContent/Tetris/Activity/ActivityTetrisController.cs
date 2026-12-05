using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;

[Controller(0)]
public class ActivityTetrisController : ActivityControllerBase
{
	public delegate void Delegate_OnTetrisUpdateFinished(List<RewardItemData> rewards);

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_008d;
				}
				if (viewName == EUiViewName.TetrisSelectLevelView)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.TetrisSelectLevelView, 1).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				result = false;
				goto end_IL_0007;
				IL_008d:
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

	public int ActivityId;

	private static ActivityTetrisController? _Instance;

	public static ActivityTetrisController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override void OnRegisterNetEvent()
	{
	}

	protected override void OnUnRegisterNetEvent()
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityCube";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityTetrisSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityTetrisData();
	}

	public void SendCompleteRequest(TetrisUpdateRequest request, Delegate_OnTetrisUpdateFinished? callback)
	{
		Net.Instance.Call((ERequestMessageId)25007, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			TetrisUpdateResponse val = (TetrisUpdateResponse)(object)((response is TetrisUpdateResponse) ? response : null);
			if (val != null)
			{
				if ((int)val.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrCode, 21709);
				}
				List<RewardItemData> list = new List<RewardItemData>(val.Items.Count);
				foreach (KeyValuePair<int, int> item in val.Items)
				{
					list.Add(new RewardItemData(item.Key, item.Value));
				}
				callback?.Invoke(list);
			}
		}), 0);
	}

	public bool GetRedPointShow()
	{
		int activityId = ActivityId;
		List<TetrisSelectGroupData> allGroupByActivityId = ActivityTetrisConfig.Instance.GetAllGroupByActivityId(activityId);
		if (allGroupByActivityId.Count == 0)
		{
			return false;
		}
		ActivityTetrisData tetrisData = GetTetrisData();
		if (tetrisData == null)
		{
			return false;
		}
		foreach (TetrisSelectGroupData item in allGroupByActivityId)
		{
			if (tetrisData.CheckGroupRedPointShow(item.ChallengeIds))
			{
				return true;
			}
		}
		return false;
	}

	public ActivityTetrisData? GetTetrisData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)91);
		ActivityTetrisData result = null;
		if (currentActivitiesByType.Count > 0)
		{
			result = currentActivitiesByType[0] as ActivityTetrisData;
		}
		return result;
	}

	public List<TetrisSelectGroupData> GetAllLevelSelectData()
	{
		return ActivityTetrisConfig.Instance.GetAllGroupByActivityId(ActivityId);
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__13))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static ActivityTetrisController GetOrCreateInstance()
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
		_Instance = new ActivityTetrisController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityTetrisController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
