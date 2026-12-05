using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomInteract;

internal class PhantomGridItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture))
		};
	}

	public void SetIcon(string? path)
	{
		UUITexture texture = GetTexture(1);
		if (path == null)
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		SetTextureByPath(path, texture);
	}
}
