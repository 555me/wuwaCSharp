using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseLevelRewardItem : GridProxyAbstract<ITrapDefenseLevelRewardItemData>
{
	private class EChildType
	{
		public const int TextTitle = 0;

		public const int ItemTalentRoot = 1;

		public const int TextTalent = 2;

		public const int LayoutMachineReward = 3;

		public const int ItemMachineReward = 4;

		public const int LayoutBdReward = 5;

		public const int ItemBdReward = 6;

		public const int ItemFinish = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseLevelRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseLevelRewardItem trapDefenseLevelRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)trapDefenseLevelRewardItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				UUILayoutBase layoutBase = trapDefenseLevelRewardItem.GetLayoutBase(5);
				UUIItem? item = trapDefenseLevelRewardItem.GetItem(6);
				AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				AUIBaseActor gridActor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
				trapDefenseLevelRewardItem.LayoutBdReward = new GenericLayout<TrapDefenseResultBdUnlockItem, ITrapDefenseResultUnlockInfo>(layoutBase, trapDefenseLevelRewardItem.CreateItemBdReward, gridActor);
				UUILayoutBase layoutBase2 = trapDefenseLevelRewardItem.GetLayoutBase(3);
				UUIItem? item2 = trapDefenseLevelRewardItem.GetItem(4);
				AActor obj2 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
				AUIBaseActor gridActor2 = (AUIBaseActor)(object)((obj2 is AUIBaseActor) ? obj2 : null);
				trapDefenseLevelRewardItem.LayoutMachineReward = new GenericLayout<TrapDefenseResultOrganUnlockItem, ITrapDefenseResultUnlockInfo>(layoutBase2, trapDefenseLevelRewardItem.CreateItemMachineReward, gridActor2);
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

	public ITrapDefenseLevelRewardItemData ItemData;

	public Action<ITrapDefenseLevelRewardItemData>? ClickCallBack;

	public GenericLayout<TrapDefenseResultOrganUnlockItem, ITrapDefenseResultUnlockInfo> LayoutMachineReward;

	public GenericLayout<TrapDefenseResultBdUnlockItem, ITrapDefenseResultUnlockInfo> LayoutBdReward;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUILayoutBase));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUILayoutBase));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(ITrapDefenseLevelRewardItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		switch (data.ItemType)
		{
		case ETrapDefenseLevelRewardItemType.Talent:
			UpdateTalent();
			break;
		case ETrapDefenseLevelRewardItemType.Machine:
			UpdateMachine();
			break;
		case ETrapDefenseLevelRewardItemType.BdBuff:
			UpdateBdBuff();
			break;
		}
	}

	private void SetTalentShow(bool show)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(show);
		}
	}

	private void SetTitleKey(string key)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(key);
		}
	}

	public void UpdateTalent()
	{
		SetTalentShow(show: true);
		LayoutBdReward.SetActive(bActive: false);
		LayoutMachineReward.SetActive(bActive: false);
		SetTitleKey(ItemData.TypeNameKey.ToString());
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(ItemData.LevelData.Config.RewardMoneyCount.ToString(), true);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(ItemData.LevelData.IsPassed);
		}
	}

	public void UpdateMachine()
	{
		LayoutMachineReward.SetActive(bActive: true);
		SetTalentShow(show: false);
		LayoutBdReward.SetActive(bActive: false);
		SetTitleKey(ItemData.TypeNameKey.ToString());
		LayoutMachineReward.RefreshByData(ItemData.LevelData.GetRewardShowListMachineData());
	}

	public void UpdateBdBuff()
	{
		LayoutBdReward.SetActive(bActive: true);
		SetTalentShow(show: false);
		LayoutMachineReward.SetActive(bActive: false);
		SetTitleKey(ItemData.TypeNameKey.ToString());
		LayoutBdReward.RefreshByData(ItemData.LevelData.GetRewardShowListBdBuffData());
	}

	public TrapDefenseResultBdUnlockItem CreateItemBdReward()
	{
		return new TrapDefenseResultBdUnlockItem();
	}

	public TrapDefenseResultOrganUnlockItem CreateItemMachineReward()
	{
		return new TrapDefenseResultOrganUnlockItem();
	}
}
