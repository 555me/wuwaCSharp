using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Vehicle.Motorcycle;
using CSharpScript.Game.Ui;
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
	private struct _003CEnterAutoPilot_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public AutoPilotController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotController autoPilotController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				}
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
						if (autoPilotRoute != null)
						{
							val = autoPilotController.StartAutoPilotMovement(autoPilotRoute, isServerReq: true).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterAutoPilot_003Ed__27>(ref val, ref this);
								return;
							}
							goto IL_015f;
						}
						Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航失败，获取合成样条线为空", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
				}
				goto end_IL_000e;
				IL_015f:
				result = val.GetResult();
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
	private struct _003CExitAutoPilot_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string reason;

		public AutoPilotController _003C_003E4__this;

		public bool clearTracking;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_01d0;
				}
				if (AutoPilotModel.Instance.GetIsInAutoPilot())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("reason", reason);
					buffer[1] = ("ExitLocation", AutoPilotModel.Instance?.ActorComp?.ActorLocationProxy);
					instance.Info((ELogModule)308, (ELogAuthor)88, "退出自动巡航", (ReadOnlySpan<(string, object)>)buffer);
					ScrollingTipsController.Instance.ShowTipsByTextId(AutoPilotDefine.EAutoPilotTextId.TextQuitTips);
					autoPilotController.EndAutoPilotMovement(isServerReq: true);
					AutoPilotModel.Instance?.ClearCirclePathResult();
					AutoPilotModel.Instance?.ResetAutoPilotTime();
					AutoPilotModel.Instance?.SetAutoPilotState(AutoPilotDefine.EAutoPilotState.None);
					autoPilotController.RemoveTick(autoPilotController.OnTickDistanceToAutopilotRoute);
					autoPilotController.RemoveTick(autoPilotController.OnTickAutoPilotTime);
					autoPilotController.RemoveTick(autoPilotController.OnTickAutoPilotStuck);
					autoPilotController.StuckAccumulatedTime = 0f;
					if (clearTracking)
					{
						AutoPilotModel.Instance?.SetTrackingMarkItem(null);
					}
					Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "关闭自动巡航界面,开始退出电影模式", default(ReadOnlySpan<(string, object)>));
					if (autoPilotController.AutoPilotView != null)
					{
						UniTask val2 = autoPilotController.AutoPilotView.ExitMovieMode(0f);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitAutoPilot_003Ed__32>(ref val, ref this);
							return;
						}
						goto IL_01d0;
					}
					goto IL_01d7;
				}
				goto end_IL_000e;
				IL_01d0:
				val.GetResult();
				goto IL_01d7;
				IL_01d7:
				Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "关闭自动巡航界面,退出电影模式完成", default(ReadOnlySpan<(string, object)>));
				autoPilotController.ClearView();
				autoPilotController.RefreshHighLightExploreSkill();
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
	private struct _003COpenAutoPilotView_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotController _003C_003E4__this;

		private UiViewBase _003CbattleView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_0136;
				}
				if (autoPilotController.AutoPilotView == null)
				{
					BattleUiModel.Instance?.ChildViewData?.HideBattleView(EBattleUiVisibleReason.AutoPilot, new List<EBattleUiChild>
					{
						EBattleUiChild.MiniMap,
						EBattleUiChild.MotorcycleControlTop,
						EBattleUiChild.MotorcycleControlHud,
						EBattleUiChild.GuideTipsView
					});
					_003CbattleView_003E5__2 = UiManager.Instance.GetViewByName(EUiViewName.BattleView);
					if (_003CbattleView_003E5__2 != null)
					{
						bool flag = Info.Instance.IsInTouch();
						autoPilotController.AutoPilotView = (flag ? ((AutoPilotView)new AutoPilotMobileView()) : ((AutoPilotView)new AutoPilotPcView()));
						UniTask val2 = autoPilotController.AutoPilotView.CreateThenShowByResourceIdAsync(AutoPilotDefine.EAutoPilotResourceId.AutoPilotView.ToEnumString(), _003CbattleView_003E5__2.GetRootItem());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenAutoPilotView_003Ed__33>(ref val, ref this);
							return;
						}
						goto IL_0136;
					}
					Log.Instance.Error((ELogModule)308, (ELogAuthor)88, "BattleView is null", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0136:
				val.GetResult();
				_003CbattleView_003E5__2.AddChild(autoPilotController.AutoPilotView);
				Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "打开自动巡航界面完成", default(ReadOnlySpan<(string, object)>));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattleView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattleView_003E5__2 = null;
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
	private struct _003CRecoverFromStuck_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotController autoPilotController = _003C_003E4__this;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					AutoPilotModel instance = AutoPilotModel.Instance;
					USplineComponent spline = instance.SplineMoveComp.CurrentSplineMoveParams.Spline;
					CharacterActorComponent actorComp = instance.ActorComp;
					double num2 = 0.0;
					double distanceAlongSplineAtWorldLocation = AutoPilotUtil.GetDistanceAlongSplineAtWorldLocation(spline, actorComp.ActorLocationProxy);
					double num3 = instance.AutoPilotStuckStepDistance;
					double num4 = distanceAlongSplineAtWorldLocation + num3;
					AutoPilotDefine.EAutoPilotState autoPilotState = instance.GetAutoPilotState();
					Nullable val = null;
					Nullable val2 = null;
					bool flag = false;
					switch (autoPilotState)
					{
					default:
						goto end_IL_000e;
					case AutoPilotDefine.EAutoPilotState.Dest:
					{
						AutoPilotFindPathResult findPathResult = instance.GetFindPathResult();
						num2 = AutoPilotUtil.GetDistanceAlongSplineAtWorldLocation(spline, findPathResult.EndPoint);
						int num5 = 0;
						while (num5 < 10)
						{
							if (!(num4 > num2))
							{
								val = spline.D_GetLocationAtDistanceAlongSpline((float)num4, (ESplineCoordinateSpace)1);
								val2 = spline.D_GetLocationAtDistanceAlongSpline((float)Math.Min(num4 + 4000.0, num2), (ESplineCoordinateSpace)1);
								Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "卡死恢复,检测位置", new ReadOnlySpan<(string, object)>(("尝试次数", (object)(num5 + 1))));
								if (!autoPilotController.CheckIsPositionBlock(val.Value, val2.Value))
								{
									flag = true;
									break;
								}
								num4 += num3;
								num5++;
								continue;
							}
							Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "卡死恢复,超过切出点,退出巡航", default(ReadOnlySpan<(string, object)>));
							UniTaskExtensions.Forget(autoPilotController.ExitAutoPilot("StuckRecovery_OverExitPoint"));
							goto end_IL_000e;
						}
						goto IL_029c;
					}
					case AutoPilotDefine.EAutoPilotState.Loop:
						{
							num2 = spline.GetSplineLength();
							AutoPilotCirclePathResult circlePathResult = instance.GetCirclePathResult();
							for (int i = 0; i < 10; i++)
							{
								if (circlePathResult.GetIsInCircle())
								{
									num4 %= num2;
									val = spline.D_GetLocationAtDistanceAlongSpline((float)num4, (ESplineCoordinateSpace)1);
									val2 = spline.D_GetLocationAtDistanceAlongSpline((float)((num4 + 4000.0) % num2), (ESplineCoordinateSpace)1);
								}
								else
								{
									if (num4 > num2)
									{
										val = circlePathResult.EnterCirclePoint.ToUeVector(false);
										flag = true;
										break;
									}
									num4 = num2;
									val = spline.D_GetLocationAtDistanceAlongSpline((float)num4, (ESplineCoordinateSpace)1);
									val2 = spline.D_GetLocationAtDistanceAlongSpline((float)Math.Min(num4 + 4000.0, num2), (ESplineCoordinateSpace)1);
								}
								Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "卡死恢复,检测位置", new ReadOnlySpan<(string, object)>(("尝试次数", (object)(i + 1))));
								if (!autoPilotController.CheckIsPositionBlock(val.Value, val2.Value))
								{
									flag = true;
									break;
								}
								num4 += num3;
							}
							goto IL_029c;
						}
						IL_029c:
						if (flag)
						{
							Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "卡死恢复,传送到前方位置", default(ReadOnlySpan<(string, object)>));
							FRotator rotationAtDistanceAlongSpline = spline.GetRotationAtDistanceAlongSpline((float)num4, (ESplineCoordinateSpace)1);
							autoPilotController.EndAutoPilotMovement(isServerReq: false);
							UniTask val3 = AutoPilotUtil.TeleportToTarget("AutoPilot_StuckRecovery", val.Value, rotationAtDistanceAlongSpline);
							val4 = val3.GetAwaiter();
							if (!val4.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val4;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRecoverFromStuck_003Ed__58>(ref val4, ref this);
								return;
							}
							break;
						}
						UniTaskExtensions.Forget(autoPilotController.ExitAutoPilot("StuckRecovery_NoForwardPosition"));
						goto end_IL_000e;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
				UAutopilotRoute autoPilotRoute = autoPilotController.GetAutoPilotRoute();
				if (autoPilotRoute == null)
				{
					Log.Instance.Error((ELogModule)308, (ELogAuthor)88, "卡死恢复，获取样条数据为空", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					UniTaskExtensions.Forget<bool>(autoPilotController.StartAutoPilotMovement(autoPilotRoute, isServerReq: false));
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
	private struct _003CStartAutoPilotMovement_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public AutoPilotController _003C_003E4__this;

		public UAutopilotRoute autopilotRoute;

		public bool isServerReq;

		private MotorcycleSplineMoveComponent _003CsplineMoveComp_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotController autoPilotController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0194;
				}
				Entity? vehicleEntity = AutoPilotModel.Instance.VehicleEntity;
				_003CsplineMoveComp_003E5__2 = ((vehicleEntity != null) ? vehicleEntity.GetComponent<MotorcycleSplineMoveComponent>() : null);
				if (_003CsplineMoveComp_003E5__2 != null)
				{
					AutoPilotModel.Instance.SplineMoveComp = _003CsplineMoveComp_003E5__2;
					AutoPilotFindPathResult autoPilotFindPathResult = AutoPilotModel.Instance?.GetFindPathResult();
					if (autoPilotFindPathResult != null)
					{
						AutoPilotModel.Instance?.SetAutoPilotState(AutoPilotDefine.EAutoPilotState.Dest);
						Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航", new ReadOnlySpan<(string, object)>(("目标点位置", (object)autoPilotFindPathResult.TargetPoint)));
					}
					else
					{
						AutoPilotModel.Instance?.SetAutoPilotState(AutoPilotDefine.EAutoPilotState.Loop);
						Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航", new ReadOnlySpan<(string, object)>(("环线Id", (object)AutoPilotModel.Instance?.GetCirclePathResult()?.CircleId)));
					}
					UniTask val2 = autoPilotController.OpenAutoPilotView();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartAutoPilotMovement_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0194;
				}
				Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航失败,获取不到MotorcycleSplineMoveComponent", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_0194:
				val.GetResult();
				_003CsplineMoveComp_003E5__2.StartSplineMoveWithAutoPilotRoute(autopilotRoute);
				Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航成功", new ReadOnlySpan<(string, object)>(("EnterLocation", (object)AutoPilotModel.Instance?.ActorComp?.ActorLocationProxy)));
				if (isServerReq)
				{
					autoPilotController.AutoPilotServerReq(isStart: true);
				}
				autoPilotController.AddTick(autoPilotController.OnTickDistanceToAutopilotRoute);
				autoPilotController.AddTick(autoPilotController.OnTickAutoPilotTime);
				autoPilotController.StuckAccumulatedTime = 0f;
				BaseActorComponent component = AutoPilotModel.Instance.VehicleEntity.GetComponent<BaseActorComponent>();
				autoPilotController.StuckLastLocation.DeepCopy(component.ActorLocationProxy);
				autoPilotController.AddTick(autoPilotController.OnTickAutoPilotStuck);
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsplineMoveComp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsplineMoveComp_003E5__2 = null;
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
	private struct _003CSummonMotor_003Ed__48 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSummonMotor_003Ed__48>(ref val, ref this);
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

	private const int BLOCK_DETECT_RADIUS = 15;

	private const int BLOCK_DETECT_HEIGHT = 100;

	private const int BLOCK_DETECT_DIS = 4000;

	private const int BLOCK_DETECT_MAXTIMES = 10;

	private const string PROFILE_KEY = "AutoPilotController CheckIsPositionBlock";

	private AutoPilotView? AutoPilotView;

	public readonly AutoPilotAreaCheck AreaCheck = new AutoPilotAreaCheck();

	private readonly Vector OffsetVector = Vector.Create();

	private readonly Vector OffsetVectorH = Vector.Create();

	private readonly Vector OffsetVectorV = Vector.Create();

	private readonly HashSet<Action<float?>> TickGroup = new HashSet<Action<float?>>();

	private TimerHandle? LeaveVehicleTimer;

	private bool IsOnMotor;

	private AutoPilotSkillHighLightLogic? HighLightLogic;

	private ExploreHighlightRequestHandle CharacterHighlightRequestHandle;

	private float StuckAccumulatedTime;

	private readonly Vector StuckLastLocation = Vector.Create();

	private bool IsRecoveringFromStuck;

	private UTraceSphereElement? TraceElement;

	private static AutoPilotController? _Instance;

	public AutoPilotView? AutoPilotViewInstance => AutoPilotView;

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
		ClearView();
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

	[AsyncStateMachine(typeof(_003CEnterAutoPilot_003Ed__27))]
	public UniTask<bool> EnterAutoPilot()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterAutoPilot_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterAutoPilot_003Ed__27>(ref obj);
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

	private UAutopilotRoute? GetAutoPilotRoute()
	{
		AutoPilotModel instance = AutoPilotModel.Instance;
		AutoPilotFindPathResult autoPilotFindPathResult = instance?.GetFindPathResult();
		if (autoPilotFindPathResult != null)
		{
			return autoPilotFindPathResult.GenerateAutopilotRoute();
		}
		return (instance?.GetCirclePathResult())?.GenerateAutopilotRoute();
	}

	[AsyncStateMachine(typeof(_003CStartAutoPilotMovement_003Ed__30))]
	private UniTask<bool> StartAutoPilotMovement(UAutopilotRoute autopilotRoute, bool isServerReq)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CStartAutoPilotMovement_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.autopilotRoute = autopilotRoute;
		obj.isServerReq = isServerReq;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartAutoPilotMovement_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void EndAutoPilotMovement(bool isServerReq)
	{
		AutoPilotModel.Instance.SplineMoveComp?.EndSplineMoveForAutoPilot();
		if (isServerReq)
		{
			AutoPilotServerReq(isStart: false);
		}
	}

	[AsyncStateMachine(typeof(_003CExitAutoPilot_003Ed__32))]
	public UniTask ExitAutoPilot(string reason, bool clearTracking = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExitAutoPilot_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reason = reason;
		obj.clearTracking = clearTracking;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitAutoPilot_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenAutoPilotView_003Ed__33))]
	public UniTask OpenAutoPilotView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAutoPilotView_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAutoPilotView_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearView()
	{
		AutoPilotView?.Destroy(() =>
		{
			Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "关闭自动巡航界面完成", default(ReadOnlySpan<(string, object)>));
			if (AutoPilotView == null)
			{
				BattleUiModel.Instance?.ChildViewData?.ShowBattleView(EBattleUiVisibleReason.AutoPilot);
			}
		});
		AutoPilotView = null;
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
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (isInCircle)
		{
			EndAutoPilotMovement(isServerReq: false);
			UAutopilotRoute val = (AutoPilotModel.Instance?.GetCirclePathResult())?.GenerateAutopilotRoute();
			if (val == null)
			{
				Log.Instance.Error((ELogModule)308, (ELogAuthor)88, "进入真正环线巡航，合成样条数据为空", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				UniTaskExtensions.Forget<bool>(StartAutoPilotMovement(val, isServerReq: false));
			}
		}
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

	private void OnTickAutoPilotTime(float? delta)
	{
		if (delta.HasValue)
		{
			AutoPilotModel.Instance?.AddAutoPilotTime(delta.Value);
		}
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

	[AsyncStateMachine(typeof(_003CSummonMotor_003Ed__48))]
	private UniTask SummonMotor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSummonMotor_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSummonMotor_003Ed__48>(ref obj);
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

	private void OnTickDistanceToAutopilotRoute(float? _)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (!AutoPilotModel.Instance.GetIsInAutoPilot())
		{
			return;
		}
		Entity? vehicleEntity = AutoPilotModel.Instance.VehicleEntity;
		MotorcycleRoadwayComponent obj = ((vehicleEntity != null) ? vehicleEntity.GetComponent<MotorcycleRoadwayComponent>() : null);
		if (obj != null && obj.GetIsOnNearestRoadway())
		{
			return;
		}
		CharacterActorComponent actorComp = AutoPilotModel.Instance.ActorComp;
		if (actorComp == null)
		{
			return;
		}
		MotorcycleSplineMoveComponent splineMoveComp = AutoPilotModel.Instance.SplineMoveComp;
		if (splineMoveComp != null && splineMoveComp.CurrentSplineMoveParams != null)
		{
			actorComp.ActorLocationProxy.Subtraction(splineMoveComp.SplineLocation, OffsetVector);
			splineMoveComp.SplineDirection.Multiply(OffsetVector.DotProduct(splineMoveComp.SplineDirection), OffsetVectorV);
			OffsetVector.Subtraction(OffsetVectorV, OffsetVectorH);
			double num = OffsetVectorH.SizeSquared();
			double num2 = Math.Abs(OffsetVector.Z);
			double autoPilotExitHorizontalDistThreshold = AutoPilotModel.Instance.AutoPilotExitHorizontalDistThreshold;
			double autoPilotExitVerticalDistThreshold = AutoPilotModel.Instance.AutoPilotExitVerticalDistThreshold;
			if (num > autoPilotExitHorizontalDistThreshold || num2 > autoPilotExitVerticalDistThreshold)
			{
				UniTaskExtensions.Forget(ExitAutoPilot("UnValidDistance"));
			}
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

	private void AutoPilotServerReq(bool isStart)
	{
		MotorCycleCruiseStatePush val = MotorCycleCruiseStatePush.Create();
		val.IsStart = isStart;
		Net.Instance.Send((EPushMessageId)28963, (IMessage)(object)val);
	}

	private void OnTickAutoPilotStuck(float? deltaF)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if (IsRecoveringFromStuck || !deltaF.HasValue)
		{
			return;
		}
		float value = deltaF.Value;
		if (value > 200f)
		{
			BaseActorComponent component = AutoPilotModel.Instance.VehicleEntity.GetComponent<BaseActorComponent>();
			StuckLastLocation.DeepCopy(component.ActorLocationProxy);
			return;
		}
		Vector actorLocationProxy = AutoPilotModel.Instance.VehicleEntity.GetComponent<BaseActorComponent>().ActorLocationProxy;
		double num = Vector.DistSquared(actorLocationProxy, StuckLastLocation);
		StuckLastLocation.DeepCopy(actorLocationProxy);
		float num2 = value * 0.001f;
		double autoPilotStuckSpeedThreshold = AutoPilotModel.Instance.AutoPilotStuckSpeedThreshold;
		if (num >= autoPilotStuckSpeedThreshold * (double)num2 * (double)num2)
		{
			StuckAccumulatedTime = Math.Max(0f, StuckAccumulatedTime - value);
			return;
		}
		StuckAccumulatedTime += value;
		double autoPilotStuckTimeThreshold = AutoPilotModel.Instance.AutoPilotStuckTimeThreshold;
		if (!((double)StuckAccumulatedTime < autoPilotStuckTimeThreshold))
		{
			StuckAccumulatedTime = 0f;
			Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "自动巡航卡住检测触发恢复", default(ReadOnlySpan<(string, object)>));
			IsRecoveringFromStuck = true;
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(RecoverFromStuck(), (Action)(() =>
			{
				IsRecoveringFromStuck = false;
			})));
		}
	}

	[AsyncStateMachine(typeof(_003CRecoverFromStuck_003Ed__58))]
	private UniTask RecoverFromStuck()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRecoverFromStuck_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRecoverFromStuck_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckIsPositionBlock(FVectorDouble start, FVectorDouble end)
	{
		VehicleActorComponent component = AutoPilotModel.Instance.VehicleEntity.GetComponent<VehicleActorComponent>();
		Vector gravityDirect = component.MoveComp?.GravityDirect ?? Vector.DownVectorProxy;
		MathUtils.Instance.CommonTempVector.FromUeVector(ref start);
		GravityUtils.Instance.AddZnInGravity(gravityDirect, MathUtils.Instance.CommonTempVector, 100.0);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)GetTraceElement(), (IVector)(object)MathUtils.Instance.CommonTempVector);
		MathUtils.Instance.CommonTempVector2.FromUeVector(ref end);
		GravityUtils.Instance.AddZnInGravity(gravityDirect, MathUtils.Instance.CommonTempVector2, 100.0);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)GetTraceElement(), (IVector)(object)MathUtils.Instance.CommonTempVector2);
		UCapsuleComponent capsuleComponent = ((ACharacter)component.VehicleOwner).CapsuleComponent;
		return TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)capsuleComponent, (UTraceBaseElement)(object)TraceElement, "AutoPilotController CheckIsPositionBlock", "AutoPilotController CheckIsPositionBlock");
	}

	private UTraceSphereElement GetTraceElement()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (TraceElement == null || !((UnrealObject)TraceElement).IsValid())
		{
			TraceElement = new UTraceSphereElement();
			((UTraceBaseElement)TraceElement).bIgnoreSelf = false;
			((UTraceBaseElement)TraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
			BaseActorComponent component = AutoPilotModel.Instance.VehicleEntity.GetComponent<BaseActorComponent>();
			((UTraceBaseElement)TraceElement).WorldContextObject = (UObject)(object)component.Owner;
			TraceElement.Radius = 15f;
			((UTraceBaseElement)TraceElement).ActorsToIgnore.Empty(true);
			MotorcyclePerformComponent component2 = AutoPilotModel.Instance.VehicleEntity.GetComponent<MotorcyclePerformComponent>();
			object obj;
			if (component2 == null)
			{
				obj = null;
			}
			else
			{
				Entity? driver = component2.Driver;
				obj = ((driver == null) ? null : driver.GetComponent<BaseActorComponent>()?.Owner);
			}
			AActor val = (AActor)obj;
			if (val != null)
			{
				((UTraceBaseElement)TraceElement).ActorsToIgnore.Add(val);
			}
		}
		return TraceElement;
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
