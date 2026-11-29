using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballAttributeItem : GridProxyAbstract<IPinballAttributeItemData>
{
	private enum EComponent
	{
		AttributeNameText,
		AttributeValueText,
		IconTexture,
		BgSprite
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IPinballAttributeItemData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		PinballPropertyIndex attributeConfig = data.AttributeConfig;
		SetTextureByPath(attributeConfig.Icon, GetTexture(2));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		attributeConfig = data.AttributeConfig;
		instance.SetLocalTextNew(text, attributeConfig.Name);
		string formatAttributeValueString = PinballModel.Instance.GetFormatAttributeValueString(data.AttributeConfig, data.AttributeValue);
		GetText(1).SetText(formatAttributeValueString, true);
		((UUIItem)GetSprite(3)).SetUIActive(data.IsBgShow);
	}
}
