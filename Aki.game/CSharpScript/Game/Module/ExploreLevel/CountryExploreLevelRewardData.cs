using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.ExploreLevel;

public class CountryExploreLevelRewardData
{
	private string ScoreName = "";

	private string RewardNameId = "";

	private string ScoreTexturePath = "";

	private int ShowItem;

	private int NeedScore;

	private int DropId;

	private string UnlockSpritePath = "";

	private int ExploreLevel;

	private bool ShowUnlockSprite;

	private int HelpId;

	private string CountryNameId = "";

	public void Initialize(ExploreReward exploreRewardConfig)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		ScoreName = exploreRewardConfig.ScoreName;
		RewardNameId = exploreRewardConfig.Reward;
		ScoreTexturePath = exploreRewardConfig.ScoreTexturePath;
		ShowItem = exploreRewardConfig.ShowItem;
		NeedScore = exploreRewardConfig.NeedScore;
		DropId = exploreRewardConfig.Drop;
		UnlockSpritePath = exploreRewardConfig.Pic;
		ExploreLevel = exploreRewardConfig.ExploreLevel;
		ShowUnlockSprite = exploreRewardConfig.Show;
		HelpId = exploreRewardConfig.Help;
		int country = exploreRewardConfig.Country;
		Nullable countryConfig = InfluenceConfig.Instance.GetCountryConfig(country);
		Country value = countryConfig.Value;
		CountryNameId = value.Title;
	}

	public string GetScoreNameId()
	{
		return ScoreName;
	}

	public string GetRewardNameId()
	{
		return RewardNameId;
	}

	public string GetScoreTexturePath()
	{
		return ScoreTexturePath;
	}

	public int GetPreviewItemConfigId()
	{
		return ShowItem;
	}

	public int GetMaxExploreScore()
	{
		return NeedScore;
	}

	public string GetCountryNameId()
	{
		return CountryNameId;
	}

	public Dictionary<int, int>? GetDropItemNumMap()
	{
		return ExploreLevelConfig.Instance.GetDropShowInfo(DropId);
	}

	public int GetExploreLevel()
	{
		return ExploreLevel;
	}

	public string GetUnlockSpritePath()
	{
		return UnlockSpritePath;
	}

	public bool IsShowUnlockSprite()
	{
		return ShowUnlockSprite;
	}

	public int GetHelpId()
	{
		return HelpId;
	}
}
