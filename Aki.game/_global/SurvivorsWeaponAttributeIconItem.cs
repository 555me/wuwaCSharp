using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorsWeaponAttributeIconItem : GridProxyAbstract<int>
{
	private static class EComponents
	{
		public const int TexAttribute = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUITexture)) };
	}

	public override void Refresh(int attributeId, bool isSelected, int gridIndex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyConfig = SurvivorsRogueConfig.Instance.GetPropertyConfig(attributeId);
		if (propertyConfig.HasValue)
		{
			SurvivorsProperty value = propertyConfig.Value;
			SetTextureShowUntilLoaded(value.Icon, GetTexture(0));
		}
	}
}
