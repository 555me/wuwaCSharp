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

internal sealed class DiceGameWeatherCollectView : DiceGameCollectTabViewBase
{
	private enum EComponents
	{
		WeatherScroll,
		HeaderTemplate,
		WeatherTemplate,
		DetailsRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameWeatherCollectView _003C_003E4__this;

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
			DiceGameWeatherCollectView diceGameWeatherCollectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameWeatherCollectView.Items = new MultiTemplateScrollView(diceGameWeatherCollectView.GetMultiTemplateScrollViewComponent(0));
					diceGameWeatherCollectView.Details = new DiceGameDiceTipsPanel();
					UniTask val = diceGameWeatherCollectView.Details.CreateThenShowByActorAsync(((UActorComponent)diceGameWeatherCollectView.GetItem(3)).GetOwner());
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

	private MultiTemplateScrollView? Items;

	private DiceGameDiceTipsPanel? Details;

	private readonly List<DiceGameWeatherCollectTemplateData> ItemData = new List<DiceGameWeatherCollectTemplateData>();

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

	protected override void Refresh(int activityId, DiceGameViewData? snapshot)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> unlocked = new HashSet<int>();
		if (snapshot != null)
		{
			unlocked.UnionWith(snapshot.UnlockWeather);
		}
		List<DiceGameWeather> list = new List<DiceGameWeather>();
		foreach (DiceGameWeather weather in DiceGameConfig.Instance.GetWeathers(activityId))
		{
			DiceGameWeather current = weather;
			if (current.CategoryId != 0)
			{
				list.Add(current);
			}
		}
		list.Sort((DiceGameWeather left, DiceGameWeather right) =>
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
			int num3 = left.SortIndex.CompareTo(right.SortIndex);
			return (num3 != 0) ? num3 : left.Id.CompareTo(right.Id);
		});
		Dictionary<int, DiceGameCollectHeaderTemplateData> headers = new Dictionary<int, DiceGameCollectHeaderTemplateData>();
		List<IMultiTemplateGridData> list2 = new List<IMultiTemplateGridData>();
		ItemData.Clear();
		ItemIndexById.Clear();
		foreach (DiceGameWeather item in list)
		{
			DiceGameWeather current2 = item;
			bool unlocked2 = unlocked.Contains(current2.Id);
			DiceGameWeatherCollectTemplateData diceGameWeatherCollectTemplateData = new DiceGameWeatherCollectTemplateData
			{
				Data = new DiceGameWeatherCollectData(current2.Id, current2.Name, current2.Icon ?? string.Empty, unlocked2, IsSelected: false, SelectItem, activityId)
			};
			ItemIndexById[current2.Id] = ItemData.Count;
			ItemData.Add(diceGameWeatherCollectTemplateData);
			diceGameWeatherCollectTemplateData.ScrollIndex = AddCategoryItem(list2, headers, current2.CategoryId, unlocked2, diceGameWeatherCollectTemplateData);
		}
		if (!ItemIndexById.ContainsKey(SelectedItemId))
		{
			SelectedItemId = 0;
			if (ItemData.Count > 0)
			{
				SelectedItemId = ItemData[0].Data.Id;
			}
		}
		foreach (DiceGameWeatherCollectTemplateData itemDatum in ItemData)
		{
			itemDatum.Data = itemDatum.Data with
			{
				IsSelected = (itemDatum.Data.Id == SelectedItemId)
			};
		}
		Items?.RefreshByData(new MultiTemplateScrollViewRefreshContext(list2));
		RefreshDetails();
	}

	private void SelectItem(int itemId)
	{
		if (ItemIndexById.ContainsKey(itemId) && SelectedItemId != itemId)
		{
			int selectedItemId = SelectedItemId;
			SelectedItemId = itemId;
			RefreshSelectedItem(selectedItemId, isSelected: false);
			RefreshSelectedItem(itemId, isSelected: true);
			RefreshDetails();
			PlayItemSwitchSequence();
		}
	}

	private void RefreshSelectedItem(int itemId, bool isSelected)
	{
		if (ItemIndexById.TryGetValue(itemId, out var value))
		{
			DiceGameWeatherCollectTemplateData diceGameWeatherCollectTemplateData = ItemData[value];
			diceGameWeatherCollectTemplateData.Data = diceGameWeatherCollectTemplateData.Data with
			{
				IsSelected = isSelected
			};
			Items?.RefreshProxyByData(diceGameWeatherCollectTemplateData.ScrollIndex, diceGameWeatherCollectTemplateData);
		}
	}

	private void RefreshDetails()
	{
		if (!ItemIndexById.TryGetValue(SelectedItemId, out var value))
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
		DiceGameDiceTipsPanel? details2 = Details;
		if (details2 != null)
		{
			UUIItem? rootItem2 = details2.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(true);
			}
		}
		Details?.Refresh(new DiceGameTipItem(SelectedItemId, (DiceGameMatchUnitType)3, EDiceGameTipsSource.Collection, IsCore: false, 0, null, null, ItemData[value].Data.Unlocked));
	}
}
