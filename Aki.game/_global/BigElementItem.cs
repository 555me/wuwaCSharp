using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BigElementItem : UiPanelBase
{
	private enum EChildComponentType
	{
		ElementBg,
		ElementTexture,
		Panel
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

	protected override void OnStart()
	{
	}

	public void Refresh(int elementId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (ElementId == elementId)
		{
			return;
		}
		ElementId = elementId;
		UUITexture texture = GetTexture(1);
		if (texture == null)
		{
			return;
		}
		Nullable elementConfig = CommonConfig.Instance.GetElementConfig(elementId);
		if (elementConfig.HasValue)
		{
			ElementInfo value = elementConfig.Value;
			string icon4Pure = value.Icon4Pure;
			if (!StringUtils.IsEmpty(icon4Pure))
			{
				value = elementConfig.Value;
				FColor color = FColor.FromHex(value.ElementColor);
				((UUIItem)GetSprite(0)).SetColor(color);
				SetTextureByPath(icon4Pure, texture);
			}
		}
	}
}
