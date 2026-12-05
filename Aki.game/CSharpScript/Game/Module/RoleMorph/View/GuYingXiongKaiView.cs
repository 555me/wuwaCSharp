using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleMorph.View;

public class GuYingXiongKaiView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		LeftContainer,
		Item1,
		Item2,
		Item3,
		Item4,
		BtnReset,
		BtnClose,
		BtnHelp
	}

	private enum ESectorScreen
	{
		Right,
		UpRight,
		Up,
		UpLeft,
		Left,
		DowLeft,
		Down,
		DownRight
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewAllSkillItems_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuYingXiongKaiView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuYingXiongKaiView guYingXiongKaiView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!Info.Instance.IsInTouch())
					{
						guYingXiongKaiView.GetItem(0).SetUIActive(false);
					}
					List<UUIItem> list = new List<UUIItem>
					{
						guYingXiongKaiView.GetItem(1),
						guYingXiongKaiView.GetItem(2),
						guYingXiongKaiView.GetItem(3),
						guYingXiongKaiView.GetItem(4)
					};
					List<UniTask> list2 = new List<UniTask>();
					for (int i = 0; i < list.Count; i++)
					{
						list2.Add(UniTask<GuYingXiongKaiSkillItem>.op_Implicit(guYingXiongKaiView.NewSkillItem(((UActorComponent)list[i]).GetOwner(), i)));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewAllSkillItems_003Ed__10>(ref val2, ref this);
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
	private struct _003CNewSkillItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GuYingXiongKaiSkillItem> _003C_003Et__builder;

		public AActor rootActor;

		public int inputIndex;

		public GuYingXiongKaiView _003C_003E4__this;

		private GuYingXiongKaiSkillItem _003CskillItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuYingXiongKaiView guYingXiongKaiView = _003C_003E4__this;
			GuYingXiongKaiSkillItem result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CskillItem_003E5__2 = new GuYingXiongKaiSkillItem();
					UniTask val = _003CskillItem_003E5__2.CreateThenShowByActorAsync(rootActor, inputIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewSkillItem_003Ed__11>(ref val2, ref this);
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
				guYingXiongKaiView.SkillItemList.Add(_003CskillItem_003E5__2);
				_003CskillItem_003E5__2.SetUiActive(visibility: false);
				result = _003CskillItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CskillItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CskillItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuYingXiongKaiView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuYingXiongKaiView guYingXiongKaiView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = guYingXiongKaiView.NewAllSkillItems();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private readonly List<GuYingXiongKaiSkillItem> SkillItemList = new List<GuYingXiongKaiSkillItem>();

	private UUIButtonComponent? BtnAttack;

	private const float SECTOR_ANGLE_SIZE = 1f / 45f;

	private const float HALF_SECTOR_ANGLE_SIZE = 22.5f;

	private const int SECTOR_NUM = 8;

	private ESectorScreen LastSector;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewAllSkillItems_003Ed__10))]
	public UniTask NewAllSkillItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllSkillItems_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllSkillItems_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewSkillItem_003Ed__11))]
	private UniTask<GuYingXiongKaiSkillItem> NewSkillItem(AActor rootActor, int inputIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewSkillItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<GuYingXiongKaiSkillItem>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputIndex = inputIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewSkillItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		BtnAttack = GetButton(5);
		if (BtnAttack != null)
		{
			BtnAttack.OnPointDownCallBack.Bind((Action)OnAttackButtonPressed);
			BtnAttack.OnPointUpCallBack.Bind((Action)OnAttackButtonReleased);
			BtnAttack.OnPointCancelCallBack.Bind((Action)OnAttackButtonCancel);
		}
	}

	protected override void OnRemoveEventListener()
	{
		if (BtnAttack != null)
		{
			((FScriptDelegate)BtnAttack.OnPointDownCallBack).Unbind();
			((FScriptDelegate)BtnAttack.OnPointUpCallBack).Unbind();
			((FScriptDelegate)BtnAttack.OnPointCancelCallBack).Unbind();
		}
	}

	protected override void OnBeforeDestroy()
	{
		foreach (GuYingXiongKaiSkillItem skillItem in SkillItemList)
		{
			skillItem.Destroy();
		}
		SkillItemList.Clear();
		BtnAttack = null;
	}

	private void OnClickClose()
	{
		EventSystem.Instance.Emit(EEventName.ChallengeAgain, "玩法放弃");
	}

	private void OnAttackButtonPressed()
	{
		InputDistributeController.Instance.InputAction("攻击", bPress: true);
	}

	private void OnAttackButtonCancel()
	{
		InputDistributeController.Instance.InputAction("攻击", bPress: false);
	}

	private void OnAttackButtonReleased()
	{
		InputDistributeController.Instance.InputAction("攻击", bPress: false);
	}

	protected override void OnTick(float delta)
	{
		foreach (GuYingXiongKaiSkillItem skillItem in SkillItemList)
		{
			skillItem.Tick(delta);
		}
		OnTickGetCursorInput();
	}

	private void OnTickGetCursorInput()
	{
		if (!Info.Instance.IsInKeyBoard())
		{
			return;
		}
		TsCharacterController characterController = Global.CharacterController;
		Vector2D cursorPosition = characterController.GetCursorPosition();
		if (cursorPosition == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		((APlayerController)characterController).GetViewportSize(ref num, ref num2);
		float num3 = (float)num * 0.5f;
		float num4 = (float)num2 * 0.5f;
		float num5 = num3 * 0.4f;
		float num6 = num4 * 0.4f;
		double num7 = cursorPosition.X - (double)num3;
		double num8 = (double)num4 - cursorPosition.Y;
		if (Math.Abs(num7) < (double)num5 && Math.Abs(num8) < (double)num6)
		{
			return;
		}
		double num9 = Math.Atan2(num8, num7) * 57.295780181884766;
		if (num9 < 0.0)
		{
			num9 += 360.0;
		}
		ESectorScreen eSectorScreen = (ESectorScreen)((int)Math.Floor((num9 + 22.5) * 0.02222222276031971) % 8);
		if (eSectorScreen != LastSector)
		{
			LastSector = eSectorScreen;
			switch (eSectorScreen)
			{
			case ESectorScreen.Right:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, 1f);
				break;
			case ESectorScreen.UpRight:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, 1f);
				InputController.Instance.InputAxis(EInputAxis.MoveForward, 1f);
				break;
			case ESectorScreen.Up:
				InputController.Instance.InputAxis(EInputAxis.MoveForward, 1f);
				break;
			case ESectorScreen.UpLeft:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, -1f);
				InputController.Instance.InputAxis(EInputAxis.MoveForward, 1f);
				break;
			case ESectorScreen.Left:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, -1f);
				break;
			case ESectorScreen.DowLeft:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, -1f);
				InputController.Instance.InputAxis(EInputAxis.MoveForward, -1f);
				break;
			case ESectorScreen.Down:
				InputController.Instance.InputAxis(EInputAxis.MoveForward, -1f);
				break;
			case ESectorScreen.DownRight:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, 1f);
				InputController.Instance.InputAxis(EInputAxis.MoveForward, -1f);
				break;
			}
		}
	}
}
