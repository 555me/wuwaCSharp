using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;

[Controller(0)]
public class MotorDecalLinkController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReceiveRewardByIpRequest_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public int ipId;

		private MotorDecalLinkData _003Cdata_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Expected Obj, but got Unknown
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				_003Cdata_003E5__2 = ActivityModel.Instance.GetActivityById(activityId) as MotorDecalLinkData;
				MotorDecalLinkUtil.Debug("ReceiveRewardByIpRequest", ("ipId", (object)ipId));
				if (_003Cdata_003E5__2 != null && _003Cdata_003E5__2.CheckIfInOpenTime())
				{
					MotorDecalTaskRequest val2 = MotorDecalTaskRequest.Create();
					val2.MotorIp = ipId;
					val = Net.Instance.CallAsync((ERequestMessageId)17341, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CReceiveRewardByIpRequest_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00e2;
				}
				goto end_IL_0007;
				IL_00e2:
				MotorDecalTaskResponse val3 = (MotorDecalTaskResponse)val.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)22439);
					}
					else
					{
						List<int> list = new List<int>(val3.Ids.Count);
						for (int i = 0; i < val3.Ids.Count; i++)
						{
							list.Add(val3.Ids[i]);
						}
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("requestIpId", ipId);
						buffer[1] = ("successTaskIds", list);
						MotorDecalLinkUtil.Debug("领奖请求", buffer);
						_003Cdata_003E5__2.OnRewardReceiveByTaskIds(list);
						EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, _003Cdata_003E5__2.Id);
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, _003Cdata_003E5__2.Id);
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestRandomMotorIpAndRefreshView_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		private MotorDecalLinkData _003Cdata_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Expected Obj, but got Unknown
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				_003Cdata_003E5__2 = ActivityModel.Instance.GetActivityById(activityId) as MotorDecalLinkData;
				if (_003Cdata_003E5__2 != null && _003Cdata_003E5__2.CheckIfInOpenTime() && _003Cdata_003E5__2.IsUnLock())
				{
					MotorDecalMotorIpRequest val2 = MotorDecalMotorIpRequest.Create();
					val2.ActivityId = activityId;
					val = Net.Instance.CallAsync((ERequestMessageId)27551, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRandomMotorIpAndRefreshView_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00c7;
				}
				goto end_IL_0007;
				IL_00c7:
				MotorDecalMotorIpResponse val3 = (MotorDecalMotorIpResponse)val.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)27523);
					}
					else
					{
						MotorDecalLinkUtil.Debug("随机IP结果", ("response.MotorIp", (object)val3.MotorIp));
						int num2 = -1;
						for (int i = 0; i < _003Cdata_003E5__2.MainViewModel.IpList.Count; i++)
						{
							if (_003Cdata_003E5__2.MainViewModel.IpList[i].IpId == val3.MotorIp)
							{
								num2 = i;
								break;
							}
						}
						_003Cdata_003E5__2.MainViewModel.SelectIpIndex((num2 >= 0) ? num2 : 0);
					}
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

	private static MotorDecalLinkController? _Instance;

	public static MotorDecalLinkController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)20711, (Action<IMessage, CallbackStatus>)OnMotorDecalUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)20711);
	}

	private void OnMotorDecalUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorDecalUpdateNotify val = (MotorDecalUpdateNotify)msg;
		ConditionTask task = val.Task;
		if (task == null)
		{
			return;
		}
		int id = task.Id;
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)101);
		if (currentActivitiesByType == null)
		{
			return;
		}
		foreach (ActivityBaseData item in currentActivitiesByType)
		{
			if (item is MotorDecalLinkData motorDecalLinkData && motorDecalLinkData.ContainsTaskId(id))
			{
				motorDecalLinkData.OnTaskUpdateNotify(val);
				EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, motorDecalLinkData.Id);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, motorDecalLinkData.Id);
				break;
			}
		}
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiView_MotoLinkageActivityMain33";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new MotorDecalLinkView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new MotorDecalLinkData(data.Id);
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CRequestRandomMotorIpAndRefreshView_003Ed__8))]
	public UniTask RequestRandomMotorIpAndRefreshView(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRandomMotorIpAndRefreshView_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRandomMotorIpAndRefreshView_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CReceiveRewardByIpRequest_003Ed__9))]
	public UniTask ReceiveRewardByIpRequest(int activityId, int ipId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CReceiveRewardByIpRequest_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj.ipId = ipId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReceiveRewardByIpRequest_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnFirstRead(int activityId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is MotorDecalLinkData motorDecalLinkData)
		{
			motorDecalLinkData.SetHasFirstRead();
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
		}
	}

	public static MotorDecalLinkController GetOrCreateInstance()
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
		_Instance = new MotorDecalLinkController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorDecalLinkController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
