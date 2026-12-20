using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Vehicle.Motorcycle;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotSession
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseViewAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotSession _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotSession autoPilotSession = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (autoPilotSession.OpenViewTask.HasValue)
					{
						val2 = autoPilotSession.OpenViewTask.Value;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewAsync_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_0089;
					}
					goto IL_0090;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011e;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_011e:
					val.GetResult();
					goto IL_0125;
					IL_0125:
					Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "关闭自动巡航界面,退出电影模式完成", default(ReadOnlySpan<(string, object)>));
					val2 = autoPilotSession.DestroyViewAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewAsync_003Ed__35>(ref val, ref this);
						return;
					}
					break;
					IL_0089:
					val.GetResult();
					goto IL_0090;
					IL_0090:
					Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "关闭自动巡航界面,开始退出电影模式", default(ReadOnlySpan<(string, object)>));
					if (autoPilotSession.View != null)
					{
						val2 = autoPilotSession.View.ExitMovieMode(0f);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewAsync_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_011e;
					}
					goto IL_0125;
				}
				val.GetResult();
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
	private struct _003CDestroyViewAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotSession _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotSession autoPilotSession = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				}
				AutoPilotView view = autoPilotSession.View;
				if (view != null)
				{
					autoPilotSession.View = null;
					val = view.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDestroyViewAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_007f;
				}
				goto end_IL_000e;
				IL_007f:
				val.GetResult();
				Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "关闭自动巡航界面完成", default(ReadOnlySpan<(string, object)>));
				BattleUiModel.Instance?.ChildViewData?.ShowBattleView(EBattleUiVisibleReason.AutoPilot);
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
	private struct _003CExitInnerAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotSession _003C_003E4__this;

		public string reason;

		public bool clearTracking;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotSession autoPilotSession = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						autoPilotSession.StopAutoPilot(reason, clearTracking);
						UniTask val = autoPilotSession.CloseViewAsync();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitInnerAsync_003Ed__33>(ref val2, ref this);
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
					AutoPilotController.Instance.RefreshHighLightExploreSkill();
				}
				finally
				{
					if (num < 0)
					{
						autoPilotSession.ExitCompletion.TrySetResult();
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
	private struct _003COpenViewAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotSession _003C_003E4__this;

		private UiViewBase _003CbattleView_003E5__2;

		private AutoPilotView _003Cview_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotSession autoPilotSession = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0150;
				}
				_003CbattleView_003E5__2 = UiManager.Instance.GetViewByName(EUiViewName.BattleView);
				if (_003CbattleView_003E5__2 != null)
				{
					BattleUiModel.Instance?.ChildViewData?.HideBattleView(EBattleUiVisibleReason.AutoPilot, new List<EBattleUiChild>
					{
						EBattleUiChild.MiniMap,
						EBattleUiChild.MotorcycleControlTop,
						EBattleUiChild.MotorcycleControlHud,
						EBattleUiChild.GuideTipsView
					});
					_003Cview_003E5__3 = (Info.Instance.IsInTouch() ? ((AutoPilotView)new AutoPilotMobileView()) : ((AutoPilotView)new AutoPilotPcView()));
					autoPilotSession.View = _003Cview_003E5__3;
					UniTask val2 = _003Cview_003E5__3.CreateThenShowByResourceIdAsync(AutoPilotDefine.EAutoPilotResourceId.AutoPilotView.ToEnumString(), _003CbattleView_003E5__2.GetRootItem());
					autoPilotSession.OpenViewTask = val2.Preserve();
					val2 = autoPilotSession.OpenViewTask.Value;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenViewAsync_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_0150;
				}
				Log.Instance.Error((ELogModule)308, (ELogAuthor)88, "BattleView is null", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0150:
				val.GetResult();
				if (!autoPilotSession.IsExited)
				{
					_003CbattleView_003E5__2.AddChild(_003Cview_003E5__3);
					Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "打开自动巡航界面完成", default(ReadOnlySpan<(string, object)>));
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattleView_003E5__2 = null;
				_003Cview_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattleView_003E5__2 = null;
			_003Cview_003E5__3 = null;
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
	private struct _003CRecoverFromStuck_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotSession _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_036e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotSession autoPilotSession = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_037d;
				}
				AutoPilotModel instance = AutoPilotModel.Instance;
				USplineComponent val2 = instance.SplineMoveComp?.CurrentSplineMoveParams?.Spline;
				if (val2 != null)
				{
					CharacterActorComponent actorComp = instance.ActorComp;
					double num2 = 0.0;
					double distanceAlongSplineAtWorldLocation = AutoPilotUtil.GetDistanceAlongSplineAtWorldLocation(val2, actorComp.ActorLocationProxy);
					double num3 = instance.AutoPilotStuckStepDistance;
					double num4 = distanceAlongSplineAtWorldLocation + num3;
					AutoPilotDefine.EAutoPilotState autoPilotState = instance.GetAutoPilotState();
					Nullable val3 = null;
					Nullable val4 = null;
					bool flag = false;
					switch (autoPilotState)
					{
					default:
						goto end_IL_000e;
					case AutoPilotDefine.EAutoPilotState.Dest:
					{
						AutoPilotFindPathResult findPathResult = instance.GetFindPathResult();
						num2 = AutoPilotUtil.GetDistanceAlongSplineAtWorldLocation(val2, findPathResult.EndPoint);
						int num5 = 0;
						while (num5 < 10)
						{
							if (!(num4 > num2))
							{
								val3 = val2.D_GetLocationAtDistanceAlongSpline((float)num4, (ESplineCoordinateSpace)1);
								val4 = val2.D_GetLocationAtDistanceAlongSpline((float)Math.Min(num4 + 4000.0, num2), (ESplineCoordinateSpace)1);
								Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "卡死恢复,检测位置", new ReadOnlySpan<(string, object)>(("尝试次数", (object)(num5 + 1))));
								if (!autoPilotSession.CheckIsPositionBlock(val3.Value, val4.Value))
								{
									flag = true;
									break;
								}
								num4 += num3;
								num5++;
								continue;
							}
							Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "卡死恢复,超过切出点,退出巡航", default(ReadOnlySpan<(string, object)>));
							UniTaskExtensions.Forget(autoPilotSession.ExitAsync("StuckRecovery_OverExitPoint"));
							goto end_IL_000e;
						}
						goto IL_02c3;
					}
					case AutoPilotDefine.EAutoPilotState.Loop:
						{
							num2 = val2.GetSplineLength();
							AutoPilotCirclePathResult circlePathResult = instance.GetCirclePathResult();
							for (int i = 0; i < 10; i++)
							{
								if (circlePathResult.GetIsInCircle())
								{
									num4 %= num2;
									val3 = val2.D_GetLocationAtDistanceAlongSpline((float)num4, (ESplineCoordinateSpace)1);
									val4 = val2.D_GetLocationAtDistanceAlongSpline((float)((num4 + 4000.0) % num2), (ESplineCoordinateSpace)1);
								}
								else
								{
									if (num4 > num2)
									{
										val3 = circlePathResult.EnterCirclePoint.ToUeVector(false);
										flag = true;
										break;
									}
									num4 = num2;
									val3 = val2.D_GetLocationAtDistanceAlongSpline((float)num4, (ESplineCoordinateSpace)1);
									val4 = val2.D_GetLocationAtDistanceAlongSpline((float)Math.Min(num4 + 4000.0, num2), (ESplineCoordinateSpace)1);
								}
								Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "卡死恢复,检测位置", new ReadOnlySpan<(string, object)>(("尝试次数", (object)(i + 1))));
								if (!autoPilotSession.CheckIsPositionBlock(val3.Value, val4.Value))
								{
									flag = true;
									break;
								}
								num4 += num3;
							}
							goto IL_02c3;
						}
						IL_02c3:
						if (flag)
						{
							Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "卡死恢复,传送到前方位置", default(ReadOnlySpan<(string, object)>));
							FRotator rotationAtDistanceAlongSpline = val2.GetRotationAtDistanceAlongSpline((float)num4, (ESplineCoordinateSpace)1);
							autoPilotSession.EndMovement(isServerReq: false);
							UniTask val5 = AutoPilotUtil.TeleportToTarget("AutoPilot_StuckRecovery", val3.Value, rotationAtDistanceAlongSpline);
							val = val5.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRecoverFromStuck_003Ed__40>(ref val, ref this);
								return;
							}
							break;
						}
						UniTaskExtensions.Forget(autoPilotSession.ExitAsync("StuckRecovery_NoForwardPosition"));
						goto end_IL_000e;
					}
					goto IL_037d;
				}
				UniTaskExtensions.Forget(autoPilotSession.ExitAsync("StuckRecovery_NoSpline"));
				goto end_IL_000e;
				IL_037d:
				val.GetResult();
				if (autoPilotSession.IsExited)
				{
					Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "卡死恢复传送期间已退出巡航", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					UAutopilotRoute autoPilotRoute = AutoPilotController.Instance.GetAutoPilotRoute();
					if (autoPilotRoute == null)
					{
						Log.Instance.Error((ELogModule)308, (ELogAuthor)88, "卡死恢复，获取样条数据为空", default(ReadOnlySpan<(string, object)>));
						UniTaskExtensions.Forget(autoPilotSession.ExitAsync("StuckRecovery_RouteNull"));
					}
					else
					{
						autoPilotSession.StartMovement(autoPilotRoute, isServerReq: false);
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
	private struct _003CStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public AutoPilotSession _003C_003E4__this;

		public MotorcycleSplineMoveComponent splineMoveComp;

		public UAutopilotRoute autopilotRoute;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotSession autoPilotSession = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					autoPilotSession.SplineMoveComp = splineMoveComp;
					autoPilotSession.SetEnterState();
					UniTask val = autoPilotSession.OpenViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartAsync_003Ed__23>(ref val2, ref this);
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
				if (autoPilotSession.IsExited)
				{
					Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航中途已退出", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					autoPilotSession.StartMovement(autopilotRoute, isServerReq: true);
					result = true;
				}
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

	private const int BLOCK_DETECT_RADIUS = 15;

	private const int BLOCK_DETECT_HEIGHT = 100;

	private const int BLOCK_DETECT_DIS = 4000;

	private const int BLOCK_DETECT_MAXTIMES = 10;

	private const string PROFILE_KEY = "AutoPilotController CheckIsPositionBlock";

	private MotorcycleSplineMoveComponent? SplineMoveComp;

	private Nullable OpenViewTask;

	private readonly UniTaskCompletionSource ExitCompletion = new UniTaskCompletionSource();

	private readonly Vector OffsetVector = Vector.Create();

	private readonly Vector OffsetVectorH = Vector.Create();

	private readonly Vector OffsetVectorV = Vector.Create();

	private float StuckAccumulatedTime;

	private readonly Vector StuckLastLocation = Vector.Create();

	private bool IsRecoveringFromStuck;

	private UTraceSphereElement? TraceElement;

	public AutoPilotView? View { get; private set; }

	public bool IsExited { get; private set; }

	[AsyncStateMachine(typeof(_003CStartAsync_003Ed__23))]
	public UniTask<bool> StartAsync(UAutopilotRoute autopilotRoute, MotorcycleSplineMoveComponent splineMoveComp)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.autopilotRoute = autopilotRoute;
		obj.splineMoveComp = splineMoveComp;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask WaitExitAsync()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (!IsExited)
		{
			return UniTask.CompletedTask;
		}
		return ExitCompletion.Task;
	}

	public UniTask ExitAsync(string reason, bool clearTracking = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!IsExited)
		{
			IsExited = true;
			UniTaskExtensions.Forget(ExitInnerAsync(reason, clearTracking));
		}
		return ExitCompletion.Task;
	}

	public void Clear()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		IsExited = true;
		RemoveTicks();
		if (AutoPilotModel.Instance != null)
		{
			AutoPilotModel.Instance.SplineMoveComp = null;
		}
		ExitCompletion.TrySetResult();
		UniTaskExtensions.Forget(DestroyViewAsync());
	}

	[AsyncStateMachine(typeof(_003COpenViewAsync_003Ed__27))]
	public UniTask OpenViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnCircleStateChange(bool isInCircle)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (isInCircle && !IsExited)
		{
			EndMovement(isServerReq: false);
			UAutopilotRoute val = AutoPilotModel.Instance?.GetCirclePathResult()?.GenerateAutopilotRoute();
			if (val == null)
			{
				Log.Instance.Error((ELogModule)308, (ELogAuthor)88, "进入真正环线巡航，合成样条数据为空", default(ReadOnlySpan<(string, object)>));
				UniTaskExtensions.Forget(ExitAsync("CircleRouteNull"));
			}
			else
			{
				StartMovement(val, isServerReq: false);
			}
		}
	}

	private void SetEnterState()
	{
		AutoPilotFindPathResult autoPilotFindPathResult = AutoPilotModel.Instance?.GetFindPathResult();
		if (autoPilotFindPathResult != null)
		{
			AutoPilotModel.Instance?.SetAutoPilotState(AutoPilotDefine.EAutoPilotState.Dest);
			Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航", new ReadOnlySpan<(string, object)>(("目标点位置", (object)autoPilotFindPathResult.TargetPoint)));
			return;
		}
		AutoPilotModel.Instance?.SetAutoPilotState(AutoPilotDefine.EAutoPilotState.Loop);
		Log instance = Log.Instance;
		(string, object) reference = ("环线Id", AutoPilotModel.Instance?.GetCirclePathResult()?.CircleId);
		instance.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航", new ReadOnlySpan<(string, object)>(in reference));
	}

	private void StartMovement(UAutopilotRoute autopilotRoute, bool isServerReq)
	{
		AutoPilotModel instance = AutoPilotModel.Instance;
		AutoPilotController instance2 = AutoPilotController.Instance;
		instance.SplineMoveComp = SplineMoveComp;
		SplineMoveComp.StartSplineMoveWithAutoPilotRoute(autopilotRoute);
		Log instance3 = Log.Instance;
		(string, object) reference = ("EnterLocation", instance.ActorComp?.ActorLocationProxy);
		instance3.Info((ELogModule)308, (ELogAuthor)88, "进入自动巡航成功", new ReadOnlySpan<(string, object)>(in reference));
		if (isServerReq)
		{
			instance2.AutoPilotServerReq(isStart: true);
		}
		instance2.AddTick(OnTickDistanceToAutopilotRoute);
		instance2.AddTick(OnTickAutoPilotTime);
		StuckAccumulatedTime = 0f;
		BaseActorComponent component = instance.VehicleEntity.GetComponent<BaseActorComponent>();
		StuckLastLocation.DeepCopy(component.ActorLocationProxy);
		instance2.AddTick(OnTickAutoPilotStuck);
		AutoPilotCirclePathResult circlePathResult = instance.GetCirclePathResult();
		if (instance.GetFindPathResult() == null && circlePathResult != null && !circlePathResult.GetIsInCircle())
		{
			instance2.AddTick(circlePathResult.RefreshPathToCircleDataInAutoPilot);
		}
	}

	private void EndMovement(bool isServerReq)
	{
		SplineMoveComp?.EndSplineMoveForAutoPilot();
		AutoPilotModel.Instance.SplineMoveComp = null;
		if (isServerReq)
		{
			AutoPilotController.Instance.AutoPilotServerReq(isStart: false);
		}
	}

	private void RemoveTicks()
	{
		AutoPilotController instance = AutoPilotController.Instance;
		instance.RemoveTick(OnTickDistanceToAutopilotRoute);
		instance.RemoveTick(OnTickAutoPilotTime);
		instance.RemoveTick(OnTickAutoPilotStuck);
		AutoPilotModel.Instance?.GetCirclePathResult()?.Clear();
	}

	[AsyncStateMachine(typeof(_003CExitInnerAsync_003Ed__33))]
	private UniTask ExitInnerAsync(string reason, bool clearTracking)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExitInnerAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reason = reason;
		obj.clearTracking = clearTracking;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitInnerAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopAutoPilot(string reason, bool clearTracking)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("reason", reason);
		buffer[1] = ("ExitLocation", AutoPilotModel.Instance?.ActorComp?.ActorLocationProxy);
		instance.Info((ELogModule)308, (ELogAuthor)88, "退出自动巡航", (ReadOnlySpan<(string, object)>)buffer);
		ScrollingTipsController.Instance.ShowTipsByTextId(AutoPilotDefine.EAutoPilotTextId.TextQuitTips);
		EndMovement(isServerReq: true);
		RemoveTicks();
		AutoPilotModel.Instance?.ClearCirclePathResult();
		AutoPilotModel.Instance?.ResetAutoPilotTime();
		AutoPilotModel.Instance?.SetAutoPilotState(AutoPilotDefine.EAutoPilotState.None);
		StuckAccumulatedTime = 0f;
		if (clearTracking)
		{
			AutoPilotModel.Instance?.SetTrackingMarkItem(null);
		}
	}

	[AsyncStateMachine(typeof(_003CCloseViewAsync_003Ed__35))]
	private UniTask CloseViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDestroyViewAsync_003Ed__36))]
	private UniTask DestroyViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyViewAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyViewAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTickAutoPilotTime(float? delta)
	{
		if (delta.HasValue)
		{
			AutoPilotModel.Instance?.AddAutoPilotTime(delta.Value);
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
				UniTaskExtensions.Forget(ExitAsync("UnValidDistance"));
			}
		}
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

	[AsyncStateMachine(typeof(_003CRecoverFromStuck_003Ed__40))]
	private UniTask RecoverFromStuck()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRecoverFromStuck_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRecoverFromStuck_003Ed__40>(ref obj);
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

	public AutoPilotSession()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
