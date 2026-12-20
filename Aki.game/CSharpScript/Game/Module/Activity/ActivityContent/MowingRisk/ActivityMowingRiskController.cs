using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

[Controller(0)]
public class ActivityMowingRiskController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestRiskHarvestInstRewardRequest_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Invalid comparison between Unknown and I4
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RiskHarvestInstRewardRequest val = RiskHarvestInstRewardRequest.Create();
					val.Id = id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19155, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRiskHarvestInstRewardRequest_003Ed__17>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RiskHarvestInstRewardResponse val3 = (RiskHarvestInstRewardResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						Log.Instance.Error((ELogModule)237, (ELogAuthor)65, $"请求失败，关卡奖励：RiskHarvestInstRewardRequest---{val3.ErrorCode}", default(ReadOnlySpan<(string, object)>));
						if ((int)val3.ErrorCode == 200373)
						{
							GenericPromptController.Instance.ShowPromptByCode("MowingRiskActivityNotOpenForReward");
						}
						else
						{
							ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22817);
						}
					}
					else
					{
						EventSystem.Instance.Emit(EEventName.MowingRiskOnRefreshRewardRedDot);
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, MowingRiskModel.Instance.ActivityData.Id);
						EventSystem.Instance.Emit(EEventName.MowingRiskOnGetReward);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRequestRiskHarvestScoreRewardRequest_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Invalid comparison between Unknown and I4
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RiskHarvestScoreRewardRequest val = RiskHarvestScoreRewardRequest.Create();
					val.Id = id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)16600, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRiskHarvestScoreRewardRequest_003Ed__18>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RiskHarvestScoreRewardResponse val3 = (RiskHarvestScoreRewardResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						Log.Instance.Error((ELogModule)237, (ELogAuthor)65, $"请求失败，积分奖励：RiskHarvestScoreRewardRequest---{val3.ErrorCode}", default(ReadOnlySpan<(string, object)>));
						if ((int)val3.ErrorCode == 200373)
						{
							GenericPromptController.Instance.ShowPromptByCode("MowingRiskActivityNotOpenForReward");
						}
						else
						{
							ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 27425);
						}
					}
					else
					{
						EventSystem.Instance.Emit(EEventName.MowingRiskOnRefreshRewardRedDot);
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, MowingRiskModel.Instance.ActivityData.Id);
						EventSystem.Instance.Emit(EEventName.MowingRiskOnGetReward);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRequestRiskHarvestSettleRequest_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RiskHarvestSettleRequest val = RiskHarvestSettleRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)15124, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRiskHarvestSettleRequest_003Ed__20>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RiskHarvestSettleResponse val3 = (RiskHarvestSettleResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode != 0)
				{
					Log.Instance.Error((ELogModule)237, (ELogAuthor)65, $"请求失败，退出请求结算：RequestRiskHarvestSettleRequest---{val3.ErrorCode}", default(ReadOnlySpan<(string, object)>));
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRequestRiskHarvestStarRewardRequest_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		public int index;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Invalid comparison between Unknown and I4
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RiskHarvestStarRewardRequest val = RiskHarvestStarRewardRequest.Create();
					val.Id = id;
					val.Index = index;
					val2 = Net.Instance.CallAsync((ERequestMessageId)16566, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRiskHarvestStarRewardRequest_003Ed__19>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RiskHarvestStarRewardResponse val3 = (RiskHarvestStarRewardResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						Log.Instance.Error((ELogModule)237, (ELogAuthor)44, $"请求失败，阶段奖励：RequestRiskHarvestStarRewardRequest---{val3.ErrorCode}", default(ReadOnlySpan<(string, object)>));
						if ((int)val3.ErrorCode == 200373)
						{
							GenericPromptController.Instance.ShowPromptByCode("MowingRiskActivityNotOpenForReward");
						}
						else
						{
							ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 29470);
						}
					}
					else
					{
						EventSystem.Instance.Emit(EEventName.MowingRiskOnRefreshRewardRedDot);
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, MowingRiskModel.Instance.ActivityData.Id);
						EventSystem.Instance.Emit(EEventName.MowingRiskOnGetReward);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CTryOpenSettleViewAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityMowingRiskController _003C_003E4__this;

		public RiskHarvestEndNotify message;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMowingRiskController activityMowingRiskController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = activityMowingRiskController.WaitForBeInInstance();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryOpenSettleViewAsync_003Ed__29>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				RiskHarvestInst value = ConfigRiskHarvestInstById.GetConfig(message.Id, true).Value;
				if (value.Accumulate)
				{
					activityMowingRiskController.OpenAccumulatedScoreSettleView(message);
				}
				else
				{
					activityMowingRiskController.OpenNotAccumulatedScoreSettleView(message);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CWaitForBeInInstance_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityMowingRiskController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMowingRiskController activityMowingRiskController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (activityMowingRiskController.BeInInstancePromise == null)
					{
						activityMowingRiskController.BeInInstancePromise = new CustomPromise();
					}
					UniTask promise = activityMowingRiskController.BeInInstancePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForBeInInstance_003Ed__32>(ref val, ref this);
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
				activityMowingRiskController.BeInInstancePromise = new CustomPromise();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private CustomPromise BeInInstancePromise = new CustomPromise();

	private static ActivityMowingRiskController? _Instance;

	public static ActivityMowingRiskController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityMowingRisk";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityMowingRiskSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		MowingRiskModel.Instance.InitContext();
		return MowingRiskModel.Instance.ActivityData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23849, (Action<IMessage, CallbackStatus>)HandleRiskHarvestEndNotify);
		Net.Instance.Register((ENotifyMessageId)20537, (Action<IMessage, CallbackStatus>)HandleRiskHarvestInstUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23777, (Action<IMessage, CallbackStatus>)HandleRiskHarvestArtifactNotify);
		Net.Instance.Register((ENotifyMessageId)29013, (Action<IMessage, CallbackStatus>)HandleRiskHarvestBuffUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)29992, (Action<IMessage, CallbackStatus>)HandleRiskHarvestBuffUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)17923, (Action<IMessage, CallbackStatus>)HandleRiskHarvestActivityUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23849);
		Net.Instance.UnRegister((ENotifyMessageId)20537);
		Net.Instance.UnRegister((ENotifyMessageId)23777);
		Net.Instance.UnRegister((ENotifyMessageId)29013);
		Net.Instance.UnRegister((ENotifyMessageId)29992);
		Net.Instance.UnRegister((ENotifyMessageId)17923);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.EnterInstanceDungeon, (Action)HandleEnterInstanceDungeon);
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeon, (Action)HandleLeaveInstanceDungeon);
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeonConfirm, (Action)HandleLeaveInstanceDungeonConfirm);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)HandleWorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.MowingRiskOnBuffTipsAfterDestroy, (Action)HandleMowingRiskOnBuffTipsAfterDestroy);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.EnterInstanceDungeon, (Action)HandleEnterInstanceDungeon);
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeon, (Action)HandleLeaveInstanceDungeon);
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeonConfirm, (Action)HandleLeaveInstanceDungeonConfirm);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)HandleWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.MowingRiskOnBuffTipsAfterDestroy, (Action)HandleMowingRiskOnBuffTipsAfterDestroy);
	}

	public override bool GetActivityLevelUnlockState(int instanceId)
	{
		return MowingRiskModel.Instance.IsInstanceUnlockedByInstanceId(instanceId);
	}

	private void HandleRiskHarvestEndNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		RiskHarvestEndNotify val = (RiskHarvestEndNotify)msg;
		DumpNotifyMessage(val);
		if (GameModeController.Instance.IsInInstance())
		{
			MowingRiskModel.Instance.SyncProtocolRiskHarvestEndNotify(val);
			UniTaskExtensions.Forget(TryOpenSettleViewAsync(val));
		}
	}

	private void HandleRiskHarvestInstUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RiskHarvestInstUpdateNotify val = (RiskHarvestInstUpdateNotify)msg;
		DumpNotifyMessage(val);
		MowingRiskModel.Instance.SyncProtocolRiskHarvestInstUpdateNotify(val);
	}

	private void HandleRiskHarvestArtifactNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RiskHarvestArtifactNotify val = (RiskHarvestArtifactNotify)msg;
		DumpNotifyMessage(val);
		MowingRiskModel.Instance.SyncProtocolRiskHarvestArtifactNotify(val);
	}

	private void HandleRiskHarvestBuffUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RiskHarvestBuffUpdateNotify val = (RiskHarvestBuffUpdateNotify)msg;
		DumpNotifyMessage(val);
		MowingRiskModel instance = MowingRiskModel.Instance;
		instance.SyncProtocolRiskHarvestBuffUpdateNotify(val);
		TryOpenNewBuffTips();
		EventSystem.Instance.Emit(EEventName.MowingRiskInBattleRootUpdate, instance.BuildInBattleRootData());
	}

	private void HandleRiskHarvestBuffUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RiskHarvestBuffUnlockNotify val = (RiskHarvestBuffUnlockNotify)msg;
		DumpNotifyMessage(val);
		MowingRiskModel.Instance.SyncProtocolRiskHarvestBuffUnlockNotify(val);
	}

	private void HandleRiskHarvestActivityUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RiskHarvestActivityUpdateNotify val = (RiskHarvestActivityUpdateNotify)msg;
		DumpNotifyMessage(val);
		MowingRiskModel instance = MowingRiskModel.Instance;
		instance.SyncProtocolRiskHarvestActivityUpdateNotify(val);
		EventSystem.Instance.Emit(EEventName.OnNeedRefreshByProtocol);
		EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, instance.ActivityData.Id);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, instance.ActivityData.Id);
		EventSystem.Instance.Emit(EEventName.MowingRiskOnRefreshRewardRedDot);
	}

	[AsyncStateMachine(typeof(_003CRequestRiskHarvestInstRewardRequest_003Ed__17))]
	public UniTask RequestRiskHarvestInstRewardRequest(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRiskHarvestInstRewardRequest_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRiskHarvestInstRewardRequest_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRiskHarvestScoreRewardRequest_003Ed__18))]
	public UniTask RequestRiskHarvestScoreRewardRequest(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRiskHarvestScoreRewardRequest_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRiskHarvestScoreRewardRequest_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRiskHarvestStarRewardRequest_003Ed__19))]
	public UniTask RequestRiskHarvestStarRewardRequest(int id, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRiskHarvestStarRewardRequest_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.id = id;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRiskHarvestStarRewardRequest_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRiskHarvestSettleRequest_003Ed__20))]
	public UniTask RequestRiskHarvestSettleRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRiskHarvestSettleRequest_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRiskHarvestSettleRequest_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandleLeaveInstanceDungeonConfirm()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (CheckInInstanceDungeon())
		{
			UniTaskExtensions.Forget(RequestRiskHarvestSettleRequest());
		}
	}

	private void HandleEnterInstanceDungeon()
	{
	}

	private void HandleLeaveInstanceDungeon()
	{
		if (CheckInInstanceDungeon())
		{
			DeadReviveModel.Instance.HandleOnClickGiveUpExternal = null;
			InstanceDungeonEntranceController.Instance.IsSettleExternalProcess = false;
			MowingRiskModel.Instance.ResetCacheInBattle();
		}
	}

	private void HandleWorldDoneAndCloseLoading()
	{
		if (CheckInInstanceDungeon())
		{
			DeadReviveModel.Instance.HandleOnClickGiveUpExternal = () =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(RequestRiskHarvestSettleRequest());
			};
			InstanceDungeonEntranceController.Instance.IsSettleExternalProcess = true;
			CustomPromise beInInstancePromise = BeInInstancePromise;
			if (beInInstancePromise != null)
			{
				beInInstancePromise.SetResult();
			}
		}
	}

	private void HandleMowingRiskOnBuffTipsAfterDestroy()
	{
		TryOpenNewBuffTips();
	}

	private void DumpNotifyMessage(object msg)
	{
	}

	private void TryOpenNewBuffTips()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.MowingBuffNewBuffTipsView) || !CheckInInstanceDungeon())
		{
			return;
		}
		MowingRiskModel instance = MowingRiskModel.Instance;
		int? nextNewBuffId = instance.NextNewBuffId;
		if (nextNewBuffId.HasValue && nextNewBuffId != 0)
		{
			IMowingRiskNewBasicBuffTipsData param = instance.BuildNewBuffTipsDataById(nextNewBuffId.Value);
			UiManager.Instance.OpenView(EUiViewName.MowingBuffNewBuffTipsView, param);
			if (instance.IsSuperBuffById(nextNewBuffId.Value))
			{
				TryShowBuffBigTip(nextNewBuffId.Value);
				EventSystem.Instance.Emit(EEventName.MowingRiskOnNeedPlayLevelUpSequence);
			}
		}
	}

	private void TryShowBuffBigTip(int buffId)
	{
		IMowingRiskInBattleBuffData extraParam = MowingRiskModel.Instance.BuildInBattleBuffDataById(buffId);
		GenericPromptController.Instance.ShowPromptByItsType(EPromptSubViewType.MowingRiskBuff, null, null, null, null, null, null, extraParam);
	}

	[AsyncStateMachine(typeof(_003CTryOpenSettleViewAsync_003Ed__29))]
	private UniTask TryOpenSettleViewAsync(RiskHarvestEndNotify message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryOpenSettleViewAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.message = message;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryOpenSettleViewAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OpenAccumulatedScoreSettleView(RiskHarvestEndNotify message)
	{
		Action<int> onClickedCallback = (int index) =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		};
		RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "riskofrain_UIBacktoworld",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = onClickedCallback
		};
		Action<int> onClickedCallback2 = (int _) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon());
		};
		RewardExploreConfirmButtonData item2 = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "ConfirmBox_133_ButtonText_1",
			IsTimeDownCloseView = false,
			IsClickedCloseView = false,
			OnClickedCallback = onClickedCallback2,
			DescriptionTextId = null
		};
		int maxScoreById = MowingRiskModel.Instance.GetMaxScoreById(message.Id);
		AccumulatedScoreData accumulatedScoreData = new AccumulatedScoreData
		{
			DetailScoreDataList = new List<IAccumulatedScoreLineData>
			{
				new AccumulatedScoreLineData
				{
					DescTextId = "RiskHarvest_Timepoint",
					ScoreText = message.TimeScore.ToString()
				},
				new AccumulatedScoreLineData
				{
					DescTextId = "RiskHarvest_Monsterpoint",
					ScoreText = message.MonsterScore.ToString()
				}
			},
			TotalScoreDataList = new List<IAccumulatedScoreLineData>
			{
				new AccumulatedScoreLineData
				{
					DescTextId = "RiskHarvest_Score",
					ScoreText = message.TotalScore.ToString()
				}
			},
			CurScore = message.InstScore,
			MaxScore = maxScoreById
		};
		string titleTextId = ((message.TimeScore > 0) ? null : "riskofrain_UIFinish");
		ItemRewardController.Instance.OpenExploreRewardView(message.Pass ? 3013 : 3012, message.Pass, null, null, null, new List<IRewardExploreConfirmButton> { item, item2 }, null, null, null, null, null, null, null, null, null, accumulatedScoreData, titleTextId);
	}

	private void OpenNotAccumulatedScoreSettleView(RiskHarvestEndNotify message)
	{
		Action<int> onClickedCallback = (int _) =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		};
		RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "riskofrain_UIBacktoworld",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = onClickedCallback
		};
		Action<int> onClickedCallback2 = (int _) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon());
		};
		RewardExploreConfirmButtonData rewardExploreConfirmButtonData = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "ConfirmBox_133_ButtonText_1",
			DescriptionTextId = "RiskHarvest_HistoryToppoint"
		};
		int num = 1;
		List<object> list = new List<object>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<object> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = MowingRiskModel.Instance.GetRecordScoreById(message.Id).ToString();
		rewardExploreConfirmButtonData.DescriptionArgs = list;
		rewardExploreConfirmButtonData.IsTimeDownCloseView = false;
		rewardExploreConfirmButtonData.IsClickedCloseView = false;
		rewardExploreConfirmButtonData.OnClickedCallback = onClickedCallback2;
		RewardExploreConfirmButtonData item2 = rewardExploreConfirmButtonData;
		int maxScoreById = MowingRiskModel.Instance.GetMaxScoreById(message.Id);
		int totalScore = message.TotalScore;
		string titleTextId = ((message.TimeScore > 0) ? null : "riskofrain_UIFinish");
		ItemRewardController.Instance.OpenExploreRewardView(message.Pass ? 3013 : 3012, message.Pass, null, null, null, new List<IRewardExploreConfirmButton> { item, item2 }, null, null, null, null, null, null, null, new ReachTargetData
		{
			TargetReached = new List<IRewardExploreTargetReached>
			{
				new RewardExploreTargetReachedData
				{
					Target = new List<string> { message.TimeScore.ToString() },
					DescriptionTextId = "RiskHarvest_Timepoint",
					IsReached = true
				},
				new RewardExploreTargetReachedData
				{
					Target = new List<string> { message.MonsterScore.ToString() },
					DescriptionTextId = "RiskHarvest_Monsterpoint",
					IsReached = true
				}
			},
			IfNewRecord = false,
			FullScore = totalScore,
			RecordTextId = ((totalScore < maxScoreById) ? "RiskHarvest_Score" : "RiskHarvest_Scorelimit")
		}, null, null, titleTextId);
	}

	[AsyncStateMachine(typeof(_003CWaitForBeInInstance_003Ed__32))]
	private UniTask WaitForBeInInstance()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForBeInInstance_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForBeInInstance_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckInInstanceDungeon()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
			if (!instanceDungeon.HasValue)
			{
				return false;
			}
			InstanceDungeon value = instanceDungeon.Value;
			return value.InstSubType == 22;
		}
		return false;
	}

	public bool IsMowingRiskInstanceDungeon(int instanceId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (instanceId <= 0)
		{
			return false;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.InstSubType == 22;
	}

	public string? GetInstanceSubtitleTextIdByInstanceId(int id)
	{
		return MowingRiskModel.Instance.BuildInstanceSubtitleTextIdByInstanceId(id);
	}

	public string[]? GetInstanceSubtitleArgsByInstanceId(int id)
	{
		return MowingRiskModel.Instance.BuildInstanceSubtitleTextArgsByInstanceId(id);
	}

	public bool CheckInstanceFinishedByInstanceId(int id)
	{
		return MowingRiskModel.Instance.CheckInstanceFinishedByInstanceId(id);
	}

	public bool CheckInstanceUnlockByInstanceId(int id)
	{
		return MowingRiskModel.Instance.IsInstanceUnlockedByInstanceId(id);
	}

	public string GetInstanceLockTextIdByInstanceId(int id)
	{
		return MowingRiskModel.Instance.GetInstanceLockTextIdByInstanceId(id);
	}

	public string[]? GetInstanceLockTextArgsByInstanceId(int id)
	{
		return MowingRiskModel.Instance.GetLockTextArgsByInstanceId(id);
	}

	public IInstanceDungeonEntranceViewSelectData GetEntranceViewDefaultSelectData(Dictionary<int, List<int>> instanceByTitleMap)
	{
		int seriesId = 0;
		int instanceId = 0;
		foreach (KeyValuePair<int, List<int>> item in instanceByTitleMap)
		{
			seriesId = item.Key;
			foreach (int item2 in item.Value)
			{
				instanceId = item2;
				if (!CheckInstanceFinishedByInstanceId(item2))
				{
					return new InstanceDungeonEntranceViewSelectData
					{
						InstanceId = instanceId,
						SeriesId = seriesId
					};
				}
			}
		}
		return new InstanceDungeonEntranceViewSelectData
		{
			InstanceId = instanceId,
			SeriesId = seriesId
		};
	}

	public static ActivityMowingRiskController GetOrCreateInstance()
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
		_Instance = new ActivityMowingRiskController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMowingRiskController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public ActivityMowingRiskController()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
