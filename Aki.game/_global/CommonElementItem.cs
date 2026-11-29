using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CommonElementItem : GridProxyAbstract<int>
{
	private enum ECommonElementCom
	{
		ElementBgSprite,
		ElementIconTexture
	}

	private int ElementId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture))
		};
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		Update(data);
		RefreshPanel();
	}

	public void Update(int elementId)
	{
		ElementId = elementId;
	}

	public void RefreshPanel()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Nullable elementConfig = CommonConfig.Instance.GetElementConfig(ElementId);
		if (elementConfig.HasValue)
		{
			ElementInfo value = elementConfig.Value;
			FColor color = FColor.FromHex(value.ElementColor);
			((UUIItem)GetSprite(0)).SetColor(color);
			value = elementConfig.Value;
			SetTextureByPath(value.Icon5, GetTexture(1));
		}
	}
}
