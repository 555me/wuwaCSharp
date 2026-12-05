using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGalleryEndingConditionItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int NameText = 0;

		public const int ValueText = 1;

		public const int AttrIcon = 2;

		public const int AttrItem = 3;

		public const int TextItem = 4;

		public const int DescText = 5;
	}

	private SolarSchoolGalleryData? Data;

	private Nullable ConditionConfig;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int conditionId, bool isSelected, int gridIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		ConditionConfig = ConfigActivityConditionById.GetConfig(conditionId, true);
		if (ConditionConfig.HasValue)
		{
			ActivityCondition value = ConditionConfig.Value;
			bool flag = value.Type == 1;
			if (flag)
			{
				SetAttrTypeView();
			}
			else
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(5);
				value = ConditionConfig.Value;
				instance.TrySetLocalTextNew(text, value.Description);
			}
			GetItem(3).SetUIActive(flag);
			GetItem(4).SetUIActive(!flag);
		}
	}

	private void SetAttrTypeView()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		int result2 = 0;
		ActivityCondition value = ConditionConfig.Value;
		int paramsLength = value.ParamsLength;
		for (int i = 0; i < paramsLength; i++)
		{
			value = ConditionConfig.Value;
			Nullable val = value.Params(i);
			if (!val.HasValue)
			{
				continue;
			}
			DicStringString value2 = val.Value;
			string key = value2.Key;
			if (!string.IsNullOrEmpty(key))
			{
				value2 = val.Value;
				string s = value2.Value ?? string.Empty;
				if (key == "Attr")
				{
					int.TryParse(s, out result);
				}
				else if (key == "Min")
				{
					int.TryParse(s, out result2);
				}
			}
		}
		Nullable attr = SolarSchoolConfig.Instance.GetAttr(result);
		if (attr.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			SolarSchoolAttr value3 = attr.Value;
			instance.TrySetLocalTextNew(text, value3.Name);
			GetText(1).SetText(result2.ToString(), true);
			value3 = attr.Value;
			SetTextureByPath(value3.YellowIconSmall, GetTexture(2));
		}
	}
}
