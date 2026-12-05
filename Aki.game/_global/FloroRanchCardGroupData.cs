using Aki.Config;

public class FloroRanchCardGroupData
{
	private readonly FloroRanchCardGroup Config;

	public string Desc
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchCardGroup config = Config;
			return ConfigMultiTextLang.GetLocalTextNew(config.Desc, (string)null);
		}
	}

	public FloroRanchCardGroupData(FloroRanchCardGroup config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public string GetName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCardGroup config = Config;
		return config.Name;
	}

	public string GetIcon()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCardGroup config = Config;
		return config.Icon;
	}

	public FloroRanchRarityData GetQualityData()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCardGroup config = Config;
		int rarityId = config.RarityId;
		return FloroRanchModel.Instance.GetFloroRanchRarity(rarityId);
	}

	public int GetRaceId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCardGroup config = Config;
		return config.Race;
	}
}
