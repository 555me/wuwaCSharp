using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

public class SmallItemGridElementComponent : SmallItemGridComponent
{
	private enum EChildType
	{
		ElementTexture
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemElement";
	}

	protected override void OnRefresh(object? tempData)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (tempData == null)
		{
			SetActive(visibility: false);
			return;
		}
		int elementId = (int)tempData;
		Nullable elementConfig = CommonConfig.Instance.GetElementConfig(elementId);
		if (!elementConfig.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		ElementInfo value = elementConfig.Value;
		string icon = value.Icon5;
		if (icon == "" || icon.Length == 0)
		{
			SetActive(visibility: false);
			return;
		}
		UUITexture texture = GetTexture(0);
		SetElementIcon(icon, texture, elementId);
		value = elementConfig.Value;
		((UUIItem)texture).SetColor(FColor.FromHex(value.ElementColor));
		SetActive(visibility: true);
	}
}
