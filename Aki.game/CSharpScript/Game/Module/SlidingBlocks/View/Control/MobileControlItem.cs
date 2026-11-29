using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks.View.Control;

public class MobileControlItem : ControlItem
{
	private class EViewComponent
	{
		public const int JoystickItem = 0;

		public const int RotateBtn = 1;

		public const int FallDownBtn = 2;

		public const int ClimbBtn = 3;

		public const int JumpBtn = 4;

		public const int DodgeBtn = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeJoystick_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SlidingBlocksJoystick> _003C_003Et__builder;

		public MobileControlItem _003C_003E4__this;

		private SlidingBlocksJoystick _003Cjoystick_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MobileControlItem mobileControlItem = _003C_003E4__this;
			SlidingBlocksJoystick result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cjoystick_003E5__2 = new SlidingBlocksJoystick();
					UUIItem item = mobileControlItem.GetItem(0);
					UniTask val = _003Cjoystick_003E5__2.NewByRootActorAsync(((UActorComponent)item).GetOwner(), mobileControlItem.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeJoystick_003Ed__9>(ref val2, ref this);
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
				_003Cjoystick_003E5__2.SetEnable(bEnable: true);
				_003Cjoystick_003E5__2.ShowBattleVisibleChildView();
				result = _003Cjoystick_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cjoystick_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cjoystick_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MobileControlItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<SlidingBlocksJoystick> _003C_003Eu__2;

		private Awaiter<ControlButton> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Invalid comparison between Unknown and I4
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MobileControlItem mobileControlItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				Awaiter<SlidingBlocksJoystick> val2;
				Awaiter<ControlButton> val;
				SlidingBlocksJoystick result;
				AActor owner;
				switch (num)
				{
				default:
				{
					UniTask val4 = ((ControlItem)mobileControlItem).OnBeforeStartAsync();
					val3 = val4.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val3, ref this);
						return;
					}
					goto IL_0078;
				}
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				case 2:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00da:
					result = val2.GetResult();
					mobileControlItem.Joystick = result;
					mobileControlItem.RotateBtn = mobileControlItem.GetButton(1);
					mobileControlItem.FallDownBtn = mobileControlItem.GetButton(2);
					mobileControlItem.ClimbBtn = mobileControlItem.GetButton(3);
					owner = ((UActorComponent)mobileControlItem.ClimbBtn).GetOwner();
					val = mobileControlItem.NewButton(owner).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ControlButton>, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					break;
					IL_0078:
					val3.GetResult();
					val2 = mobileControlItem.InitializeJoystick().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SlidingBlocksJoystick>, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
						return;
					}
					goto IL_00da;
				}
				ControlButton result2 = val.GetResult();
				mobileControlItem.ClimbBtnItem = result2;
				if ((int)SlidingBlocksModel.Instance.GameData.PlayMode == 2)
				{
					UUIButtonComponent? rotateBtn = mobileControlItem.RotateBtn;
					if (rotateBtn != null)
					{
						UUIItem val5 = ((ULGUIBehaviour)rotateBtn).RootUIComp.Get();
						if (val5 != null)
						{
							val5.SetUIActive(false);
						}
					}
					UUIButtonComponent? fallDownBtn = mobileControlItem.FallDownBtn;
					if (fallDownBtn != null)
					{
						UUIItem val6 = ((ULGUIBehaviour)fallDownBtn).RootUIComp.Get();
						if (val6 != null)
						{
							val6.SetUIActive(false);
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

	private SlidingBlocksJoystick? Joystick;

	private UUIButtonComponent? RotateBtn;

	private UUIButtonComponent? FallDownBtn;

	private UUIButtonComponent? ClimbBtn;

	private CharacterClimbComponent? ClimbComp;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnRotateBtnClick));
		num++;
		span2[num] = (2, new Action(OnFallDownBtnClick));
		num++;
		span2[num] = (3, new Action(OnClimbBtnClick));
		num++;
		span2[num] = (4, new Action(OnJumpBtnClick));
		num++;
		span2[num] = (5, new Action(OnDodgeBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		Joystick?.Tick(delta);
	}

	[AsyncStateMachine(typeof(_003CInitializeJoystick_003Ed__9))]
	private UniTask<SlidingBlocksJoystick> InitializeJoystick()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeJoystick_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<SlidingBlocksJoystick>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeJoystick_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void OnJumpBtnClick()
	{
		InputController.Instance.InputAction(CSharpScript.Game.Input.EInputAction.跳跃, EInputState.Press);
	}

	private static void OnDodgeBtnClick()
	{
		InputController.Instance.InputAction(CSharpScript.Game.Input.EInputAction.闪避, EInputState.Press);
	}

	protected override void OnClimbBtnClick()
	{
		base.OnClimbBtnClick();
	}

	protected override void OnRotateBtnClick()
	{
		base.OnRotateBtnClick();
	}

	protected override void OnFallDownBtnClick()
	{
		base.OnFallDownBtnClick();
	}
}
