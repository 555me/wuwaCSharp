using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class VisionIdentifyAttributeItem : GridProxyAbstract<AttrListScrollData>
{
	private enum EComponent
	{
		AttributeText,
		BeforeText,
		ArrowItem,
		AfterText,
		AttributeTexture
	}

	public override void Refresh(AttrListScrollData data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture))
		};
	}

	public void Update(AttrListScrollData data)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(data.Id);
		if (propertyIndexInfo.HasValue)
		{
			PropertyIndex value = propertyIndexInfo.Value;
			SetTextureByPath(value.Icon, GetTexture(4));
			UUIText? text = GetText(0);
			value = propertyIndexInfo.Value;
			text.ShowTextNew(value.Name);
			GetText(1).SetText(AttributeModel.Instance.GetFormatAttributeValueString(data.Id, data.BaseValue, data.IsRatio), true);
			GetText(3).SetText(AttributeModel.Instance.GetFormatAttributeValueString(data.Id, data.AddValue, data.IsRatio), true);
			GetItem(2).SetUIActive(data.AddValue - data.BaseValue > 0.0);
			((UUIItem)GetText(3)).SetUIActive(data.AddValue - data.BaseValue > 0.0);
		}
	}
}
