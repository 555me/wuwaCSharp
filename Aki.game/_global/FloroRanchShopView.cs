using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.FloroRanch;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

public class FloroRanchShopView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int CloseButton = 0;

		public const int RefreshButton = 1;

		public const int RefreshTexture = 2;

		public const int RefreshPrice = 3;

		public const int RefreshButtonText = 4;

		public const int GoodsScrollView = 5;

		public const int GoodsItem = 6;

		public const int HideButton = 7;

		public const int ItemCost = 8;

		public const int GoodsTipItem = 9;

		public const int GoodsName = 10;

		public const int GoodsTexture = 11;

		public const int GoodsType = 12;

		public const int GoodsRaceItem = 13;

		public const int GoodsRaceTexture = 14;

		public const int GoodsRaceName = 15;

		public const int EarnTexture = 16;

		public const int EarnCount = 17;

		public const int GoodsDesc = 18;

		public const int QualityTexture = 19;

		public const int QualityBTexture = 20;

		public const int SoldItem = 21;

		public const int BuyButton = 22;

		public const int BuyButtonText = 23;

		public const int BuyTexture = 24;

		public const int BuyCount = 25;

		public const int ItemHidePanel = 26;

		public const int ToyLayout = 27;

		public const int ToyItemTemplate = 28;

		public const int RefreshTimePanel = 29;

		public const int RefreshTimeText = 30;

		public const int ToyRaceItem = 31;

		public const int ToyRaceIcon = 32;

		public const int ItemPhantomIcon = 33;

		public const int RecommendSprite = 34;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateToyItem_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchShopView _003C_003E4__this;

		public int point;

		private FloroRanchToyGridItem _003CtoyItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchShopView floroRanchShopView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003CtoyItem_003E5__2 = new FloroRanchToyGridItem();
					_003CtoyItem_003E5__2.BindClickCallback(floroRanchShopView.OnClickToyItem);
					UUIItem item = floroRanchShopView.GetItem(28);
					UUIItem item2 = floroRanchShopView.GetItem(27);
					UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
					UniTask val2 = _003CtoyItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateToyItem_003Ed__20>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				floroRanchShopView.ToyItemMap[point] = _003CtoyItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtoyItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtoyItem_003E5__2 = null;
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

		public FloroRanchShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchShopView floroRanchShopView = _003C_003E4__this;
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
						goto IL_0131;
					}
					List<UniTask> list = new List<UniTask>();
					floroRanchShopView.ToyItemMap.Clear();
					int enableToyCount = FloroRanchGamePlayModel.Instance.EnableToyCount;
					for (int i = 0; i < enableToyCount; i++)
					{
						list.Add(floroRanchShopView.CreateToyItem(i));
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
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
				floroRanchShopView.ItemCost = new FloroRanchCurrencyItem();
				UUIItem item = floroRanchShopView.GetItem(8);
				val2 = floroRanchShopView.ItemCost.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0131;
				IL_0131:
				val.GetResult();
				floroRanchShopView.GoodsScrollView = new GenericScrollViewNew<FloroRanchGoodsItem, FloroRanchShopItemDataBase>(floroRanchShopView.GetScrollViewWithScrollbar(5), floroRanchShopView.CreateGoodsItem);
				UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)floroRanchShopView.GetScrollViewWithScrollbar(5)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
				floroRanchShopView.AnimController = (UUIInturnAnimController)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
				floroRanchShopView.InitUiBlur();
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

	private FloroRanchCurrencyItem ItemCost;

	private GenericScrollViewNew<FloroRanchGoodsItem, FloroRanchShopItemDataBase> GoodsScrollView;

	private FloroRanchShop ShopData;

	private FloroRanchActivityData ActivityData;

	private readonly List<FloroRanchGoodsItem> GoodsItemList = new List<FloroRanchGoodsItem>();

	private FloroRanchShopItemDataBase CurSelectGoods;

	private readonly Dictionary<int, FloroRanchToyGridItem> ToyItemMap = new Dictionary<int, FloroRanchToyGridItem>();

	private Action CloseCallback;

	private UUIInturnAnimController AnimController;

	private TsUiBlur? UiBlur;

	private readonly string[] TypeTextId = new string[3] { "Farm_CardType1", "Farm_CardType3", "Farm_CardType2" };

	public readonly List<FloroRanchShopItemDataBase> ShopItemDataList = new List<FloroRanchShopItemDataBase>();

	protected override void OnRegisterComponent()
	{
		int num = 35;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUITexture));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUITexture));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUITexture));
		num2++;
		span[num2] = (25, typeof(UUIText));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIText));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUITexture));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (22, new Action(OnClickBuyButton));
		num++;
		span2[num] = (1, new Action(OnClickRefreshButton));
		num++;
		span2[num] = (7, new Action(OnClickHideButton));
		num++;
		span2[num] = (0, new Action(OnClickCloseButton));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		ActivityData = FloroRanchModel.Instance.GetActivityData();
		FloroRanchShopViewParam floroRanchShopViewParam = (FloroRanchShopViewParam)OpenParam;
		CloseCallback = floroRanchShopViewParam.CloseCallback;
		FloroRanchShop shopData = floroRanchShopViewParam.ShopData;
		InitShopItemDataList(shopData);
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(18),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.FloroRanch,
			Style = ETermExplanationViewStyle.FloroRanch
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnBeforeShow()
	{
		RefreshGoodsView(resetToFirst: true);
		ShowAllToy();
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.FloroRanchGamePlayView);
		if (viewByName != null)
		{
			(viewByName as FloroRanchGamePlayView).SetToyPanelActive(bActive: false);
		}
		UUIInturnAnimController animController = AnimController;
		if (animController != null)
		{
			animController.Play("", -1, false);
		}
		SetUiBlurEnabled(enabled: true);
	}

	protected override void OnBeforeHide()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.FloroRanchGamePlayView);
		if (viewByName != null)
		{
			(viewByName as FloroRanchGamePlayView).SetToyPanelActive(bActive: true);
		}
		SetUiBlurEnabled(enabled: false);
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(18));
		UiBlur = null;
	}

	private FloroRanchGoodsItem CreateGoodsItem()
	{
		FloroRanchGoodsItem floroRanchGoodsItem = new FloroRanchGoodsItem();
		floroRanchGoodsItem.BindClickCallback(OnClickGoodItem);
		GoodsItemList.Add(floroRanchGoodsItem);
		return floroRanchGoodsItem;
	}

	[AsyncStateMachine(typeof(_003CCreateToyItem_003Ed__20))]
	private UniTask CreateToyItem(int point)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateToyItem_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.point = point;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateToyItem_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitUiBlur()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		UiBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
	}

	private void SetUiBlurEnabled(bool enabled)
	{
		if (UiBlur != null)
		{
			UiBlur.EnableUiBlur = enabled;
			RefreshUiBlurBehaviour();
		}
	}

	private void RefreshGoodsView(bool resetToFirst)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCurrencyData diamondData = FloroRanchGamePlayModel.Instance.DiamondData;
		ItemCost.SetCurrencyData(diamondData);
		bool allowedRefresh = ShopData.AllowedRefresh;
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(allowedRefresh);
		}
		if (allowedRefresh)
		{
			int count = ShopData.Cost[0].Count;
			bool flag = FloroRanchGamePlayModel.Instance.DiamondData.GetAmount() >= count;
			UUIText text = GetText(3);
			text.SetText($"-{count}", true);
			bool flag2 = !flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
			FloroRanchCurrencyConfigData floroRanchCurrencyConfig = FloroRanchModel.Instance.GetFloroRanchCurrencyConfig(ECurrencyType.Diamond);
			SetTextureByPath(floroRanchCurrencyConfig.GetSmallIcon(), GetTexture(2));
			int freeTimes = ShopData.FreeTimes;
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				text2.ShowTextNew((freeTimes > 0) ? "Farm_Edit5" : "Farm_Edit4");
			}
			UUIItem? item = GetItem(29);
			if (item != null)
			{
				item.SetUIActive(freeTimes > 0);
			}
			UUIText? text3 = GetText(30);
			if (text3 != null)
			{
				text3.SetText($"{freeTimes}", true);
			}
		}
		foreach (FloroRanchGoodsItem goodsItem in GoodsItemList)
		{
			goodsItem.SetSelectState(isSelect: false);
		}
		UniTaskExtensions.ContinueWith(GoodsScrollView.RefreshByDataAsync(ShopItemDataList), (Action)(() =>
		{
			UpdateSelectionAfterDataChange(resetToFirst);
			UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		}));
	}

	private void RefreshGoodsTip()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Invalid comparison between Unknown and I4
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Invalid comparison between Unknown and I4
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectGoods == null)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "商店没有选中商品！", default(ReadOnlySpan<(string, object)>));
			return;
		}
		FloroRanchShopItemType type = CurSelectGoods.Type;
		UUIText? text = GetText(10);
		if (text != null)
		{
			text.ShowTextNew(CurSelectGoods.GetName());
		}
		UUIText? text2 = GetText(18);
		if (text2 != null)
		{
			text2.SetText(CurSelectGoods.Desc, true);
		}
		SetTextureByPath(CurSelectGoods.GetIcon(), GetTexture(11));
		bool flag = (int)type == 2;
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(31);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		if (!flag)
		{
			int race = CurSelectGoods.GetRace();
			FloroRanchRaceData floroRanchRaceData = FloroRanchModel.Instance.GetFloroRanchRaceData(race);
			if (floroRanchRaceData != null)
			{
				SetTextureByPath(floroRanchRaceData.SmallIcon, GetTexture(14));
				UUIText? text3 = GetText(15);
				if (text3 != null)
				{
					text3.ShowTextNew(floroRanchRaceData.GetRaceName());
				}
			}
		}
		else
		{
			FloroRanchRaceData toyRaceData = CurSelectGoods.GetToyRaceData();
			if (toyRaceData != null)
			{
				SetTextureByPath(toyRaceData.SmallIcon, GetTexture(32));
				UUIItem? item3 = GetItem(31);
				if (item3 != null)
				{
					item3.SetUIActive(true);
				}
			}
		}
		bool flag2 = (int)CurSelectGoods.Type == 0;
		if (flag2)
		{
			FloroRanchCurrencyData floroRanchCurrencyData = new FloroRanchCurrencyData(ECurrencyType.Salary);
			SetTextureByPath(floroRanchCurrencyData.ConfigData.GetSmallIcon(), GetTexture(16));
			UUIText? text4 = GetText(17);
			if (text4 != null)
			{
				text4.SetText(CurSelectGoods.GetEarnCount().ToString(), true);
			}
		}
		UUITexture? texture = GetTexture(16);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag2);
		}
		UUIText? text5 = GetText(17);
		if (text5 != null)
		{
			((UUIItem)text5).SetUIActive(flag2);
		}
		UUIItem? item4 = GetItem(33);
		if (item4 != null)
		{
			item4.SetUIActive(CurSelectGoods.GetIsSpecialPhantom());
		}
		FloroRanchCurrencyData diamondData = FloroRanchGamePlayModel.Instance.DiamondData;
		bool isSold = CurSelectGoods.IsSold;
		if (!isSold)
		{
			int price = CurSelectGoods.Price;
			UUIText text6 = GetText(25);
			text6.SetText($"-{price}", true);
			long amount = diamondData.GetAmount();
			bool flag3 = amount < price;
			Nullable val = ((UUIItem)text6).changeColor;
			((UUIItem)text6).SetChangeColor(flag3, ref val);
			SetTextureByPath(diamondData.ConfigData.GetSmallIcon(), GetTexture(24));
		}
		UUIButtonComponent? button = GetButton(22);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!isSold);
		}
		UUIItem? item5 = GetItem(21);
		if (item5 != null)
		{
			item5.SetUIActive(isSold);
		}
		UUIText? text7 = GetText(23);
		if (text7 != null)
		{
			text7.ShowTextNew("Farm_Edit1");
		}
		UUIText? text8 = GetText(12);
		if (text8 != null)
		{
			text8.ShowTextNew(TypeTextId[type]);
		}
		FloroRanchRarityData qualityData = CurSelectGoods.GetQualityData();
		SetTextureByPath(qualityData.GetRarityDetailCardBigBg(), GetTexture(19));
		SetTextureByPath(qualityData.GetRarityDetailCardSmallBg(), GetTexture(20));
		FloroRanchActivityData currentActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		EFloroRanchCardType? eFloroRanchCardType = null;
		if ((int)type == 2)
		{
			eFloroRanchCardType = EFloroRanchCardType.Toy;
		}
		else if ((int)type == 0)
		{
			eFloroRanchCardType = EFloroRanchCardType.Phantom;
		}
		bool num = eFloroRanchCardType.HasValue && currentActivityData.IsSubDungeonRecommendItem(subInstanceId, CurSelectGoods.Id, eFloroRanchCardType.Value);
		UUISprite sprite = GetSprite(34);
		if (!num)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		else if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	private void ShowAllToy()
	{
		int enableToyCount = FloroRanchGamePlayModel.Instance.EnableToyCount;
		for (int i = 0; i < enableToyCount; i++)
		{
			if (FloroRanchGamePlayModel.Instance.GetToyEntityByPoint(i) != null)
			{
				ShowToy(i);
			}
			else
			{
				HideToy(i);
			}
		}
	}

	private void ShowToy(int point)
	{
		if (ToyItemMap.TryGetValue(point, out FloroRanchToyGridItem value))
		{
			FloroRanchEntityBase toyEntityByPoint = FloroRanchGamePlayModel.Instance.GetToyEntityByPoint(point);
			value.PlayShowAnim(toyEntityByPoint);
		}
	}

	private void HideToy(int point)
	{
		if (ToyItemMap.TryGetValue(point, out FloroRanchToyGridItem value))
		{
			value.SetInfoPanelActive(isActive: false);
		}
	}

	private void SetToyListActive(bool isActive)
	{
		GetItem(27).SetAlpha((float)(isActive ? 1 : 0));
	}

	private void ToySellCallback(int point)
	{
		HideToy(point);
		RefreshGoodsView(resetToFirst: false);
	}

	private void OnClickGoodItem(FloroRanchShopItemDataBase data)
	{
		SelectGoodsData(data);
	}

	private void SelectGoodsData(FloroRanchShopItemDataBase data)
	{
		if (CurSelectGoods != null)
		{
			RefreshGoodsItemToggleState(isSelected: false, CurSelectGoods.IncId);
		}
		CurSelectGoods = data;
		if (data != null)
		{
			RefreshGoodsItemToggleState(isSelected: true, data.IncId);
		}
		RefreshGoodsTip();
	}

	private void RefreshGoodsItemToggleState(bool isSelected, int incId)
	{
		GoodsItemList.Find((FloroRanchGoodsItem item) =>
		{
			FloroRanchShopItemDataBase data = item.Data;
			return data != null && data.IncId == incId;
		})?.SetSelectState(isSelected);
	}

	private void OnClickToyItem(int point)
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchShopTipView, new FloroRanchShopTipViewParam
		{
			ToyPoint = point,
			SellCallback = ToySellCallback,
			ShowToyListCallback = SetToyListActive
		});
		if (ToyItemMap.TryGetValue(point, out FloroRanchToyGridItem value))
		{
			value.SetSelectState(isSelect: false);
		}
	}

	private void OnClickBuyButton()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected I4, but got Unknown
		if (CurSelectGoods == null)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "商店没有选中商品！", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int cardLimitCount = FloroRanchGamePlayModel.Instance.GetCurrentActivityData().CardLimitCount;
		if (FloroRanchGamePlayModel.Instance.OwnCardEntityCount >= cardLimitCount)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhrolovaFarm_AnimalMax");
			return;
		}
		long amount = FloroRanchGamePlayModel.Instance.DiamondData.GetAmount();
		int price = CurSelectGoods.Price;
		if (amount < price)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_BuyFail");
			return;
		}
		int id = CurSelectGoods.Id;
		FloroRanchShopItemType type = CurSelectGoods.Type;
		if ((int)type == 2)
		{
			int curToyCount = FloroRanchGamePlayModel.Instance.GetCurToyCount();
			int enableToyCount = FloroRanchGamePlayModel.Instance.EnableToyCount;
			if (curToyCount >= enableToyCount)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ToyFull");
				return;
			}
		}
		int activityId = FloroRanchGamePlayModel.Instance.ActivityId;
		FloroRanchController.Instance.SendFloroRanchPlayShopBuyRequest(activityId, FloroRanchGamePlayModel.Instance.SubInstanceId, ShopData.IncId, id, (int)type, CurSelectGoods.IncId, (FloroRanchPlayShopBuyResponse? response) =>
		{
			if (response != null)
			{
				InitShopItemDataList(response.Shop);
				RefreshGoodsView(resetToFirst: false);
				ScrollingTipsController.Instance.ShowTipsByTextId("Farm_BuySuccess");
				if (response.Toy != null)
				{
					int point = response.Toy.NewToy.Point;
					ShowToy(point);
				}
			}
		});
	}

	private void OnClickRefreshButton()
	{
		if (!ShopData.AllowedRefresh)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "商店刷新 allowedRefresh 为 false", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (FloroRanchGamePlayModel.Instance.DiamondData.GetAmount() < ShopData.Cost[0].Count)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_MoneyNotEnough");
			return;
		}
		FloroRanchGamePlayModel instance = FloroRanchGamePlayModel.Instance;
		int activityId = instance.ActivityId;
		FloroRanchController.Instance.SendFloroRanchPlayRefreshShopRequest(activityId, instance.SubInstanceId, ShopData.IncId, (FloroRanchPlayRefreshShopResponse? response) =>
		{
			InitShopItemDataList(response.Shop);
			RefreshGoodsView(resetToFirst: true);
			UUIInturnAnimController animController = AnimController;
			if (animController != null)
			{
				animController.Play("", -1, false);
			}
		});
	}

	private void SendCloseTaskRequest()
	{
		if (ShopData != null)
		{
			int activityId = FloroRanchGamePlayModel.Instance.ActivityId;
			int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
			FloroRanchController.Instance.SendFloroRanchCloseTaskRequest(activityId, subInstanceId, ShopData.IncId);
		}
		else
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "商店数据为空！ 无法发送关闭任务请求", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void OnClickHideButton()
	{
		FloroRanchGamePlayModel.Instance.HideRecordView();
	}

	private void OnClickCloseButton()
	{
		SendCloseTaskRequest();
		CloseMe();
		CloseCallback?.Invoke();
	}

	public void InitShopItemDataList(FloroRanchShop shopData)
	{
		ShopData = shopData;
		RepeatedField<FloroRanchShopItem> items = shopData.Items;
		ShopItemDataList.Clear();
		foreach (FloroRanchShopItem item in items)
		{
			FloroRanchShopItemDataBase floroRanchShopItemDataBase = CreateShopItem(item);
			if (floroRanchShopItemDataBase != null)
			{
				ShopItemDataList.Add(floroRanchShopItemDataBase);
			}
		}
		ActivityData = FloroRanchModel.Instance.GetActivityData();
	}

	private void UpdateSelectionAfterDataChange(bool resetToFirst)
	{
		if (ShopItemDataList.Count == 0)
		{
			CurSelectGoods = null;
			return;
		}
		if (resetToFirst)
		{
			CurSelectGoods = null;
			SelectGoodsData(ShopItemDataList[0]);
			return;
		}
		int? curSelectGoodIncId = CurSelectGoods?.IncId;
		if (curSelectGoodIncId.HasValue && curSelectGoodIncId.GetValueOrDefault() != 0)
		{
			FloroRanchShopItemDataBase floroRanchShopItemDataBase = ShopItemDataList.Find((FloroRanchShopItemDataBase item) => item.IncId == curSelectGoodIncId.Value);
			if (floroRanchShopItemDataBase != null)
			{
				SelectGoodsData(floroRanchShopItemDataBase);
			}
			else
			{
				SelectGoodsData(ShopItemDataList[0]);
			}
		}
	}

	private FloroRanchShopItemDataBase CreateShopItem(FloroRanchShopItem item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchShopItemType type = item.Type;
		switch ((int)type)
		{
		case 0:
			return new FloroRanchShopItemCardData(item);
		case 1:
			return new FloroRanchShopItemCardGroupData(item);
		case 2:
			return new FloroRanchShopItemToyData(item);
		default:
			Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "FloroRanch商店物品类型错误", new ReadOnlySpan<(string, object)>(("type", (object)item.Type)));
			return null;
		}
	}
}
