using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingProgressItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtProgress = 0;

		public const int PanelProgress = 1;

		public const int PanelProgressAnim = 2;

		public const int PanelProgressFrame = 3;

		public const int PanelProgressFrame2 = 4;
	}

	private const float PROGRESS_START_ANGLE = -77f;

	private const float PROGRESS_END_ANGLE = 0f;

	private const float PAUSE_TIME = 0f;

	private const float MIN_ANIM_TIME = 100f;

	protected IFishingQteConfig? GameConfig;

	protected FishingQteGameInfo? GameInfo;

	private Rotator CurrentRotator = Rotator.Create();

	private Rotator AnimRotator = Rotator.Create();

	private UUIItem? PanelProgressItem;

	private UUIItem? PanelProgressFrameItem;

	private UUIItem? PanelProgressFrameItem2;

	private UUIItem? PanelProgressAnimItem;

	private bool InAnim;

	private float CurrentAnimTime;

	private float AnimStartProgress;

	private float AnimTime;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Init(IFishingQteConfig config, FishingQteGameInfo gameInfo)
	{
		GameInfo = gameInfo;
		GameConfig = config;
		AnimTime = Math.Max(config.HitColdTime, 100f);
	}

	protected override void OnStart()
	{
		PanelProgressItem = GetItem(1);
		PanelProgressFrameItem = GetItem(3);
		PanelProgressFrameItem2 = GetItem(4);
		PanelProgressAnimItem = GetItem(2);
	}

	protected override void OnBeforeDestroy()
	{
		PanelProgressItem = null;
		PanelProgressFrameItem = null;
		PanelProgressAnimItem = null;
	}

	public void OnTick(float delta)
	{
		float currentProgress = GetCurrentProgress();
		RefreshAnimProgress(currentProgress, delta);
		RefreshProgress(currentProgress);
	}

	private void RefreshProgress(float progress)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		double value = Math.Ceiling(progress * 100f);
		GetText(0).SetText($"{value}%", true);
		CurrentRotator.Yaw = MathUtils.Instance.Lerp(-77f, 0f, progress);
		UUIItem? panelProgressItem = PanelProgressItem;
		if (panelProgressItem != null)
		{
			FRotator val = CurrentRotator.ToUeRotator();
			panelProgressItem.SetUIRelativeRotation(ref val);
		}
		UUIItem? panelProgressFrameItem = PanelProgressFrameItem;
		if (panelProgressFrameItem != null)
		{
			FRotator val = CurrentRotator.ToUeRotator();
			panelProgressFrameItem.SetUIRelativeRotation(ref val);
		}
		UUIItem? panelProgressFrameItem2 = PanelProgressFrameItem2;
		if (panelProgressFrameItem2 != null)
		{
			FRotator val = CurrentRotator.ToUeRotator();
			panelProgressFrameItem2.SetUIRelativeRotation(ref val);
		}
	}

	private void RefreshAnimProgress(float currentProgress, float delta)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		float num = currentProgress;
		if (InAnim)
		{
			CurrentAnimTime += delta;
			if (0f < CurrentAnimTime && CurrentAnimTime <= 0f + AnimTime)
			{
				float num2 = (CurrentAnimTime - 0f) / AnimTime;
				num = MathUtils.Instance.Lerp(AnimStartProgress, currentProgress, num2);
			}
			else
			{
				InAnim = false;
				num = currentProgress;
			}
		}
		AnimRotator.Yaw = MathUtils.Instance.Lerp(-77f, 0f, num);
		UUIItem? panelProgressAnimItem = PanelProgressAnimItem;
		if (panelProgressAnimItem != null)
		{
			FRotator val = AnimRotator.ToUeRotator();
			panelProgressAnimItem.SetUIRelativeRotation(ref val);
		}
	}

	private float GetCurrentProgress()
	{
		float currentScore = GameInfo.CurrentScore;
		int maxScore = GameConfig.MaxScore;
		return MathUtils.Instance.Clamp(currentScore / (float)maxScore, 0f, 1f);
	}

	public void StartAnimProgress()
	{
		AnimStartProgress = GetCurrentProgress();
		CurrentAnimTime = 0f;
		InAnim = true;
	}

	public void EnterNextRound()
	{
		AnimStartProgress = 0f;
	}
}
