using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuoselaSlot : SpecialEnergyBarSlot
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSlotItem_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem slotItem;

		public SpecialEnergyBarLuoselaSlot _003C_003E4__this;

		private SpecialEnergyBarLuoselaSlotItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarLuoselaSlot specialEnergyBarLuoselaSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Citem_003E5__2 = new SpecialEnergyBarLuoselaSlotItem();
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)slotItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSlotItem_003Ed__3>(ref val2, ref this);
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
				specialEnergyBarLuoselaSlot.SlotItemList.Add(_003Citem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	private bool IsUlt;

	private int PointIndex;

	protected override void OnStart()
	{
		base.OnStart();
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			(slotItem as SpecialEnergyBarLuoselaSlotItem)?.SetFullEffectPercent(1f);
		}
	}

	[AsyncStateMachine(typeof(_003CInitSlotItem_003Ed__3))]
	protected override UniTask InitSlotItem(UUIItem slotItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSlotItem_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.slotItem = slotItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSlotItem_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SwitchPointColor(bool enhanced)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int num = (enhanced ? 1 : 0);
		FColor color = FColor.FromHex((Config != null && num < Config.PointColorList.Length) ? Config.PointColorList[num] : "ffffff");
		FLinearColor color2 = FLinearColor.FromSRGBColor(ref color);
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.SetPointColor(in color);
			slotItem.SetBarColor(in color);
			slotItem.SetFullEffectColor(in color2);
		}
	}

	public void SwitchKeyItem(SpecialEnergyBarInfo? cfg)
	{
		if (cfg != null)
		{
			Config = cfg;
			KeyItem?.SetConfig(cfg);
			KeyItem?.SwitchToKeyInfoList(Config.KeyInfoList);
		}
	}

	public void SetSlotUlt(bool b)
	{
		if (IsUlt != b)
		{
			IsUlt = b;
			for (int i = 0; i < SlotItemList.Count; i++)
			{
				(SlotItemList[i] as SpecialEnergyBarLuoselaSlotItem)?.SetSlotItemUlt(b, i <= PointIndex);
			}
			RefreshBarPercent();
		}
	}

	public void SetSlotPoint(int pointIndex)
	{
		PointIndex = pointIndex;
	}
}
