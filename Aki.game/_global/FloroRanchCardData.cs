using Aki.Config;

public class FloroRanchCardData : IFloroRanchCardOrToyData
{
	private readonly FloroRanchCard Config;

	public FloroRanchTagData TagData = new FloroRanchTagData();

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchCard config = Config;
			return config.Id;
		}
	}

	public string Name
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchCard config = Config;
			return ConfigMultiTextLang.GetLocalTextNew(config.Name, (string)null);
		}
	}

	public string Desc => TagData.Desc;

	public bool IsShowInHandBook
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchCard config = Config;
			return config.Illustration;
		}
	}

	public bool IsSpecialPhantom
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchCard config = Config;
			return config.IsSpecial;
		}
	}

	public string Video
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchCard config = Config;
			return config.Video;
		}
	}

	public FloroRanchCardData(FloroRanchCard config)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		TagData.SetTagId(Config.Tag);
	}

	public string GetName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return config.Name;
	}

	public FloroRanchRarityData GetCardQualityData()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		int rarityId = config.RarityId;
		return FloroRanchModel.Instance.GetFloroRanchRarity(rarityId);
	}

	public int GetDeleteCost()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return config.Cost;
	}

	public string GetIcon()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return config.Icon;
	}

	public string GetRaceName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		int race = config.Race;
		return FloroRanchModel.Instance.GetFloroRanchRaceData(race).GetRaceName();
	}

	public int GetBasicSalary()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return config.Salary;
	}

	public int GetRace()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return config.Race;
	}

	public int GetRarity()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return config.RarityId;
	}

	public int GetCardSalary()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return config.Salary;
	}

	public string GetSpineAtlas()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return config.Spine;
	}

	public string GetSpineData()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return config.SpineSkeletonData;
	}

	public int GetEvolveItemOffsetY()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return config.EvolveItemOffsetY;
	}

	public EFloroRanchCardDirection GetCardDefaultDirection()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return (EFloroRanchCardDirection)config.Towards;
	}

	public EFloroRanchSpecialEffectType GetCardSpecialEffect()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCard config = Config;
		return (EFloroRanchSpecialEffectType)config.SpeicalEffectshow;
	}
}
