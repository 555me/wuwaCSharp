using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class HonamiStoryTipsPropertyItem : GridProxyAbstract<IHonamiStoryTipsPropertyData>
{
	private enum EDefine
	{
		SpriteBg,
		TexIcon,
		TxtName,
		TxtNum
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
	}

	public override void Refresh(IHonamiStoryTipsPropertyData data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		int propId = data.PropId;
		Nullable honamiStoryProp = HonamiStoryConfig.Instance.GetHonamiStoryProp(propId);
		if (honamiStoryProp.HasValue)
		{
			PropertyIndexConfig instance = PropertyIndexConfig.Instance;
			object obj;
			HonamiStoryProp value;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				value = honamiStoryProp.Value;
				obj = instance.GetPropertyIndexName(value.PropId);
			}
			string text = (string)obj;
			LguiUtil.Instance.SetLocalTextNew(GetText(2), text ?? string.Empty);
			PropertyIndexConfig instance2 = PropertyIndexConfig.Instance;
			object obj2;
			if (instance2 == null)
			{
				obj2 = null;
			}
			else
			{
				value = honamiStoryProp.Value;
				obj2 = instance2.GetPropertyIndexIcon(value.PropId);
			}
			string text2 = (string)obj2;
			SetTextureByPath(text2 ?? string.Empty, GetTexture(1));
			int? propertyNumber = data.PropertyNumber;
			int num;
			if (!propertyNumber.HasValue)
			{
				value = honamiStoryProp.Value;
				num = value.StandardProperty;
			}
			else
			{
				num = propertyNumber.GetValueOrDefault();
			}
			int num2 = num;
			string empty = string.Empty;
			value = honamiStoryProp.Value;
			empty = ((!value.ShowPercent) ? num2.ToString() : (((double)num2 / 100.0).ToString("F1") + "%"));
			UUIText? text3 = GetText(3);
			if (text3 != null)
			{
				text3.SetText(empty, true);
			}
		}
	}
}
