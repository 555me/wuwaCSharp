using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameBadgeCollectView : DiceGameCollectTabViewBase
{
	private enum EComponents
	{
		ItemScroll,
		HeaderTemplate,
		ItemTemplate,
		DetailsRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBadgeCollectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBadgeCollectView diceGameBadgeCollectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameBadgeCollectView.Items = new MultiTemplateScrollView(diceGameBadgeCollectView.GetMultiTemplateScrollViewComponent(0));
					diceGameBadgeCollectView.Details = new DiceGameDiceTipsPanel();
					UniTask val = diceGameBadgeCollectView.Details.CreateThenShowByActorAsync(((UActorComponent)diceGameBadgeCollectView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private MultiTemplateScrollView? Items;

	private DiceGameDiceTipsPanel? Details;

	private readonly List<DiceGameDiceCollectTemplateData> ItemData = new List<DiceGameDiceCollectTemplateData>();

	private readonly Dictionary<int, int> ItemIndexById = new Dictionary<int, int>();

	private int SelectedItemId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void Refresh(int activityId, DiceGameViewData? snapshot)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> unlocked = new HashSet<int>();
		if (snapshot != null)
		{
			unlocked.UnionWith(snapshot.UnlockBadgeConfig);
		}
		List<DiceGameBadge> list = new List<DiceGameBadge>(DiceGameConfig.Instance.GetAllBadges());
		list.Sort((DiceGameBadge left, DiceGameBadge right) =>
		{
			int num = left.CategoryId.CompareTo(right.CategoryId);
			if (num != 0)
			{
				return num;
			}
			int num2 = unlocked.Contains(right.Id).CompareTo(unlocked.Contains(left.Id));
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = right.Rarity.CompareTo(left.Rarity);
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = left.SortIndex.CompareTo(right.SortIndex);
			return (num4 != 0) ? num4 : left.Id.CompareTo(right.Id);
		});
		Dictionary<int, DiceGameCollectHeaderTemplateData> headers = new Dictionary<int, DiceGameCollectHeaderTemplateData>();
		List<IMultiTemplateGridData> list2 = new List<IMultiTemplateGridData>();
		ItemData.Clear();
		ItemIndexById.Clear();
		foreach (DiceGameBadge item in list)
		{
			DiceGameBadge current = item;
			if (current.CategoryId != 0)
			{
				DiceGameDiceCollectTemplateData diceGameDiceCollectTemplateData = new DiceGameDiceCollectTemplateData
				{
					Data = new DiceGameDiceCollectData(current.Id, current.Name, unlocked.Contains(current.Id), 0, current.Id == SelectedItemId, SelectItem, DiceGameCollectItemKind.Badge, activityId)
				};
				ItemIndexById[current.Id] = ItemData.Count;
				ItemData.Add(diceGameDiceCollectTemplateData);
				diceGameDiceCollectTemplateData.ScrollIndex = AddCategoryItem(list2, headers, current.CategoryId, diceGameDiceCollectTemplateData.Data.Unlocked, diceGameDiceCollectTemplateData);
			}
		}
		if (!ItemIndexById.ContainsKey(SelectedItemId))
		{
			SelectedItemId = ((ItemData.Count > 0) ? ItemData[0].Data.Id : 0);
		}
		foreach (DiceGameDiceCollectTemplateData itemDatum in ItemData)
		{
			itemDatum.Data = itemDatum.Data with
			{
				IsSelected = (itemDatum.Data.Id == SelectedItemId)
			};
		}
		Items?.RefreshByData(new MultiTemplateScrollViewRefreshContext(list2));
		RefreshDetails(SelectedItemId);
	}

	private void SelectItem(int itemId)
	{
		if (SelectedItemId != itemId)
		{
			int selectedItemId = SelectedItemId;
			SelectedItemId = itemId;
			RefreshSelectedItem(selectedItemId, isSelected: false);
			RefreshSelectedItem(itemId, isSelected: true);
			RefreshDetails(itemId);
			PlayItemSwitchSequence();
		}
	}

	private void RefreshSelectedItem(int itemId, bool isSelected)
	{
		if (ItemIndexById.TryGetValue(itemId, out var value))
		{
			DiceGameDiceCollectTemplateData diceGameDiceCollectTemplateData = ItemData[value];
			diceGameDiceCollectTemplateData.Data = diceGameDiceCollectTemplateData.Data with
			{
				IsSelected = isSelected
			};
			Items?.RefreshProxyByData(diceGameDiceCollectTemplateData.ScrollIndex, diceGameDiceCollectTemplateData);
		}
	}

	private void RefreshDetails(int itemId)
	{
		if (!ItemIndexById.TryGetValue(itemId, out var value))
		{
			DiceGameDiceTipsPanel? details = Details;
			if (details != null)
			{
				UUIItem? rootItem = details.GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetUIActive(false);
				}
			}
			return;
		}
		DiceGameDiceCollectData data = ItemData[value].Data;
		DiceGameDiceTipsPanel? details2 = Details;
		if (details2 != null)
		{
			UUIItem? rootItem2 = details2.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(true);
			}
		}
		Details?.Refresh(new DiceGameTipItem(data.Id, (DiceGameMatchUnitType)2, EDiceGameTipsSource.Collection, IsCore: false, 0, null, null, data.Unlocked));
	}
}
