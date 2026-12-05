using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks.View.Control;

public class ControlItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewButton_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ControlButton> _003C_003Et__builder;

		public AActor rootActor;

		private ControlButton _003Cobj_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ControlButton result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cobj_003E5__2 = new ControlButton();
					UniTask val = _003Cobj_003E5__2.CreateByActorAsync(rootActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewButton_003Ed__10>(ref val2, ref this);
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
				result = _003Cobj_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cobj_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cobj_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ControlItem _003C_003E4__this;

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
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ControlItem controlItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)controlItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
				object obj;
				if (getCurrentEntity == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = getCurrentEntity.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent(typeof(CharacterClimbComponent)) : null);
				}
				controlItem.ClimbComp = obj as CharacterClimbComponent;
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

	protected ControlButton? ClimbBtnItem;

	protected ControlButton? RotateBtnItem;

	protected ControlButton? FallDownBtnItem;

	private CharacterClimbComponent? ClimbComp;

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		ClimbBtnItem?.Show();
		RotateBtnItem?.Show();
		FallDownBtnItem?.Show();
	}

	public virtual void OnTick(float delta)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		Tetromino curTetromino = SlidingBlocksModel.Instance.GameData.CurTetromino;
		if (curTetromino != null)
		{
			ControlButton? rotateBtnItem = RotateBtnItem;
			if (rotateBtnItem != null)
			{
				UUIButtonComponent? button = rotateBtnItem.Button;
				if (button != null)
				{
					((UUISelectableComponent)button).SetSelfInteractive(curTetromino.GetState() == ETetrominoState.Aiming);
				}
			}
			ControlButton? fallDownBtnItem = FallDownBtnItem;
			if (fallDownBtnItem != null)
			{
				UUIButtonComponent? button2 = fallDownBtnItem.Button;
				if (button2 != null)
				{
					((UUISelectableComponent)button2).SetSelfInteractive(curTetromino.GetState() == ETetrominoState.Aiming);
				}
			}
		}
		if (ClimbComp == null)
		{
			return;
		}
		bool uIActive = ClimbComp.GetTsClimbState().攀爬状态 != EClimbState.无;
		ControlButton? climbBtnItem = ClimbBtnItem;
		if (climbBtnItem == null)
		{
			return;
		}
		UUIButtonComponent? button3 = climbBtnItem.Button;
		if (button3 != null)
		{
			UUIItem val = ((ULGUIBehaviour)button3).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
	}

	protected virtual void OnClimbBtnClick()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		ControlButton? climbBtnItem = ClimbBtnItem;
		if (climbBtnItem != null)
		{
			UUIButtonComponent? button = climbBtnItem.Button;
			bool? flag;
			if (button == null)
			{
				flag = null;
			}
			else
			{
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				flag = ((val != null) ? new bool?(val.IsUIActiveInHierarchy()) : ((bool?)null));
			}
			bool? flag2 = flag;
			if (flag2 == true)
			{
				InputController.Instance.InputAction(CSharpScript.Game.Input.EInputAction.攀爬, EInputState.Press);
				ClimbBtnItem?.PlayClickEffect();
			}
		}
	}

	protected virtual void OnRotateBtnClick()
	{
		Tetromino curTetromino = SlidingBlocksModel.Instance.GameData.CurTetromino;
		if (curTetromino != null && curTetromino.GetState() == ETetrominoState.Aiming)
		{
			if (curTetromino.Rotate())
			{
				SlidingBlocksController.OpenAudio(SlidingBlocksModel.Instance.GameData.AudioData.RotateAudio);
			}
			RotateBtnItem?.PlayClickEffect();
		}
	}

	protected virtual void OnFallDownBtnClick()
	{
		Tetromino curTetromino = SlidingBlocksModel.Instance.GameData.CurTetromino;
		if (curTetromino != null && curTetromino.GetState() == ETetrominoState.Aiming)
		{
			curTetromino.SkipAimingStage();
			FallDownBtnItem?.PlayClickEffect();
		}
	}

	[AsyncStateMachine(typeof(_003CNewButton_003Ed__10))]
	protected UniTask<ControlButton> NewButton(AActor rootActor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewButton_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ControlButton>.Create();
		obj.rootActor = rootActor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewButton_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
