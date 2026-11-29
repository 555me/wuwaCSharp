using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.TurntableControl;

public class TurntableControlView : UiViewBase
{
	public enum ETurntableControlView
	{
		BtnReset,
		BtnSwitch,
		BtnRotate,
		BtnBack
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBtnResetClickedImp_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TurntableControlView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TurntableControlView turntableControlView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				UniTask val3;
				switch (num)
				{
				default:
					Log.Instance.Info((ELogModule)76, (ELogAuthor)40, "[TurntableControlView] 重置开始，隐藏UI", default(ReadOnlySpan<(string, object)>));
					val = turntableControlView.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBtnResetClickedImp_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0098;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010b;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0197;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_010b:
					val2.GetResult();
					TurntableControlController.Instance.ResetRingsAngle();
					TurntableControlController.Instance.SelectRingByIndex(0, exclusive: true);
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.TurntableControlViewOnBtnResetClicked, "TurntableControlView_OnBtnResetClicked");
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBtnResetClickedImp_003Ed__18>(ref val2, ref this);
						return;
					}
					goto IL_0197;
					IL_0098:
					val.GetResult();
					val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.TurntableControlViewOnBtnResetClicked, ELoadingPerform.CameraFade, "TurntableControlView_OnBtnResetClicked");
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBtnResetClickedImp_003Ed__18>(ref val2, ref this);
						return;
					}
					goto IL_010b;
					IL_0197:
					val2.GetResult();
					Log.Instance.Info((ELogModule)76, (ELogAuthor)40, "[TurntableControlView] 重置结束，显示UI", default(ReadOnlySpan<(string, object)>));
					val = turntableControlView.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBtnResetClickedImp_003Ed__18>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				turntableControlView.OnTurntableControllerBusyStateChange(isBusyRotating: false, isBusyAnimating: false);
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

	private UUIButtonComponent? BtnReset;

	private UUIButtonComponent? BtnSwitch;

	private UUIButtonComponent? BtnRotate;

	private UUIButtonComponent? BtnBack;

	private bool OpenViewSeqEventTriggered;

	public TurntableControlView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Invalid comparison between Unknown and I4
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnBtnResetClicked)),
			(1, new Action(OnBtnSwitchClicked)),
			(3, new Action(OnBtnBackClicked))
		};
		if ((int)TurntableControlController.Instance.GetControlType().GetValueOrDefault() == 1)
		{
			BtnBindInfo.Add((2, new Action(OnBtnRotateClicked)));
		}
	}

	protected override void OnStart()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		BtnReset = GetButton(0);
		BtnSwitch = GetButton(1);
		BtnRotate = GetButton(2);
		BtnBack = GetButton(3);
		if (TurntableControlController.Instance.GetControlType() == (Nullable)0)
		{
			BtnRotate.OnPointDownCallBack.Bind((Action)OnBtnRotateDown);
			BtnRotate.OnPointUpCallBack.Bind((Action)OnBtnRotateUp);
			UiComponentUtil.BindAudioEvent((UUISelectableComponent)(object)BtnRotate);
		}
	}

	protected override void OnBeforeShow()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("TurntableControl");
	}

	protected override void OnAfterHide()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("TurntableControl");
	}

	protected override void OnBeforeDestroy()
	{
		TurntableControlController.Instance.HandleTurntableControlViewClose();
		if (((FScriptDelegate)BtnRotate.OnPointDownCallBack).IsBound())
		{
			((FScriptDelegate)BtnRotate.OnPointDownCallBack).Unbind();
		}
		if (((FScriptDelegate)BtnRotate.OnPointUpCallBack).IsBound())
		{
			((FScriptDelegate)BtnRotate.OnPointUpCallBack).Unbind();
		}
		UiComponentUtil.UnBindAudioEvent((UUISelectableComponent)(object)BtnRotate);
		BtnReset = null;
		BtnSwitch = null;
		BtnRotate = null;
		BtnBack = null;
	}

	protected override void OnAfterShow()
	{
		if (TurntableControlController.Instance.IsAllRingsAtTarget())
		{
			((UUISelectableComponent)BtnReset).SetSelfInteractive(false);
			((UUISelectableComponent)BtnSwitch).SetSelfInteractive(false);
			((UUISelectableComponent)BtnRotate).SetSelfInteractive(false);
		}
		if (!OpenViewSeqEventTriggered)
		{
			Log.Instance.Info((ELogModule)76, (ELogAuthor)40, "[TurntableControlView] Seq事件未触发过，初始隐藏UI", default(ReadOnlySpan<(string, object)>));
			GetRootItem().SetUIActive(false);
		}
	}

	protected override void OnAddEventListener()
	{
		Entity controllerEntity = TurntableControlController.Instance.GetControllerEntity();
		if (controllerEntity != null && !EventSystem.Instance.HasWithTarget((object)controllerEntity, EEventName.OnTurntableControllerBusyStateChange, (Delegate)new Action<bool, bool>(OnTurntableControllerBusyStateChange)))
		{
			EventSystem.Instance.AddWithTarget((object)controllerEntity, EEventName.OnTurntableControllerBusyStateChange, (Delegate)new Action<bool, bool>(OnTurntableControllerBusyStateChange));
		}
		EventSystem.Instance.Add(EEventName.OnExecuteUiCameraSequenceEvent, (Delegate)new Action<string>(OnExecuteUiCameraSequenceEvent));
	}

	protected override void OnRemoveEventListener()
	{
		Entity controllerEntity = TurntableControlController.Instance.GetControllerEntity();
		if (controllerEntity != null && EventSystem.Instance.HasWithTarget((object)controllerEntity, EEventName.OnTurntableControllerBusyStateChange, (Delegate)new Action<bool, bool>(OnTurntableControllerBusyStateChange)))
		{
			EventSystem.Instance.RemoveWithTarget((object)controllerEntity, EEventName.OnTurntableControllerBusyStateChange, (Delegate)new Action<bool, bool>(OnTurntableControllerBusyStateChange));
		}
		EventSystem.Instance.Remove(EEventName.OnExecuteUiCameraSequenceEvent, (Delegate)new Action<string>(OnExecuteUiCameraSequenceEvent));
	}

	private void OnExecuteUiCameraSequenceEvent(string sequenceEventName)
	{
		if (sequenceEventName == "OnOpenTurntableControlViewBlackScreen")
		{
			OpenViewSeqEventTriggered = true;
			TurntableControlController.Instance.SelectRingByIndex(0, exclusive: true);
			Log.Instance.Info((ELogModule)76, (ELogAuthor)40, "[TurntableControlView] Seq触发黑幕进入事件，显示UI", default(ReadOnlySpan<(string, object)>));
			GetRootItem().SetUIActive(true);
		}
	}

	private void OnTurntableControllerBusyStateChange(bool isBusyRotating, bool isBusyAnimating)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		if (isBusyAnimating)
		{
			((UUISelectableComponent)BtnReset).SetSelfInteractive(false);
			((UUISelectableComponent)BtnSwitch).SetSelfInteractive(false);
			((UUISelectableComponent)BtnRotate).SetSelfInteractive(false);
			((UUISelectableComponent)BtnBack).SetSelfInteractive(false);
		}
		else if (isBusyRotating)
		{
			((UUISelectableComponent)BtnReset).SetSelfInteractive(false);
			((UUISelectableComponent)BtnSwitch).SetSelfInteractive(true);
			if ((int)TurntableControlController.Instance.GetControlType().GetValueOrDefault() == 1)
			{
				((UUISelectableComponent)BtnRotate).SetSelfInteractive(false);
			}
			else
			{
				((UUISelectableComponent)BtnRotate).SetSelfInteractive(true);
			}
			((UUISelectableComponent)BtnBack).SetSelfInteractive(false);
		}
		else
		{
			((UUISelectableComponent)BtnReset).SetSelfInteractive(true);
			((UUISelectableComponent)BtnSwitch).SetSelfInteractive(true);
			((UUISelectableComponent)BtnRotate).SetSelfInteractive(true);
			((UUISelectableComponent)BtnBack).SetSelfInteractive(true);
		}
	}

	private void OnBtnResetClicked()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		OnTurntableControllerBusyStateChange(isBusyRotating: false, isBusyAnimating: true);
		OnBtnResetClickedImp();
	}

	[AsyncStateMachine(typeof(_003COnBtnResetClickedImp_003Ed__18))]
	private UniTask OnBtnResetClickedImp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBtnResetClickedImp_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBtnResetClickedImp_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBtnSwitchClicked()
	{
		TurntableControlController.Instance.SwitchSelectedRing();
	}

	private void OnBtnRotateClicked()
	{
		TurntableControlController.Instance.StartRotateSelected();
	}

	private void OnBtnRotateDown()
	{
		TurntableControlController.Instance.StartRotateSelected();
	}

	private void OnBtnRotateUp()
	{
		TurntableControlController.Instance.StopAllRotate();
	}

	private void OnBtnBackClicked()
	{
		CloseMe();
	}
}
