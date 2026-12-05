using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisGemProgressGrid : GridProxyAbstract<TetrisGemProgressData>
{
	private TetrisGemProgressData? LevelData;

	private LevelSequencePlayer? ViewSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ViewSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(TetrisGemProgressData data, bool isSelected, int gridIndex)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(data.GemId);
		if (gemConfig.HasValue)
		{
			TetrisGem valueOrDefault = gemConfig.GetValueOrDefault();
			SetSpriteByPath(valueOrDefault.TargetBgPath, GetSprite(1), setSize: false);
			SetTextureByPath(valueOrDefault.TargetTextureBgPath, GetTexture(7));
			SetSpriteByPath(valueOrDefault.TargetIconPath, GetSprite(0), setSize: false);
		}
		int num = Math.Min(data.CurrentGemCount, data.TargetGemCount);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{num}/{data.TargetGemCount}", true);
		}
		GetSprite(1).SetFillAmount((float)data.CurrentGemCount / (float)data.TargetGemCount);
		if (num > (LevelData?.CurrentGemCount ?? 0))
		{
			ViewSequencePlayer.PlayLevelSequenceByName("Up");
		}
		LevelData = data;
	}

	protected override void OnBeforeDestroy()
	{
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
	}
}
