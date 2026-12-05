using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Kurotato.View.Activity;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Kurotato;

[Controller(0)]
public class KurotatoActivityController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public KurotatoActivityController _003C_003E4__this;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoActivityController kurotatoActivityController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				}
				if (kurotatoActivityController.ActivityData == null)
				{
					result = false;
				}
				else
				{
					if (viewName == EUiViewName.KurotatoMainView)
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.KurotatoMainView, kurotatoActivityController.ActivityData).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_00a6;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00a6:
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

	private KurotatoActivityData? ActivityData;

	private static KurotatoActivityController? _Instance;

	public static KurotatoActivityController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiView_ActivitySurvivorMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewKurotato();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return ActivityData = new KurotatoActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		EUiViewName[] array = new EUiViewName[2]
		{
			EUiViewName.KurotatoMainView,
			EUiViewName.KurotatoLimitedTimeRewardView
		};
		for (int i = 0; i < array.Length; i++)
		{
			if (UiManager.Instance.IsViewOpen(array[i]))
			{
				return true;
			}
		}
		return false;
	}

	public KurotatoActivityData? GetActivityData()
	{
		if (ActivityData == null)
		{
			Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "Kurotato活动数据不存在", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return ActivityData;
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__7))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)16470, (Action<IMessage, CallbackStatus>)OnKurotatoRoleUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)17855, (Action<IMessage, CallbackStatus>)OnKurotatoLevelDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)17432, (Action<IMessage, CallbackStatus>)OnKurotatoWeaponUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)20943, (Action<IMessage, CallbackStatus>)OnKurotatoItemUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)27726, (Action<IMessage, CallbackStatus>)OnKurotatoNormalRewardUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)29083, (Action<IMessage, CallbackStatus>)OnKurotatoLimitTimeRewardUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16470);
		Net.Instance.UnRegister((ENotifyMessageId)17855);
		Net.Instance.UnRegister((ENotifyMessageId)17432);
		Net.Instance.UnRegister((ENotifyMessageId)20943);
		Net.Instance.UnRegister((ENotifyMessageId)27726);
		Net.Instance.UnRegister((ENotifyMessageId)29083);
	}

	private void OnKurotatoRoleUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoRoleUnlockNotify val = (KurotatoRoleUnlockNotify)msg;
		GetActivityData()?.UpdateRoleData((IList<KurotatoRoleInfo>)val.KurotatoRoleInfos, needEmit: true);
	}

	private void OnKurotatoLevelDataUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoLevelDataUpdateNotify val = (KurotatoLevelDataUpdateNotify)msg;
		GetActivityData()?.UpdateLevelData((IList<KurotatoLevelInfo>)val.KurotatoLevelInfos, needEmit: true);
	}

	private void OnKurotatoWeaponUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoWeaponUnlockNotify val = (KurotatoWeaponUnlockNotify)msg;
		GetActivityData()?.UpdateKurotatoWeaponDataList((IList<int>)val.UnlockWeapons, needEmit: true);
	}

	private void OnKurotatoItemUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoItemUnlockNotify val = (KurotatoItemUnlockNotify)msg;
		GetActivityData()?.UpdateKurotatoItemDataList((IList<int>)val.UnlockItems, needEmit: true);
	}

	private void OnKurotatoNormalRewardUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoResTaskUpdateNotify val = (KurotatoResTaskUpdateNotify)msg;
		GetActivityData()?.UpdateNormalRewardData((IList<ConditionTask>)val.ResTasks);
	}

	private void OnKurotatoLimitTimeRewardUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		KurotatoLimitTaskUpdateNotify val = (KurotatoLimitTaskUpdateNotify)msg;
		GetActivityData()?.UpdateLimitTimeRewardData((IList<ConditionTask>)val.LimitTasks);
	}

	public void RequestNormalReward(List<int> taskIds)
	{
		KurotatoResTaskReceiveRequest val = KurotatoResTaskReceiveRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)16881, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			KurotatoResTaskReceiveResponse val2 = (KurotatoResTaskReceiveResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)21172);
				}
				else
				{
					GetActivityData()?.SetNormalRewardReceived(taskIds);
				}
			}
		}), 0);
	}

	public void RequestLimitTimeReward(List<int> taskIds, Action? finishCallback)
	{
		KurotatoLimitTaskReceiveRequest val = KurotatoLimitTaskReceiveRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)19700, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			KurotatoLimitTaskReceiveResponse val2 = (KurotatoLimitTaskReceiveResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)20933);
				}
				KurotatoActivityData activityData = GetActivityData();
				if (activityData != null)
				{
					activityData.SetLimitTimeRewardReceived(taskIds);
					finishCallback?.Invoke();
				}
			}
		}), 0);
	}

	public void RequestScoreRewardReceive(Action? finishCallback)
	{
		KurotatoScoreTaskReceiveRequest val = KurotatoScoreTaskReceiveRequest.Create();
		KurotatoActivityData activityData = GetActivityData();
		if (activityData == null)
		{
			return;
		}
		List<int> canClaimedScoreIdList = activityData.GetCanClaimedScoreRewardList();
		val.TaskIds.AddRange((IEnumerable<int>)canClaimedScoreIdList);
		Net.Instance.Call((ERequestMessageId)25395, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			KurotatoScoreTaskReceiveResponse val2 = (KurotatoScoreTaskReceiveResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)20122);
				}
				else
				{
					activityData.SetScoreRewardReceived(canClaimedScoreIdList);
					finishCallback?.Invoke();
				}
			}
		}), 0);
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.KurotatoActivityOpenView);
	}

	public static KurotatoActivityController GetOrCreateInstance()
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
		_Instance = new KurotatoActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KurotatoActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
