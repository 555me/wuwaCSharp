using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGameShopView : RoverlikeActionViewBase
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int BtnFunctionTitle = 1;

		public const int ItemInfo = 2;

		public const int ShopScrollView = 3;

		public const int ItemShopGroup = 4;

		public const int ItemRefresh = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeGameShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeGameShopView roverlikeGameShopView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01cc;
					}
					roverlikeGameShopView.CaptionItem = new PopupCaptionItem(roverlikeGameShopView.GetItem(0));
					roverlikeGameShopView.InfoPanel = new RoverlikeGameShopInfoItem();
					roverlikeGameShopView.RefreshBtn = new RoverlikeGameShopRefreshItem();
					roverlikeGameShopView.ShopScrollView = new GenericScrollViewNew<RoverlikeGameShopGroupItem, IRoverlikeGameShopGroupData>(roverlikeGameShopView.GetScrollViewWithScrollbar(3), roverlikeGameShopView.CreateShopGroupItem);
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						roverlikeGameShopView.InfoPanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeGameShopView.GetItem(2)).GetOwner()),
						roverlikeGameShopView.RefreshBtn.CreateThenShowByActorAsync(((UActorComponent)roverlikeGameShopView.GetItem(5)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
				if (currentActivityData != null)
				{
					Nullable paramConfig = currentActivityData.GetParamConfig();
					int insideCurrencyItemId;
					if (!paramConfig.HasValue)
					{
						insideCurrencyItemId = 0;
					}
					else
					{
						RoverRogueActivity valueOrDefault = paramConfig.GetValueOrDefault();
						insideCurrencyItemId = valueOrDefault.InsideCurrencyItemId;
					}
					roverlikeGameShopView.InsideCurrencyItemId = insideCurrencyItemId;
				}
				roverlikeGameShopView.CaptionItem.SetCloseCallBack(roverlikeGameShopView.OnClickClose);
				if (roverlikeGameShopView.InsideCurrencyItemId > 0)
				{
					val2 = roverlikeGameShopView.CaptionItem.SetCurrencyItemList(new int[1] { roverlikeGameShopView.InsideCurrencyItemId });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_01cc;
				}
				goto IL_01d3;
				IL_01d3:
				roverlikeGameShopView.InfoPanel.SetCurrencyContext(roverlikeGameShopView.InsideCurrencyItemId);
				roverlikeGameShopView.InfoPanel.BindOnConfirm(roverlikeGameShopView.OnConfirmBuy);
				roverlikeGameShopView.RefreshBtn.BindOnRefresh(roverlikeGameShopView.OnRefreshShop);
				goto end_IL_000e;
				IL_01cc:
				val.GetResult();
				goto IL_01d3;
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

	private PopupCaptionItem? CaptionItem;

	private RoverlikeGameShopInfoItem? InfoPanel;

	private RoverlikeGameShopRefreshItem? RefreshBtn;

	private GenericScrollViewNew<RoverlikeGameShopGroupItem, IRoverlikeGameShopGroupData>? ShopScrollView;

	private RoverRogueShopSnapshot? CurrentSnapshot;

	private int SelectedIncId;

	private ERoverlikeGameShopItemType? SelectedGroupType;

	private int InsideCurrencyItemId;

	public RoverlikeGameShopView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBtnFunctionTitle));
		BtnBindInfo = list2;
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
		object? openParam = OpenParam;
		RoverRogueShopSnapshot val = (RoverRogueShopSnapshot)((openParam is RoverRogueShopSnapshot) ? openParam : null);
		if (val != null)
		{
			RefreshBySnapshot(val);
			EventSystem.Instance.Add<RoverRogueShopSnapshot>(EEventName.RoverlikeShopInfoUpdate, OnShopInfoUpdate);
			EventSystem.Instance.Add<int>(EEventName.OnPlayerCurrencyChange, OnCurrencyChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<RoverRogueShopSnapshot>(EEventName.RoverlikeShopInfoUpdate, OnShopInfoUpdate);
		EventSystem.Instance.Remove<int>(EEventName.OnPlayerCurrencyChange, OnCurrencyChange);
		CurrentSnapshot = null;
		SelectedIncId = 0;
		SelectedGroupType = null;
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnCurrencyChange(int itemId)
	{
		if (itemId == InsideCurrencyItemId && CurrentSnapshot != null)
		{
			RefreshBySnapshot(CurrentSnapshot);
		}
	}

	private void OnShopInfoUpdate(RoverRogueShopSnapshot snapshot)
	{
		RefreshBySnapshot(snapshot);
		ScrollingTipsController.Instance.ShowTipsByTextId("RoverRogue_RefreshSuccess");
	}

	private void OnClickBtnFunctionTitle()
	{
		RoverlikeController.Instance.OpenGameInfoView();
	}

	private void OnGridSelected(IRoverlikeGameShopGridData data)
	{
		if (SelectedIncId == data.IncId)
		{
			InfoPanel?.Refresh(data);
			return;
		}
		if (SelectedGroupType.HasValue && SelectedIncId != 0)
		{
			ShopScrollView?.GetScrollItemByKey(SelectedGroupType.Value)?.SetGridSelected(SelectedIncId, selected: false);
		}
		SelectedIncId = data.IncId;
		SelectedGroupType = data.Type;
		InfoPanel?.Refresh(data);
	}

	private void OnConfirmBuy()
	{
		TryInteractAction(() =>
		{
			if (SelectedIncId != 0)
			{
				RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
				if (currentActivityData != null)
				{
					int buyIncId = SelectedIncId;
					int currentCurrencyCount = GetCurrentCurrencyCount();
					int? num = null;
					int? num2 = null;
					RoverRogueShopSnapshot? currentSnapshot = CurrentSnapshot;
					foreach (RoverRogueShopGood item in ((currentSnapshot != null) ? currentSnapshot.Goods : null) ?? new RepeatedField<RoverRogueShopGood>())
					{
						if (item.IncId == buyIncId)
						{
							num = item.FinalPrice;
							num2 = item.ShowItemId;
							break;
						}
					}
					if (!num.HasValue || !num2.HasValue || num > currentCurrencyCount)
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("RoverRogue_InsufficientFund");
					}
					else
					{
						int obtainShowItemId = num2.Value;
						RoverlikeController.Instance.RoverRogueShopBuyRequest(currentActivityData.Id, buyIncId, (bool success) =>
						{
							//IL_0032: Unknown result type (might be due to invalid IL or missing references)
							//IL_0037: Unknown result type (might be due to invalid IL or missing references)
							//IL_0045: Unknown result type (might be due to invalid IL or missing references)
							//IL_004a: Unknown result type (might be due to invalid IL or missing references)
							if (success)
							{
								ApplyBuyLocally(buyIncId);
								Nullable itemConfig = RoverlikeConfig.Instance.GetItemConfig(obtainShowItemId);
								if (itemConfig.HasValue)
								{
									RoverRogueItem value = itemConfig.Value;
									if (value.Classify == 2)
									{
										value = itemConfig.Value;
										if (value.ShowObtain)
										{
											RoverlikeGainEntry roverlikeGainEntry = RoverlikeModel.Instance.InstanceData?.GetGainByIncId(buyIncId);
											if (roverlikeGainEntry != null)
											{
												IRoverlikeGeneralObtainParam param = new RoverlikeGeneralObtainParam
												{
													Entries = new List<RoverlikeGainEntry> { roverlikeGainEntry },
													IsLose = false
												};
												RoverlikeController.Instance.OpenRoverlikeGeneralObtainView(param);
											}
										}
									}
								}
							}
						});
					}
				}
			}
		});
	}

	private void OnRefreshShop()
	{
		TryInteractAction(() =>
		{
			RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
			if (currentActivityData != null && CurrentSnapshot != null)
			{
				int currentCurrencyCount = GetCurrentCurrencyCount();
				if (CurrentSnapshot.MaxRefreshCount <= 0 || CurrentSnapshot.NextRefreshCost > currentCurrencyCount)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("RoverRogue_InsufficientFund");
				}
				else
				{
					RoverlikeController.Instance.RoverRogueShopRefreshRequest(currentActivityData.Id, (RoverRogueShopSnapshot? snapshot) =>
					{
						if (snapshot != null)
						{
							RefreshBySnapshot(snapshot);
						}
					});
				}
			}
		});
	}

	private RoverlikeGameShopGroupItem CreateShopGroupItem()
	{
		RoverlikeGameShopGroupItem roverlikeGameShopGroupItem = new RoverlikeGameShopGroupItem();
		roverlikeGameShopGroupItem.BindOnGridSelect(OnGridSelected);
		roverlikeGameShopGroupItem.BindOnGridsRefreshed(OnGroupGridsRefreshed);
		return roverlikeGameShopGroupItem;
	}

	private void OnGroupGridsRefreshed(ERoverlikeGameShopItemType groupType)
	{
		if (SelectedIncId != 0 && SelectedGroupType == groupType)
		{
			UUIItem val = ShopScrollView?.GetScrollItemByKey(groupType)?.GetGridNavigationItem(SelectedIncId);
			if (val != null)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: true);
			}
		}
	}

	private void RefreshBySnapshot(RoverRogueShopSnapshot snapshot)
	{
		CurrentSnapshot = snapshot;
		List<IRoverlikeGameShopGroupData> list = BuildGroupDataList(snapshot);
		FallbackSelection(list);
		StampSelection(list);
		ShopScrollView.RefreshByData(list);
		InfoPanel?.Refresh(GetSelectedGridData(list));
		int currentCurrencyCount = GetCurrentCurrencyCount();
		bool flag = snapshot.MaxRefreshCount > 0;
		RefreshBtn?.SetUiActive(flag);
		if (flag)
		{
			RefreshBtn?.Refresh(snapshot.NextRefreshCost, snapshot.RefreshCount, snapshot.MaxRefreshCount, InsideCurrencyItemId, currentCurrencyCount);
		}
	}

	private void StampSelection(List<IRoverlikeGameShopGroupData> groups)
	{
		foreach (IRoverlikeGameShopGroupData group in groups)
		{
			foreach (IRoverlikeGameShopGridData grid in group.Grids)
			{
				grid.IsSelected = grid.IncId == SelectedIncId;
			}
		}
	}

	private List<IRoverlikeGameShopGroupData> BuildGroupDataList(RoverRogueShopSnapshot snapshot)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		List<IShopGridSortInfo> list = new List<IShopGridSortInfo>();
		List<IShopGridSortInfo> list2 = new List<IShopGridSortInfo>();
		RepeatedField<RoverRogueShopGood> val = snapshot.Goods ?? new RepeatedField<RoverRogueShopGood>();
		int num = 0;
		foreach (RoverRogueShopGood item4 in val)
		{
			Nullable itemConfig = RoverlikeConfig.Instance.GetItemConfig(item4.ShowItemId);
			if (itemConfig.HasValue)
			{
				RoverRogueItem value = itemConfig.Value;
				int classify = value.Classify;
				IRoverlikeGameShopGridData data = new RoverlikeGameShopGridData
				{
					IncId = item4.IncId,
					ShowItemId = item4.ShowItemId,
					Type = (ERoverlikeGameShopItemType)classify,
					FinalPrice = item4.FinalPrice,
					OriginalPrice = item4.Price,
					IsBought = item4.IsBought,
					IsSelected = false
				};
				IShopGridSortInfo item = new ShopGridSortInfo
				{
					Data = data,
					OriginalIndex = num
				};
				if (classify == 2)
				{
					list2.Add(item);
				}
				else
				{
					list.Add(item);
				}
				num++;
			}
		}
		List<IRoverlikeGameShopGridData> list3 = SortGroupGrids(list);
		List<IRoverlikeGameShopGridData> list4 = SortGroupGrids(list2);
		List<IRoverlikeGameShopGroupData> list5 = new List<IRoverlikeGameShopGroupData>();
		if (list3.Count > 0)
		{
			IRoverlikeGameShopGroupData item2 = new RoverlikeGameShopGroupData
			{
				GroupType = ERoverlikeGameShopItemType.Preview,
				TitleTextKey = "RoverRogue_BlessingWithEnhance",
				Grids = list3
			};
			list5.Add(item2);
		}
		if (list4.Count > 0)
		{
			IRoverlikeGameShopGroupData item3 = new RoverlikeGameShopGroupData
			{
				GroupType = ERoverlikeGameShopItemType.Item,
				TitleTextKey = "RoverRogue_ShopItem",
				Grids = list4
			};
			list5.Add(item3);
		}
		return list5;
	}

	private List<IRoverlikeGameShopGridData> SortGroupGrids(List<IShopGridSortInfo> list)
	{
		List<IShopGridSortInfo> list2 = new List<IShopGridSortInfo>(list);
		list2.Sort((IShopGridSortInfo a, IShopGridSortInfo b) =>
		{
			if (a.Data.IsBought != b.Data.IsBought)
			{
				if (!a.Data.IsBought)
				{
					return -1;
				}
				return 1;
			}
			bool flag = a.Data.OriginalPrice != a.Data.FinalPrice;
			bool flag2 = b.Data.OriginalPrice != b.Data.FinalPrice;
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			if (flag & flag2)
			{
				if (a.Data.FinalPrice != b.Data.FinalPrice)
				{
					return a.Data.FinalPrice - b.Data.FinalPrice;
				}
			}
			else if (a.Data.OriginalPrice != b.Data.OriginalPrice)
			{
				return a.Data.OriginalPrice - b.Data.OriginalPrice;
			}
			return a.OriginalIndex - b.OriginalIndex;
		});
		List<IRoverlikeGameShopGridData> list3 = new List<IRoverlikeGameShopGridData>();
		foreach (IShopGridSortInfo item in list2)
		{
			list3.Add(item.Data);
		}
		return list3;
	}

	private void FallbackSelection(List<IRoverlikeGameShopGroupData> groups)
	{
		List<IRoverlikeGameShopGridData> list = new List<IRoverlikeGameShopGridData>();
		foreach (IRoverlikeGameShopGroupData group in groups)
		{
			foreach (IRoverlikeGameShopGridData grid in group.Grids)
			{
				list.Add(grid);
			}
		}
		if (list.Count == 0)
		{
			SelectedIncId = 0;
			SelectedGroupType = null;
			return;
		}
		if (SelectedIncId != 0)
		{
			foreach (IRoverlikeGameShopGridData item in list)
			{
				if (item.IncId == SelectedIncId && !item.IsBought)
				{
					SelectedGroupType = item.Type;
					return;
				}
			}
		}
		foreach (IRoverlikeGameShopGridData item2 in list)
		{
			if (!item2.IsBought)
			{
				SelectedIncId = item2.IncId;
				SelectedGroupType = item2.Type;
				return;
			}
		}
		IRoverlikeGameShopGridData roverlikeGameShopGridData = list[0];
		SelectedIncId = roverlikeGameShopGridData.IncId;
		SelectedGroupType = roverlikeGameShopGridData.Type;
	}

	private IRoverlikeGameShopGridData? GetSelectedGridData(List<IRoverlikeGameShopGroupData> groups)
	{
		if (SelectedIncId == 0)
		{
			return null;
		}
		foreach (IRoverlikeGameShopGroupData group in groups)
		{
			foreach (IRoverlikeGameShopGridData grid in group.Grids)
			{
				if (grid.IncId == SelectedIncId)
				{
					return grid;
				}
			}
		}
		return null;
	}

	private void ApplyBuyLocally(int incId)
	{
		RoverRogueShopSnapshot currentSnapshot = CurrentSnapshot;
		if (currentSnapshot == null)
		{
			return;
		}
		foreach (RoverRogueShopGood item in currentSnapshot.Goods ?? new RepeatedField<RoverRogueShopGood>())
		{
			if (item.IncId == incId)
			{
				item.IsBought = true;
				break;
			}
		}
		RepeatedField<int> val = currentSnapshot.BoughtIncIds ?? new RepeatedField<int>();
		bool flag = false;
		foreach (int item2 in val)
		{
			if (item2 == incId)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			val.Add(incId);
		}
		RefreshBySnapshot(currentSnapshot);
	}

	private int GetCurrentCurrencyCount()
	{
		return RoverlikeModel.Instance.Gold;
	}
}
