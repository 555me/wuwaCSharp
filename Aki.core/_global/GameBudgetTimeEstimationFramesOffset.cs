using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using UnrealEngine;

public class GameBudgetTimeEstimationFramesOffset : IGameBudgetTimeEstimation
{
	private float GtFrameConsumeBaseTimeMs = 16.6f;

	private float GtFrameMaxBudgetTimeMs = 5f;

	private int GtAverageConsumeTimeStatisticsFrameCount = 60;

	private float GtAverageOffsetTime;

	private readonly float GtOffsetToleranceTimePercentage = 1f / 30f;

	private float GtOffsetToleranceTime;

	private int CurrentConsumeTimesPointer = -1;

	private readonly List<float> GtHistoryConsumeTimes = new List<float>();

	public float TickBudgetTime = 8f;

	private readonly bool DebugEnabled;

	public GameBudgetTimeEstimationFramesOffset()
	{
		GtOffsetToleranceTime = GtFrameConsumeBaseTimeMs * GtOffsetToleranceTimePercentage;
	}

	public void Initialize()
	{
		UKuroGameBudgetAllocatorCSharpInterface.SetBudgetTime(TickBudgetTime);
	}

	public void SetMaximumFrameRate(int fps)
	{
		GtFrameConsumeBaseTimeMs = 1000f / (float)fps * (Info.Instance.IsMobilePlatform() ? 0.8f : 0.95f);
		GtFrameMaxBudgetTimeMs = GtFrameConsumeBaseTimeMs / (Info.Instance.IsMobilePlatform() ? 2.33f : 1.5f);
		TickBudgetTime = (float)Math.Floor(GtFrameConsumeBaseTimeMs / 2f);
		GtOffsetToleranceTime = GtFrameConsumeBaseTimeMs * GtOffsetToleranceTimePercentage;
		GtAverageConsumeTimeStatisticsFrameCount = fps;
		CurrentConsumeTimesPointer = -1;
		GtHistoryConsumeTimes.Clear();
		GtAverageOffsetTime = 0f;
		UKuroGameBudgetAllocatorCSharpInterface.SetBudgetTime(TickBudgetTime);
	}

	public void UpdateBudgetTime(float delta)
	{
		float lastFrameGameThreadConsumeTime = UKuroGameBudgetAllocatorCSharpInterface.GetLastFrameGameThreadConsumeTime();
		if (GtHistoryConsumeTimes.Count < GtAverageConsumeTimeStatisticsFrameCount)
		{
			GtHistoryConsumeTimes.Add(lastFrameGameThreadConsumeTime - GtFrameConsumeBaseTimeMs);
			if (GtHistoryConsumeTimes.Count == GtAverageConsumeTimeStatisticsFrameCount)
			{
				float num = 0f;
				for (int i = 0; i < GtHistoryConsumeTimes.Count; i++)
				{
					num += GtHistoryConsumeTimes[i];
				}
				GtAverageOffsetTime = num / (float)GtAverageConsumeTimeStatisticsFrameCount;
				CurrentConsumeTimesPointer = -1;
			}
			return;
		}
		CurrentConsumeTimesPointer++;
		if (CurrentConsumeTimesPointer >= GtAverageConsumeTimeStatisticsFrameCount)
		{
			CurrentConsumeTimesPointer = 0;
		}
		if (CurrentConsumeTimesPointer < GtHistoryConsumeTimes.Count)
		{
			float num2 = GtHistoryConsumeTimes[CurrentConsumeTimesPointer];
			float num3 = lastFrameGameThreadConsumeTime - GtFrameConsumeBaseTimeMs;
			GtHistoryConsumeTimes[CurrentConsumeTimesPointer] = num3;
			GtAverageOffsetTime += (num3 - num2) / (float)GtAverageConsumeTimeStatisticsFrameCount;
			if (GtAverageOffsetTime < 0f - GtOffsetToleranceTime)
			{
				float num4 = (GtOffsetToleranceTime - GtAverageOffsetTime) / GtOffsetToleranceTime;
				TickBudgetTime += GtOffsetToleranceTime * num4 / (float)GtAverageConsumeTimeStatisticsFrameCount;
			}
			else if (GtAverageOffsetTime > GtOffsetToleranceTime)
			{
				float num5 = (GtAverageOffsetTime - GtOffsetToleranceTime) / GtOffsetToleranceTime;
				TickBudgetTime -= GtOffsetToleranceTime * num5 / (float)GtAverageConsumeTimeStatisticsFrameCount;
			}
			TickBudgetTime = MathCommon.Clamp(TickBudgetTime, 0f, GtFrameMaxBudgetTimeMs);
			UKuroGameBudgetAllocatorCSharpInterface.SetBudgetTime(TickBudgetTime);
			_ = DebugEnabled;
		}
	}
}
