using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerInfoTextItem : GridProxyAbstract<RoleTowerPropBuffData>
{
	private static class EChildType
	{
		public const int PnlActiviceState = 0;

		public const int SprChoose = 1;

		public const int TxtLevel = 2;

		public const int TxtDesc = 3;

		public const int SprBg = 4;
	}

	private const string InactiveHexColor = "adadadff";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite))
		};
	}

	public override void Refresh(RoleTowerPropBuffData data, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		if (item != null)
		{
			bool flag = !data.IsActive;
			Nullable val = item.changeColor;
			item.SetChangeColor(flag, ref val);
		}
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.IsActive);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew(data.Title);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.Desc, data.DescParams);
		FColor value = FColor.FromHex("adadadff");
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			bool flag2 = !data.IsActive;
			Nullable val = value;
			((UUIItem)text2).SetChangeColor(flag2, ref val);
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			bool flag3 = !data.IsActive;
			Nullable val = value;
			((UUIItem)text3).SetChangeColor(flag3, ref val);
		}
		UUISprite sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			bool flag4 = !data.IsActive;
			Nullable val = ((UUIItem)sprite2).changeColor;
			((UUIItem)sprite2).SetChangeColor(flag4, ref val);
		}
	}

	public override object GetKey(RoleTowerPropBuffData data, int displayIndex)
	{
		return displayIndex;
	}
}
