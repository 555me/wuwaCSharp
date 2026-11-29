using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DangoAbyssRoleAttributeItem : GridProxyAbstract<AttrListScrollData>
{
	private class EChildType
	{
		public const int AttributeText = 0;

		public const int AttributeNumText = 1;

		public const int ArrowItem = 2;

		public const int AttributeAddText = 3;

		public const int AttributeIcon = 4;

		public const int Bg = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(AttrListScrollData data, bool isSelected, int gridIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		PropertyIndex value = PropertyIndexConfig.Instance.GetPropertyIndexInfo(data.Id).Value;
		SetTextureByPath(value.Icon, GetTexture(4));
		GetText(0).ShowTextNew(value.Name);
		GetItem(2).SetUIActive(false);
		((UUIItem)GetText(3)).SetUIActive(false);
		string formatAttributeValueString = AttributeModel.Instance.GetFormatAttributeValueString(data.Id, data.BaseValue + data.AddValue, data.IsRatio);
		GetText(1).SetText(formatAttributeValueString, true);
	}
}
