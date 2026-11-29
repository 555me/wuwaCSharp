using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AttributeSelectItem : UiPanelBase
{
	private enum EToggleComponent
	{
		IconAttribute,
		TextName,
		TextValue,
		PanelSelect,
		PanelConfirm
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	private void RefreshByData(IRefineAttrItemData data)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		GetItem(3).SetUIActive(false);
		GetItem(4).SetUIActive(true);
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(data.PropIndexId);
		UUIText? text = GetText(1);
		PropertyIndex value = propertyIndexInfo.Value;
		text.ShowTextNew(value.Name);
		value = propertyIndexInfo.Value;
		SetTextureShowUntilLoaded(value.Icon, GetTexture(0));
		PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(data.PropItemId);
		bool isRatio = phantomMainPropertyItemId.AddType == 2;
		double propRatioValue = TipsDataTool.GetPropRatioValue(phantomMainPropertyItemId.StandardProperty, isRatio);
		string formatAttributeValueString = AttributeModel.Instance.GetFormatAttributeValueString(data.PropIndexId, propRatioValue, isRatio);
		GetText(2).SetText(formatAttributeValueString, true);
	}

	public void RefreshUi(IRefineAttrItemData? data)
	{
		if (data != null)
		{
			RefreshByData(data);
			return;
		}
		GetItem(3).SetUIActive(true);
		GetItem(4).SetUIActive(false);
	}
}
