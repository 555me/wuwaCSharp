using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOutBackpackBag : DangoBrawlOutBackpackItemBase
{
	private enum EBagComponents
	{
		SprIconMask03 = 10,
		SprIconMask02
	}

	private UUITexture? SprIconMask02 => GetTexture(11);

	private UUITexture? SprIconMask03 => GetTexture(10);

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((10, typeof(UUITexture)));
		ComponentRegisterInfos.Add((11, typeof(UUITexture)));
	}

	protected override void CollectIconTextures(List<UUITexture> textures)
	{
		base.CollectIconTextures(textures);
		if (SprIconMask02 != null)
		{
			textures.Add(SprIconMask02);
		}
		if (SprIconMask03 != null)
		{
			textures.Add(SprIconMask03);
		}
	}
}
