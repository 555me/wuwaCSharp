using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.MingSu.View;

public class DarkCoastDeliveryLevelUpItem : GridProxyAbstract<DarkCoastDeliveryLevelData>
{
	private static class EComponent
	{
		public const int VisionTexture = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUITexture)) };
	}

	public override void Refresh(DarkCoastDeliveryLevelData data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		DarkCoastDelivery config = data.Config;
		string visionTexture = config.VisionTexture;
		SetTextureShowUntilLoaded(visionTexture, GetTexture(0));
	}
}
