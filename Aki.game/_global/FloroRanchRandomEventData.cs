using Aki.Config;

public class FloroRanchRandomEventData
{
	private readonly FloroRanchEvent Config;

	public FloroRanchRandomEventData(FloroRanchEvent config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public int GetId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchEvent config = Config;
		return config.Id;
	}

	public string GetEventTitle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchEvent config = Config;
		return config.Title;
	}

	public string GetEventDesc()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchEvent config = Config;
		return config.Desc;
	}
}
