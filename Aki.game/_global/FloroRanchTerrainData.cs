using Aki.Config;

public class FloroRanchTerrainData
{
	private readonly FloroRanchTerrain Config;

	public FloroRanchTagData TagData = new FloroRanchTagData();

	public string Name
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchTerrain config = Config;
			return ConfigMultiTextLang.GetLocalTextNew(config.Name, (string)null);
		}
	}

	public string Desc => TagData.Desc;

	public string Icon
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchTerrain config = Config;
			return config.Pic;
		}
	}

	public FloroRanchTerrainData(FloroRanchTerrain config)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		TagData.SetTagId(Config.Tag);
	}
}
