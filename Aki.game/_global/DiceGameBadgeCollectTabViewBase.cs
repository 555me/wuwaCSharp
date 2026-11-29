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

internal abstract class DiceGameBadgeCollectTabViewBase : DiceGameCollectTabViewBase
{
	private enum EComponents
	{
		BadgeScroll,
		BadgeTemplate,
		DetailsRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBadgeCollectTabViewBase _003C_003E4__this;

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
			DiceGameBadgeCollectTabViewBase diceGameBadgeCollectTabViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameBadgeCollectTabViewBase.Items = new MultiTemplateScrollView(diceGameBadgeCollectTabViewBase.GetMultiTemplateScrollViewComponent(0));
					diceGameBadgeCollectTabViewBase.Details = new DiceGameDiceTipsPanel();
					UniTask val = diceGameBadgeCollectTabViewBase.Details.CreateThenShowByActorAsync(((UActorComponent)diceGameBadgeCollectTabViewBase.GetItem(2)).GetOwner());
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

	private readonly List<DiceGameBadgeCollectTemplateData> ItemData = new List<DiceGameBadgeCollectTemplateData>();

	private readonly Dictionary<int, int> ItemIndexById = new Dictionary<int, int>();

	private int SelectedItemId;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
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
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> unlockedCoreBadges = new HashSet<int>();
		if (snapshot != null)
		{
			unlockedCoreBadges.UnionWith(snapshot.UnlockCoreBadgeConfig);
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (snapshot != null)
		{
			foreach (DiceGameCoreBadgeSnapshot coreBadge in snapshot.CoreBadges)
			{
				dictionary[coreBadge.Id] = coreBadge.Level;
			}
		}
		Dictionary<int, DiceGameCollectHeaderTemplateData> headers = new Dictionary<int, DiceGameCollectHeaderTemplateData>();
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		ItemData.Clear();
		ItemIndexById.Clear();
		List<DiceGameCoreBadge> list2 = new List<DiceGameCoreBadge>(DiceGameConfig.Instance.GetCoreBadges(activityId));
		list2.Sort((DiceGameCoreBadge left, DiceGameCoreBadge right) =>
		{
			int num = left.CategoryId.CompareTo(right.CategoryId);
			if (num != 0)
			{
				return num;
			}
			int num2 = unlockedCoreBadges.Contains(right.Id).CompareTo(unlockedCoreBadges.Contains(left.Id));
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = left.SortIndex.CompareTo(right.SortIndex);
			return (num3 != 0) ? num3 : left.Id.CompareTo(right.Id);
		});
		foreach (DiceGameCoreBadge item in list2)
		{
			DiceGameCoreBadge current2 = item;
			if (current2.Obtainable && current2.CategoryId != 0)
			{
				dictionary.TryGetValue(current2.Id, out var value);
				DiceGameBadgeCollectTemplateData diceGameBadgeCollectTemplateData = new DiceGameBadgeCollectTemplateData
				{
					Data = new DiceGameBadgeCollectData(current2.Id, current2.Name, current2.Desc, unlockedCoreBadges.Contains(current2.Id), IsCore: true, value, current2.Id == SelectedItemId, SelectItem, activityId)
				};
				ItemIndexById[current2.Id] = ItemData.Count;
				ItemData.Add(diceGameBadgeCollectTemplateData);
				diceGameBadgeCollectTemplateData.ScrollIndex = AddCategoryItem(list, headers, current2.CategoryId, diceGameBadgeCollectTemplateData.Data.Unlocked, diceGameBadgeCollectTemplateData);
			}
		}
		if (!ItemIndexById.ContainsKey(SelectedItemId))
		{
			SelectedItemId = 0;
			if (ItemData.Count > 0)
			{
				SelectedItemId = ItemData[0].Data.Id;
			}
		}
		foreach (DiceGameBadgeCollectTemplateData itemDatum in ItemData)
		{
			itemDatum.Data = itemDatum.Data with
			{
				IsSelected = (itemDatum.Data.Id == SelectedItemId)
			};
		}
		Items?.RefreshByData(new MultiTemplateScrollViewRefreshContext(list));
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
			DiceGameBadgeCollectTemplateData diceGameBadgeCollectTemplateData = ItemData[value];
			diceGameBadgeCollectTemplateData.Data = diceGameBadgeCollectTemplateData.Data with
			{
				IsSelected = isSelected
			};
			Items?.RefreshProxyByData(diceGameBadgeCollectTemplateData.ScrollIndex, diceGameBadgeCollectTemplateData);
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
		DiceGameBadgeCollectData data = ItemData[value].Data;
		DiceGameDiceTipsPanel? details2 = Details;
		if (details2 != null)
		{
			UUIItem? rootItem2 = details2.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(true);
			}
		}
		Details?.Refresh(new DiceGameTipItem(data.Id, (DiceGameMatchUnitType)2, EDiceGameTipsSource.Collection, data.IsCore, data.Level, null, null, data.Unlocked));
	}
}
