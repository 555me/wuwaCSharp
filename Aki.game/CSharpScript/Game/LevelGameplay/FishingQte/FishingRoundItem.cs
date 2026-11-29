using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingRoundItem : GridProxyAbstract<int>
{
	public class EComponents
	{
		public const int PanelFish = 0;

		public const int SpriteIcon = 1;
	}

	private Dictionary<int, string> fishingIconPath = new Dictionary<int, string>
	{
		[1] = "SP_Fishing_IconMaterial",
		[0] = "SP_Fishing_IconFish"
	};

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		((UUIItem)GetSprite(1)).SetUIActive(false);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
	}

	public void ShowIcon(int type)
	{
		UUISprite sprite = GetSprite(1);
		string resourceId = fishingIconPath[type];
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, sprite, setSize: false, null, (bool _) =>
		{
			((UUIItem)sprite).SetUIActive(true);
			LevelSequencePlayer.PlayLevelSequenceByName("Fish");
		});
	}
}
