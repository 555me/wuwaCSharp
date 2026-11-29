using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class CommonTouchUiEditRootPanel : UiPanelBase
{
	private static class EComponent
	{
		public const int ItemAttachRoot = 0;

		public const int TexBg = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture))
		};
	}

	public UUIItem? GetItemAttachRoot()
	{
		return GetItem(0);
	}

	public void SetBackgroundTexture(string texturePath)
	{
		UUITexture texture = GetTexture(1);
		if (texture == null || string.IsNullOrEmpty(texturePath))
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
		SetTextureByPath(texturePath, texture);
	}
}
