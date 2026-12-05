using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.Cook;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.Manufacture.Common.Item;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Forging.View;

public class ForgingIngredientsVerticalView : UiPanelBase
{
	private class EVerticalGroupComponents
	{
		public const int SvInfo = 0;

		public const int PnlLimit = 1;

		public const int TxtLimitNum = 2;

		public const int PnlQuota = 3;

		public const int TxtQuotaNum = 4;

		public const int AmountItem = 8;

		public const int PnlCost = 9;

		public const int MakeCount = 10;

		public const int TxtCost = 11;

		public const int TxtPlace = 12;

		public const int ImgCostIcon = 13;

		public const int PnlTitle = 16;

		public const int TxtMaterialBarTitle = 17;

		public const int PnlLeftItem = 18;

		public const int MaterialScrollView = 19;

		public const int PnlCenterItem = 20;

		public const int LockGrid = 21;

		public const int PnlLock = 22;

		public const int TxtLock = 23;

		public const int PnlLimitedTime = 24;

		public const int TxtTime = 25;

		public const int ProficiencyView = 26;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ForgingIngredientsVerticalView _003C_003E4__this;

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
			ForgingIngredientsVerticalView forgingIngredientsVerticalView = _003C_003E4__this;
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
					forgingIngredientsVerticalView.MaterialScrollView = new GenericScrollViewNew<ManufactureMaterialItem, ISingleItemInfo>(forgingIngredientsVerticalView.GetScrollViewWithScrollbar(19), forgingIngredientsVerticalView.OnMaterialItemCreate);
					forgingIngredientsVerticalView.SvInfoView = new SvInfo();
					val2 = forgingIngredientsVerticalView.SvInfoView.CreateByActorAsync(((UActorComponent)forgingIngredientsVerticalView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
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
				forgingIngredientsVerticalView.SvInfoView.SetActive(visibility: true);
				forgingIngredientsVerticalView.ProficiencyViewComponent = new ProficiencyView();
				val2 = forgingIngredientsVerticalView.ProficiencyViewComponent.CreateThenShowByActorAsync(((UActorComponent)forgingIngredientsVerticalView.GetItem(26)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_0138;
				IL_0138:
				val.GetResult();
				forgingIngredientsVerticalView.ProficiencyViewComponent.BindChangeRoleClick(forgingIngredientsVerticalView.OnClickChangeRole);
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

	private int Count = 1;

	private SvInfo? SvInfoView;

	private NumberSelectComponent? NumberSelect;

	private IWeaponForgingData? ItemData;

	private MediumItemGrid? UnlockMaterialComponent;

	private Action? ChangeRoleClickCall;

	private GenericScrollViewNew<ManufactureMaterialItem, ISingleItemInfo>? MaterialScrollView;

	private ProficiencyView? ProficiencyViewComponent;

	private bool HasCoin;

	private int SingleNeedCoinCount;

	public int GetManufactureCount()
	{
		return Count;
	}

	protected override void OnRegisterComponent()
	{
		int num = 21;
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

	protected override void OnStart()
	{
		GetItem(1).SetUIActive(false);
		GetText(17).ShowTextNew("PrefabTextItem_MaterialChoose_Text");
		GetText(23).ShowTextNew("NeedMaterialTitleText");
		UnlockMaterialComponent = new MediumItemGrid();
		UnlockMaterialComponent.Initialize(((UActorComponent)GetItem(21)).GetOwner());
		UnlockMaterialComponent.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		UnlockMaterialComponent.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
		{
			int itemId = (int)callbackParameter.Data;
			ItemController.Instance.OpenItemTipsByItemId(itemId);
		});
		UUIItem item = GetItem(8);
		NumberSelect = new NumberSelectComponent(item);
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = 0,
			ValueChangeFunction = SetSum
		};
		NumberSelect.Init(data);
		NumberSelect.SetNumberSelectTipsVisible(bVisible: false);
		NumberSelect.SetAddReduceButtonActive(state: true);
		SvInfoView.ChangeRoleClickDelegate = OnClickChangeRole;
		SvInfoView.SetTypeNameVisible(visible: false);
		((UUIItem)GetText(12)).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		SvInfoView.Destroy();
	}

	public void BindChangeClickCall(Action func)
	{
		ChangeRoleClickCall = func;
	}

	private void OnClickChangeRole()
	{
		if (ChangeRoleClickCall != null)
		{
			ChangeRoleClickCall();
		}
	}

	private ManufactureMaterialItem OnMaterialItemCreate()
	{
		ManufactureMaterialItem manufactureMaterialItem = new ManufactureMaterialItem();
		manufactureMaterialItem.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		manufactureMaterialItem.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
		{
			ISingleItemInfo singleItemInfo = (ISingleItemInfo)callbackParameter.Data;
			ItemController.Instance.OpenItemTipsByItemId(singleItemInfo.Proto_ItemId);
		});
		return manufactureMaterialItem;
	}

	private void SetSum(int sum)
	{
		Count = sum;
		if (ItemData != null)
		{
			int maxCreateCount = ForgingController.Instance.GetMaxCreateCount(ItemData.ItemId);
			NumberSelect.SetAddButtonInteractive(sum < maxCreateCount);
			NumberSelect.SetReduceButtonInteractive(sum > 1);
		}
		RefreshMaterialNeedNum();
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "Text_ItemSelectForgeQuantityTip_text", new _003C_003Ez__ReadOnlySingleElementList<object>(Count));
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

	private void RefreshCommon(IWeaponForgingData data)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		Count = 1;
		int maxCreateCount = CommonManager.Instance.GetMaxCreateCount(ItemData.ItemId);
		NumberSelect.Refresh(maxCreateCount);
		NumberSelect.SetAddReduceButtonActive(state: true);
		NumberSelect.SetReduceButtonInteractive(state: false);
		SvInfoView.SetDescVisible(visible: true);
		SvInfoView.SetDescBgVisible(visible: false);
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(data.ItemId);
		InventoryConfig instance = InventoryConfig.Instance;
		ForgeFormula value = forgeFormulaById.Value;
		Nullable weaponItemConfig = instance.GetWeaponItemConfig(value.ItemId);
		string[] weaponConfigDescParams = WeaponModel.Instance.GetWeaponConfigDescParams(weaponItemConfig.Value, 1);
		WeaponConf value2 = weaponItemConfig.Value;
		string desc = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(value2.Desc, (string)null), weaponConfigDescParams);
		value = forgeFormulaById.Value;
		string text;
		if (!StringUtils.IsEmpty(value.Background))
		{
			CookConfig instance2 = CookConfig.Instance;
			value = forgeFormulaById.Value;
			text = instance2.GetLocalText(value.Background);
		}
		else
		{
			text = "";
		}
		string descBg = text;
		SvInfoView.SetDesc(desc);
		SvInfoView.SetDescBg(descBg);
		ProficiencyViewComponent.SetExpNumVisible(visible: false);
	}

	private (bool hasCoin, int coinCount, List<ISingleItemInfo> list) FilterMaterialList(List<ISingleItemInfo> list)
	{
		bool item = false;
		int item2 = 0;
		List<ISingleItemInfo> list2 = new List<ISingleItemInfo>(list.Count);
		foreach (ISingleItemInfo item3 in list)
		{
			if (item3.Proto_ItemId != ComposeController.Instance.ComposeCoinId)
			{
				list2.Add(item3);
				continue;
			}
			item = true;
			item2 = item3.Proto_ItemNum;
		}
		return (hasCoin: item, coinCount: item2, list: list2);
	}

	private void RefreshMaterial()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData.IsUnlock > 0)
		{
			GetItem(20).SetUIActive(false);
			GetItem(18).SetUIActive(true);
			List<ISingleItemInfo> forgingMaterialList = ForgingModel.Instance.GetForgingMaterialList(ItemData.ItemId);
			(bool, int, List<ISingleItemInfo>) tuple = FilterMaterialList(forgingMaterialList);
			MaterialScrollView.RefreshByData(tuple.Item3, RefreshMaterialNeedNum);
			(HasCoin, SingleNeedCoinCount, _) = tuple;
			return;
		}
		GetItem(20).SetUIActive(true);
		GetItem(18).SetUIActive(false);
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(ItemData.ItemId);
		InventoryConfig instance = InventoryConfig.Instance;
		ForgeFormula value = forgeFormulaById.Value;
		Nullable itemConfig = instance.GetItemConfig(value.FormulaItemId);
		if (itemConfig.HasValue)
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
			value = forgeFormulaById.Value;
			propMediumItemGrid.Data = value.FormulaItemId;
			value = forgeFormulaById.Value;
			propMediumItemGrid.ItemConfigId = value.FormulaItemId;
			ItemInfo value2 = itemConfig.Value;
			propMediumItemGrid.BottomTextId = value2.Name;
			propMediumItemGrid.IsProhibit = true;
			propMediumItemGrid.IsOmitBottomText = true;
			PropMediumItemGrid parameters = propMediumItemGrid;
			UnlockMaterialComponent.Apply(parameters);
		}
	}

	private bool CheckDataValid(IWeaponForgingData itemData)
	{
		if (itemData == null)
		{
			Log.Instance.Error((ELogModule)176, (ELogAuthor)50, "缺少itemData数据", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private void SetSelectedRoleTexture()
	{
		int value = CommonManager.Instance.GetCurrentRoleId().Value;
		if (value != 0)
		{
			ProficiencyViewComponent.SetRoleTexture(value);
		}
	}

	private void SetRecommendedRoleTexture(IWeaponForgingData itemData)
	{
		if (CheckDataValid(itemData))
		{
			int num = CommonManager.Instance.GetCurrentRoleId().Value;
			if (num == 0)
			{
				num = PlayerInfoModel.Instance.GetPlayerRoleId();
				CommonManager.Instance.SetCurrentRoleId(num);
			}
			if (num != 0)
			{
				ProficiencyViewComponent.SetRoleTexture(num);
			}
		}
	}

	public void RefreshHelpRole()
	{
		SetSelectedRoleTexture();
	}

	public void OnSecondTimerRefresh()
	{
		if (ItemData != null)
		{
			RefreshLimitTime(ItemData);
		}
	}

	private void RefreshLimitTime(IWeaponForgingData itemData)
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

	private void RefreshLimitCount(IWeaponForgingData itemData)
	{
		if (itemData.TotalMakeCountInLimitTime <= 0)
		{
			GetItem(3).SetUIActive(false);
			NumberSelect.ResetLimitMaxValue();
			return;
		}
		int num = itemData.TotalMakeCountInLimitTime - itemData.MadeCountInLimitTime;
		NumberSelect.SetLimitMaxValue(Math.Max(1, num));
		string text = num.ToString();
		if (num == 0)
		{
			text = StringUtils.Format("<color=#c25757>{0}</color>", new string[1] { num.ToString() });
		}
		GetItem(3).SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "MakeLimit", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text, itemData.TotalMakeCountInLimitTime }));
	}

	private void RefreshCost(bool hasCoin, int count)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(12)).GetParentAsUIItem().SetUIActive(hasCoin);
		if (hasCoin)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(ComposeController.Instance.ComposeCoinId);
			Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(ComposeController.Instance.ComposeCoinId);
			if (itemCountByConfigId < count)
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

	public void RefreshForging(IWeaponForgingData data)
	{
		RefreshLimitTime(data);
		RefreshLimitCount(data);
		RefreshCommon(data);
		RefreshMaterial();
		SvInfoView.SetWeaponAttribute(data);
		if (data.IsUnlock > 0)
		{
			ProficiencyViewComponent.SetActive(visibility: false);
			SetRecommendedRoleTexture(ItemData);
			NumberSelect.SetActive(visibility: true);
			GetItem(22).SetUIActive(false);
			GetItem(16).SetUIActive(true);
			GetItem(9).SetUIActive(true);
		}
		else
		{
			ProficiencyViewComponent.SetActive(visibility: false);
			NumberSelect.SetActive(visibility: false);
			GetItem(22).SetUIActive(true);
			GetItem(16).SetUIActive(false);
			GetItem(9).SetUIActive(false);
		}
	}
}
