using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DrinksRoleRequireItem : GridProxyAbstract<IDrinksRequireInfo>
{
	private static class EItem
	{
		public const int IconLock = 0;

		public const int PanelCheck = 1;

		public const int SpriteCheck = 2;

		public const int Desc = 3;

		public const int SpriteMain = 4;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite))
		};
	}

	public override void Refresh(IDrinksRequireInfo data, bool isSelected, int gridIndex)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.Completed);
		}
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(data.Type == EDrinksRequireType.Flavor);
		}
		UUIText? text = GetText(3);
		bool completed = data.Completed;
		Nullable val = ((UUIItem)GetText(3)).changeColor;
		((UUIItem)text).SetChangeColor(completed, ref val);
		if (data.Type != EDrinksRequireType.Flavor || !data.FlavorRangeId.HasValue)
		{
			Nullable requireList = DrinksConfig.Instance.GetRequireList(data.RequireId);
			string text2 = "";
			DrinksRequireList value;
			switch (data.Type)
			{
			case EDrinksRequireType.DrinksBase:
				value = requireList.Value;
				text2 = value.DrinkNeedKey;
				break;
			case EDrinksRequireType.Batching:
				value = requireList.Value;
				text2 = value.BatchingNeedKey;
				break;
			case EDrinksRequireType.Ornament:
				value = requireList.Value;
				text2 = value.OrnamentNeedKey;
				break;
			default:
				text2 = "";
				break;
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(3), text2);
		}
		else
		{
			Nullable flavorRange = DrinksConfig.Instance.GetFlavorRange(data.FlavorRangeId.Value);
			DrinksConfig instance = DrinksConfig.Instance;
			DrinksFlavorRange value2 = flavorRange.Value;
			Nullable flavorType = instance.GetFlavorType((EDrinksFlavorType)value2.FlavorTypeRef);
			value2 = flavorRange.Value;
			int[] flavorValuesArray = value2.GetFlavorValuesArray();
			int num = flavorValuesArray[0];
			int num2 = flavorValuesArray[1];
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text3 = GetText(3);
			value2 = flavorRange.Value;
			string desc = value2.Desc;
			object[] array = new object[3];
			DrinksFlavorType value3 = flavorType.Value;
			array[0] = value3.IconRichTxt;
			array[1] = num;
			array[2] = num2;
			instance2.SetLocalTextNew(text3, desc, new _003C_003Ez__ReadOnlyArray<object>(array));
		}
	}
}
