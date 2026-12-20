using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;

[Controller(0)]
public class RhythmShipController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00ae;
				}
				if (RhythmShipModel.Instance.ActivityData == null)
				{
					result = false;
				}
				else
				{
					if (viewName == EUiViewName.RhythmShipChoseLevelView)
					{
						RhythmShipChoseLevelViewData param = new RhythmShipChoseLevelViewData
						{
							OpenShowType = ERhythmShipPlanetType.Normal
						};
						val = UiManager.Instance.OpenViewAsync(EUiViewName.RhythmShipChoseLevelView, param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_00ae;
					}
					result = false;
				}
				goto end_IL_0007;
				IL_00ae:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRhythmMainLineInfoRequest_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RhythmMainLineInfoRequest val = RhythmMainLineInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)19782, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRhythmMainLineInfoRequest_003Ed__20>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RhythmMainLineInfoResponse val3 = (RhythmMainLineInfoResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode <= 0)
				{
					RhythmActivityPb rhythmMainLinePb = val3.RhythmMainLinePb;
					if (rhythmMainLinePb != null)
					{
						IEnumerator<RhythmShipPlanetPb> enumerator = rhythmMainLinePb.RhythmShipPlanetPb.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								RhythmShipPlanetPb current = enumerator.Current;
								RhythmShipModel.Instance.InitMainLinePlanetInfo(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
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
	private struct _003CRhythmRankListRequest_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Expected Obj, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Invalid comparison between Unknown and I4
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipController rhythmShipController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				}
				if (!(TimeUtil.Instance.GetServerTime() <= rhythmShipController.NextCanRhythmRankListRequestTime))
				{
					rhythmShipController.NextCanRhythmRankListRequestTime = TimeUtil.Instance.GetServerTime() + 1800.0;
					RhythmRankListRequest val2 = RhythmRankListRequest.Create();
					val2.ActivityId = RhythmShipModel.Instance.ActivityId;
					val = Net.Instance.CallAsync((ERequestMessageId)23633, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRhythmRankListRequest_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				}
				goto end_IL_000e;
				IL_00c1:
				RhythmRankListResponse val3 = (RhythmRankListResponse)val.GetResult();
				if (val3 != null && (int)val3.ErrorCode <= 0)
				{
					RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
					if (activityData != null)
					{
						activityData.FriendLevelRatingInfoList = new List<RhythmPlayerRankingInfo>((IEnumerable<RhythmPlayerRankingInfo>)val3.FriendData);
						RhythmPlayerRankingInfo selfData = val3.SelfData;
						activityData.SelfLevelRatingInfoList = new List<RhythmPlayerRankingSubLevelInfo>((IEnumerable<RhythmPlayerRankingSubLevelInfo>)((selfData != null) ? selfData.SubLevelInfo : null));
					}
				}
				end_IL_000e:;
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
	private struct _003CRhythmRankListSelfDataRequest_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RhythmRankListSelfDataRequest val = RhythmRankListSelfDataRequest.Create();
					val.ActivityId = RhythmShipModel.Instance.ActivityId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)26719, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRhythmRankListSelfDataRequest_003Ed__16>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RhythmRankListSelfDataResponse val3 = (RhythmRankListSelfDataResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode <= 0)
				{
					RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
					if (activityData != null)
					{
						RhythmPlayerRankingInfo selfData = val3.SelfData;
						activityData.SelfLevelRatingInfoList = new List<RhythmPlayerRankingSubLevelInfo>((IEnumerable<RhythmPlayerRankingSubLevelInfo>)((selfData != null) ? selfData.SubLevelInfo : null));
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
	private struct _003CStartRequestAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int instanceId;

		public int levelId;

		public int subLevelId;

		public RhythmShipController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipController rhythmShipController = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceId, new List<int>()).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartRequestAsync_003Ed__19>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (val.GetResult())
					{
						RhythmShipModel.Instance.RhythmShipLevelId = levelId;
						RhythmShipModel.Instance.RhythmShipSubLevelId = subLevelId;
						rhythmShipController.StopLoopAudioEvent();
					}
					else
					{
						LoadingModel.Instance.ClearSpecifiedLoadingConfig();
					}
				}
				finally
				{
					if (num < 0)
					{
						rhythmShipController.IsStartRequesting = false;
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

	private bool IsStartRequesting;

	public double NextCanRhythmRankListRequestTime;

	public string LastLoopAudio = "";

	private static RhythmShipController? _Instance;

	public static RhythmShipController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_RhythmShipActivityMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new RhythmShipSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		RhythmShipModel.Instance.ActivityId = data.Id;
		return new RhythmShipData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	private void OnWorldDone()
	{
		RhythmShipModel.Instance.InitLocalCalibrationValue();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)22272, (Action<IMessage, CallbackStatus>)RhythmRoleUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)16691, (Action<IMessage, CallbackStatus>)RhythmTaskUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)19233, (Action<IMessage, CallbackStatus>)RhythmSubLevelUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)22529, (Action<IMessage, CallbackStatus>)RhythmShipStartNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22272);
		Net.Instance.UnRegister((ENotifyMessageId)16691);
		Net.Instance.UnRegister((ENotifyMessageId)19233);
		Net.Instance.UnRegister((ENotifyMessageId)22529);
	}

	public void RhythmSetRedDotRequest(List<int>? planetId = null, List<int>? subLevelId = null, List<int>? roleId = null)
	{
		int activityId = 0;
		if (subLevelId != null)
		{
			activityId = RhythmShipModel.Instance.GetSubLevelActivityId(subLevelId[0]);
		}
		else if (planetId != null)
		{
			activityId = RhythmShipModel.Instance.GetPlanetActivityId(planetId[0]);
		}
		else if (roleId != null)
		{
			activityId = RhythmShipModel.Instance.ActivityData?.Id ?? 0;
		}
		RhythmSetRedDotRequest val = RhythmSetRedDotRequest.Create();
		val.ActivityId = activityId;
		val.RedDot = RhythmRedDotPb.Create();
		val.RedDot.ReadPlanet.AddRange((IEnumerable<int>)(planetId ?? new List<int>()));
		val.RedDot.ReadSubLevel.AddRange((IEnumerable<int>)(subLevelId ?? new List<int>()));
		val.RedDot.ReadRole.AddRange((IEnumerable<int>)(roleId ?? new List<int>()));
		Net.Instance.Call((ERequestMessageId)27367, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I4
			RhythmSetRedDotResponse val2 = (RhythmSetRedDotResponse)msg;
			if ((int)val2 != 0 && (int)val2.ErrorCode <= 0)
			{
				RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
				if (activityData != null)
				{
					if (planetId != null)
					{
						RhythmRedDotPb? redDotInfo = activityData.RedDotInfo;
						if (redDotInfo != null)
						{
							redDotInfo.ReadPlanet.AddRange((IEnumerable<int>)planetId);
						}
					}
					if (subLevelId != null)
					{
						RhythmRedDotPb? redDotInfo2 = activityData.RedDotInfo;
						if (redDotInfo2 != null)
						{
							redDotInfo2.ReadSubLevel.AddRange((IEnumerable<int>)subLevelId);
						}
					}
					if (roleId != null)
					{
						RhythmRedDotPb? redDotInfo3 = activityData.RedDotInfo;
						if (redDotInfo3 != null)
						{
							redDotInfo3.ReadRole.AddRange((IEnumerable<int>)roleId);
						}
					}
					EventSystem.Instance.Emit(EEventName.OnRhythmShipRedDotRefresh, planetId, subLevelId, roleId);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, RhythmShipModel.Instance.ActivityId);
				}
			}
		}), 0);
	}

	public void RhythmChangePartnerRoleRequest(int roleId)
	{
		RhythmChangePartnerRoleRequest val = RhythmChangePartnerRoleRequest.Create();
		val.RhythmRoleId = roleId;
		Net.Instance.Call((ERequestMessageId)19793, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I4
			RhythmChangePartnerRoleResponse val2 = (RhythmChangePartnerRoleResponse)msg;
			if ((int)val2 != 0 && (int)val2.ErrorCode <= 0)
			{
				RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
				if (activityData != null)
				{
					activityData.CurrentRole = roleId;
				}
				EventSystem.Instance.Emit(EEventName.OnRhythmShipSelectRoleRefresh);
			}
		}), 0);
	}

	public void RhythmTaskOneKeyRewardRequest(int taskId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		RhythmTaskOneKeyRewardRequest val = RhythmTaskOneKeyRewardRequest.Create();
		Nullable rhythmShipTaskById = RhythmShipConfig.Instance.GetRhythmShipTaskById(taskId);
		RepeatedField<int> taskId2 = val.TaskId;
		RhythmShipModel instance = RhythmShipModel.Instance;
		RhythmTask value = rhythmShipTaskById.Value;
		int taskType = value.TaskType;
		value = rhythmShipTaskById.Value;
		taskId2.AddRange((IEnumerable<int>)instance.GetAllCanGetRewardTaskByType((RhythmTaskTypePb)taskType, value.TaskTab));
		value = rhythmShipTaskById.Value;
		val.TaskType = (RhythmTaskTypePb)value.TaskType;
		Net.Instance.Call((ERequestMessageId)24752, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRhythmRankListRequest_003Ed__15))]
	public UniTask RhythmRankListRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRhythmRankListRequest_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRhythmRankListRequest_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRhythmRankListSelfDataRequest_003Ed__16))]
	public UniTask RhythmRankListSelfDataRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRhythmRankListSelfDataRequest_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRhythmRankListSelfDataRequest_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RhythmSettleRequest(int subLevelId, RhythmSettleReasonPb reason, RhythmResultPayload payload, Dictionary<ERhythmShipSettlementType, int> settlementItemMap, bool isDisableRecordUpLoad, bool isQuit = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		int score = payload.Score;
		RhythmShipRank rank = payload.Rank;
		if (isDisableRecordUpLoad)
		{
			payload.Score = 0;
			payload.Rank = (RhythmShipRank)5;
			payload.Accuracy = 0;
		}
		RhythmSettleRequest val = RhythmSettleRequest.Create();
		val.SubLevelId = subLevelId;
		val.SettleReason = reason;
		val.Payload = payload;
		Net.Instance.Call((ERequestMessageId)22703, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I4
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			RhythmSettleResponse val2 = (RhythmSettleResponse)msg;
			if ((int)val2 != 0 && (int)val2.ErrCode <= 0 && !isQuit)
			{
				payload.Score = score;
				payload.Rank = rank;
				RhythmShipSettlementViewData param = new RhythmShipSettlementViewData
				{
					SubLevelId = subLevelId,
					Reason = reason,
					Payload = payload,
					SettlementItemMap = settlementItemMap
				};
				UiManager.Instance.OpenView(EUiViewName.RhythmShipSettlementView, param);
			}
		}), 0);
	}

	public void StartRequest(int subLevelId, int levelId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (!IsStartRequesting)
		{
			IsStartRequesting = true;
			RhythmCtx val = RhythmCtx.Create();
			val.SubLevelId = subLevelId;
			InstanceDungeonModel.Instance.InstanceEnterContentText.RhythmCtx = val;
			RhythmSubLevel value = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(subLevelId).Value;
			int instId = value.InstId;
			UniTaskExtensions.Forget(StartRequestAsync(instId, subLevelId, levelId));
		}
	}

	[AsyncStateMachine(typeof(_003CStartRequestAsync_003Ed__19))]
	private UniTask StartRequestAsync(int instanceId, int subLevelId, int levelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CStartRequestAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.instanceId = instanceId;
		obj.subLevelId = subLevelId;
		obj.levelId = levelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartRequestAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRhythmMainLineInfoRequest_003Ed__20))]
	public UniTask RhythmMainLineInfoRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRhythmMainLineInfoRequest_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRhythmMainLineInfoRequest_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RhythmRoleUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RhythmRoleUpdateNotify val = (RhythmRoleUpdateNotify)msg;
		RhythmShipModel.Instance.ActivityData?.RoleUnlockList.AddRange((IEnumerable<int>)val.UnlockedRole);
	}

	private void RhythmTaskUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		RhythmTaskUpdateNotify val = (RhythmTaskUpdateNotify)msg;
		RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		foreach (RhythmTaskPb item in val.RhythmTask)
		{
			if ((int)item.TaskType == 0)
			{
				foreach (ConditionTask item2 in item.Task)
				{
					activityData.TaskInfoMap[item2.Id] = item2;
				}
			}
			if ((int)item.TaskType == 1)
			{
				foreach (ConditionTask item3 in item.Task)
				{
					activityData.LimitTaskInfoMap[item3.Id] = item3;
				}
			}
			EventSystem.Instance.Emit(EEventName.OnRhythmShipTaskRefresh);
			foreach (int taskTab in activityData.TaskTabList)
			{
				EventSystem.Instance.Emit(EEventName.OnRhythmShipTaskTabRefresh, taskTab);
			}
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, RhythmShipModel.Instance.ActivityId);
		}
	}

	private void RhythmSubLevelUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (RhythmSubLevelPb item in ((RhythmSubLevelUpdateNotify)msg).UpdateSubLevelPb)
		{
			if (RhythmShipModel.Instance.GetSubLevelActivityId(item.SubLevelId) != 0)
			{
				RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
				if (activityData != null)
				{
					activityData.SubLevelInfoMap[item.SubLevelId] = item;
				}
			}
			else
			{
				RhythmShipModel.Instance.MainLineSubLevelInfoMap[item.SubLevelId] = item;
			}
		}
	}

	private void RhythmShipStartNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RhythmShipStartNotify val = (RhythmShipStartNotify)msg;
		RhythmShipModel.Instance.RhythmShipLevelRole = val.RhythmRoleId;
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__25))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayLoopAudioEvent(string @event)
	{
		if (StringUtils.IsEmpty(LastLoopAudio))
		{
			LastLoopAudio = @event;
			AudioSystem.Instance.PostEvent(@event);
		}
		else if (@event != LastLoopAudio)
		{
			AudioSystem.Instance.ExecuteAction(LastLoopAudio, (EAudioActionType)0, (Nullable)null);
			LastLoopAudio = @event;
			AudioSystem.Instance.PostEvent(@event);
		}
		else
		{
			LastLoopAudio = @event;
			AudioSystem.Instance.ExecuteAction(LastLoopAudio, (EAudioActionType)2, (Nullable)null);
		}
	}

	public void StopLoopAudioEvent()
	{
		if (!StringUtils.IsEmpty(LastLoopAudio))
		{
			AudioSystem.Instance.ExecuteAction(LastLoopAudio, (EAudioActionType)0, (Nullable)null);
			LastLoopAudio = "";
		}
	}

	public static RhythmShipController GetOrCreateInstance()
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
		_Instance = new RhythmShipController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RhythmShipController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
