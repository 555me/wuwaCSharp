using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorWeaponSlotToggle : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorWeaponSlotToggle _003C_003E4__this;

		private void MoveNext()
		{
			SpringManorWeaponSlotToggle springManorWeaponSlotToggle = _003C_003E4__this;
			try
			{
				springManorWeaponSlotToggle.SequencePlayer = new UiSequencePlayer(springManorWeaponSlotToggle.GetRootItem());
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

	private int SlotIndex = -1;

	private Action<int>? OnSelectedCallback;

	private int AssignedWeaponItemId;

	private UiSequencePlayer? SequencePlayer;

	private bool? PreviousHasWeapon;

	private void OnClickWeaponTog(EToggleState state)
	{
		if (SlotIndex >= 0)
		{
			OnSelectedCallback?.Invoke(SlotIndex);
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickWeaponTog)) };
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

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void Setup(int index, Action<int> callback)
	{
		SlotIndex = index;
		OnSelectedCallback = callback;
	}

	public void SetSelected(bool isSelected)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			EToggleState val = (EToggleState)(isSelected ? 1 : 0);
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	public void SetWeaponItemId(int itemId)
	{
		AssignedWeaponItemId = itemId;
		RefreshSlotState();
	}

	public int GetWeaponItemId()
	{
		return AssignedWeaponItemId;
	}

	private void RefreshSlotState()
	{
		bool flag = AssignedWeaponItemId != 0;
		if (PreviousHasWeapon.HasValue && SequencePlayer != null)
		{
			if (!PreviousHasWeapon.Value & flag)
			{
				SequencePlayer.PlaySequence("Assembled");
			}
			else if (PreviousHasWeapon.Value && !flag)
			{
				SequencePlayer.PlaySequence("Unassembled");
			}
		}
		PreviousHasWeapon = flag;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
	}
}
