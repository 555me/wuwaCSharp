using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorsWeaponAttributeItem : GridProxyAbstract<ISurvivorsWeaponAttributeData>
{
	private static class EAttributeComponents
	{
		public const int TexIcon = 0;

		public const int TxtDesc = 1;

		public const int BgItem = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	public override void Refresh(ISurvivorsWeaponAttributeData data, bool isSelected, int gridIndex)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsWeaponLv = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponLv(data.WeaponLvId);
		Nullable propertyConfig = SurvivorsRogueConfig.Instance.GetPropertyConfig(data.AttrId);
		if (propertyConfig.HasValue && survivorsWeaponLv.HasValue)
		{
			SurvivorsProperty value = propertyConfig.Value;
			SetTextureShowUntilLoaded(value.Icon, GetTexture(0));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			SurvivorsWeaponLv value2 = survivorsWeaponLv.Value;
			instance.SetLocalTextNew(text, value2.Describe);
			GetItem(2).SetUIActive(gridIndex % 2 == 0);
		}
	}
}
