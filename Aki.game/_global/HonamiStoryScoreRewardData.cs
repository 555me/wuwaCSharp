using System;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryScoreRewardData
{
	public int ConfigId;

	private EHonamiStoryCollectState StateInternal;

	public EHonamiStoryCollectState State => StateInternal;

	public int Id
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryScoreReward value = GetConfig().Value;
			return value.Id;
		}
	}

	public string Name
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryScoreReward value = GetConfig().Value;
			return value.Name;
		}
	}

	public string LockTip
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryScoreReward value = GetConfig().Value;
			return value.LockTip;
		}
	}

	public int Score
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryScoreReward value = GetConfig().Value;
			return value.Score;
		}
	}

	public int DropId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryScoreReward value = GetConfig().Value;
			return value.DropId;
		}
	}

	public HonamiStoryScoreRewardData(int configId)
	{
		ConfigId = configId;
	}

	private Nullable GetConfig()
	{
		return HonamiStoryConfig.Instance.GetHonamiStoryScoreRewardConfig(ConfigId);
	}

	public void UpdateState(EHonamiStoryCollectState state)
	{
		StateInternal = state;
	}
}
