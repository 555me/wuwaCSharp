using Aki.Config;

public class FloroRanchToyData : IFloroRanchCardOrToyData
{
	private FloroRanchToy Config;

	public FloroRanchTagData TagData = new FloroRanchTagData();

	public int Id => Config.Id;

	public string Name => ConfigMultiTextLang.GetLocalTextNew(Config.Name, (string)null);

	public string Desc => TagData.Desc;

	public bool IsAdaptAllRace => Config.RaceLength == 0;

	public int InitLevel => Config.Level;

	public FloroRanchToyData(FloroRanchToy config)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		TagData.SetTagId(Config.Tag);
	}

	public int GetToyType()
	{
		return Config.Type;
	}

	public string GetName()
	{
		return Config.Name;
	}

	public FloroRanchRarityData GetToyQualityData()
	{
		int rarityId = Config.RarityId;
		return FloroRanchModel.Instance.GetFloroRanchRarity(rarityId);
	}

	public int GetDeleteEarn()
	{
		return Config.Remove;
	}

	public string GetIcon()
	{
		return Config.Icon;
	}

	public bool GetIsUnique()
	{
		return Config.Unique;
	}

	public int GetRarity()
	{
		return Config.RarityId;
	}

	public int GetRace()
	{
		if (Config.RaceLength == 0)
		{
			return -1;
		}
		return Config.GetRaceBytes()[0];
	}

	public FloroRanchRaceData? GetToyRaceData()
	{
		int race = GetRace();
		if (race == -1)
		{
			return null;
		}
		return FloroRanchModel.Instance.GetFloroRanchRaceData(race);
	}

	public bool CheckCanSell()
	{
		return GetDeleteEarn() != -1;
	}
}
