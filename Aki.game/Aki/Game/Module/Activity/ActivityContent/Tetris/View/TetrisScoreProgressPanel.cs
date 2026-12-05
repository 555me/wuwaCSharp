using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisScoreProgressPanel : UiPanelBase
{
	private int CurrentScore;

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

	protected override void OnBeforeDestroy()
	{
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
	}

	public void RefreshInfinite(int currentScore, long? highestScore)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(0);
		if (gemConfig.HasValue)
		{
			TetrisGem valueOrDefault = gemConfig.GetValueOrDefault();
			SetSpriteByPath(valueOrDefault.TargetBgPath, GetSprite(1), setSize: false);
			SetTextureByPath(valueOrDefault.TargetTextureBgPath, GetTexture(7));
			SetSpriteByPath(valueOrDefault.TargetIconPath, GetSprite(0), setSize: false);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(currentScore.ToString(), true);
		}
		GetSprite(1).SetFillAmount(1f);
		GetItem(3).SetUIActive(currentScore > highestScore);
		if (currentScore > CurrentScore)
		{
			ViewSequencePlayer.PlayLevelSequenceByName("Up");
		}
		CurrentScore = currentScore;
	}

	public void Refresh(int currentScore, int targetScore)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(0);
		if (gemConfig.HasValue)
		{
			TetrisGem valueOrDefault = gemConfig.GetValueOrDefault();
			SetSpriteByPath(valueOrDefault.TargetBgPath, GetSprite(1), setSize: false);
			SetTextureByPath(valueOrDefault.TargetTextureBgPath, GetTexture(7));
			SetSpriteByPath(valueOrDefault.TargetIconPath, GetSprite(0), setSize: false);
		}
		int value = Math.Min(currentScore, targetScore);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{value}/{targetScore}", true);
		}
		GetSprite(1).SetFillAmount((float)currentScore / (float)targetScore);
		if (currentScore > CurrentScore)
		{
			ViewSequencePlayer.PlayLevelSequenceByName("Up");
		}
		CurrentScore = currentScore;
	}
}
