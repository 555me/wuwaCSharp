using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.Item;

public class ComposeItem : GridProxyAbstract<IBaseItemData>
{
	private class EComposeContentItemDefine
	{
		public const int ComposeExtendToggle = 6;

		public const int LockItem = 7;

		public const int ShadowItem = 8;

		public const int NewItem = 9;

		public const int QualitySprite = 10;

		public const int IconTexture = 11;

		public const int TxtName = 12;
	}

	private IBaseItemData? ItemData;

	private Action<IBaseItemData>? OnClickedCallback;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action<EToggleState>(OnItemButtonClicked));
		BtnBindInfo = list2;
	}

	public override void Refresh(IBaseItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		RefreshName();
		RefreshQuality();
		RefreshIcon();
		RefreshLock();
		RefreshShadow();
		RefreshNew();
		Selected(isSelected, fire: false);
	}

	private void RefreshName()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(GetConfigId(ItemData));
		ComposeConfig instance = ComposeConfig.Instance;
		SynthesisFormula value = synthesisFormulaById.Value;
		string localText = instance.GetLocalText(value.Name);
		GetText(12).SetText(localText, true);
	}

	private void RefreshQuality()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		switch (GetMainType(ItemData))
		{
		case EComposeListType.ReagentProduction:
			if (((IReagentProductionData)ItemData).SubType == ESubComposeDataType.ComposeMenu)
			{
				SetItemQualityIcon(GetSprite(10), GetConfigId(ItemData), null, (EQualityIconType)0);
				return;
			}
			break;
		case EComposeListType.Structure:
			if (((IStructureData)ItemData).SubType == ESubStructureDataType.StructureMenu)
			{
				SetItemQualityIcon(GetSprite(10), GetConfigId(ItemData), null, (EQualityIconType)0);
				return;
			}
			break;
		}
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(GetConfigId(ItemData));
		UUISprite? sprite = GetSprite(10);
		SynthesisFormula value = synthesisFormulaById.Value;
		SetItemQualityIcon(sprite, value.ItemId, null, (EQualityIconType)0);
	}

	private void RefreshIcon()
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		SynthesisFormula value;
		switch (GetMainType(ItemData))
		{
		case EComposeListType.ReagentProduction:
			if (((IReagentProductionData)ItemData).SubType == ESubComposeDataType.Compose)
			{
				Nullable synthesisFormulaById4 = ComposeConfig.Instance.GetSynthesisFormulaById(GetConfigId(ItemData));
				UUITexture? texture4 = GetTexture(11);
				value = synthesisFormulaById4.Value;
				SetItemIcon(texture4, value.ItemId);
			}
			else
			{
				SetItemIcon(GetTexture(11), GetConfigId(ItemData));
			}
			break;
		case EComposeListType.Structure:
			if (((IStructureData)ItemData).SubType == ESubStructureDataType.Structure)
			{
				Nullable synthesisFormulaById3 = ComposeConfig.Instance.GetSynthesisFormulaById(GetConfigId(ItemData));
				UUITexture? texture3 = GetTexture(11);
				value = synthesisFormulaById3.Value;
				SetItemIcon(texture3, value.ItemId);
			}
			else
			{
				SetItemIcon(GetTexture(11), GetConfigId(ItemData));
			}
			break;
		case EComposeListType.Purification:
		{
			Nullable synthesisFormulaById2 = ComposeConfig.Instance.GetSynthesisFormulaById(GetConfigId(ItemData));
			UUITexture? texture2 = GetTexture(11);
			value = synthesisFormulaById2.Value;
			SetItemIcon(texture2, value.ItemId);
			break;
		}
		case EComposeListType.Collect:
		{
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(GetConfigId(ItemData));
			UUITexture? texture = GetTexture(11);
			value = synthesisFormulaById.Value;
			SetItemIcon(texture, value.ItemId);
			break;
		}
		case EComposeListType.Exchange:
			break;
		}
	}

	private void RefreshLock()
	{
		switch (GetMainType(ItemData))
		{
		case EComposeListType.ReagentProduction:
			GetItem(7).SetUIActive(false);
			break;
		case EComposeListType.Structure:
			GetItem(7).SetUIActive(false);
			break;
		case EComposeListType.Purification:
		{
			IPurificationData purificationData = (IPurificationData)ItemData;
			GetItem(7).SetUIActive(purificationData.IsUnlock == 0);
			break;
		}
		case EComposeListType.Collect:
		{
			ICollectData collectData = (ICollectData)ItemData;
			GetItem(7).SetUIActive(collectData.IsUnlock == 0);
			break;
		}
		case EComposeListType.Exchange:
			break;
		}
	}

	private void RefreshShadow()
	{
		switch (GetMainType(ItemData))
		{
		case EComposeListType.ReagentProduction:
		{
			IReagentProductionData reagentProductionData = (IReagentProductionData)ItemData;
			if (reagentProductionData.SubType == ESubComposeDataType.ComposeMenu)
			{
				GetItem(8).SetUIActive(false);
				break;
			}
			bool flag3 = ComposeController.Instance.CheckCanReagentProduction(reagentProductionData.ConfigId);
			GetItem(8).SetUIActive(!flag3);
			break;
		}
		case EComposeListType.Structure:
		{
			IStructureData structureData = (IStructureData)ItemData;
			if (structureData.SubType == ESubStructureDataType.StructureMenu)
			{
				GetItem(8).SetUIActive(false);
				break;
			}
			bool flag2 = ComposeController.Instance.CheckCanStructure(structureData.ConfigId);
			GetItem(8).SetUIActive(!flag2);
			break;
		}
		case EComposeListType.Purification:
		{
			IPurificationData purificationData = (IPurificationData)ItemData;
			if (ComposeModel.Instance.GetPurificationDataById(purificationData.ConfigId).IsUnlock == 0)
			{
				GetItem(8).SetUIActive(true);
				break;
			}
			bool flag4 = ComposeController.Instance.CheckCanPurification(purificationData.ConfigId);
			GetItem(8).SetUIActive(!flag4);
			break;
		}
		case EComposeListType.Collect:
		{
			ICollectData collectData = (ICollectData)ItemData;
			if (ComposeModel.Instance.GetCollectDataById(collectData.ConfigId).IsUnlock == 0)
			{
				GetItem(8).SetUIActive(true);
				break;
			}
			bool flag = ComposeController.Instance.CheckCanCollect(collectData.ConfigId);
			GetItem(8).SetUIActive(!flag);
			break;
		}
		case EComposeListType.Exchange:
			break;
		}
	}

	private void RefreshNew()
	{
		GetItem(9).SetUIActive(GetIsNew(ItemData));
	}

	public void BindOnClickedCallback(Action<object> onItemButtonClicked)
	{
		OnClickedCallback = onItemButtonClicked;
	}

	public override void OnSelected(bool fireEvent)
	{
		Selected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		Selected(bSelected: false);
	}

	private void Selected(bool bSelected, bool fire = true)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(6);
		if (bSelected)
		{
			extendToggle.SetToggleState((EToggleState)1, fire, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void OnItemButtonClicked(EToggleState state)
	{
		if (OnClickedCallback != null)
		{
			OnClickedCallback(ItemData);
			RefreshNew();
		}
	}

	private int GetConfigId(object data)
	{
		if (data is ICollectData collectData)
		{
			return collectData.ConfigId;
		}
		if (data is IPurificationData purificationData)
		{
			return purificationData.ConfigId;
		}
		if (data is IReagentProductionData reagentProductionData)
		{
			return reagentProductionData.ConfigId;
		}
		if (data is IStructureData structureData)
		{
			return structureData.ConfigId;
		}
		return 0;
	}

	private EComposeListType GetMainType(object data)
	{
		if (data is ICollectData collectData)
		{
			return collectData.MainType;
		}
		if (data is IPurificationData purificationData)
		{
			return purificationData.MainType;
		}
		if (data is IReagentProductionData reagentProductionData)
		{
			return reagentProductionData.MainType;
		}
		if (data is IStructureData structureData)
		{
			return structureData.MainType;
		}
		return EComposeListType.Purification;
	}

	private bool GetIsNew(object data)
	{
		if (data is ICollectData collectData)
		{
			return collectData.IsNew;
		}
		if (data is IPurificationData purificationData)
		{
			return purificationData.IsNew;
		}
		if (data is IReagentProductionData reagentProductionData)
		{
			return reagentProductionData.IsNew;
		}
		if (data is IStructureData structureData)
		{
			return structureData.IsNew;
		}
		return false;
	}
}
