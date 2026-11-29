using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarPointSlot : SpecialEnergyBarBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSlotItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarPointSlot _003C_003E4__this;

		public UUIItem slotItem;

		private SpecialEnergyBarPointItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarPointSlot specialEnergyBarPointSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Citem_003E5__2 = new SpecialEnergyBarPointItem();
					_003Citem_003E5__2.InitPrefabInfo(specialEnergyBarPointSlot.ResolvedSlotPointNum, specialEnergyBarPointSlot.PointWidth);
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)slotItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSlotItem_003Ed__14>(ref val2, ref this);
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
				specialEnergyBarPointSlot.SlotItemList.Add(_003Citem_003E5__2);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarPointSlot _003C_003E4__this;

		private int _003Ci_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarPointSlot specialEnergyBarPointSlot = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (num != 1)
					{
						_003Ci_003E5__2 = 0;
						goto IL_009d;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0084;
				IL_009d:
				UniTask val2;
				if (_003Ci_003E5__2 < specialEnergyBarPointSlot.SlotNum)
				{
					val2 = specialEnergyBarPointSlot.InitSlotItem(specialEnergyBarPointSlot.GetItem(_003Ci_003E5__2));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				val2 = specialEnergyBarPointSlot.InitKeyItem(specialEnergyBarPointSlot.GetItem(specialEnergyBarPointSlot.SlotNum));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_010e;
				IL_010e:
				val.GetResult();
				goto end_IL_000e;
				IL_0084:
				val.GetResult();
				_003Ci_003E5__2++;
				goto IL_009d;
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

	private const int TOTAL_POINT_NUM = 41;

	[StaticVariableRuleIgnore]
	private static readonly int[] DefaultSlotPointNums = new int[6] { 41, 20, 13, 9, 7, 6 };

	protected int SlotNum;

	protected readonly List<SpecialEnergyBarPointItem> SlotItemList = new List<SpecialEnergyBarPointItem>();

	public int SlotPointNum;

	public float PointWidth = 9f;

	public bool PlayPointEffect = true;

	public float ForceEffectBasePercent = -1f;

	public bool ForceHideBottomLine;

	public bool OverrideColor;

	private int ResolvedSlotPointNum
	{
		get
		{
			if (SlotPointNum <= 0)
			{
				return DefaultSlotPointNums[SlotNum - 1];
			}
			return SlotPointNum;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>();
		SlotNum = Config.SlotNum;
		if (SlotNum <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", Config.Id);
			buffer[1] = ("SlotNum", SlotNum);
			instance.Error((ELogModule)35, (ELogAuthor)18, "点槽型能量条的分段数量必须大于0", (ReadOnlySpan<(string, object)>)buffer);
		}
		for (int i = 0; i <= SlotNum + 1; i++)
		{
			ComponentRegisterInfos.Add((i, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSlotItem_003Ed__14))]
	protected virtual UniTask InitSlotItem(UUIItem slotItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSlotItem_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.slotItem = slotItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSlotItem_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (Config == null)
		{
			return;
		}
		float effectBasePercent = ((ForceEffectBasePercent > 0f) ? ForceEffectBasePercent : ((float)ResolvedSlotPointNum / 41f));
		foreach (SpecialEnergyBarPointItem slotItem in SlotItemList)
		{
			slotItem.SetEffectBasePercent(effectBasePercent);
		}
		if (!OverrideColor && !string.IsNullOrEmpty(Config.EffectColor))
		{
			FColor val = FColor.FromHex(Config.EffectColor);
			FLinearColor color = new FLinearColor(ref val);
			foreach (SpecialEnergyBarPointItem slotItem2 in SlotItemList)
			{
				slotItem2.SetFullEffectColor(in color);
			}
		}
		UUIItem? item = GetItem(SlotNum + 1);
		if (item != null)
		{
			item.SetUIActive(!ForceHideBottomLine);
		}
		RefreshBarPercent(isStart: true);
	}

	protected virtual void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			float percent = Math.Clamp(curPercent * (float)SlotNum - (float)i, 0f, 1f);
			SlotItemList[i].UpdatePercent(percent, PlayPointEffect && !isStart);
		}
		KeyItem?.RefreshKeyEnable(GetKeyEnable(), isStart);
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
		foreach (SpecialEnergyBarPointItem slotItem in SlotItemList)
		{
			slotItem.Tick(delta);
		}
	}

	public override void ReplaceFullEffect(UNiagaraSystem niagara)
	{
		foreach (SpecialEnergyBarPointItem slotItem in SlotItemList)
		{
			slotItem.ReplaceFullEffect(niagara);
		}
	}

	public override void RevertFullEffect()
	{
		foreach (SpecialEnergyBarPointItem slotItem in SlotItemList)
		{
			slotItem.ResetFullEffect();
		}
	}

	public UUIItem? GetKeyItem()
	{
		return GetItem(SlotNum);
	}
}
