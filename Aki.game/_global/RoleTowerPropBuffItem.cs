using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerPropBuffItem : GridProxyAbstract<RoleTowerPropBuffData>
{
	private static class EChildType
	{
		public const int PrtState = 0;

		public const int SprNone = 1;

		public const int SprChoose = 2;

		public const int PrtTitle = 3;

		public const int TxtContentA = 4;

		public const int TxtContentB = 5;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText))
		};
	}

	public override void Refresh(RoleTowerPropBuffData data, bool isSelected, int gridIndex)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		if (sprite != null)
		{
			bool isActive = data.IsActive;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(isActive, ref val);
		}
		UUISprite? sprite2 = GetSprite(2);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(data.IsActive);
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.ShowTextNew(data.Title);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), data.Desc, data.DescParams);
	}

	public override object GetKey(RoleTowerPropBuffData data, int displayIndex)
	{
		return displayIndex;
	}
}
