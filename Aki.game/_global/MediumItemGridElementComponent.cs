using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

public class MediumItemGridElementComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int ElementTexture = 0;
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

	protected override void OnRefresh(object? data)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (!(data is int elementId))
		{
			SetActive(visibility: false);
			return;
		}
		Nullable elementConfig = CommonConfig.Instance.GetElementConfig(elementId);
		if (!elementConfig.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		ElementInfo value = elementConfig.Value;
		string icon = value.Icon5;
		if (string.IsNullOrEmpty(icon))
		{
			SetActive(visibility: false);
			return;
		}
		UUITexture texture = GetTexture(0);
		SetElementIcon(icon, texture, elementId);
		if (texture != null)
		{
			value = elementConfig.Value;
			((UUIItem)texture).SetColor(FColor.FromHex(value.ElementColor));
		}
		SetActive(visibility: true);
	}
}
