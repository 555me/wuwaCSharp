using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.Cook.View;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.Manufacture.Common.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook;

public class CookingIngredientsVerticalView : UiPanelBase
{
	private enum EVerticalGroupComponents
	{
		SvInfo = 0,
		PnlLimit = 1,
		TxtLimitNum = 2,
		PnlQuota = 3,
		TxtQuotaNum = 4,
		AmountItem = 8,
		PnlCost = 9,
		MakeCount = 10,
		TxtCost = 11,
		TxtPlace = 12,
		ImgCostIcon = 13,
		PnlTitle = 16,
		TxtMaterialBarTitle = 17,
		PnlLeftItem = 18,
		MaterialScrollView = 19,
		PnlCenterItem = 20,
		LockGrid = 21,
		PnlLock = 22,
		TxtLock = 23,
		PnlLimitedTime = 24,
		TxtTime = 25,
		ProficiencyView = 26
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CookingIngredientsVerticalView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CookingIngredientsVerticalView cookingIngredientsVerticalView = _003C_003E4__this;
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
						goto IL_0138;
					}
					cookingIngredientsVerticalView.MaterialScrollView = new GenericScrollViewNew<ManufactureMaterialItem, ISingleItemInfo>(cookingIngredientsVerticalView.GetScrollViewWithScrollbar(19), cookingIngredientsVerticalView.OnMaterialItemCreate);
					cookingIngredientsVerticalView.SvInfoView = new SvInfo();
					val2 = cookingIngredientsVerticalView.SvInfoView.CreateByActorAsync(((UActorComponent)cookingIngredientsVerticalView.GetItem(0)).GetOwner());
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
				cookingIngredientsVerticalView.SvInfoView.SetActive(visibility: true);
				cookingIngredientsVerticalView.ProficiencyViewComponent = new CookProficiencyView();
				val2 = cookingIngredientsVerticalView.ProficiencyViewComponent.CreateThenShowByActorAsync(((UActorComponent)cookingIngredientsVerticalView.GetItem(26)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0138;
				IL_0138:
				val.GetResult();
				cookingIngredientsVerticalView.ProficiencyViewComponent.BindChangeRoleClick(cookingIngredientsVerticalView.OnClickChangeRole);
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

	private SvInfo? SvInfoView;

	public ICookItemData? ItemData;

	private NumberSelectComponent? NumberSelect;

	private int Count = 1;

	public bool ShowMaterialItemRemoveControl;

	private GenericScrollViewNew<ManufactureMaterialItem, ISingleItemInfo>? MaterialScrollView;

	private CookProficiencyView? ProficiencyViewComponent;

	private bool HasCoin;

	private int SingleNeedCoinCount;

	private MediumItemGrid? UnlockMaterialComponent;

	public Action? OnChangeMaterialSelectionDelegate;

	public int CurrentSetCount => Count;

	protected override void OnRegisterComponent()
	{
		int num = 22;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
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
		GetItem(18).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		GetItem(16).SetUIActive(true);
		GetItem(18).SetUIActive(true);
		GetItem(22).SetUIActive(false);
		GetText(23).ShowTextNew("NeedMaterialTitleText");
		GetText(17).ShowTextNew("PrefabTextItem_MaterialChoose_Text");
		UUIItem item = GetItem(8);
		NumberSelect = new NumberSelectComponent(item);
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = 0,
			ValueChangeFunction = SetSum
		};
		NumberSelect.Init(data);
		NumberSelect.SetUiActive(visibility: true);
		NumberSelect.SetNumberSelectTipsVisible(bVisible: false);
		NumberSelect.SetAddReduceButtonActive(state: true);
		((UUIItem)GetText(12)).SetUIActive(false);
		UnlockMaterialComponent = new MediumItemGrid();
		UnlockMaterialComponent.Initialize(((UActorComponent)GetItem(21)).GetOwner());
		UnlockMaterialComponent.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		UnlockMaterialComponent.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
		{
			int itemId = (int)callbackParameter.Data;
			ItemController.Instance.OpenItemTipsByItemId(itemId);
		});
	}

	protected override void OnBeforeDestroy()
	{
		SvInfoView = null;
		MaterialScrollView = null;
		OnChangeMaterialSelectionDelegate = null;
	}

	private ManufactureMaterialItem OnMaterialItemCreate()
	{
		ManufactureMaterialItem manufactureMaterialItem = new ManufactureMaterialItem();
		manufactureMaterialItem.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		manufactureMaterialItem.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
		{
			ISingleItemInfo singleItemInfo = callbackParameter.Data as ISingleItemInfo;
			if (singleItemInfo.Proto_IsUnlock)
			{
				ItemController.Instance.OpenItemTipsByItemId(singleItemInfo.Proto_ItemId);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("ItemSelectCookUnlockTip");
			}
		});
		return manufactureMaterialItem;
	}

	private void OnClickChangeRole()
	{
		EventSystem.Instance.Emit(EEventName.OpenCookRole, ItemData.ItemId);
	}

	private void SetSum(int sum)
	{
		Count = sum;
		RefreshMaterialNeedNum();
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "Text_ItemSelectCookQuantityTip_text", new _003C_003Ez__ReadOnlySingleElementList<object>(Count));
		if (ItemData != null && ItemData.MainType == ECookListType.Cooking)
		{
			RefreshProficiency((ICookingData)ItemData, Count);
		}
		if (ItemData != null)
		{
			int maxCreateCount = CookController.Instance.GetMaxCreateCount(ItemData.ItemId, ItemData.MainType);
			NumberSelect.SetAddButtonInteractive(sum < maxCreateCount);
			NumberSelect.SetReduceButtonInteractive(sum > 1);
		}
	}

	private bool CheckDataValid(object itemData)
	{
		if (itemData == null)
		{
			Log.Instance.Error((ELogModule)169, (ELogAuthor)50, "缺少itemData数据", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private void SetRecommendedRoleTexture(ICookingData itemData)
	{
		if (CheckDataValid(itemData))
		{
			int? currentCookRoleId = CookModel.Instance.CurrentCookRoleId;
			if (!currentCookRoleId.HasValue)
			{
				currentCookRoleId = CookModel.Instance.GetCookRoleId(itemData.ItemId);
				CookModel.Instance.CurrentCookRoleId = currentCookRoleId;
			}
			ProficiencyViewComponent.SetRoleTexture(currentCookRoleId.Value, itemData.ItemId);
		}
	}

	private void RefreshMaterialNeedNum()
	{
		RefreshCost(HasCoin, SingleNeedCoinCount * Count);
		List<ManufactureMaterialItem> list = MaterialScrollView?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (ManufactureMaterialItem item in list)
		{
			item.SetTimes(Count);
		}
	}

	private void SetTypeName(string tag, ECookListType cookType)
	{
		string textById = TextConfig.Instance.GetTextById(tag);
		switch (cookType)
		{
		case ECookListType.Cooking:
			SvInfoView.SetTypeName();
			ProficiencyViewComponent.SetTypeContent(textById);
			break;
		case ECookListType.Machining:
			SvInfoView.SetTypeName(textById);
			ProficiencyViewComponent.SetTypeContent();
			break;
		default:
			SvInfoView.SetTypeName();
			ProficiencyViewComponent.SetTypeContent();
			break;
		}
	}

	private void RefreshLimitTime(ICookingData itemData)
	{
		if (itemData.ExistEndTime <= 0.0)
		{
			GetItem(24).SetUIActive(false);
			NumberSelect.ResetLimitMaxValue();
		}
		else
		{
			GetItem(24).SetUIActive(true);
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat(itemData.ExistEndTime - TimeUtil.Instance.GetServerTime());
			GetText(25).SetText(remainTimeDataFormat.CountDownText, true);
		}
	}

	private void RefreshLimitCount(ICookingData? itemData = null)
	{
		if (itemData == null || itemData.LimitTotalCount <= 0)
		{
			GetItem(3).SetUIActive(false);
			NumberSelect.ResetLimitMaxValue();
			return;
		}
		int num = itemData.LimitTotalCount - itemData.CookCount;
		NumberSelect.SetLimitMaxValue(Math.Max(1, num));
		string text = num.ToString();
		if (num == 0)
		{
			text = StringUtils.Format("<color=#c25757>{0}</color>", new string[1] { num.ToString() });
		}
		GetItem(3).SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "MakeLimit", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text, itemData.LimitTotalCount }));
	}

	private void RefreshCost(bool hasCoin, int count)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(12)).GetParentAsUIItem().SetUIActive(hasCoin);
		if (hasCoin)
		{
			int commonItemCount = InventoryModel.Instance.GetCommonItemCount(CookController.Instance.CookCoinId);
			Nullable config = ItemConfig.Instance.GetConfig(CookController.Instance.CookCoinId);
			if (commonItemCount < count)
			{
				GetText(11).SetText(StringUtils.Format("<color=#c25757>{0}</color>", new string[1] { count.ToString() }), true);
			}
			else
			{
				GetText(11).SetText(count.ToString(), true);
			}
			ItemInfo value = config.Value;
			SetTextureByPath(value.IconSmall, GetTexture(13));
		}
	}

	public void RefreshProficiency(ICookingData data, int times)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(data.ItemId);
		int proficiency = cookFormulaById.Proficiency;
		int maxProficiencyCount = cookFormulaById.MaxProficiencyCount;
		ProficiencyViewComponent.SetExpNum(data.CookCount, proficiency, maxProficiencyCount, times);
		SetRecommendedRoleTexture(data);
	}

	private (bool, int, List<ISingleItemInfo>) FilterMaterialList(List<ISingleItemInfo> list)
	{
		bool item = false;
		int item2 = 0;
		List<ISingleItemInfo> list2 = new List<ISingleItemInfo>();
		foreach (ISingleItemInfo item3 in list)
		{
			if (item3.Proto_ItemId != CookController.Instance.CookCoinId)
			{
				list2.Add(item3);
				continue;
			}
			item = true;
			item2 = item3.Proto_ItemNum;
		}
		return (item, item2, list2);
	}

	public void OnSecondTimerRefresh()
	{
		if (ItemData != null && ItemData.MainType == ECookListType.Cooking)
		{
			RefreshLimitTime((ICookingData)ItemData);
		}
	}

	public void RefreshCooking(object itemData)
	{
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		if (!(itemData is ICookItemData cookItemData))
		{
			return;
		}
		ItemData = cookItemData;
		Count = 1;
		if (!(cookItemData is ICookingData cookingData))
		{
			return;
		}
		NumberSelect.SetUiActive(cookingData.IsUnLock);
		GetItem(9).SetUIActive(cookingData.IsUnLock);
		SvInfoView.RefreshCooking(cookingData, Count);
		GetItem(26).SetUIActive(true);
		RefreshProficiency(cookingData, Count);
		SetTypeName("Dishes", ECookListType.Cooking);
		if (cookingData.IsUnLock)
		{
			GetItem(20).SetUIActive(false);
			GetItem(18).SetUIActive(true);
			List<ISingleItemInfo> cookMaterialList = CookModel.Instance.GetCookMaterialList(ItemData.ItemId, ECookListType.Cooking);
			List<ISingleItemInfo> item = FilterMaterialList(cookMaterialList).Item3;
			MaterialScrollView.RefreshByData(item, RefreshMaterialNeedNum);
			NumberSelect.SetUiActive(visibility: true);
			GetItem(9).SetUIActive(true);
			RefreshLimitTime((ICookingData)ItemData);
			RefreshLimitCount((ICookingData)ItemData);
			int maxCreateCount = CookController.Instance.GetMaxCreateCount(ItemData.ItemId, CookModel.Instance.CurrentCookListType);
			NumberSelect.Refresh(maxCreateCount);
			NumberSelect.SetAddReduceButtonActive(state: true);
			NumberSelect.SetReduceButtonInteractive(state: false);
			return;
		}
		RefreshLimitCount();
		GetItem(20).SetUIActive(true);
		GetItem(18).SetUIActive(false);
		CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(ItemData.ItemId);
		Nullable config = ItemConfig.Instance.GetConfig(cookFormulaById.FormulaItemId);
		if (config.HasValue)
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				Data = cookFormulaById.FormulaItemId,
				ItemConfigId = cookFormulaById.FormulaItemId
			};
			ItemInfo value = config.Value;
			propMediumItemGrid.BottomTextId = value.Name;
			propMediumItemGrid.IsProhibit = true;
			propMediumItemGrid.IsOmitBottomText = true;
			PropMediumItemGrid parameters = propMediumItemGrid;
			UnlockMaterialComponent.Apply(parameters);
		}
	}

	public void RefreshMachining(object itemData)
	{
		if (itemData == null)
		{
			return;
		}
		GetItem(20).SetUIActive(false);
		GetItem(18).SetUIActive(true);
		ItemData = (ICookItemData)itemData;
		SetTypeName("Accessory", ECookListType.Machining);
		SvInfoView.RefreshMachining((IMachiningData)ItemData);
		GetItem(26).SetUIActive(false);
		MaterialSelectionCacheData.TmpSelectedMaterialData = new List<ISelectedData>();
		ShowMaterialItemRemoveControl = false;
		List<ISingleItemInfo> cookMaterialList = CookModel.Instance.GetCookMaterialList(ItemData.ItemId, ItemData.MainType);
		CookModel.Instance.CreateTmpMachiningItemList(cookMaterialList);
		MaterialScrollView.RefreshByData(cookMaterialList, RefreshMaterialNeedNum);
		bool flag = true;
		foreach (ISingleItemInfo item in cookMaterialList)
		{
			if (!item.Proto_IsUnlock)
			{
				flag = false;
				break;
			}
		}
		NumberSelect.SetUiActive(flag);
		GetItem(9).SetUIActive(flag);
		if (flag)
		{
			int maxCreateCount = CookController.Instance.GetMaxCreateCount(ItemData.ItemId, CookModel.Instance.CurrentCookListType);
			NumberSelect.ResetLimitMaxValue();
			NumberSelect.Refresh(maxCreateCount);
			NumberSelect.SetAddReduceButtonActive(state: true);
			NumberSelect.SetReduceButtonInteractive(state: false);
			GetItem(24).SetUIActive(false);
			GetItem(3).SetUIActive(false);
		}
	}
}
