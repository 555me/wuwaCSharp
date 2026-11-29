using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsDangoTerrainItem : GridProxyAbstract<int>
{
	private class EComponent
	{
		public const int TerrainIcon = 0;

		public const int TerrainName = 1;

		public const int TerrainDesc = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Nullable organConfig = RacingBetsConfig.Instance.GetOrganConfig(data);
		if (organConfig.HasValue)
		{
			UUIText? text = GetText(1);
			RacingBetsOrgan value = organConfig.Value;
			text.ShowTextNew(value.Name);
			UUIText? text2 = GetText(2);
			value = organConfig.Value;
			text2.ShowTextNew(value.Description);
			value = organConfig.Value;
			SetTextureShowUntilLoaded(value.IconPath, GetTexture(0));
		}
	}
}
