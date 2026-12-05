using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleElementGrid : UiPanelBase
{
	private enum EChildType
	{
		TextureElement,
		SpriteBg
	}

	private int ElementId;

	private Nullable Config
	{
		get
		{
			if (ElementId == 0)
			{
				return null;
			}
			return ElementInfoConfig.Instance.GetElementInfo(ElementId);
		}
	}

	public RoleElementGrid(AActor actor)
	{
		CreateThenShowByActor(actor);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite))
		};
	}

	private void UpdateElementTexture()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(0);
		UUISprite sprite = GetSprite(1);
		if (texture == null || sprite == null)
		{
			return;
		}
		Nullable config = Config;
		if (config.HasValue)
		{
			ElementInfo value = config.Value;
			FColor color = FColor.FromHex(value.ElementColor);
			((UUIItem)sprite).SetColor(color);
			value = config.Value;
			string icon = value.Icon;
			if (!string.IsNullOrEmpty(icon))
			{
				SetElementIcon(icon, texture, ElementId);
			}
		}
	}

	public void Refresh(int elementId)
	{
		ElementId = elementId;
		UpdateElementTexture();
	}
}
