using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MiniElementItem : UiPanelBase
{
	private enum EChildComponentType
	{
		ElementBg,
		ElementTexture
	}

	private readonly int ElementId;

	public MiniElementItem(int elementId, UUIItem? parentUiItem = null, AActor? rootActor = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ElementId = elementId;
		if (rootActor == null && parentUiItem != null)
		{
			CreateThenShowByResourceIdAsync("UiItem_MiniElement_Prefab", parentUiItem);
		}
		else
		{
			CreateThenShowByActor(rootActor);
		}
	}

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
		RefreshMiniElement(ElementId);
	}

	public void RefreshMiniElement(int elementId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		if (texture == null)
		{
			return;
		}
		Nullable elementConfig = CommonConfig.Instance.GetElementConfig(elementId);
		if (elementConfig.HasValue)
		{
			ElementInfo value = elementConfig.Value;
			if (!string.IsNullOrEmpty(value.Icon5))
			{
				value = elementConfig.Value;
				FColor color = FColor.FromHex(value.ElementColor);
				((UUIItem)GetSprite(0)).SetColor(color);
				value = elementConfig.Value;
				SetTextureByPath(value.Icon5, texture);
			}
		}
	}

	public void SetIconByPath(string iconPath)
	{
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			SetTextureShowUntilLoaded(iconPath, texture);
		}
	}
}
