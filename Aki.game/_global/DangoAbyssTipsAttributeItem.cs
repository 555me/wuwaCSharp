using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DangoAbyssTipsAttributeItem : GridProxyAbstract<AttrListScrollData>
{
	private enum EComponent
	{
		AttributeIcon,
		AttributeName,
		AttributeValue
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(AttrListScrollData attributeData, bool isSelected, int gridIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		PropertyIndex value = PropertyIndexConfig.Instance.GetPropertyIndexInfo(attributeData.Id).Value;
		GetText(1).ShowTextNew(value.Name);
		SetTextureShowUntilLoaded(value.Icon, GetTexture(0));
		double propRatioValue = TipsDataTool.GetPropRatioValue(attributeData.BaseValue, attributeData.IsRatio);
		string formatAttributeValueString = AttributeModel.Instance.GetFormatAttributeValueString(attributeData.Id, propRatioValue, attributeData.IsRatio);
		GetText(2).SetText(formatAttributeValueString, true);
	}
}
