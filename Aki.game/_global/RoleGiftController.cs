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
public class RoleGiftController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestRoleGiftReward_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		private RoleGiftData _003Cdata_003E5__2;

		private int _003CconfigId_003E5__3;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Expected Obj, but got Unknown
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019a;
				}
				ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(activityId);
				_003Cdata_003E5__2 = activityById as RoleGiftData;
				if (_003Cdata_003E5__2 == null || !_003Cdata_003E5__2.CheckIfInOpenTime())
				{
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("activityId", activityId);
					buffer[1] = ("hasData", _003Cdata_003E5__2 != null);
					RoleGiftUtil.Debug("RoleGiftRewardRequest 中断：无数据或不在开放时间", buffer);
				}
				else
				{
					RoleGiftRewardRequest val2 = RoleGiftRewardRequest.Create();
					_003CconfigId_003E5__3 = _003Cdata_003E5__2.GetRoleGiftConfigId();
					if (_003CconfigId_003E5__3 > 0)
					{
						val2.TaskId = _003CconfigId_003E5__3;
						val = Net.Instance.CallAsync((ERequestMessageId)29332, (IMessage)(object)val2, 0).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRoleGiftReward_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_019a;
					}
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("activityId", activityId);
					buffer2[1] = ("configId", _003CconfigId_003E5__3);
					RoleGiftUtil.Debug("RoleGiftRewardRequest 中断：configId无效", buffer2);
				}
				goto end_IL_0007;
				IL_019a:
				RoleGiftRewardResponse val3 = (RoleGiftRewardResponse)val.GetResult();
				if (val3 == null)
				{
					RoleGiftUtil.Debug("RoleGiftRewardRequest 中断：响应为空", ("configId", (object)_003CconfigId_003E5__3));
				}
				else if ((int)val3.ErrorCode != 0)
				{
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("configId", _003CconfigId_003E5__3);
					buffer3[1] = ("Proto_ErrorCode", val3.ErrorCode);
					RoleGiftUtil.Error("RoleGiftRewardRequest 失败：错误码", buffer3);
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)28753);
				}
				else
				{
					RoleGiftUtil.Debug("RoleGiftRewardRequest 成功", ("configId", (object)_003CconfigId_003E5__3));
					_003Cdata_003E5__2.SetHadGetReward(hadGet: true);
					EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, _003Cdata_003E5__2.Id);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, _003Cdata_003E5__2.Id);
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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

	private bool PendingSplashAfterActivitySync;

	private bool HadPushedSplash;

	private static RoleGiftController? _Instance;

	public static RoleGiftController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<int, IReadOnlyList<int>>(EEventName.OnReceiveActivityData, OnReceiveActivityData);
		EventSystem.Instance.Add(EEventName.ActivityViewRefreshCurrent, (Delegate)new Action<int>(OnActivityViewRefreshCurrent));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove<int, IReadOnlyList<int>>(EEventName.OnReceiveActivityData, OnReceiveActivityData);
		EventSystem.Instance.Remove(EEventName.ActivityViewRefreshCurrent, (Delegate)new Action<int>(OnActivityViewRefreshCurrent));
	}

	protected override void OnRegisterNetEvent()
	{
	}

	protected override void OnUnRegisterNetEvent()
	{
	}

	private void OnWorldDone()
	{
		if (PublicUtil.Instance.GetIsSilentLogin())
		{
			RoleGiftUtil.Debug("RoleGift 开屏任务跳过：静默登录", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!ConfigSplashScreenById.GetConfig(9, true).HasValue)
		{
			RoleGiftUtil.Debug("RoleGift 开屏任务跳过：开屏动画表无 RoleGiftActivity 配置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RoleGiftData roleGiftData = TryGetSingleActivityData();
		if (roleGiftData == null)
		{
			PendingSplashAfterActivitySync = true;
			RoleGiftUtil.Debug("RoleGift 开屏：暂无活动数据，待活动信息更新后重试", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			TryPushRoleGiftSplash(roleGiftData);
		}
	}

	private void OnReceiveActivityData(int type, IReadOnlyList<int> activityIds)
	{
		if (PendingSplashAfterActivitySync && type == 104)
		{
			RoleGiftUtil.Debug("RoleGift 收到 RoleGift 活动数据同步", ("activityIds", (object)activityIds));
			TryResolvePendingSplashAfterActivitySync();
		}
	}

	private void TryResolvePendingSplashAfterActivitySync()
	{
		if (!PendingSplashAfterActivitySync)
		{
			return;
		}
		if (PublicUtil.Instance.GetIsSilentLogin())
		{
			PendingSplashAfterActivitySync = false;
			return;
		}
		if (!ConfigSplashScreenById.GetConfig(9, true).HasValue)
		{
			PendingSplashAfterActivitySync = false;
			return;
		}
		RoleGiftData roleGiftData = TryGetSingleActivityData();
		if (roleGiftData != null)
		{
			PendingSplashAfterActivitySync = false;
			TryPushRoleGiftSplash(roleGiftData, isInstantly: true);
		}
	}

	private void OnActivityViewRefreshCurrent(int activityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if (ActivityModel.Instance.GetActivityById(activityId) is RoleGiftData roleGiftData && (int)roleGiftData.Type == 104)
		{
			TryPushRoleGiftSplash(roleGiftData);
		}
	}

	private void TryPushRoleGiftSplash(RoleGiftData data, bool isInstantly = false)
	{
		if (GameModeModel.Instance.IsMulti)
		{
			RoleGiftUtil.Debug("RoleGift 开屏任务跳过：多人在线模式", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!data.NeedSplash())
		{
			RoleGiftUtil.Debug("RoleGift 开屏任务跳过：无满足条件的活动", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (HadPushedSplash)
		{
			RoleGiftUtil.Debug("RoleGift 开屏任务跳过：开屏动画已入过队", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int activityId = data.Id;
		SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.RoleGiftActivity, ESplashScreenType.Config, () =>
		{
			HadPushedSplash = true;
			UiManager.Instance.OpenView(EUiViewName.RoleGiftSplashView, activityId);
		});
		RoleGiftUtil.Debug("RoleGift 开屏任务入队", ("activityId", (object)activityId));
		SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask, isInstantly);
	}

	public RoleGiftData? TryGetSingleActivityData()
	{
		List<ActivityBaseData> activitiesByType = ActivityModel.Instance.GetActivitiesByType(104);
		if (activitiesByType == null || activitiesByType.Count <= 0)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("reason", "empty_list");
			buffer[1] = ("count", activitiesByType?.Count ?? 0);
			RoleGiftUtil.Debug("GetSingleActivityData", buffer);
			return null;
		}
		if (activitiesByType.Count > 1)
		{
			RoleGiftUtil.Error("RoleGift multiple activity data found", ("count", (object)activitiesByType.Count));
			return null;
		}
		if (!(activitiesByType[0] is RoleGiftData roleGiftData))
		{
			return null;
		}
		if (!roleGiftData.CheckIfInOpenTime())
		{
			return null;
		}
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("reason", "ok");
		buffer2[1] = ("activityId", roleGiftData.Id);
		RoleGiftUtil.Debug("GetSingleActivityData", buffer2);
		return roleGiftData;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_PresentMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new RoleGiftView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new RoleGiftData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CRequestRoleGiftReward_003Ed__17))]
	public UniTask RequestRoleGiftReward(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRoleGiftReward_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRoleGiftReward_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static RoleGiftController GetOrCreateInstance()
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
		_Instance = new RoleGiftController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleGiftController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
