using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarPointGraduate : SpecialEnergyBarBase
{
	private enum EChildType
	{
		SlotItem,
		PointItem,
		GraduateItem,
		KeyContainerItem,
		BottomDescItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitPointItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarPointGraduate _003C_003E4__this;

		public UUIItem pointItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarPointGraduate specialEnergyBarPointGraduate = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				if (specialEnergyBarPointGraduate.NeedInitPoint)
				{
					specialEnergyBarPointGraduate.PointItem = new SpecialEnergyBarPointItem();
					specialEnergyBarPointGraduate.PointItem.InitPrefabInfo(41, 9f);
					UniTask val2 = specialEnergyBarPointGraduate.PointItem.CreateThenShowByResourceIdAsync("UiItem_EnergyBarPoint", pointItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPointItem_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_00a1:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSlotItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarPointGraduate _003C_003E4__this;

		public UUIItem slotItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarPointGraduate specialEnergyBarPointGraduate = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				if (specialEnergyBarPointGraduate.NeedInitSlot)
				{
					specialEnergyBarPointGraduate.SlotItem = new SpecialEnergyBarSlotItem();
					UniTask val2 = specialEnergyBarPointGraduate.SlotItem.CreateThenShowByResourceIdAsync("UiItem_EnergyBarSlot", slotItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSlotItem_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarPointGraduate _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarPointGraduate specialEnergyBarPointGraduate = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						specialEnergyBarPointGraduate.InitSlotItem(specialEnergyBarPointGraduate.GetItem(0)),
						specialEnergyBarPointGraduate.InitPointItem(specialEnergyBarPointGraduate.GetItem(1)),
						specialEnergyBarPointGraduate.InitNumItem(specialEnergyBarPointGraduate.GetItem(3)),
						specialEnergyBarPointGraduate.InitKeyItem(specialEnergyBarPointGraduate.GetItem(3))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				SpecialEnergyBarNumItem? numItem = specialEnergyBarPointGraduate.NumItem;
				if (numItem != null)
				{
					numItem.GetRootItem().SetHierarchyIndex(0);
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

	private const int POINT_NUM = 41;

	private const float POINT_WIDTH = 9f;

	private const float TOTAL_WIDTH = 369f;

	protected SpecialEnergyBarSlotItem? SlotItem;

	protected SpecialEnergyBarPointItem? PointItem;

	protected List<UUIItem> GraduateItemList = new List<UUIItem>();

	protected bool IsKeyEnable;

	protected float LastPercent;

	protected bool NeedInitSlot = true;

	protected bool NeedInitPoint = true;

	public bool IsMorph;

	protected override void OnInitData()
	{
		LastPercent = PercentMachine.GetCurPercent();
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSlotItem_003Ed__15))]
	protected UniTask InitSlotItem(UUIItem slotItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSlotItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.slotItem = slotItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSlotItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPointItem_003Ed__16))]
	protected UniTask InitPointItem(UUIItem pointItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPointItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pointItem = pointItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPointItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (Config == null)
		{
			return;
		}
		if (Config.EffectColor != null)
		{
			FColor color = FColor.FromHex(Config.EffectColor);
			FLinearColor color2 = new FLinearColor(ref color);
			FColor color3 = color;
			if (Config.PointColor != null)
			{
				color3 = FColor.FromHex(Config.PointColor);
			}
			PointItem?.SetFullEffectColor(in color2);
			SlotItem?.SetBarColor(in color);
			SlotItem?.SetPointColor(in color3);
			SlotItem?.SetFullEffectColor(in color2);
		}
		UUIItem item = GetItem(2);
		GraduateItemList.Add(item);
		int num = Config.SlotNum - 1;
		if (num > 1)
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			UUIItem parentAsUIItem = item.GetParentAsUIItem();
			for (int i = 1; i < num; i++)
			{
				AActor val = LguiUtil.Instance.DuplicateActor(owner, (USceneComponent?)(object)parentAsUIItem);
				List<UUIItem> graduateItemList = GraduateItemList;
				UActorComponent componentByClass = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				graduateItemList.Add((UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null));
			}
		}
		else
		{
			item.SetUIActive(num > 0);
		}
		for (int j = 0; j < num; j++)
		{
			SetGraduateItemOffset(j, Config.ExtraFloatParams[j]);
		}
		GetItem(4).SetUIActive(!IsMorph);
		RefreshBarPercent(isStart: true);
	}

	public void SetGraduateItemOffset(int index, float percent)
	{
		UUIItem valueOrDefault = ListExtensions.GetValueOrDefault<UUIItem>((IReadOnlyList<UUIItem>)GraduateItemList, index);
		if (valueOrDefault != null)
		{
			valueOrDefault.SetAnchorOffsetX(369f * (percent - 0.5f));
		}
	}

	protected virtual void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		bool changeVisible = false;
		if (IsKeyEnable != keyEnable)
		{
			IsKeyEnable = keyEnable;
			changeVisible = true;
		}
		SlotItem?.UpdatePercentWithVisible(curPercent, !keyEnable, changeVisible, isStart, LastPercent);
		PointItem?.UpdatePercentWithVisible(curPercent, keyEnable, changeVisible, isStart);
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
		LastPercent = curPercent;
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
		PointItem?.Tick(delta);
		SlotItem?.Tick(delta);
	}

	public override void ReplaceFullEffect(UNiagaraSystem niagara)
	{
		PointItem.ReplaceFullEffect(niagara);
		SlotItem.ReplaceFullEffect(niagara);
	}
}
