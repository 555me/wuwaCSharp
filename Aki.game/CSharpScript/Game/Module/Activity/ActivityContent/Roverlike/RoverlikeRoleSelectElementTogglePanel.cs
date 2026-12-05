using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRoleSelectElementTogglePanel : UiPanelBase
{
	private class EComponents
	{
		public const int PnlLock = 0;

		public const int TexBgColor = 1;

		public const int TexFeatherBg = 2;

		public const int TexFeatherShadowUp = 3;

		public const int TexFeatherShadowDown = 4;

		public const int SprIconBg = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void SetLocked(bool locked)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(locked);
		}
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).useChangeColor = locked;
		}
		UUITexture texture2 = GetTexture(2);
		if (texture2 != null)
		{
			((UUIItem)texture2).useChangeColor = locked;
		}
		UUITexture texture3 = GetTexture(3);
		if (texture3 != null)
		{
			((UUIItem)texture3).useChangeColor = locked;
		}
		UUITexture texture4 = GetTexture(4);
		if (texture4 != null)
		{
			((UUIItem)texture4).useChangeColor = locked;
		}
		UUISprite sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).useChangeColor = locked;
		}
	}
}
