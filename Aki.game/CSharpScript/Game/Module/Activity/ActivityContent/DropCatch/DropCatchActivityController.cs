using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class DropCatchActivityController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		private void MoveNext()
		{
			bool result;
			try
			{
				if (viewName == EUiViewName.DropCatchLevelSelectView)
				{
					UiManager.Instance.OpenView(EUiViewName.DropCatchLevelSelectView);
				}
				result = true;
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

	private static DropCatchActivityController? _Instance;

	public static DropCatchActivityController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17472, (Action<IMessage, CallbackStatus>)OnDropCatchLevelRewardResponse);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17472);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityMainGoldCatch";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new DropCatchSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new DropCatchActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	private void OnDropCatchLevelRewardResponse(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		DropCatchLevelRewardUpdateNotify val = (DropCatchLevelRewardUpdateNotify)msg;
		if (val != null && val.DropCatchLevelInfos != null && ActivityModel.Instance.GetActivityById(ActivityId) is DropCatchActivityData dropCatchActivityData)
		{
			dropCatchActivityData.OnLevelRewardUpdateNotify((IList<DropCatchLevelInfo>)val.DropCatchLevelInfos);
			EventSystem.Instance.Emit(EEventName.DropCatchActivityRewardUpdate);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}

	public void RequestLevelReward(int configId)
	{
		if (!(ActivityModel.Instance.GetActivityById(ActivityId) is DropCatchActivityData dropCatchActivityData))
		{
			return;
		}
		DropCatchLevelRewardRequest val = DropCatchLevelRewardRequest.Create();
		val.DropCatchId = configId;
		DropCatchLevelData levelData = dropCatchActivityData.GetLevelData(configId);
		if (levelData == null)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < levelData.RewardStates.Count; i++)
		{
			if (levelData.RewardStates[i] == EDropCatchLevelState.Unlock)
			{
				list.Add(i);
			}
		}
		val.RewardIdxs.AddRange((IEnumerable<int>)list);
		Net.Instance.Call((ERequestMessageId)16558, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			DropCatchLevelRewardResponse val2 = (DropCatchLevelRewardResponse)msg;
			if (val2 != null && (int)val2.Error != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Error, 24285);
			}
		}), 0);
	}

	public bool IsNewRoleClicked(int configId)
	{
		ServerStorageSet obj = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)28) as ServerStorageSet;
		if (obj == null)
		{
			return true;
		}
		return !obj.Has(configId);
	}

	public void SetNewRoleClicked(int roleId)
	{
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)28) as ServerStorageSet;
		if (serverStorageSet == null || !serverStorageSet.Has(roleId))
		{
			serverStorageSet?.Add(roleId);
			EventSystem.Instance.Emit(EEventName.DropCatchActivityRewardUpdate);
		}
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__12))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckLevelCompleted(int levelId)
	{
		if (!(ActivityModel.Instance.GetActivityById(ActivityId) is DropCatchActivityData dropCatchActivityData))
		{
			Log.Instance.Info((ELogModule)327, (ELogAuthor)88, "找不到对应活动信息", new ReadOnlySpan<(string, object)>(("ActivityId", (object)ActivityId)));
			return false;
		}
		return dropCatchActivityData.CheckLevelCompleted(levelId);
	}

	public bool CheckLevelUnlock(int levelId)
	{
		if (!(ActivityModel.Instance.GetActivityById(ActivityId) is DropCatchActivityData dropCatchActivityData))
		{
			Log.Instance.Info((ELogModule)327, (ELogAuthor)88, "找不到对应活动信息", new ReadOnlySpan<(string, object)>(("ActivityId", (object)ActivityId)));
			return false;
		}
		return dropCatchActivityData.GetLevelData(levelId)?.IsUnlock ?? false;
	}

	public void SetPreferredOpenLevel(int levelId)
	{
		if (ActivityModel.Instance.GetActivityById(ActivityId) is DropCatchActivityData dropCatchActivityData)
		{
			dropCatchActivityData.SetPreferredOpenLevel(levelId);
		}
	}

	public bool CheckIfActivityClose(bool isShowTips)
	{
		if (!(ActivityModel.Instance.GetActivityById(ActivityId) is DropCatchActivityData dropCatchActivityData))
		{
			if (isShowTips)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_ErrCoinCatchNotOpen");
			}
			return true;
		}
		bool flag = dropCatchActivityData.CheckIfClose();
		if (flag & isShowTips)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_ErrCoinCatchNotOpen");
		}
		return flag;
	}

	public static DropCatchActivityController GetOrCreateInstance()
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
		_Instance = new DropCatchActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DropCatchActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
