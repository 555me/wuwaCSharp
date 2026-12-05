using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadIconEnergyBarFuLuoLuo : HeadIconEnergyBarBase
{
	private enum EChildType
	{
		SlotItem1,
		SlotItem2,
		SlotItem3,
		SlotItem4,
		SlotItem5,
		SlotItem6
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HeadIconEnergyBarFuLuoLuo _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HeadIconEnergyBarFuLuoLuo headIconEnergyBarFuLuoLuo = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask[] array = new UniTask[6];
					for (int i = 0; i < 6; i++)
					{
						UUIItem item = headIconEnergyBarFuLuoLuo.GetItem(i);
						headIconEnergyBarFuLuoLuo.SlotItemList[i] = item;
						HeadIconEnergyBarFuLuoLuoNoteItem headIconEnergyBarFuLuoLuoNoteItem = new HeadIconEnergyBarFuLuoLuoNoteItem();
						headIconEnergyBarFuLuoLuo.NoteItemList[i] = headIconEnergyBarFuLuoLuoNoteItem;
						array[i] = headIconEnergyBarFuLuoLuoNoteItem.CreateThenShowByPathAsync("/Game/Aki/UI/UIResources/UiFight/Prefabs/EnergyBar/UiItem_BarFuLuoLuoAPoint.UiItem_BarFuLuoLuoAPoint", item);
					}
					UniTask val = UniTask.WhenAll(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private const int SPECIAL_ENERGY_COUNT = 6;

	private static readonly int BurstTag = GameplayTagDefine.EGameplayTagId["角色.R2T1FuluoluoMd10011.状态标识.大招状态"];

	private const string NOTE_ITEM_PATH = "/Game/Aki/UI/UIResources/UiFight/Prefabs/EnergyBar/UiItem_BarFuLuoLuoAPoint.UiItem_BarFuLuoLuoAPoint";

	private readonly UUIItem[] SlotItemList = new UUIItem[6];

	private readonly HeadIconEnergyBarFuLuoLuoNoteItem[] NoteItemList = new HeadIconEnergyBarFuLuoLuoNoteItem[6];

	private readonly int[] SpecialEnergyTypeList = new int[6];

	private double AttributeValue;

	private bool BurstState;

	private bool DirtyMark;

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
	}

	public override void Tick(float delta)
	{
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		SetBurstState(TagComponent?.HasTag(BurstTag) ?? false);
		RefreshAttribute();
		RefreshEnergy();
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(BurstTag, OnBurstTagChange);
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		RemoveListenTagAddOrRemove(BurstTag);
	}

	private void OnBurstTagChange(int tagId, bool tagExist)
	{
		SetBurstState(tagExist);
		RefreshEnergy();
	}

	protected override void OnAttributeChanged()
	{
		RefreshAttribute();
		RefreshEnergy();
	}

	private void RefreshAttribute()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		double num = AttributeComponent.GetCurrentValue(AttributeId);
		if (num != AttributeValue)
		{
			AttributeValue = num;
			DirtyMark = true;
		}
	}

	private void SetBurstState(bool state)
	{
		if (BurstState != state)
		{
			BurstState = state;
			DirtyMark = true;
		}
	}

	private void RefreshEnergy()
	{
		if (DirtyMark)
		{
			RefreshAllNoteItemEnergyType();
			DirtyMark = false;
		}
	}

	private void RefreshAllNoteItemEnergyType()
	{
		int num = 0;
		for (int i = 0; i < 6; i++)
		{
			int num2 = (6 - i - 1) * 2;
			int num3 = ((int)AttributeValue & (3 << num2)) >> num2;
			if (BurstState || num3 > 0)
			{
				SpecialEnergyTypeList[num] = num3;
				num++;
			}
		}
		for (int j = 0; j < NoteItemList.Length; j++)
		{
			HeadIconEnergyBarFuLuoLuoNoteItem obj = NoteItemList[j];
			int energyType = ((j < num) ? SpecialEnergyTypeList[j] : 0);
			obj.SetEnergyType(energyType);
		}
	}
}
