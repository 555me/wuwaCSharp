using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Overview;

public class KurotatoWeaponOverviewTabView : UiTabViewBase
{
	private enum EComponents
	{
		MultiTemplateScrollViewInfo,
		PanelTitle,
		PanelItem,
		PanelEmpty,
		ItemBase,
		TipItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateWeaponTipAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoWeaponOverviewTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoWeaponOverviewTabView kurotatoWeaponOverviewTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoWeaponOverviewTabView.ItemTip.IsOutside = kurotatoWeaponOverviewTabView.ExtraParams is KurotatoInstInfo;
					UniTask val = kurotatoWeaponOverviewTabView.ItemTip.CreateThenShowByActorAsync(((UActorComponent)kurotatoWeaponOverviewTabView.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateWeaponTipAsync_003Ed__10>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoWeaponOverviewTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoWeaponOverviewTabView kurotatoWeaponOverviewTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[1] { kurotatoWeaponOverviewTabView.CreateWeaponTipAsync() });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				kurotatoWeaponOverviewTabView.CreateItemMultiTemplateScrollViewAsync();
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

	private EKurotatoCardType SelectedType;

	private int SelectedId;

	private int? SelectedPreWaveDealtDamage;

	private WeaponGridItem? SelectedItem;

	private readonly KurotatoItemInfoTipPanel ItemTip = new KurotatoItemInfoTipPanel();

	private MultiTemplateScrollView? ItemMultiTemplateScrollView;

	private readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateWeaponTipAsync_003Ed__10))]
	private UniTask CreateWeaponTipAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateWeaponTipAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateWeaponTipAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateItemMultiTemplateScrollViewAsync()
	{
		ItemMultiTemplateScrollView = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(0));
		object? extraParams = ExtraParams;
		KurotatoInstInfo saveInstInfo = (KurotatoInstInfo)((extraParams is KurotatoInstInfo) ? extraParams : null);
		InitScrollViewData(saveInstInfo);
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(ScrollDataList);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
		ItemMultiTemplateScrollView.RefreshByData(multiTemplateScrollViewRefreshContext);
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		GetTabBehavior<UiTabSequence>()?.PlaySequence("Switch");
		if (ItemMultiTemplateScrollView != null)
		{
			object? extraParams = ExtraParams;
			KurotatoInstInfo saveInstInfo = (KurotatoInstInfo)((extraParams is KurotatoInstInfo) ? extraParams : null);
			SelectedItem?.SetSelected(selected: false);
			SelectedId = 0;
			SelectedItem = null;
			InitScrollViewData(saveInstInfo);
			MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(ScrollDataList);
			multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
			ItemMultiTemplateScrollView.RefreshByData(multiTemplateScrollViewRefreshContext);
			RefreshItemTip();
			RefreshSelectItem();
		}
	}

	private void InitScrollViewData(KurotatoInstInfo? saveInstInfo)
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig kurotatoConfig = KurotatoConfig.Instance;
		KurotatoModel instance = KurotatoModel.Instance;
		ScrollDataList.Clear();
		bool flag = false;
		Dictionary<int, int> itemQuality = new Dictionary<int, int>();
		List<IKurotatoItemData> list;
		KurotatoItem valueOrDefault;
		if (saveInstInfo != null)
		{
			KurotatoItemPanelPbData itemPanelPbData = saveInstInfo.ItemPanelPbData;
			RepeatedField<KurotatoItemPbData> obj = ((itemPanelPbData != null) ? itemPanelPbData.ItemPbDatas : null) ?? new RepeatedField<KurotatoItemPbData>();
			list = new List<IKurotatoItemData>();
			foreach (KurotatoItemPbData item in obj)
			{
				Nullable itemConfigByItemId = kurotatoConfig.GetItemConfigByItemId(item.ItemId);
				if (itemConfigByItemId.HasValue)
				{
					valueOrDefault = itemConfigByItemId.GetValueOrDefault();
					if (valueOrDefault.Type == 2)
					{
						list.Add(new KurotatoItemData
						{
							ItemId = item.ItemId,
							Count = item.Count
						});
					}
				}
			}
		}
		else
		{
			list = new List<IKurotatoItemData>();
			foreach (IKurotatoItemData holdItemDatum in instance.GetHoldItemData())
			{
				Nullable itemConfigByItemId = kurotatoConfig.GetItemConfigByItemId(holdItemDatum.ItemId);
				if (itemConfigByItemId.HasValue)
				{
					valueOrDefault = itemConfigByItemId.GetValueOrDefault();
					if (valueOrDefault.Type == 2)
					{
						list.Add(holdItemDatum);
					}
				}
			}
		}
		List<IKurotatoWeaponData> list2;
		if (saveInstInfo != null)
		{
			KurotatoWeaponPanelPbData weaponPanelPbData = saveInstInfo.WeaponPanelPbData;
			RepeatedField<KurotatoWeaponPbData> obj2 = ((weaponPanelPbData != null) ? weaponPanelPbData.WeaponPbDatas : null) ?? new RepeatedField<KurotatoWeaponPbData>();
			list2 = new List<IKurotatoWeaponData>();
			foreach (KurotatoWeaponPbData item2 in obj2)
			{
				list2.Add(new KurotatoWeaponData
				{
					WeaponId = item2.WeaponId,
					IncId = item2.IncId,
					SellPrice = item2.SellPrice,
					PreWaveDealtDamage = item2.PreWaveDealtDamage
				});
			}
		}
		else
		{
			list2 = new List<IKurotatoWeaponData>(instance.GetHoldWeaponData());
		}
		list.Sort((IKurotatoItemData a, IKurotatoItemData b) =>
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			KurotatoItem value;
			if (!itemQuality.ContainsKey(a.ItemId))
			{
				Dictionary<int, int> dictionary = itemQuality;
				int itemId = a.ItemId;
				value = kurotatoConfig.GetItemConfigByItemId(a.ItemId).Value;
				dictionary[itemId] = value.Quality;
			}
			if (!itemQuality.ContainsKey(b.ItemId))
			{
				Dictionary<int, int> dictionary2 = itemQuality;
				int itemId2 = b.ItemId;
				value = kurotatoConfig.GetItemConfigByItemId(b.ItemId).Value;
				dictionary2[itemId2] = value.Quality;
			}
			int valueOrDefault3 = itemQuality.GetValueOrDefault(a.ItemId, 0);
			return itemQuality.GetValueOrDefault(b.ItemId, 0) - valueOrDefault3;
		});
		Nullable activityConfig = instance.GetActivityConfig();
		int num;
		if (!activityConfig.HasValue)
		{
			num = list2.Count;
		}
		else
		{
			KurotatoActivityConfig valueOrDefault2 = activityConfig.GetValueOrDefault();
			num = valueOrDefault2.WeaponCount;
		}
		int num2 = num;
		GridTitleItemData gridTitleItemData = new GridTitleItemData();
		gridTitleItemData.Data = new GridTitleItemDataInner
		{
			Title = "Kurotato_prefabTilte_weapon",
			Num = $"{list2.Count}/{num2}"
		};
		ScrollDataList.Add(gridTitleItemData);
		foreach (IKurotatoWeaponData item3 in list2)
		{
			if (!flag)
			{
				flag = true;
				SelectedId = item3.IncId;
				SelectedType = EKurotatoCardType.Weapon;
				SelectedPreWaveDealtDamage = item3.PreWaveDealtDamage;
			}
			OverviewGridItemData overviewGridItemData = new OverviewGridItemData();
			overviewGridItemData.Data = new KurotatoMediumItemGridData
			{
				Type = EKurotatoCardType.Weapon,
				Id = item3.WeaponId,
				IncId = item3.IncId,
				Count = 1,
				PreWaveDealtDamage = item3.PreWaveDealtDamage
			};
			overviewGridItemData.OnClickCb = OnClickGridItem;
			overviewGridItemData.IsSelectedCb = IsGridDataSelected;
			ScrollDataList.Add(overviewGridItemData);
		}
		for (int num3 = list2.Count; num3 < num2; num3++)
		{
			OverviewGridItemData overviewGridItemData2 = new OverviewGridItemData();
			overviewGridItemData2.Data = new KurotatoMediumItemGridData
			{
				Type = EKurotatoCardType.None,
				Id = 0,
				IncId = 0,
				Count = 0
			};
			overviewGridItemData2.OnClickCb = OnClickGridItem;
			overviewGridItemData2.IsSelectedCb = IsGridDataSelected;
			ScrollDataList.Add(overviewGridItemData2);
		}
		GridTitleItemData gridTitleItemData2 = new GridTitleItemData();
		int num4 = 0;
		foreach (IKurotatoItemData item4 in list)
		{
			num4 += item4.Count;
		}
		gridTitleItemData2.Data = new GridTitleItemDataInner
		{
			Title = "Kurotato_prefabTilte_item",
			Num = num4.ToString()
		};
		ScrollDataList.Add(gridTitleItemData2);
		foreach (IKurotatoItemData item5 in list)
		{
			if (!flag)
			{
				flag = true;
				SelectedId = item5.ItemId;
				SelectedType = EKurotatoCardType.Item;
			}
			OverviewGridItemData overviewGridItemData3 = new OverviewGridItemData();
			overviewGridItemData3.Data = new KurotatoMediumItemGridData
			{
				Type = EKurotatoCardType.Item,
				Id = item5.ItemId,
				IncId = 0,
				Count = item5.Count
			};
			overviewGridItemData3.OnClickCb = OnClickGridItem;
			overviewGridItemData3.IsSelectedCb = IsGridDataSelected;
			ScrollDataList.Add(overviewGridItemData3);
		}
		if (list.Count <= 0)
		{
			ScrollDataList.Add(new OverviewEmptyGridData());
		}
	}

	protected override void OnStart()
	{
		RefreshItemTip();
		RefreshSelectItem();
	}

	private void RefreshSelectItem()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		SelectedItem = null;
		bool flag = false;
		for (int i = 0; i < ScrollDataList.Count; i++)
		{
			if (ScrollDataList[i] is OverviewGridItemData overviewGridItemData)
			{
				flag = true;
				if (IsGridDataSelected(overviewGridItemData.Data))
				{
					SelectedItem = ItemMultiTemplateScrollView?.GetProxyByGridIndex(i) as WeaponGridItem;
					break;
				}
			}
		}
		UUIItem val = ((ULGUIBehaviour)GetMultiTemplateScrollViewComponent(0)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(flag);
		}
		GetItem(3).SetUIActive(!flag);
	}

	private void RefreshItemTip()
	{
		if (SelectedId <= 0)
		{
			ItemTip.SetUiActive(visibility: false);
			return;
		}
		ItemTip.SetUiActive(visibility: true);
		if (ItemTip.IsOutside && SelectedType == EKurotatoCardType.Weapon)
		{
			foreach (IMultiTemplateGridData scrollData in ScrollDataList)
			{
				if (scrollData is OverviewGridItemData overviewGridItemData && overviewGridItemData.Data.IncId == SelectedId)
				{
					SelectedPreWaveDealtDamage = overviewGridItemData.Data.PreWaveDealtDamage;
					ItemTip.Refresh(SelectedType, overviewGridItemData.Data.Id, tipShowLeft: true, showBuildInfo: false, SelectedPreWaveDealtDamage);
					break;
				}
			}
			return;
		}
		ItemTip.Refresh(SelectedType, SelectedId, tipShowLeft: true, showBuildInfo: false, SelectedPreWaveDealtDamage);
	}

	private bool IsGridDataSelected(IKurotatoMediumItemGridData data)
	{
		if (SelectedType != data.Type)
		{
			return false;
		}
		if (data.Type == EKurotatoCardType.Weapon)
		{
			return SelectedId == data.IncId;
		}
		return SelectedId == data.Id;
	}

	private void OnClickGridItem(WeaponGridItem item, bool selected)
	{
		if (!selected)
		{
			return;
		}
		IKurotatoMediumItemGridData data = item.Data;
		if (data.Type == EKurotatoCardType.None)
		{
			return;
		}
		for (int i = 0; i < ScrollDataList.Count; i++)
		{
			if (ItemMultiTemplateScrollView?.GetProxyByGridIndex(i) is WeaponGridItem weaponGridItem && IsGridDataSelected(weaponGridItem.Data))
			{
				weaponGridItem.SetSelected(selected: false);
				break;
			}
		}
		SelectedType = data.Type;
		if (data.Type == EKurotatoCardType.Weapon)
		{
			SelectedId = data.IncId;
			SelectedPreWaveDealtDamage = data.PreWaveDealtDamage;
		}
		else
		{
			SelectedId = data.Id;
			SelectedPreWaveDealtDamage = null;
		}
		SelectedItem = item;
		item.SetSelected(selected: true);
		RefreshItemTip();
	}
}
