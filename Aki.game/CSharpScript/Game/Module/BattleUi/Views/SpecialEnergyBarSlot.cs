using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarSlot : SpecialEnergyBarBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSlotItem_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem slotItem;

		public SpecialEnergyBarSlot _003C_003E4__this;

		private SpecialEnergyBarSlotItem _003Citem_003E5__2;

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
			SpecialEnergyBarSlot specialEnergyBarSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Citem_003E5__2 = new SpecialEnergyBarSlotItem();
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)slotItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSlotItem_003Ed__9>(ref val2, ref this);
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
				specialEnergyBarSlot.SlotItemList.Add(_003Citem_003E5__2);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarSlot _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarSlot specialEnergyBarSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < specialEnergyBarSlot.SlotNum; i++)
					{
						list.Add(specialEnergyBarSlot.InitSlotItem(specialEnergyBarSlot.GetItem(i)));
					}
					list.Add(specialEnergyBarSlot.InitKeyItem(specialEnergyBarSlot.GetItem(specialEnergyBarSlot.SlotNum)));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly float[] effectBasePercents = new float[6] { 1f, 0.4878049f, 0.31707317f, 0.2195122f, 0.17073171f, 0.14634146f };

	protected int SlotNum;

	protected readonly List<SpecialEnergyBarSlotItem> SlotItemList = new List<SpecialEnergyBarSlotItem>();

	public bool IsMorph;

	public bool ForceHideBottomLine;

	public float ForceEffectBasePercent = -1f;

	public bool OverrideColor;

	protected override void OnRegisterComponent()
	{
		SlotNum = Config.SlotNum;
		if (SlotNum == 0)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "槽型的能量条，分段数量不能为0", new ReadOnlySpan<(string, object)>(("id", (object)Config.Id)));
		}
		for (int i = 0; i <= SlotNum + 1; i++)
		{
			ComponentRegisterInfos.Add((i, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSlotItem_003Ed__9))]
	protected virtual UniTask InitSlotItem(UUIItem slotItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSlotItem_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.slotItem = slotItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSlotItem_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (Config == null)
		{
			return;
		}
		float effectBasePercent = ((ForceEffectBasePercent > 0f) ? ForceEffectBasePercent : effectBasePercents[SlotNum - 1]);
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.SetEffectBasePercent(effectBasePercent);
		}
		if (!OverrideColor && !string.IsNullOrEmpty(Config.EffectColor))
		{
			FColor color = FColor.FromHex(Config.EffectColor);
			FLinearColor color2 = new FLinearColor(ref color);
			FColor color3 = color;
			if (!string.IsNullOrEmpty(Config.PointColor))
			{
				color3 = FColor.FromHex(Config.PointColor);
			}
			foreach (SpecialEnergyBarSlotItem slotItem2 in SlotItemList)
			{
				slotItem2.SetBarColor(in color);
				slotItem2.SetPointColor(in color3);
				slotItem2.SetFullEffectColor(in color2, IsMorph);
			}
		}
		bool uIActive = true;
		if (ForceHideBottomLine)
		{
			uIActive = false;
		}
		else if (IsMorph && !string.IsNullOrEmpty(Config?.IconPath))
		{
			uIActive = false;
		}
		UUIItem? item = GetItem(SlotNum + 1);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		RefreshBarPercent(isStart: true);
	}

	protected virtual void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SlotItemList[i].UpdatePercent(curPercent * (float)SlotNum - (float)i, keyEnable);
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	protected override void OnKeyEnableChanged()
	{
		RefreshBarPercent();
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.Tick(delta);
		}
	}

	public override void ReplaceFullEffect(UNiagaraSystem niagara)
	{
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.ReplaceFullEffect(niagara);
		}
	}

	public override void RevertFullEffect()
	{
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.RevertFullEffect();
		}
	}

	public void UpdateFullEffectOffsetBySlotWidth()
	{
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.SetFullEffectOffsetX(slotItem.GetRootItem().Width / 2f);
		}
	}

	public void SetCustomEffectBasePercent(float effectBasePercent)
	{
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.SetEffectBasePercent(effectBasePercent);
		}
	}

	public void SetFullEffectVisible(int index, bool visible)
	{
		ListExtensions.GetValueOrDefault<SpecialEnergyBarSlotItem>((IReadOnlyList<SpecialEnergyBarSlotItem>)SlotItemList, index)?.SetFullEffectVisible(visible);
	}

	public void SetUseEffectMode(EUseEffectMode mode)
	{
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.SetUseEffectMode(mode);
		}
	}

	public UUIItem? GetKeyItem()
	{
		return GetItem(SlotNum);
	}
}
