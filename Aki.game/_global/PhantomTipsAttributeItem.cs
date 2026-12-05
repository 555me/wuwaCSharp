using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomTipsAttributeItem : UiPanelBase
{
	private enum EComponent
	{
		AttributeIcon,
		AttributeName,
		AttributeValue
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public void RefreshUi(AttrListScrollData attributeData)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(attributeData.Id);
		UUIText? text = GetText(1);
		PropertyIndex value = propertyIndexInfo.Value;
		text.ShowTextNew(value.Name);
		value = propertyIndexInfo.Value;
		SetTextureShowUntilLoaded(value.Icon, GetTexture(0));
		string formatAttributeValueString = AttributeModel.Instance.GetFormatAttributeValueString(attributeData.Id, attributeData.BaseValue, attributeData.IsRatio);
		GetText(2).SetText(formatAttributeValueString, true);
	}
}
