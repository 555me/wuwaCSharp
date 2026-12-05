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
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeIngredientsVerticalView : UiPanelBase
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

		public ComposeIngredientsVerticalView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposeIngredientsVerticalView composeIngredientsVerticalView = _003C_003E4__this;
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
						goto IL_012c;
					}
					composeIngredientsVerticalView.MaterialScrollView = new GenericScrollViewNew<ManufactureMaterialItem, ISingleItemInfo>(composeIngredientsVerticalView.GetScrollViewWithScrollbar(19), composeIngredientsVerticalView.OnMaterialItemCreate);
					composeIngredientsVerticalView.SvInfoView = new SvInfo();
					val2 = composeIngredientsVerticalView.SvInfoView.CreateByActorAsync(((UActorComponent)composeIngredientsVerticalView.GetItem(0)).GetOwner());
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
				composeIngredientsVerticalView.ProficiencyViewComponent = new ProficiencyView();
				val2 = composeIngredientsVerticalView.ProficiencyViewComponent.CreateThenShowByActorAsync(((UActorComponent)composeIngredientsVerticalView.GetItem(26)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_012c;
				IL_012c:
				val.GetResult();
				composeIngredientsVerticalView.ProficiencyViewComponent.BindChangeRoleClick(composeIngredientsVerticalView.OnClickChangeRole);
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

	private IBaseItemData? ItemData;

	private int Count = 1;

	private NumberSelectComponent? NumberSelect;

	private Action? ChangeRoleClickCall;

	private GenericScrollViewNew<ManufactureMaterialItem, ISingleItemInfo>? MaterialScrollView;

	private bool HasCoin;

	private int SingleNeedCoinCount;

	private MediumItemGrid? UnlockMaterialComponent;

	private ProficiencyView? ProficiencyViewComponent;

	public int GetManufactureCount()
	{
		return Count;
	}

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
		SvInfoView.SetActive(visibility: true);
		GetItem(1).SetUIActive(false);
		GetItem(9).SetUIActive(true);
		GetItem(22).SetUIActive(false);
		GetItem(16).SetUIActive(true);
		GetText(23).ShowTextNew("NeedMaterialTitleText");
		GetText(17).ShowTextNew("PrefabTextItem_MaterialChoose_Text");
		GetItem(18).SetUIActive(true);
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

	private void SetSum(int sum)
	{
		Count = sum;
		RefreshMaterialNeedNum();
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "Text_ItemSelectSynthesisQuantityTip_text", new _003C_003Ez__ReadOnlySingleElementList<object>(Count));
		if (ItemData != null && ItemData is IReagentProductionData)
		{
			int maxCreateCount = ComposeController.Instance.GetMaxCreateCount(ItemData.ConfigId);
			NumberSelect.SetAddButtonInteractive(sum < maxCreateCount);
			NumberSelect.SetReduceButtonInteractive(sum > 1);
			RefreshProficiency((IReagentProductionData)ItemData);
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

	protected override void OnBeforeDestroy()
	{
		SvInfoView = null;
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

	private void SetTypeName(string tag)
	{
		string textById = TextConfig.Instance.GetTextById(tag);
		SvInfoView.SetTypeName();
		ProficiencyViewComponent.SetTypeContent(textById);
	}

	private void SetExpNum(int count, int single, int sum, int times)
	{
		ProficiencyViewComponent.SetExpNum(count, single, sum, times);
	}

	private bool CheckDataValid(IBaseItemData itemData)
	{
		if (itemData == null)
		{
			Log.Instance.Error((ELogModule)176, (ELogAuthor)50, "缺少itemData数据", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private void SetSelectedRoleTexture(int itemId)
	{
		int? currentRoleId = CommonManager.Instance.GetCurrentRoleId();
		if (currentRoleId.HasValue)
		{
			ProficiencyViewComponent.SetRoleTexture(currentRoleId.Value, itemId);
		}
	}

	private void SetRecommendedRoleTexture(IBaseItemData itemData)
	{
		if (CheckDataValid(itemData))
		{
			int num = CommonManager.Instance.GetCurrentRoleId().Value;
			if (num == 0)
			{
				num = CommonManager.Instance.GetManufactureRoleId(itemData.ConfigId).Value;
				CommonManager.Instance.SetCurrentRoleId(num);
			}
			if (num == 0)
			{
				num = PlayerInfoModel.Instance.GetPlayerRoleId();
				CommonManager.Instance.SetCurrentRoleId(num);
			}
			if (num != 0)
			{
				ProficiencyViewComponent.SetRoleTexture(num, itemData.ConfigId);
			}
		}
	}

	private (bool hasCoin, int coinCount, List<ISingleItemInfo> ret) FilterMaterialList(List<ISingleItemInfo> list)
	{
		bool item = false;
		int item2 = 0;
		List<ISingleItemInfo> list2 = new List<ISingleItemInfo>();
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
		return (hasCoin: item, coinCount: item2, ret: list2);
	}

	private void RefreshCommon(IBaseItemData data)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData != null && ItemData.ConfigId != data.ConfigId)
		{
			ComposeModel.Instance.CurrentComposeRoleId = 0;
		}
		ItemData = data;
		Count = 1;
		int maxCreateCount = ComposeController.Instance.GetMaxCreateCount(ItemData.ConfigId);
		NumberSelect.Refresh(maxCreateCount);
		NumberSelect.SetAddReduceButtonActive(state: true);
		NumberSelect.SetReduceButtonInteractive(state: false);
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
		SvInfoView.SetDescVisible(visible: true);
		SvInfoView.SetDescBgVisible(visible: false);
		CSharpScript.Game.Module.Item.ItemConfig instance = CSharpScript.Game.Module.Item.ItemConfig.Instance;
		SynthesisFormula value = synthesisFormulaById.Value;
		string desc = instance.GetItemAttributeDesc(value.ItemId) ?? string.Empty;
		value = synthesisFormulaById.Value;
		string text;
		if (!StringUtils.IsEmpty(value.ComposeBackground))
		{
			CookConfig instance2 = CookConfig.Instance;
			value = synthesisFormulaById.Value;
			text = instance2.GetLocalText(value.ComposeBackground);
		}
		else
		{
			text = "";
		}
		string descBg = text;
		SvInfoView.SetDesc(desc);
		SvInfoView.SetDescBg(descBg);
		NumberSelect.SetUiActive(data.IsUnlock > 0);
		GetItem(9).SetUIActive(data.IsUnlock > 0);
		if (data.IsUnlock > 0)
		{
			GetItem(20).SetUIActive(false);
			GetItem(18).SetUIActive(true);
			List<ISingleItemInfo> composeMaterialList = ComposeModel.Instance.GetComposeMaterialList(data.ConfigId);
			(bool hasCoin, int coinCount, List<ISingleItemInfo> ret) tuple = FilterMaterialList(composeMaterialList);
			bool item = tuple.hasCoin;
			int item2 = tuple.coinCount;
			List<ISingleItemInfo> item3 = tuple.ret;
			HasCoin = item;
			SingleNeedCoinCount = item2;
			MaterialScrollView.RefreshByData(item3, RefreshMaterialNeedNum);
			return;
		}
		GetItem(20).SetUIActive(true);
		GetItem(18).SetUIActive(false);
		Nullable synthesisFormulaById2 = ComposeConfig.Instance.GetSynthesisFormulaById(ItemData.ConfigId);
		InventoryConfig instance3 = InventoryConfig.Instance;
		value = synthesisFormulaById2.Value;
		Nullable itemConfig = instance3.GetItemConfig(value.FormulaItemId);
		if (itemConfig.HasValue)
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
			value = synthesisFormulaById2.Value;
			propMediumItemGrid.Data = value.FormulaItemId;
			value = synthesisFormulaById2.Value;
			propMediumItemGrid.ItemConfigId = value.FormulaItemId;
			ItemInfo value2 = itemConfig.Value;
			propMediumItemGrid.BottomTextId = value2.Name;
			propMediumItemGrid.IsProhibit = true;
			propMediumItemGrid.IsOmitBottomText = true;
			PropMediumItemGrid parameters = propMediumItemGrid;
			UnlockMaterialComponent.Apply(parameters);
		}
	}

	public void BindChangeClickCall(Action func)
	{
		ChangeRoleClickCall = func;
	}

	private void RefreshProficiency(IReagentProductionData data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
		SynthesisFormula value = synthesisFormulaById.Value;
		int proficiency = value.Proficiency;
		value = synthesisFormulaById.Value;
		int maxProficiencyCount = value.MaxProficiencyCount;
		SetExpNum(data.ComposeCount, proficiency, maxProficiencyCount, Count);
	}

	public void OnSecondTimerRefresh()
	{
		if (ItemData != null)
		{
			RefreshLimitTime(ItemData);
		}
	}

	public void RefreshProficiencyAndHelpRole(IReagentProductionData data)
	{
		RefreshProficiency(data);
		SetSelectedRoleTexture(data.ConfigId);
	}

	public void RefreshHelpRole()
	{
		SetSelectedRoleTexture(ItemData.ConfigId);
	}

	private void RefreshLimitTime(IBaseItemData itemData)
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

	private void RefreshLimitCount(IBaseItemData itemData)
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

	private void SetProficiencyViewVisible(bool visible, bool keepShowRole = false)
	{
		if (keepShowRole)
		{
			ProficiencyViewComponent.SetExpVisible(visible);
		}
		else
		{
			ProficiencyViewComponent.SetActive(visible);
		}
	}

	public void RefreshReagentProduction(IReagentProductionData data)
	{
		RefreshLimitTime(data);
		RefreshLimitCount(data);
		RefreshCommon(data);
		SetProficiencyViewVisible(visible: true, keepShowRole: true);
		SetTypeName("Material");
		RefreshProficiency(data);
		SetRecommendedRoleTexture(data);
	}

	public void RefreshStructure(IStructureData data)
	{
		RefreshLimitTime(data);
		RefreshLimitCount(data);
		RefreshCommon(data);
		SetTypeName("Prop");
		SetProficiencyViewVisible(visible: false, keepShowRole: true);
		SetRecommendedRoleTexture(data);
	}

	public void RefreshPurification(IPurificationData data)
	{
		RefreshLimitTime(data);
		RefreshLimitCount(data);
		RefreshCommon(data);
		SetTypeName("Material");
		SetProficiencyViewVisible(visible: false, keepShowRole: true);
		SetRecommendedRoleTexture(data);
		if (data.IsUnlock <= 0)
		{
			NumberSelect.Refresh(0);
		}
	}
}
