using System;
using Aki.Config;
using CSharpScript.Game.Module.Area;

namespace CSharpScript.Game.Module.ExploreLevel;

public class CountryExploreScoreData
{
	public int CountryId;

	public int AreaId;

	public int Progress;

	public int LastProgress;

	public int Score;

	private bool IsReceived;

	private Nullable AreaConfig;

	public void Initialize(int countryId, int areaId, int progress, int lastProgress, int score)
	{
		CountryId = countryId;
		AreaId = areaId;
		Progress = progress;
		LastProgress = lastProgress;
		Score = score;
		IsReceived = false;
		AreaConfig = CSharpScript.Game.Module.Area.AreaConfig.Instance.GetAreaInfo(areaId);
	}

	public void SetReceived(bool bReceived)
	{
		IsReceived = bReceived;
	}

	public bool GetIsReceived()
	{
		return IsReceived;
	}

	public string GetAreaNameTextId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Area value = AreaConfig.Value;
		return value.Title;
	}

	public Nullable GetAreaConfig()
	{
		return AreaConfig;
	}

	public bool CanReceive()
	{
		if (GetAreaProgress() >= Progress)
		{
			return !IsReceived;
		}
		return false;
	}

	public int GetAreaProgress()
	{
		return ExploreProgressModel.Instance.GetExploreAreaData(AreaId).GetProgress();
	}
}
