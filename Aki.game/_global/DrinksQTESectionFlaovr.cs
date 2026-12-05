using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DrinksQTESectionFlaovr : GridProxyAbstract<IQTEFlavorInfo>
{
	private static class EFlavor
	{
		public const int TexIcon = 0;

		public const int Txt = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(IQTEFlavorInfo data, bool isSelected, int gridIndex)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable flavorType = DrinksConfig.Instance.GetFlavorType(data.Type);
		DrinksFlavorType value = flavorType.Value;
		SetTextureByPath(value.Icon, GetTexture(0));
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(data.Value.ToString(), true);
		}
	}
}
