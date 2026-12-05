using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.Transport;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventStartMotorCruise : LevelEventBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleAutoPilot_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelEventStartMotorCruise _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelEventStartMotorCruise levelEventStartMotorCruise = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cb;
				}
				if (levelEventStartMotorCruise.InParams == null)
				{
					levelEventStartMotorCruise.FinishExecute(value: false);
				}
				else
				{
					UKuroRoadway roadWay = TransportNetworkController.Instance.GetTransportSystem().GetRoadWay(levelEventStartMotorCruise.InParams.EndPoint.Spline);
					if (roadWay == null)
					{
						Log.Instance.Error((ELogModule)119, (ELogAuthor)88, "巡航终点样条线id不存在", new ReadOnlySpan<(string, object)>(("SplineId", (object)levelEventStartMotorCruise.InParams.EndPoint.Spline)));
						levelEventStartMotorCruise.FinishExecute(value: false);
					}
					else
					{
						USplineComponent roadSpline = roadWay.RoadSpline;
						Nullable val2 = ((roadSpline != null) ? new Nullable(roadSpline.D_GetLocationAtSplinePoint(levelEventStartMotorCruise.InParams.EndPoint.PointId, (ESplineCoordinateSpace)1)) : ((Nullable)null));
						if (val2.HasValue)
						{
							AutoPilotTrackingData trackingData = new AutoPilotTrackingData
							{
								TargetPos = Vector.Create((IVector)(object)val2),
								MapId = MapModel.Instance.CurrentWorldMapConfigId
							};
							AutoPilotModel.Instance?.SetIsCanShowSkipBtn(levelEventStartMotorCruise.InParams.AllowSkip);
							AutoPilotModel.Instance?.SetTrackingData(trackingData);
							val = AutoPilotController.Instance.EnterAutoPilot().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHandleAutoPilot_003Ed__4>(ref val, ref this);
								return;
							}
							goto IL_01cb;
						}
						Log.Instance.Error((ELogModule)119, (ELogAuthor)88, "巡航终点样条线上的点id不存在", new ReadOnlySpan<(string, object)>(("PointId", (object)levelEventStartMotorCruise.InParams.EndPoint.PointId)));
						levelEventStartMotorCruise.FinishExecute(value: false);
					}
				}
				goto end_IL_000e;
				IL_01cb:
				if (!val.GetResult())
				{
					levelEventStartMotorCruise.FinishExecute(value: false);
				}
				else
				{
					EventSystem.Instance.Once<bool>(EEventName.OnAutoPilotStateChange, levelEventStartMotorCruise.OnAutoPilotStateChange);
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
	private struct _003CHandleTeleport_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FVectorDouble startPoint;

		public FRotator rotator;

		public LevelEventStartMotorCruise _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelEventStartMotorCruise levelEventStartMotorCruise = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					ITeleportContextParam param = new ITeleportContextParam
					{
						ClientReason = "LevelEventStartMotorCruise",
						TargetPosition = startPoint,
						TargetRotation = (IRotator?)(object)rotator,
						TeleportMode = ETeleportMode.Loading
					};
					val = TeleportController.Instance.TeleportPlayerInVehicle(param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHandleTeleport_003Ed__3>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					levelEventStartMotorCruise.FinishExecute(value: false);
				}
				else
				{
					Log.Instance.Info((ELogModule)119, (ELogAuthor)88, "StartMotorCruise:传送到起点", default(ReadOnlySpan<(string, object)>));
					levelEventStartMotorCruise.HandleAutoPilot();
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

	private StartMotorCruise? InParams;

	public LevelEventStartMotorCruise(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		InParams = (StartMotorCruise?)(object)((inParams is StartMotorCruise) ? inParams : null);
		UKuroRoadway roadWay = TransportNetworkController.Instance.GetTransportSystem().GetRoadWay(InParams.StartPoint.Spline);
		if (roadWay == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)88, "巡航起点样条线id不存在", new ReadOnlySpan<(string, object)>(("SplineId", (object)InParams.StartPoint.Spline)));
			FinishExecute(value: false);
			return;
		}
		USplineComponent roadSpline = roadWay.RoadSpline;
		Nullable val = ((roadSpline != null) ? new Nullable(roadSpline.D_GetLocationAtSplinePoint(InParams.StartPoint.PointId, (ESplineCoordinateSpace)1)) : ((Nullable)null));
		USplineComponent roadSpline2 = roadWay.RoadSpline;
		Nullable val2 = ((roadSpline2 != null) ? new Nullable(roadSpline2.GetRotationAtSplinePoint(InParams.StartPoint.PointId, (ESplineCoordinateSpace)1)) : ((Nullable)null));
		if (!val.HasValue || !val2.HasValue)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)88, "巡航起点样条线上的点id不存在", new ReadOnlySpan<(string, object)>(("PointId", (object)InParams.StartPoint.PointId)));
			FinishExecute(value: false);
		}
		else
		{
			HandleTeleport(val.Value, val2.Value);
		}
	}

	[AsyncStateMachine(typeof(_003CHandleTeleport_003Ed__3))]
	private UniTask HandleTeleport(FVectorDouble startPoint, FRotator rotator)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleTeleport_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.startPoint = startPoint;
		obj.rotator = rotator;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleTeleport_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHandleAutoPilot_003Ed__4))]
	private UniTask HandleAutoPilot()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleAutoPilot_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleAutoPilot_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnAutoPilotStateChange(bool isInAutoPilot)
	{
		if (!isInAutoPilot)
		{
			Log.Instance.Info((ELogModule)119, (ELogAuthor)88, "StartMotorCruise:巡航完成", default(ReadOnlySpan<(string, object)>));
			AutoPilotModel.Instance?.SetIsCanShowSkipBtn(value: false);
			AutoPilotModel.Instance?.ClearTrackingData();
			FinishExecute(value: true);
		}
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}
}
