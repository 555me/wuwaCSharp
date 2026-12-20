using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.SplineOrbitFollow;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Role.Mecha.Session;

public sealed class MechEscortFlySession
{
	private sealed class UiSession
	{
		public required int Handle;

		public required AutoPilotView View;

		public bool Closed;

		public Action? RestoreHud;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public BattleUiChildViewData hud;

		internal void _003COpenUi_003Eb__0()
		{
			hud.ShowBattleView(EBattleUiVisibleReason.MechEscortFly);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseUi_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiSession session;

		public MechEscortFlySession _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechEscortFlySession mechEscortFlySession = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0061;
				}
				if (!session.Closed)
				{
					session.Closed = true;
					if (mechEscortFlySession.CurrentUi == session)
					{
						mechEscortFlySession.CurrentUi = null;
						mechEscortFlySession.MovieCamerasByPointIndex.Clear();
					}
					session.View.SetUiActive(visibility: false);
					goto IL_0061;
				}
				goto end_IL_000e;
				IL_0061:
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f3;
					}
					if (session.View.EscortFlyMovieRequested || session.View.EscortFlyMovieActive)
					{
						UniTask val2 = session.View.ExitMovieMode(0f);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseUi_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_00f3;
					}
					goto end_IL_0061;
					IL_00f3:
					val.GetResult();
					end_IL_0061:;
				}
				finally
				{
					if (num < 0)
					{
						Action? restoreHud = session.RestoreHud;
						session.RestoreHud = null;
						restoreHud?.Invoke();
						session.View.CloseEscortFly();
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
	private struct _003COpenUi_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiSession session;

		public MechEscortFlySession _003C_003E4__this;

		private _003C_003Ec__DisplayClass17_0 _003C_003E8__1;

		private AutoPilotView _003Cview_003E5__2;

		private UiViewBase _003CbattleView_003E5__3;

		private UUIItem _003CparentItem_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechEscortFlySession mechEscortFlySession = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011c;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02b9;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass17_0();
				_003Cview_003E5__2 = session.View;
				_003CbattleView_003E5__3 = UiManager.Instance.GetViewByName(EUiViewName.BattleView);
				_003CparentItem_003E5__4 = _003CbattleView_003E5__3?.GetRootItem();
				if (_003CbattleView_003E5__3 != null && !_003CbattleView_003E5__3.IsDestroyOrDestroying && !_003CbattleView_003E5__3.IsPendingDestroy)
				{
					UUIItem val3 = _003CparentItem_003E5__4;
					if (val3 != null && ((UnrealObject)val3).IsValid())
					{
						UniTask val4 = _003Cview_003E5__2.CreateByResourceIdAsync(AutoPilotDefine.EAutoPilotResourceId.AutoPilotView.ToEnumString(), _003CparentItem_003E5__4);
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenUi_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_011c;
					}
				}
				mechEscortFlySession.FailUi(session, "伴飞界面缺少有效 BattleView");
				goto end_IL_000e;
				IL_02b9:
				if (!val2.GetResult())
				{
					mechEscortFlySession.FailUi(session, "伴飞界面显示失败");
				}
				else if (!mechEscortFlySession.IsCurrentUi(session))
				{
					mechEscortFlySession.ExitFromUi(session);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.RefreshCursor);
				}
				goto end_IL_000e;
				IL_011c:
				val.GetResult();
				if (!mechEscortFlySession.IsCurrentUi(session))
				{
					mechEscortFlySession.ExitFromUi(session);
				}
				else
				{
					if (_003CbattleView_003E5__3.IsDestroyOrDestroying || _003CbattleView_003E5__3.IsPendingDestroy || !((UnrealObject)_003CparentItem_003E5__4).IsValid())
					{
						goto IL_01ac;
					}
					UUIItem? rootItem = _003Cview_003E5__2.GetRootItem();
					if (rootItem == null || !((UnrealObject)rootItem).IsValid() || _003Cview_003E5__2.IsDestroyOrDestroying || _003Cview_003E5__2.IsPendingDestroy || !_003Cview_003E5__2.HasEscortFlyExitButton)
					{
						goto IL_01ac;
					}
					_003CbattleView_003E5__3.AddChild(_003Cview_003E5__2);
					_003C_003E8__1.hud = BattleUiModel.Instance?.ChildViewData;
					if (_003C_003E8__1.hud != null)
					{
						session.RestoreHud = () =>
						{
							_003C_003E8__1.hud.ShowBattleView(EBattleUiVisibleReason.MechEscortFly);
						};
						_003C_003E8__1.hud.HideBattleView(EBattleUiVisibleReason.MechEscortFly, new EBattleUiChild[2]
						{
							EBattleUiChild.MiniMap,
							EBattleUiChild.GuideTipsView
						});
					}
					if (mechEscortFlySession.IsCurrentUi(session))
					{
						val2 = _003Cview_003E5__2.ShowAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenUi_003Ed__17>(ref val2, ref this);
							return;
						}
						goto IL_02b9;
					}
					mechEscortFlySession.ExitFromUi(session);
				}
				goto end_IL_000e;
				IL_01ac:
				mechEscortFlySession.FailUi(session, "伴飞界面创建失败或退出按钮缺失");
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cview_003E5__2 = null;
				_003CbattleView_003E5__3 = null;
				_003CparentItem_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cview_003E5__2 = null;
			_003CbattleView_003E5__3 = null;
			_003CparentItem_003E5__4 = null;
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

	private readonly EntityComponent Owner;

	private readonly CharacterMoveComponent? MoveComp;

	private readonly CharacterUnifiedStateComponent? StateComp;

	private int MoveHandle;

	private int RequestVersion;

	private UiSession? CurrentUi;

	private Dictionary<int, IEnterMovieCameraType> MovieCamerasByPointIndex = new Dictionary<int, IEnterMovieCameraType>();

	private const string MovieCameraRowNameParam = "MechEscortFlyMovieCameraRowName";

	private Entity Entity => Owner.Entity;

	public MechEscortFlySession(EntityComponent owner)
	{
		Owner = owner;
		MoveComp = Entity.GetComponent<CharacterMoveComponent>();
		StateComp = Entity.GetComponent<CharacterUnifiedStateComponent>();
	}

	public bool TryStart(IMechEscortFly option, Action? stopCallback)
	{
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		CharacterJetFlightComponent jetFlight;
		int? jetFlightDisableHandle;
		if (CanContinue() && MoveComp != null)
		{
			CharacterUnifiedStateComponent? stateComp = StateComp;
			if (stateComp != null && ((EntityComponent)stateComp).Valid && option.EscortPoints != null && option.EscortPoints.Count != 0)
			{
				EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(option.TargetEntity);
				WorldEntity worldEntity = entityByPbDataId?.Entity;
				if (worldEntity == null || !((ObjectBase)worldEntity).Valid || ((ObjectBase)worldEntity).Id == ((ObjectBase)Entity).Id)
				{
					return false;
				}
				jetFlight = Entity.GetComponent<CharacterJetFlightComponent>();
				CharacterJetFlightComponent characterJetFlightComponent = jetFlight;
				if (characterJetFlightComponent != null && ((EntityComponent)characterJetFlightComponent).Valid)
				{
					CharacterHoverComponent component = Entity.GetComponent<CharacterHoverComponent>();
					if (component != null && ((EntityComponent)component).Valid)
					{
						Dictionary<int, IEnterMovieCameraType> dictionary = new Dictionary<int, IEnterMovieCameraType>();
						SplineOrbitFollowPoint[] array = new SplineOrbitFollowPoint[option.EscortPoints.Count];
						for (int i = 0; i < array.Length; i++)
						{
							IMechEscortPoint val = option.EscortPoints[i];
							if (val == null)
							{
								return false;
							}
							array[i] = new SplineOrbitFollowPoint(val.SplinePointIndex, (double)val.Radius * 100.0, val.Angle, (double)val.ForwardOffset * 100.0);
							if (val.MovieCamera != null)
							{
								dictionary.TryAdd(val.SplinePointIndex, val.MovieCamera);
							}
						}
						int num = ++RequestVersion;
						int handle = 0;
						UiSession uiSession = null;
						jetFlightDisableHandle = null;
						bool isStart = false;
						SplineOrbitFollowConfig config = new SplineOrbitFollowConfig
						{
							Target = (Entity)(object)worldEntity,
							SplineId = option.TargetSpline,
							Points = array,
							CanContinue = CanContinue,
							MovementMode = (EMovementMode)6,
							CustomMovementMode = 17,
							ExitMovementMode = (EMovementMode)6,
							ExitCustomMovementMode = 16,
							SplinePointChanged = OnSplinePointChanged,
							Stopped = () =>
							{
								//IL_0041: Unknown result type (might be due to invalid IL or missing references)
								if (handle != 0 && MoveHandle == handle)
								{
									MoveHandle = 0;
								}
								ReleaseJetFlight();
								if (uiSession != null)
								{
									UniTaskExtensions.Forget(CloseUi(uiSession));
								}
								if (isStart)
								{
									stopCallback?.Invoke();
								}
							}
						};
						jetFlightDisableHandle = ((EntityComponent)jetFlight).Disable("[SplineOrbit][State] 伴飞接管喷射组件");
						handle = MoveComp.MoveController.StartSplineOrbitFollow(config, "[SplineOrbit][Move] MechEscortFly");
						if (handle == 0)
						{
							ReleaseJetFlight();
							return false;
						}
						if (num != RequestVersion)
						{
							MoveComp.MoveController.StopMoveByHandleId(handle, "[SplineOrbit][Move] MechEscortFly.Superseded");
							return false;
						}
						MoveHandle = handle;
						MovieCamerasByPointIndex = dictionary;
						uiSession = new UiSession
						{
							Handle = handle,
							View = (Info.Instance.IsInTouch() ? ((AutoPilotView)new AutoPilotMobileView()) : ((AutoPilotView)new AutoPilotPcView()))
						};
						CurrentUi = uiSession;
						UiSession session = uiSession;
						session.View.ConfigureEscortFly($"MechEscortFly:{((ObjectBase)Entity).Id}:{handle}", entityByPbDataId, ConfigCommonParamById.GetStringArrayConfig("MechEscortFlyMovieCameraRowName") ?? Array.Empty<string>(), () =>
						{
							ExitFromUi(session);
						}, () =>
						{
							ExitFromUi(session);
						});
						UniTaskExtensions.Forget(OpenUi(session));
						isStart = true;
						return MoveHandle == handle;
					}
				}
				Log.Instance.Error((ELogModule)85, (ELogAuthor)43, "[SplineOrbit][State] 机甲喷射或悬浮组件无效", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)Entity).Id)));
				return false;
			}
		}
		return false;
		void ReleaseJetFlight()
		{
			int? num2 = jetFlightDisableHandle;
			jetFlightDisableHandle = null;
			if (num2.HasValue && ((EntityComponent)jetFlight).Valid)
			{
				((EntityComponent)jetFlight).Enable(num2, "[SplineOrbit][State] 释放喷射组件禁用");
			}
		}
	}

	public void Stop()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		RequestVersion++;
		int moveHandle = MoveHandle;
		MoveHandle = 0;
		UiSession currentUi = CurrentUi;
		if (moveHandle != 0)
		{
			MoveComp?.MoveController.StopMoveByHandleId(moveHandle, "[SplineOrbit][Move] MechEscortFly.End");
		}
		if (currentUi != null)
		{
			UniTaskExtensions.Forget(CloseUi(currentUi));
		}
	}

	private bool CanContinue()
	{
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (Owner.Valid && ((ObjectBase)Entity).Valid && getCurrentTeamItem != null && getCurrentTeamItem.IsMecha())
		{
			return getCurrentTeamItem.EntityHandle?.Id == ((ObjectBase)Entity).Id;
		}
		return false;
	}

	private void OnSplinePointChanged(int pointIndex)
	{
		UiSession currentUi = CurrentUi;
		if (currentUi != null && !currentUi.Closed && MovieCamerasByPointIndex.TryGetValue(pointIndex, out IEnterMovieCameraType value))
		{
			currentUi.View.PlayEscortFlyNodeMovieCamera(value);
		}
	}

	private bool IsCurrentUi(UiSession session)
	{
		if (!session.Closed && CurrentUi == session && CanContinue() && MoveHandle == session.Handle)
		{
			return MoveComp?.MoveController.GetCurrentMoveHandleId() == session.Handle;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003COpenUi_003Ed__17))]
	private UniTask OpenUi(UiSession session)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenUi_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.session = session;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenUi_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FailUi(UiSession session, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
		buffer[1] = ("Handle", session.Handle);
		buffer[2] = ("Reason", reason);
		instance.Error((ELogModule)85, (ELogAuthor)43, "[SplineOrbit][UI] 伴飞界面打开失败，退出对应伴飞", (ReadOnlySpan<(string, object)>)buffer);
		ExitFromUi(session);
	}

	private void ExitFromUi(UiSession session)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!session.Closed)
		{
			UniTaskExtensions.Forget(CloseUi(session));
			if (MoveHandle == session.Handle)
			{
				MoveHandle = 0;
				MoveComp?.MoveController.StopMoveByHandleId(session.Handle, "[SplineOrbit][UI] MechEscortFly.UiClosed");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCloseUi_003Ed__20))]
	private UniTask CloseUi(UiSession session)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseUi_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.session = session;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseUi_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
