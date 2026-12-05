using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotoMoveCtrlPanel : UiPanelBase
{
	private enum EComponents
	{
		BtnUp,
		BtnDown,
		BtnLeft,
		BtnRight,
		BtnFront,
		BtnBack,
		ItemMoveCharacter,
		ItemJoystick,
		ItemMoveCamera
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoMoveCtrlPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoMoveCtrlPanel photoMoveCtrlPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AActor owner = ((UActorComponent)photoMoveCtrlPanel.GetItem(7)).GetOwner();
					photoMoveCtrlPanel.JoystickPanel = new PhotoJoystickPanel();
					UniTask val = photoMoveCtrlPanel.JoystickPanel.NewByRootActorAsync(owner, photoMoveCtrlPanel.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				photoMoveCtrlPanel.JoystickPanel.SetEnable(bEnable: true);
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

	private PhotoMainViewModel ViewModel;

	private PhotoJoystickPanel? JoystickPanel;

	private const float MOVE_AXIS_VALUE = 1f;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		BindMoveButton(EComponents.BtnFront, "PhotoMoveForward", 1f);
		BindMoveButton(EComponents.BtnBack, "PhotoMoveForward", -1f);
		BindMoveButton(EComponents.BtnLeft, "PhotoMoveRight", -1f);
		BindMoveButton(EComponents.BtnRight, "PhotoMoveRight", 1f);
		BindMoveButton(EComponents.BtnUp, "PhotoMoveUp", 1f);
		BindMoveButton(EComponents.BtnDown, "PhotoMoveUp", -1f);
	}

	public void TickJoystick(float delta)
	{
		JoystickPanel?.Tick(delta);
	}

	public void RefreshByMode(PhotoCameraType mode)
	{
		bool flag = PhotoCameraUtil.IsModeAllowCharacterMove(mode);
		if (flag)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			JoystickPanel?.ShowBattleVisibleChildView();
		}
		else
		{
			JoystickPanel?.HideBattleVisibleChildView();
			UUIItem? item2 = GetItem(6);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		UUIItem? item3 = GetItem(8);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
	}

	protected override void OnBeforeDestroy()
	{
		JoystickPanel = null;
		UnbindMoveButton(EComponents.BtnFront);
		UnbindMoveButton(EComponents.BtnBack);
		UnbindMoveButton(EComponents.BtnLeft);
		UnbindMoveButton(EComponents.BtnRight);
		UnbindMoveButton(EComponents.BtnUp);
		UnbindMoveButton(EComponents.BtnDown);
		ViewModel.MoveForwardInputValue = 0f;
		ViewModel.MoveRightInputValue = 0f;
		ViewModel.MoveUpInputValue = 0f;
	}

	private void BindMoveButton(EComponents comp, string axisName, float value)
	{
		UUIButtonComponent button = GetButton((int)comp);
		if (button != null)
		{
			button.OnPointDownCallBack.Bind((Action)(() =>
			{
				SetMoveInput(axisName, value);
			}));
			button.OnPointUpCallBack.Bind((Action)(() =>
			{
				ReleaseMoveInput(axisName);
			}));
			button.OnPointCancelCallBack.Bind((Action)(() =>
			{
				ReleaseMoveInput(axisName);
			}));
		}
	}

	private void SetMoveInput(string axisName, float value)
	{
		switch (axisName)
		{
		case "PhotoMoveForward":
			ViewModel.MoveForwardInputValue = value;
			break;
		case "PhotoMoveRight":
			ViewModel.MoveRightInputValue = value;
			break;
		case "PhotoMoveUp":
			ViewModel.MoveUpInputValue = value;
			break;
		}
	}

	private void ReleaseMoveInput(string axisName)
	{
		SetMoveInput(axisName, 0f);
		InputDistributeController.Instance.InputAxis(axisName, 0f);
	}

	private void UnbindMoveButton(EComponents comp)
	{
		UUIButtonComponent button = GetButton((int)comp);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointDownCallBack).Unbind();
			((FScriptDelegate)button.OnPointUpCallBack).Unbind();
			((FScriptDelegate)button.OnPointCancelCallBack).Unbind();
		}
	}

	public void SetViewModel(PhotoMainViewModel viewModel)
	{
		ViewModel = viewModel;
	}
}
