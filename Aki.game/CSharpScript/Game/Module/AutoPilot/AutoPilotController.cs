using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

[TickController(0)]
public class AutoPilotController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterAutoPilot_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public AutoPilotController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotController autoPilotController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f9;
					}
					if (autoPilotController.CurrentSession == null)
					{
						goto IL_0087;
					}
					UniTask val2 = autoPilotController.CurrentSession.WaitExitAsync();
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterAutoPilot_003Ed__15>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				goto IL_0087;
				IL_01f9:
				result = val.GetResult();
				goto end_IL_000e;
				IL_0087:
				AutoPilotModel instance = AutoPilotModel.Instance;
				if (instance != null && instance.GetIsInAutoPilot())
				{
					Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航失败，已处于自动巡航中", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					autoPilotController.CheckAutoPilotEnabled();
					AutoPilotDefine.IEnableAutoPilot enableAutoPilot = AutoPilotModel.Instance?.GetEnableAutoPilot();
					if (enableAutoPilot != null && enableAutoPilot.Value == AutoPilotDefine.EEnableAutoPilot.Disable)
					{
						ScrollingTipsController.Instance.ShowTipsByTextId(AutoPilotDefine.failReasonTxt[enableAutoPilot.DisableReason.Value]);
						Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航失败，当前状态不可自动巡航", new ReadOnlySpan<(string, object)>(("reason", (object)enableAutoPilot.DisableReason)));
						result = false;
					}
					else
					{
						UAutopilotRoute autoPilotRoute = autoPilotController.GetAutoPilotRoute();
						if (autoPilotRoute == null)
						{
							Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航失败，获取合成样条线为空", default(ReadOnlySpan<(string, object)>));
							result = false;
						}
						else
						{
							MotorcycleSplineMoveComponent splineMoveComp = autoPilotController.GetSplineMoveComp();
							if (splineMoveComp != null)
							{
								autoPilotController.CurrentSession = new AutoPilotSession();
								val = autoPilotController.CurrentSession.StartAsync(autoPilotRoute, splineMoveComp).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterAutoPilot_003Ed__15>(ref val, ref this);
									return;
								}
								goto IL_01f9;
							}
							result = false;
						}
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
	private struct _003COpenAutoPilotView_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotController autoPilotController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0103;
				}
				AutoPilotSession? currentSession = autoPilotController.CurrentSession;
				UniTask val2;
				if (currentSession == null || currentSession.IsExited)
				{
					if (autoPilotController.CurrentSession != null)
					{
						val2 = autoPilotController.CurrentSession.WaitExitAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenAutoPilotView_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_0098;
					}
					goto IL_009f;
				}
				goto end_IL_000e;
				IL_009f:
				autoPilotController.CurrentSession = new AutoPilotSession();
				val2 = autoPilotController.CurrentSession.OpenViewAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenAutoPilotView_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_0103;
				IL_0098:
				val.GetResult();
				goto IL_009f;
				IL_0103:
				val.GetResult();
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
	private struct _003CSummonMotor_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				bool flag;
				Awaiter<bool> val;
				if (num != 0)
				{
					CharacterActorComponent? actorComp = AutoPilotModel.Instance.ActorComp;
					Entity obj = ((actorComp != null) ? ((EntityComponent)actorComp).Entity : null);
					CharacterSkillComponent characterSkillComponent = ((obj != null) ? obj.GetComponent<CharacterSkillComponent>() : null);
					flag = characterSkillComponent != null;
					if (!flag)
					{
						goto IL_009b;
					}
					val = characterSkillComponent.BeginSkillAsync(AutoPilotDefine.SUMMONMOTOR_SKILLID).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSummonMotor_003Ed__33>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				flag = val.GetResult();
				goto IL_009b;
				IL_009b:
				if (!flag)
				{
					Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "释放召唤摩托技能失败", default(ReadOnlySpan<(string, object)>));
					AutoPilotModel.Instance.IsSummonWaitingEnterVehicle = false;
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

	private AutoPilotSession? CurrentSession;

	public readonly AutoPilotAreaCheck AreaCheck = new AutoPilotAreaCheck();

	private readonly HashSet<Action<float?>> TickGroup = new HashSet<Action<float?>>();

	private TimerHandle? LeaveVehicleTimer;

	private bool IsOnMotor;

	private AutoPilotSkillHighLightLogic? HighLightLogic;

	private ExploreHighlightRequestHandle CharacterHighlightRequestHandle;

	private static AutoPilotController? _Instance;

	public AutoPilotView? AutoPilotViewInstance => CurrentSession?.View;

	public static AutoPilotController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		((ControllerBase)this).PauseTick();
		AreaCheck.Init();
		HighLightLogic = new AutoPilotSkillHighLightLogic();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		AreaCheck.Clear();
		CurrentSession?.Clear();
		CurrentSession = null;
		ClearLeaveVehicleTimer();
		HighLightLogic?.Dispose();
		HighLightLogic = null;
		CancelCharacterHighlightRequest();
		AutoPilotServerReq(isStart: false);
		return true;
	}

	private void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportEnd);
		EventSystem.Instance.Add<bool>(EEventName.OnCircleStateChange, OnCircleStateChange);
		EventSystem.Instance.Add(EEventName.InfrastructureRoadDataUpdate, (Action)OnInfrastructureRoadDataUpdate);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		EventSystem.Instance.Add(EEventName.OnChangeSelectedExploreId, (Action)OnChangeSelectedExploreId);
	}

	private void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Remove<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnTeleportEnd);
		EventSystem.Instance.Remove<bool>(EEventName.OnCircleStateChange, OnCircleStateChange);
		EventSystem.Instance.Remove(EEventName.InfrastructureRoadDataUpdate, (Action)OnInfrastructureRoadDataUpdate);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, (Action)OnChangeSelectedExploreId);
	}

	private void OnWorldDone()
	{
		((ControllerBase)this).ResumeTick();
		RefreshAutoPilotAreaId();
	}

	private void OnBeforeLoadMap()
	{
		((ControllerBase)this).PauseTick();
	}

	private void OnTeleportStart(bool _)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!(TeleportModel.Instance.TeleportContext?.ClientReason == "AutoPilot_StuckRecovery"))
		{
			UniTaskExtensions.Forget(ExitAutoPilot("OnTeleportStart"));
			((ControllerBase)this).PauseTick();
		}
	}

	private void OnTeleportEnd(TeleportContext? _)
	{
		((ControllerBase)this).ResumeTick();
		RefreshAutoPilotAreaId();
	}

	[AsyncStateMachine(typeof(_003CEnterAutoPilot_003Ed__15))]
	public UniTask<bool> EnterAutoPilot()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterAutoPilot_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterAutoPilot_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckAutoPilotEnabled()
	{
		AutoPilotFindPathResult autoPilotFindPathResult = AutoPilotModel.Instance?.GetFindPathResult();
		if (autoPilotFindPathResult != null)
		{
			autoPilotFindPathResult.CheckFindPathAutoPilotConditions(null);
		}
		else
		{
			AutoPilotModel.Instance?.CheckCircleAutoPilotConditions();
		}
	}

	public UAutopilotRoute? GetAutoPilotRoute()
	{
		AutoPilotModel instance = AutoPilotModel.Instance;
		AutoPilotFindPathResult autoPilotFindPathResult = instance?.GetFindPathResult();
		if (autoPilotFindPathResult != null)
		{
			return autoPilotFindPathResult.GenerateAutopilotRoute();
		}
		return (instance?.GetCirclePathResult())?.GenerateAutopilotRoute();
	}

	private MotorcycleSplineMoveComponent? GetSplineMoveComp()
	{
		Entity? vehicleEntity = AutoPilotModel.Instance.VehicleEntity;
		MotorcycleSplineMoveComponent obj = ((vehicleEntity != null) ? vehicleEntity.GetComponent<MotorcycleSplineMoveComponent>() : null);
		if (obj == null)
		{
			Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航失败,获取不到MotorcycleSplineMoveComponent", default(ReadOnlySpan<(string, object)>));
		}
		return obj;
	}

	public UniTask ExitAutoPilot(string reason, bool clearTracking = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSession == null)
		{
			return UniTask.CompletedTask;
		}
		if (!AutoPilotModel.Instance.GetIsInAutoPilot())
		{
			return CurrentSession.WaitExitAsync();
		}
		return CurrentSession.ExitAsync(reason, clearTracking);
	}

	[AsyncStateMachine(typeof(_003COpenAutoPilotView_003Ed__20))]
	public UniTask OpenAutoPilotView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAutoPilotView_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAutoPilotView_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SkipToTarget()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		AutoPilotFindPathResult autoPilotFindPathResult = AutoPilotModel.Instance?.GetFindPathResult();
		if (autoPilotFindPathResult == null)
		{
			Log.Instance.Error((ELogModule)308, (ELogAuthor)88, "找不到寻路数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKuroRoadway lastRoadWay = autoPilotFindPathResult.GetLastRoadWay();
		if (lastRoadWay == null)
		{
			Log.Instance.Error((ELogModule)308, (ELogAuthor)88, "找不到寻路数据的最后一条公路", default(ReadOnlySpan<(string, object)>));
			return;
		}
		USplineComponent roadSpline = lastRoadWay.RoadSpline;
		if (roadSpline == null)
		{
			Log.Instance.Error((ELogModule)308, (ELogAuthor)88, "最后一条公路的样条组件为空", new ReadOnlySpan<(string, object)>(("Id", (object)lastRoadWay.Id)));
			return;
		}
		double distanceAlongSplineAtWorldLocation = AutoPilotUtil.GetDistanceAlongSplineAtWorldLocation(roadSpline, autoPilotFindPathResult.EndPoint);
		FRotator rotationAtDistanceAlongSpline = roadSpline.GetRotationAtDistanceAlongSpline((float)distanceAlongSplineAtWorldLocation, (ESplineCoordinateSpace)1);
		UniTaskExtensions.Forget<bool>(TeleportController.Instance.TeleportPlayerInVehicle(new ITeleportContextParam
		{
			ClientReason = "AutoPilotController.SkipToTarget",
			TargetPosition = autoPilotFindPathResult.EndPoint.ToUeVector(false),
			TargetRotation = (IRotator?)(object)rotationAtDistanceAlongSpline,
			TeleportMode = ETeleportMode.Loading
		}));
	}

	protected override void OnTick(float delta)
	{
		if (TickGroup.Count <= 0)
		{
			return;
		}
		foreach (Action<float?> item in TickGroup)
		{
			item(delta);
		}
	}

	public void AddTick(Action<float?> tick)
	{
		TickGroup.Add(tick);
	}

	public void RemoveTick(Action<float?> tick)
	{
		TickGroup.Remove(tick);
	}

	private void OnCircleStateChange(bool isInCircle)
	{
		CurrentSession?.OnCircleStateChange(isInCircle);
	}

	public void RefreshHighLightExploreSkill()
	{
		HighLightExploreSkill(isHighLight: false);
		AutoPilotDefine.IEnableAutoPilot enableAutoPilot = AutoPilotModel.Instance?.GetEnableAutoPilot();
		if (enableAutoPilot != null && enableAutoPilot.Value == AutoPilotDefine.EEnableAutoPilot.Dest)
		{
			HighLightExploreSkill(isHighLight: true);
		}
	}

	private void HighLightExploreSkill(bool isHighLight)
	{
		AutoPilotModel instance = AutoPilotModel.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? actorComp = instance.ActorComp;
			obj = ((actorComp != null) ? ((EntityComponent)actorComp).Entity : null);
		}
		Entity val = (Entity)obj;
		if (IsOnMotor)
		{
			if (isHighLight)
			{
				HighLightLogic?.ShowHighlightExploreSkill();
				return;
			}
			CancelCharacterHighlightRequest();
			HighLightLogic?.HideHighlightExploreSkill();
			return;
		}
		ERouletteExploreId exploreToolId = ERouletteExploreId.摩托上车接自动巡航;
		CharacterExploreComponent characterExploreComponent = ((val != null) ? val.GetComponent<CharacterExploreComponent>() : null);
		if (isHighLight)
		{
			CharacterHighlightRequestHandle = characterExploreComponent?.RequestExploreSkillHighlight(ExploreHighlightRequestSourceContext.Gameplay(), (int)exploreToolId, AutoPilotModel.Instance?.GetSkillHighLightTime() ?? (-1), needRevertSkill: true, AutoPilotDefine.HIGHLIGHT_TAG_NAME) ?? ExploreHighlightRequestHandle.Invalid;
		}
		else
		{
			CancelCharacterHighlightRequest();
		}
	}

	private void CancelCharacterHighlightRequest()
	{
		if (CharacterHighlightRequestHandle.IsValid)
		{
			AutoPilotModel instance = AutoPilotModel.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				CharacterActorComponent? actorComp = instance.ActorComp;
				obj = ((actorComp != null) ? ((EntityComponent)actorComp).Entity : null);
			}
			(((obj != null) ? ((Entity)obj).GetComponent<CharacterExploreComponent>() : null) ?? CharacterExploreModel.Instance?.GetActiveExploreComponent())?.CancelExploreHighlightRequest(CharacterHighlightRequestHandle);
			CharacterHighlightRequestHandle = ExploreHighlightRequestHandle.Invalid;
		}
	}

	private void RefreshAutoPilotAreaId()
	{
		CharacterActorComponent characterActorComponent = AutoPilotModel.Instance?.ActorComp;
		if (characterActorComponent != null)
		{
			int currentWorldMapConfigId = MapModel.Instance.CurrentWorldMapConfigId;
			AutoPilotModel.Instance.AutoPilotAreaId = GetAutoPilotAreaId(characterActorComponent.ActorLocationProxy, currentWorldMapConfigId);
		}
	}

	public int GetAutoPilotAreaId(Vector inputP, int mapId)
	{
		return AreaCheck.BinTest(inputP, mapId);
	}

	public void SummonMotorAndEnterAutoPilot()
	{
		AutoPilotModel.Instance.IsSummonWaitingEnterVehicle = true;
	}

	private void OnChangeSelectedExploreId()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (AutoPilotModel.Instance.IsSummonWaitingEnterVehicle)
		{
			UniTaskExtensions.Forget(SummonMotor());
		}
	}

	[AsyncStateMachine(typeof(_003CSummonMotor_003Ed__33))]
	private UniTask SummonMotor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSummonMotor_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSummonMotor_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (!info.IsDriver || (int)info.VehicleType != 5 || !info.IsRolePassenger(control: true))
		{
			return;
		}
		if (LeaveVehicleTimer != null)
		{
			ClearLeaveVehicleTimer();
			return;
		}
		IsOnMotor = true;
		AutoPilotModel.Instance.VehicleEntity = info.VehicleEntity;
		if (AutoPilotModel.Instance.IsSummonWaitingEnterVehicle)
		{
			UniTaskExtensions.Forget<bool>(EnterAutoPilot());
			AutoPilotModel.Instance.IsSummonWaitingEnterVehicle = false;
		}
		RefreshHighLightExploreSkill();
	}

	private void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		if (info.IsDriver && (int)info.VehicleType == 5 && info.IsRolePassenger(control: true))
		{
			ClearLeaveVehicleTimer();
			LeaveVehicleTimer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				LeaveVehicleTimer = null;
				IsOnMotor = false;
				UniTaskExtensions.Forget(ExitAutoPilot("OnLeaveVehicle"));
				RefreshHighLightExploreSkill();
			}), (Stat)null, (string)null);
		}
	}

	private void OnInfrastructureRoadDataUpdate()
	{
		AutoPilotModel.Instance?.UpdateCirclePathData();
	}

	private void ClearLeaveVehicleTimer()
	{
		if (TimerSystem.Instance.Has(LeaveVehicleTimer))
		{
			TimerSystem.Instance.Remove(LeaveVehicleTimer);
			LeaveVehicleTimer = null;
		}
	}

	public void AutoPilotServerReq(bool isStart)
	{
		MotorCycleCruiseStatePush val = MotorCycleCruiseStatePush.Create();
		val.IsStart = isStart;
		Net.Instance.Send((EPushMessageId)28963, (IMessage)(object)val);
	}

	public static AutoPilotController GetOrCreateInstance()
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
		_Instance = new AutoPilotController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AutoPilotController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
