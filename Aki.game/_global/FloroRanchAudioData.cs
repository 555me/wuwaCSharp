using Aki.Config;

public class FloroRanchAudioData
{
	private readonly FloroRanchAudio Config;

	public FloroRanchAudioData(FloroRanchAudio config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public string GetAudioText()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchAudio config = Config;
		return config.Text;
	}

	public string GetAudioEvent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchAudio config = Config;
		return config.AudioEvent;
	}
}
