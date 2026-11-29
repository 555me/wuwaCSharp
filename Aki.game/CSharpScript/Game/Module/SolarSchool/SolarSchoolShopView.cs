using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolShopView(UiViewInfo info) : UiTickViewBase(info)
{
	private class EComponent
	{
		public const int Caption = 0;

		public const int PnlSpineParentItem = 1;

		public const int TxtTime = 2;

		public const int ItemScroll = 3;

		public const int PnlList = 4;

		public const int PnlItem = 5;

		public const int TxtDesc = 6;

		public const int PnlGot = 7;

		public const int TxtGot = 8;

		public const int BtnBuy = 9;

		public const int PnlSoldOut = 10;

		public const int TxtTitle = 11;

		public const int PnlGift = 12;

		public const int PnlLike = 13;

		public const int PnlRoleHead = 14;

		public const int RoleHeadItem = 15;

		public const int GoodsRowItem = 16;

		public const int PnlRole = 17;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolShopView solarSchoolShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolShopView.Caption = new SolarSchoolCaptionItem();
					solarSchoolShopView.BuyButton = new SolarSchoolBtnItem();
					solarSchoolShopView.ClerkSpineItem = new SolarSchoolCharacterSpineItem();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						solarSchoolShopView.Caption.CreateThenShowByActorAsync(((UActorComponent)solarSchoolShopView.GetItem(0)).GetOwner()),
						solarSchoolShopView.BuyButton.CreateThenShowByActorAsync(((UActorComponent)solarSchoolShopView.GetItem(9)).GetOwner()),
						solarSchoolShopView.ClerkSpineItem.CreateByActorAsync(((UActorComponent)solarSchoolShopView.GetItem(1)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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
				solarSchoolShopView.Caption.SetNavCallbacks(null, solarSchoolShopView.CloseSelf);
				solarSchoolShopView.Caption.SetCloseVisible(visible: true);
				solarSchoolShopView.Caption.SetTipCostVisible(visible: true);
				solarSchoolShopView.Caption.SetOverviewVisible(visible: true);
				solarSchoolShopView.Caption.SetBackpackVisible(visible: true);
				solarSchoolShopView.BuyButton.SetClickCallback(solarSchoolShopView.OnBuyClick);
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
	private struct _003CRefreshViewAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolShopView _003C_003E4__this;

		public ESolarSchoolSpineScene spineScene;

		private long _003CselectedGoodsKey_003E5__2;

		private SolarSchoolGamePlayModel _003Cmodel_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolShopView solarSchoolShopView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b4;
				}
				SolarSchoolShopGoodsData? selectedGoods = solarSchoolShopView.SelectedGoods;
				int num2;
				if (selectedGoods == null)
				{
					num2 = 0;
				}
				else
				{
					SolarSchoolShopGoods goods = selectedGoods.Goods;
					num2 = goods.Id;
				}
				_003CselectedGoodsKey_003E5__2 = num2;
				_003Cmodel_003E5__3 = SolarSchoolGamePlayModel.Instance;
				UniTask val2;
				if (_003Cmodel_003E5__3.ShopData.IsShopOpen())
				{
					_003Cmodel_003E5__3.ShopData.MarkCurrentCycleEntered();
					solarSchoolShopView.RefreshTime();
					val2 = solarSchoolShopView.ShowClerkAsync(spineScene);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshViewAsync_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_00dc;
				}
				solarSchoolShopView.CloseSelf();
				goto end_IL_000e;
				IL_00dc:
				val.GetResult();
				solarSchoolShopView.GoodsList.Clear();
				List<SolarSchoolShopGoodsData> currentShopGoods = _003Cmodel_003E5__3.GetCurrentShopGoods();
				if (currentShopGoods.Count > 8)
				{
					Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 商店商品数量超过正式资源上限，仅展示前八个", new ReadOnlySpan<(string, object)>(("goodsCount", (object)currentShopGoods.Count)));
				}
				solarSchoolShopView.AddGoodsBySoldOut(currentShopGoods, isSoldOut: false);
				solarSchoolShopView.AddGoodsBySoldOut(currentShopGoods, isSoldOut: true);
				solarSchoolShopView.BuildGoodsRows();
				val2 = solarSchoolShopView.GoodsRowScroll.RefreshByDataAsync(solarSchoolShopView.GoodsRows);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshViewAsync_003Ed__27>(ref val, ref this);
					return;
				}
				goto IL_01b4;
				IL_01b4:
				val.GetResult();
				if (solarSchoolShopView.GoodsList.Count == 0)
				{
					solarSchoolShopView.SelectedGoods = null;
					GenericLayout<SolarSchoolShopBonusItem, SolarSchoolShopBonusItemData>? bonusLayout = solarSchoolShopView.BonusLayout;
					if (bonusLayout != null)
					{
						UUIItem? rootUiItem = bonusLayout.GetRootUiItem();
						if (rootUiItem != null)
						{
							rootUiItem.SetUIActive(false);
						}
					}
					UUIItem? item = solarSchoolShopView.GetItem(7);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = solarSchoolShopView.GetItem(9);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
					UUIItem? item3 = solarSchoolShopView.GetItem(10);
					if (item3 != null)
					{
						item3.SetUIActive(false);
					}
					UUIItem? item4 = solarSchoolShopView.GetItem(12);
					if (item4 != null)
					{
						item4.SetUIActive(false);
					}
					UUIItem? item5 = solarSchoolShopView.GetItem(13);
					if (item5 != null)
					{
						item5.SetUIActive(false);
					}
					solarSchoolShopView.LikeRoleIds.Clear();
					solarSchoolShopView.LikeRoleLayout?.RefreshByData(solarSchoolShopView.LikeRoleIds);
					UUIText? text = solarSchoolShopView.GetText(11);
					if (text != null)
					{
						text.SetText(string.Empty, true);
					}
					UUIText? text2 = solarSchoolShopView.GetText(6);
					if (text2 != null)
					{
						text2.SetText(string.Empty, true);
					}
				}
				else
				{
					int index = solarSchoolShopView.FindGoodsIndex(_003CselectedGoodsKey_003E5__2);
					solarSchoolShopView.SelectGoods(solarSchoolShopView.GoodsList[index]);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__3 = null;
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
	private struct _003CShowClerkAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolShopView _003C_003E4__this;

		public ESolarSchoolSpineScene spineScene;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolShopView solarSchoolShopView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				}
				if (solarSchoolShopView.ClerkSpineItem != null)
				{
					val = solarSchoolShopView.ClerkSpineItem.ShowByRoleSpineAsync(SolarSchoolUtils.GetRoleSpineIdByScene(spineScene)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowClerkAsync_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_0097;
				}
				UUIItem? item = solarSchoolShopView.GetItem(17);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_0097:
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

	private const int GoodsCapacity = 8;

	private const int GoodsPerRow = 4;

	private const int LikeRoleCapacity = 3;

	private SolarSchoolCaptionItem? Caption;

	private SolarSchoolBtnItem? BuyButton;

	private GenericScrollViewNew<SolarSchoolShopGoodsRowItem, SolarSchoolShopGoodsRowData>? GoodsRowScroll;

	private GenericLayout<SolarSchoolShopBonusItem, SolarSchoolShopBonusItemData>? BonusLayout;

	private GenericLayout<SolarSchoolShopLikeRoleItem, int>? LikeRoleLayout;

	private SolarSchoolCharacterSpineItem? ClerkSpineItem;

	private readonly List<SolarSchoolShopGoodsData> GoodsList = new List<SolarSchoolShopGoodsData>();

	private readonly List<SolarSchoolShopGoodsRowData> GoodsRows = new List<SolarSchoolShopGoodsRowData>();

	private readonly List<SolarSchoolShopBonusItemData> BonusList = new List<SolarSchoolShopBonusItemData>();

	private readonly List<int> LikeRoleIds = new List<int>();

	private SolarSchoolShopGoodsData? SelectedGoods;

	private bool WaitRewardTip;

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIGridLayout));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		Func<SolarSchoolShopGoodsRowItem> gridProxyCreateFunction = CreateGoodsRowItem;
		AActor owner = ((UActorComponent)GetItem(16)).GetOwner();
		GoodsRowScroll = new GenericScrollViewNew<SolarSchoolShopGoodsRowItem, SolarSchoolShopGoodsRowData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		GoodsRowScroll.SetHorizontalScrollEnable(enable: false);
		GoodsRowScroll.SetVerticalScrollEnable(enable: false);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(4);
		Func<SolarSchoolShopBonusItem> gridProxyCreateFunction2 = CreateBonusItem;
		AActor owner2 = ((UActorComponent)GetItem(5)).GetOwner();
		BonusLayout = new GenericLayout<SolarSchoolShopBonusItem, SolarSchoolShopBonusItemData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		UUIGridLayout? gridLayout = GetGridLayout(14);
		Func<SolarSchoolShopLikeRoleItem> gridProxyCreateFunction3 = CreateLikeRoleItem;
		AActor owner3 = ((UActorComponent)GetItem(15)).GetOwner();
		LikeRoleLayout = new GenericLayout<SolarSchoolShopLikeRoleItem, int>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction3, (AUIBaseActor?)(object)((owner3 is AUIBaseActor) ? owner3 : null));
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		}
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Switch")
		{
			SelectGoods(SelectedGoods);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshViewAsync(ESolarSchoolSpineScene.Shop));
	}

	protected override void OnTick(float delta)
	{
		if (WaitRewardTip)
		{
			SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
			UUIItem? item = GetItem(17);
			if (item != null)
			{
				item.SetAlpha(instance.HasVisibleRewardTips() ? 0.5f : 1f);
			}
			if (!instance.HasUnfinishedRewardTips())
			{
				WaitRewardTip = false;
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		ClerkSpineItem = null;
		GoodsRowScroll = null;
		LikeRoleLayout = null;
	}

	private SolarSchoolShopGoodsRowItem CreateGoodsRowItem()
	{
		return new SolarSchoolShopGoodsRowItem
		{
			ClickCallback = OnGoodsClick
		};
	}

	private static SolarSchoolShopBonusItem CreateBonusItem()
	{
		return new SolarSchoolShopBonusItem();
	}

	private static SolarSchoolShopLikeRoleItem CreateLikeRoleItem()
	{
		return new SolarSchoolShopLikeRoleItem();
	}

	[AsyncStateMachine(typeof(_003CRefreshViewAsync_003Ed__27))]
	private UniTask RefreshViewAsync(ESolarSchoolSpineScene spineScene)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshViewAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.spineScene = spineScene;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshViewAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddGoodsBySoldOut(List<SolarSchoolShopGoodsData> goodsList, bool isSoldOut)
	{
		foreach (SolarSchoolShopGoodsData goods in goodsList)
		{
			if (GoodsList.Count >= 8)
			{
				break;
			}
			if (goods.IsSoldOut() == isSoldOut)
			{
				GoodsList.Add(goods);
			}
		}
	}

	private void BuildGoodsRows()
	{
		GoodsRows.Clear();
		for (int i = 0; i < 2; i++)
		{
			List<SolarSchoolShopSlotData> list = new List<SolarSchoolShopSlotData>(4);
			for (int j = 0; j < 4; j++)
			{
				int num = i * 4 + j;
				list.Add((num < GoodsList.Count) ? new SolarSchoolShopSlotData(GoodsList[num]) : SolarSchoolShopSlotData.Empty);
			}
			GoodsRows.Add(new SolarSchoolShopGoodsRowData(list));
		}
	}

	private int FindGoodsIndex(long goodsKey)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < GoodsList.Count; i++)
		{
			SolarSchoolShopGoods goods = GoodsList[i].Goods;
			if (goods.Id == goodsKey)
			{
				return i;
			}
		}
		return 0;
	}

	private void RefreshTime()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int shopRefreshRemainingDays = instance.ShopData.GetShopRefreshRemainingDays(instance.TimeData.DayIndex);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "SolarSchoolShopDay", new _003C_003Ez__ReadOnlySingleElementList<object>(shopRefreshRemainingDays));
	}

	[AsyncStateMachine(typeof(_003CShowClerkAsync_003Ed__32))]
	private UniTask ShowClerkAsync(ESolarSchoolSpineScene spineScene)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowClerkAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.spineScene = spineScene;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowClerkAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshDetail(SolarSchoolShopGoodsData data)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		SelectedGoods = data;
		SolarSchoolInventoryData inventoryData = SolarSchoolGamePlayModel.Instance.InventoryData;
		SolarSchoolShopGoods goods = data.Goods;
		int itemCount = inventoryData.GetItemCount(goods.ItemId);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "SolarSchool_BagNum", new _003C_003Ez__ReadOnlySingleElementList<object>(itemCount));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(11);
		SolarSchoolItem item2 = data.Item;
		instance.SetLocalTextNew(text, item2.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(6);
		item2 = data.Item;
		instance2.SetLocalTextNew(text2, item2.Desc);
		RefreshBonusList(data.Item);
		RefreshGiftMetadata(data.Item);
		UUIItem? item3 = GetItem(9);
		if (item3 != null)
		{
			item3.SetUIActive(!data.IsSoldOut());
		}
		UUIItem? item4 = GetItem(10);
		if (item4 != null)
		{
			item4.SetUIActive(data.IsSoldOut());
		}
	}

	private void RefreshGiftMetadata(SolarSchoolItem item)
	{
		bool flag = item.ItemType == 1;
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		LikeRoleIds.Clear();
		if (flag)
		{
			int[] favorRoleListArray = item.GetFavorRoleListArray();
			foreach (int num in favorRoleListArray)
			{
				if (LikeRoleIds.Count >= 3)
				{
					break;
				}
				if (!LikeRoleIds.Contains(num) && SolarSchoolConfig.Instance.GetRole(num).HasValue)
				{
					LikeRoleIds.Add(num);
				}
			}
		}
		LikeRoleLayout?.RefreshByData(LikeRoleIds);
		UUIItem? item3 = GetItem(13);
		if (item3 != null)
		{
			item3.SetUIActive(LikeRoleIds.Count > 0);
		}
	}

	private void OnGoodsClick(SolarSchoolShopGoodsData data)
	{
		SelectedGoods = data;
		UiViewSequence?.PlayOrReplaySequenceByName("Switch");
	}

	private void SelectGoods(SolarSchoolShopGoodsData data)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		foreach (SolarSchoolShopGoodsRowItem item in GoodsRowScroll?.GetScrollItemList() ?? new List<SolarSchoolShopGoodsRowItem>())
		{
			SolarSchoolShopGoods goods = data.Goods;
			item.SelectGoods(goods.Id);
		}
		RefreshDetail(data);
	}

	private void RefreshBonusList(SolarSchoolItem item)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		BonusList.Clear();
		foreach (var (attr, value) in SolarSchoolGamePlayModel.Instance.GetItemAttrDeltas(item))
		{
			BonusList.Add(new SolarSchoolShopBonusItemData(attr, value));
		}
		bool flag = BonusList.Count > 0;
		GenericLayout<SolarSchoolShopBonusItem, SolarSchoolShopBonusItemData>? bonusLayout = BonusLayout;
		if (bonusLayout != null)
		{
			UUIItem? rootUiItem = bonusLayout.GetRootUiItem();
			if (rootUiItem != null)
			{
				rootUiItem.SetUIActive(flag);
			}
		}
		if (flag)
		{
			BonusLayout?.RefreshByData(BonusList);
		}
	}

	private void OnBuyClick()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolShopGoodsData data = SelectedGoods;
		if (data == null || data.IsSoldOut())
		{
			return;
		}
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int price = data.GetPrice();
		if (instance.PlayerData.GetAttr(ESolarSchoolSecondAttr.Money) < price)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_InsufficientFunds");
			return;
		}
		Nullable attrConfig = instance.GetAttrConfig(ESolarSchoolSecondAttr.Money);
		if (attrConfig.HasValue)
		{
			SolarSchoolAttr value = attrConfig.Value;
			string text = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? string.Empty;
			string[] array = new string[1];
			value = attrConfig.Value;
			array[0] = value.YellowIconSmall;
			string text2 = StringUtils.Format("<texture={0}>", array) + text;
			SolarSchoolItem item = data.Item;
			string text3 = ConfigMultiTextLang.GetLocalTextNew(item.Name, (string)null) ?? string.Empty;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SolarSchoolShopConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				SolarSchoolShopView solarSchoolShopView = this;
				int shopId = data.ShopId;
				SolarSchoolShopGoods goods = data.Goods;
				solarSchoolShopView.BuyGoods(shopId, goods.Id);
			};
			confirmBoxDataNew.SetTextArgs(text2, price.ToString(), text3, "1");
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void BuyGoods(int shopId, int goodsId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (SolarSchoolGamePlayModel.Instance.BuyShopGoods(shopId, goodsId, 1))
		{
			WaitRewardTip = true;
			UniTaskExtensions.Forget(RefreshViewAsync(ESolarSchoolSpineScene.ShopBuy));
		}
	}
}
