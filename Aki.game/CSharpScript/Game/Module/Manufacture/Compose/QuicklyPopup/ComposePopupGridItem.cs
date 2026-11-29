using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;

public class ComposePopupGridItem : GridProxyAbstract<IComposePopupGridItemData>
{
	private enum EComp
	{
		BgEnough,
		TxtEnough,
		ItemScroll,
		Content,
		ItemGridL,
		TxtTips,
		Arrow,
		ItemGridR,
		PanelRight,
		BtnConfirmR,
		BtnSecConfirmR,
		Checked,
		Line,
		PnlNotEnough,
		Niagara
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposePopupGridItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposePopupGridItem composePopupGridItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					composePopupGridItem.ItemGrid = new ComposePopupMediumItemGrid();
					list.Add(composePopupGridItem.ItemGrid.CreateThenShowByActorAsync(((UActorComponent)composePopupGridItem.GetItem(7)).GetOwner()));
					composePopupGridItem.PurificationButton = new ButtonItem();
					list.Add(composePopupGridItem.PurificationButton.CreateThenShowByActorAsync(((UActorComponent)composePopupGridItem.GetItem(10)).GetOwner()));
					composePopupGridItem.NormalConfirmButton = new ButtonItem();
					list.Add(composePopupGridItem.NormalConfirmButton.CreateThenShowByActorAsync(((UActorComponent)composePopupGridItem.GetItem(9)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				composePopupGridItem.ConsumeItemScroll = new GenericScrollViewNew<ComposePopupScrollItemGrid, ISelectedData>(composePopupGridItem.GetScrollViewWithScrollbar(2), composePopupGridItem.CreateItemScrollGrid);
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

	public const int ITEM_INVALID_ID = -1;

	private ComposePopupMediumItemGrid? ItemGrid;

	private GenericScrollViewNew<ComposePopupScrollItemGrid, ISelectedData>? ConsumeItemScroll;

	private ButtonItem? PurificationButton;

	private ButtonItem? NormalConfirmButton;

	private IComposePopupGridItemData? CachedData;

	private int CachedGetWayId;

	public EUiViewName? BelongView;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ItemGrid?.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		ItemGrid.UseSelectedCoin = false;
		PurificationButton?.SetFunction(OnClickConfirm);
		NormalConfirmButton?.SetFunction(OnClickConfirm);
	}

	public override void Refresh(IComposePopupGridItemData data, bool isSelected, int gridIndex)
	{
		if (CachedData?.Item.ItemId != data.Item.ItemId)
		{
			StopNiagara();
		}
		CachedData = data;
		RefreshByState(data.State);
		RefreshMainItem(data.Item);
		if (data.ComposeList == null)
		{
			return;
		}
		List<ISelectedData> list = null;
		if (data.Item.ItemId == 2)
		{
			list = new List<ISelectedData>();
			list.Add(data.Item);
			foreach (ISelectedData compose in data.ComposeList)
			{
				list?.Add(compose);
			}
		}
		else
		{
			list = data.ComposeList;
		}
		if (data.State == EGridState.Purification || data.State == EGridState.Exchange)
		{
			RefreshItemScroll(list);
		}
		else
		{
			ConsumeItemScroll?.RefreshByData(list);
		}
	}

	private void RefreshByState(EGridState state)
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = state == EGridState.Enough;
		bool flag = state != EGridState.Enough && state != EGridState.NotEnough;
		bool uIActive2 = state == EGridState.NotEnough;
		bool flag2 = state == EGridState.Purification || state == EGridState.Exchange || state == EGridState.NotEnough;
		bool flag3 = state == EGridState.Purification;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(12);
		if (item4 != null)
		{
			item4.SetUIActive(flag2);
		}
		UUIItem? item5 = GetItem(13);
		if (item5 != null)
		{
			item5.SetUIActive(state == EGridState.NotEnough && CachedData.Item.ItemId != 2);
		}
		PurificationButton?.SetUiActive(flag3);
		NormalConfirmButton?.SetUiActive(flag2 && !flag3);
		string text;
		if (flag3)
		{
			text = null;
			if (CachedData.Item.ItemId == 2)
			{
				text = "AutoSynthesis_GetCellCreditBtn_Text";
			}
			else
			{
				Nullable synthesisFormulaByItemId = ComposeConfig.Instance.GetSynthesisFormulaByItemId(CachedData.Item.ItemId);
				if (synthesisFormulaByItemId.HasValue)
				{
					SynthesisFormula valueOrDefault = synthesisFormulaByItemId.GetValueOrDefault();
					if (valueOrDefault.IsCollect)
					{
						bool flag4 = false;
						if (CachedData.ComposeList != null)
						{
							foreach (ISelectedData compose in CachedData.ComposeList)
							{
								CSharpScript.Game.Module.Inventory.ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(compose.ItemId);
								if (itemConfigData != null && itemConfigData.ItemType == InventoryDefine.EItemType.Gift)
								{
									flag4 = true;
									break;
								}
							}
						}
						text = (flag4 ? "PrefabTextItem_4115765186_Text" : "GatherCraft_Btn");
						goto IL_01cf;
					}
				}
				text = "PrefabTextItem_4115765186_Text";
			}
			goto IL_01cf;
		}
		if (flag2)
		{
			string text2 = null;
			text2 = ((state != EGridState.Exchange) ? "AutoSynthesis_TrackBtn_Text" : "AutoSynthesis_ConversionBtn_Text");
			NormalConfirmButton?.SetShowText(text2);
		}
		goto IL_0211;
		IL_01cf:
		PurificationButton?.SetShowText(text);
		goto IL_0211;
		IL_0211:
		bool uIActive3 = flag;
		UUIText text3 = GetText(5);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(uIActive2);
		}
		if (state == EGridState.NotEnough)
		{
			Nullable itemFirstAccessByItemId = GetItemFirstAccessByItemId(CachedData.Item.ItemId);
			if (!itemFirstAccessByItemId.HasValue)
			{
				if (text3 != null)
				{
					text3.ShowTextNew("AutoSynthesis_Track_Tips");
				}
				CachedGetWayId = 0;
				return;
			}
			AccessPath value;
			if (CachedData.Item.ItemId == 2)
			{
				if (text3 != null)
				{
					text3.ShowTextNew("AutoSynthesis_CellCreditMissing_Tips");
				}
				uIActive3 = true;
				ConsumeItemScroll?.RefreshByData(new _003C_003Ez__ReadOnlySingleElementList<ISelectedData>(CachedData.Item));
			}
			else if (text3 != null)
			{
				value = itemFirstAccessByItemId.Value;
				text3.ShowTextNew(value.Description);
			}
			value = itemFirstAccessByItemId.Value;
			CachedGetWayId = value.Id;
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive3);
			}
		}
	}

	private Nullable GetItemFirstAccessByItemId(int itemId)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		int[] array = InventoryConfig.Instance.GetItemConfigData(itemId)?.ItemAccess;
		if (array == null || array.Length == 0)
		{
			return null;
		}
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("ComposePopupSkipBlackList");
		int[] array2 = array;
		foreach (int num in array2)
		{
			if (ListExtensions.IndexOf<int>(intArrayConfig, num) >= 0 || !SkipInterfaceModel.Instance.CheckAccessPathCondition(num))
			{
				continue;
			}
			Nullable configById = GetWayConfig.Instance.GetConfigById(num);
			if (configById.HasValue)
			{
				AccessPath value = configById.Value;
				if (value.Type != 1)
				{
					return configById;
				}
			}
		}
		return null;
	}

	private void RefreshMainItem(ISelectedData selectedData)
	{
		ItemGrid?.Refresh(selectedData, isSelected: false, 0);
		ItemGrid?.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
		{
			OpenItemTipsBySelectedData(selectedData);
		});
	}

	private void RefreshItemScroll(IList<ISelectedData> data)
	{
		int value = ConfigCommonParamById.GetIntConfig("CraftingMaterialGridNum").Value;
		List<ISelectedData> list = new List<ISelectedData>(data);
		for (int i = data.Count; i < value; i++)
		{
			list.Add(new SelectedData
			{
				ItemId = -1,
				IncId = 0,
				Count = 0,
				SelectedCount = 0
			});
		}
		ConsumeItemScroll?.RefreshByData(list);
	}

	private ComposePopupScrollItemGrid CreateItemScrollGrid()
	{
		return new ComposePopupScrollItemGrid
		{
			OnToggleCallback = OpenItemTipsBySelectedData
		};
	}

	private void OpenItemTipsBySelectedData(ISelectedData selectedData)
	{
		ItemController.Instance.OpenItemTipsByItemId(selectedData.ItemId);
		ComposeModel.Instance.ComposeSelectItem = selectedData;
		ComposeModel.Instance.ComposeSkipSourceView = BelongView;
		InventoryModel.Instance.SetItemNeedCount(selectedData.Count - selectedData.SelectedCount);
	}

	private void OnClickConfirm(int _)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		if (CachedData == null)
		{
			return;
		}
		switch (CachedData.State)
		{
		case EGridState.Purification:
		{
			List<SingleItemInfo> list = new List<SingleItemInfo>();
			if (CachedData.ComposeList != null)
			{
				foreach (ISelectedData compose in CachedData.ComposeList)
				{
					list.Add(new SingleItemInfo
					{
						ItemId = compose.ItemId,
						ItemNum = compose.Count
					});
				}
			}
			int composeCount = CachedData.Item.Count - CachedData.Item.SelectedCount;
			UniTaskExtensions.Forget(ComposeController.Instance.SendSynthesisItemRequestNew(CachedData.Item.ItemId, composeCount, list, () =>
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("AutoSynthesis_PurificationFinish_Tips");
			}));
			PlayNiagara();
			break;
		}
		case EGridState.Exchange:
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (CachedData.ComposeList != null)
			{
				foreach (ISelectedData compose2 in CachedData.ComposeList)
				{
					dictionary[compose2.ItemId] = compose2.Count;
				}
			}
			UniTaskExtensions.Forget(ComposeController.Instance.SendBatchMaterialReplaceRequest(CachedData.Item.ItemId, dictionary, () =>
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("AutoSynthesis_SynthesizeFinish_Tips");
			}));
			PlayNiagara();
			break;
		}
		case EGridState.NotEnough:
			if (CachedGetWayId == 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("SkipTask_Prevent");
			}
			else
			{
				SkipTaskManager.RunByConfigId(CachedGetWayId, CachedData.Item.ItemId);
			}
			break;
		case EGridState.Enough:
			break;
		}
	}

	private void PlayNiagara()
	{
		UUINiagara? uiNiagara = GetUiNiagara(14);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(true);
		}
	}

	public void StopNiagara()
	{
		UUINiagara? uiNiagara = GetUiNiagara(14);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
	}
}
