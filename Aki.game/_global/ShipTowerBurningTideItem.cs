using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ShipTowerBurningTideItem : UiPanelBase
{
	private static class EComponent
	{
		public const int ProgressSprite = 0;

		public const int BuffIconTexture = 1;

		public const int ProgressText = 2;

		public const int Button = 3;

		public const int PointItem = 4;
	}

	private FRotator PointRotator;

	private UUIText ProgressText;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		PointRotator = new FRotator(0f, 0f, 0f);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
		ProgressText = GetText(2);
		ProgressText.SetText("0%", true);
	}

	public void UpdateValue(int curScore, int maxScore)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)curScore / (float)maxScore;
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(num);
		}
		PointRotator.Yaw = num * -360f;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIRelativeRotation(ref PointRotator);
		}
		ProgressText.SetText((int)(num * 100f) + "%", true);
		UUIText progressText = ProgressText;
		bool flag = curScore >= maxScore;
		Nullable val = ((UUIItem)ProgressText).changeColor;
		((UUIItem)progressText).SetChangeColor(flag, ref val);
		if (num >= 1f)
		{
			PlayLevelSequence("Immortal");
		}
		else
		{
			PlayLevelSequence("Start2");
		}
	}

	private void PlayLevelSequence(string sequenceName)
	{
		Log.Instance.Info((ELogModule)263, (ELogAuthor)79, "ShipTowerBurningTideItem 播放序列", new ReadOnlySpan<(string, object)>(("sequenceName", (object)sequenceName)));
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlaySequencePurely(sequenceName);
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			PlayLevelSequence("Loop2");
		}
		else if (sequenceName == "Start2")
		{
			PlayLevelSequence("Loop1");
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}
}
