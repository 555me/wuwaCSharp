using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FurniturePresetItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFillAndApplyInternalAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurniturePresetItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurniturePresetItem furniturePresetItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0079;
				}
				if (!furniturePresetItem.IsDoingFillAndApply)
				{
					furniturePresetItem.IsDoingFillAndApply = true;
					UniTask val2 = furniturePresetItem.FillInternalAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFillAndApplyInternalAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0079;
				}
				goto end_IL_000e;
				IL_0079:
				val.GetResult();
				furniturePresetItem.ApplyInternal();
				furniturePresetItem.IsDoingFillAndApply = false;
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
	private struct _003CFillInternalAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurniturePresetItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurniturePresetItem furniturePresetItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					CustomPromise<bool> buySuccessPromise = new CustomPromise<bool>();
					List<ActivityBuyItem> list = new List<ActivityBuyItem>();
					HashSet<int>.Enumerator enumerator = furniturePresetItem.GoodsSet.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							ActivityBuyItem val = ActivityBuyItem.Create();
							val.Id = current;
							val.Count = 1;
							list.Add(val);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					PayShopController.Instance.ActivityPayShopBuyRequest(list, (bool buySuccess, List<ActivityBuyItem>? _) =>
					{
						buySuccessPromise.SetResult(buySuccess);
					});
					val2 = buySuccessPromise.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFillInternalAsync_003Ed__22>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurniturePresetItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurniturePresetItem furniturePresetItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016d;
				}
				furniturePresetItem.PresetScrollView = new GenericScrollViewNew<FurniturePresetGridItem, IFurniturePresetGridItemData>(furniturePresetItem.GetScrollViewWithScrollbar(3), furniturePresetItem.CreatePresetGridItem);
				Nullable gameplayConfigById = FurnitureConfig.Instance.GetGameplayConfigById(FurnitureModel.Instance.HandleId);
				if (gameplayConfigById.HasValue)
				{
					PayShopConfig instance = PayShopConfig.Instance;
					SpringFestival value = gameplayConfigById.Value;
					PayShop payShopConfig = instance.GetPayShopConfig(value.ShopId);
					furniturePresetItem.CurrencyId = payShopConfig.Money(0);
					furniturePresetItem.CurrencyListComponent = new CommonCurrencyItemListComponent(furniturePresetItem.GetItem(10));
					furniturePresetItem.ApplyButtonItem = new ButtonItem();
					furniturePresetItem.FillAndApplyButtonItem = new ButtonItem();
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						furniturePresetItem.ApplyButtonItem.CreateThenShowByActorAsync(((UActorComponent)furniturePresetItem.GetItem(6)).GetOwner()),
						furniturePresetItem.FillAndApplyButtonItem.CreateThenShowByActorAsync(((UActorComponent)furniturePresetItem.GetItem(7)).GetOwner()),
						furniturePresetItem.CurrencyListComponent.SetCurrencyItemList(new int[1] { furniturePresetItem.CurrencyId })
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_016d;
				}
				goto end_IL_000e;
				IL_016d:
				val.GetResult();
				furniturePresetItem.ApplyButtonItem.SetFunction(furniturePresetItem.OnApplyButtonClick);
				furniturePresetItem.FillAndApplyButtonItem.SetFunction(furniturePresetItem.OnFillAndApplyButtonClick);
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

	private FurnitureAreaData? AreaData;

	private int CurrencyId;

	private int NeedCostCurrency;

	private int LockCount;

	private readonly HashSet<int> GoodsSet = new HashSet<int>();

	private bool IsDoingFillAndApply;

	private readonly List<IFurniturePresetGridItemData> GridItemDataList = new List<IFurniturePresetGridItemData>();

	protected GenericScrollViewNew<FurniturePresetGridItem, IFurniturePresetGridItemData>? PresetScrollView;

	private CommonCurrencyItemListComponent? CurrencyListComponent;

	private ButtonItem? ApplyButtonItem;

	private ButtonItem? FillAndApplyButtonItem;

	public Action<FurnitureAreaData>? OnApplyDelegate;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnShopButtonClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(FurnitureAreaData areaData)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		AreaData = areaData;
		int areaId = areaData.GetAreaId();
		Nullable furniturePresetConfig = FurnitureConfig.Instance.GetFurniturePresetConfig(areaId);
		UpdateGridItemDataList(furniturePresetConfig.Value);
		UpdateCostData();
		PresetScrollView.RefreshByData(GridItemDataList);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		FurniturePresetConfig value = furniturePresetConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		value = furniturePresetConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(1));
		bool flag = LockCount > 0;
		bool flag2 = LockCount == GridItemDataList.Count;
		bool flag3 = LockCount == 0;
		ApplyButtonItem?.SetEnableClick(!flag2);
		ApplyButtonItem?.SetLocalTextNew(flag3 ? "DIY_FoolproofWindow_SetAll_Button" : "DIY_FoolproofWindow_SetExist_Button");
		FillAndApplyButtonItem?.SetUiActive(flag);
		if (flag)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(CurrencyId);
			SetItemIcon(GetTexture(8), CurrencyId);
			UUIText text2 = GetText(9);
			text2.SetText(NeedCostCurrency.ToString(), true);
			bool flag4 = itemCountByConfigId < NeedCostCurrency;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag4, ref val);
			FillAndApplyButtonItem?.SetEnableClick(itemCountByConfigId >= NeedCostCurrency);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "DIY_FoolproofWindow_FurList_Title", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			GridItemDataList.Count - LockCount,
			GridItemDataList.Count
		}));
	}

	private void UpdateGridItemDataList(FurniturePresetConfig furniturePresetConfig)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		GridItemDataList.Clear();
		LockCount = 0;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (IntArray value in furniturePresetConfig.FurniturePlaceInfo().Values)
		{
			IntArray current = value;
			foreach (int item in current.ArrayIntIter())
			{
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
					Nullable furnitureConfig = FurnitureConfig.Instance.GetFurnitureConfig(item);
					bool flag = !FurnitureModel.Instance.GetIsFurnitureUnlockById(item);
					GridItemDataList.Add(new FurniturePresetGridItemData
					{
						FurnitureConfig = furnitureConfig.Value,
						IsLock = flag,
						IsFinished = !flag
					});
					if (flag)
					{
						LockCount++;
					}
				}
			}
		}
		SortGridItemDataList();
	}

	private void SortGridItemDataList()
	{
		GridItemDataList.Sort((IFurniturePresetGridItemData a, IFurniturePresetGridItemData b) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			if (a.IsLock == b.IsLock)
			{
				Furniture furnitureConfig = a.FurnitureConfig;
				int id = furnitureConfig.Id;
				furnitureConfig = b.FurnitureConfig;
				return id - furnitureConfig.Id;
			}
			return (!a.IsLock) ? 1 : (-1);
		});
	}

	private void UpdateCostData()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		NeedCostCurrency = 0;
		GoodsSet.Clear();
		foreach (IFurniturePresetGridItemData gridItemData in GridItemDataList)
		{
			if (!gridItemData.IsLock)
			{
				continue;
			}
			Furniture furnitureConfig = gridItemData.FurnitureConfig;
			if (furnitureConfig.SourceType != 1)
			{
				continue;
			}
			int getWayId = furnitureConfig.GetWayId;
			if (!GoodsSet.Contains(getWayId))
			{
				PayShopGoods payShopGoods = PayShopModel.Instance.GetPayShopGoods(getWayId);
				if (payShopGoods != null && payShopGoods.IfCanBuy())
				{
					NeedCostCurrency += (payShopGoods?.GetPriceData())?.NowPrice ?? 0;
					GoodsSet.Add(getWayId);
				}
			}
		}
	}

	private void OnShopButtonClick()
	{
		UiManager.Instance.CloseView(EUiViewName.FurniturePresetView, (bool _) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FurnitureController.Instance.OpenFurnitureShopViewAsync();
		});
	}

	private void OnApplyButtonClick(int _)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FurniturePresetApplyConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap.Add(2, ApplyInternal);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void ApplyInternal()
	{
		if (AreaData != null)
		{
			OnApplyDelegate?.Invoke(AreaData);
		}
	}

	private void OnFillAndApplyButtonClick(int _)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FurniturePresetFillAndApplyConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(FillAndApplyInternalAsync());
		});
		confirmBoxDataNew.TextArgs = new string[1] { NeedCostCurrency.ToString() };
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	[AsyncStateMachine(typeof(_003CFillInternalAsync_003Ed__22))]
	private UniTask FillInternalAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFillInternalAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFillInternalAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFillAndApplyInternalAsync_003Ed__23))]
	private UniTask FillAndApplyInternalAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFillAndApplyInternalAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFillAndApplyInternalAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FurniturePresetGridItem CreatePresetGridItem()
	{
		return new FurniturePresetGridItem();
	}
}
