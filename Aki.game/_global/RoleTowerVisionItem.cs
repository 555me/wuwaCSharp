using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerVisionItem : GridProxyAbstract<RoleTowerVisionItemData>
{
	private static class EChildType
	{
		public const int TogItem = 0;

		public const int TexIcon = 1;

		public const int TxtLevel = 2;

		public const int TxtCost = 3;

		public const int PnlSelected = 4;
	}

	private int VisionId;

	private Action<int>? ClickCallback;

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTog)) };
	}

	public override void Refresh(RoleTowerVisionItemData data, bool isSelected, int gridIndex)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		VisionId = data.VisionId;
		UUITexture texture = GetTexture(1);
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			SetTextureByPath(data.IconPath, texture);
		}
		else if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"Lv.{data.Level}", true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(data.Cost.ToString(), true);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(data.IsSelected);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
	}

	private void OnClickTog(EToggleState check)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)check == 1)
		{
			ClickCallback?.Invoke(VisionId);
		}
	}

	public override object GetKey(RoleTowerVisionItemData data, int displayIndex)
	{
		return data.VisionId;
	}
}
