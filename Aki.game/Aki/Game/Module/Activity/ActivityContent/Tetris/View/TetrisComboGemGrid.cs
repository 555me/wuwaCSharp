using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisComboGemGrid : GridProxyAbstract<TetrisGemGetData>
{
	private static class EComponents
	{
		public const int SpriteBg = 0;

		public const int SpriteIcon = 1;

		public const int Count = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(TetrisGemGetData data, bool isSelected, int gridIndex)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(data.GemId);
		if (gemConfig.HasValue)
		{
			TetrisGem valueOrDefault = gemConfig.GetValueOrDefault();
			SetSpriteByPath(valueOrDefault.BgPath, GetSprite(0), setSize: false);
			SetSpriteByPath(valueOrDefault.GemPath, GetSprite(1), setSize: false);
			GetArtText(2).SetText("+" + data.GetGemCount);
			UUIArtText? artText = GetArtText(2);
			if (artText != null)
			{
				((UUIItem)artText).SetColor(FColor.FromHex(TetrisComboPanel.CurrentComboColorHex.ToEnumString()));
			}
		}
	}
}
