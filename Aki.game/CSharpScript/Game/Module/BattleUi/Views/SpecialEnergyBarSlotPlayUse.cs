using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarSlotPlayUse : SpecialEnergyBarSlot
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSlotItem_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarSlotPlayUse _003C_003E4__this;

		public UUIItem slotItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarSlotPlayUse specialEnergyBarSlotPlayUse = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((SpecialEnergyBarSlot)specialEnergyBarSlotPlayUse).InitSlotItem(slotItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSlotItem_003Ed__1>(ref val2, ref this);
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
				specialEnergyBarSlotPlayUse.SlotItemLastPercent.Add(0f);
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

	private readonly List<float> SlotItemLastPercent = new List<float>();

	[AsyncStateMachine(typeof(_003CInitSlotItem_003Ed__1))]
	protected override UniTask InitSlotItem(UUIItem slotItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSlotItem_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.slotItem = slotItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSlotItem_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SpecialEnergyBarSlotItem specialEnergyBarSlotItem = SlotItemList[i];
			float num = curPercent * (float)SlotNum - (float)i;
			specialEnergyBarSlotItem.UpdatePercent(num, keyEnable);
			if (SlotItemLastPercent[i] > 0f && num <= 0f)
			{
				specialEnergyBarSlotItem.PlayUseEffectWithPercent(SlotItemLastPercent[i]);
			}
			SlotItemLastPercent[i] = num;
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}
}
