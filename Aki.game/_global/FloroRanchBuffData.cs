using Aki.Config;
using Aki.Protocol;

public class FloroRanchBuffData
{
	private int InstanceId;

	private int ConfigId;

	private int Day;

	private int Plies;

	private FloroRanchBuff BuffConfig;

	public int RemindDay => Day;

	public bool IsShowOnTip => BuffConfig.IsShowOnTip;

	public bool IsShowEffect => BuffConfig.IsShowEffect;

	public void RefreshBuffData(FloroRanchPlayBuff buff)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		InstanceId = buff.PlayIncId;
		ConfigId = buff.Id;
		Day = buff.Day;
		Plies = buff.Plies;
		BuffConfig = FloroRanchConfig.Instance.GetFloroRanchBuffById(ConfigId).Value;
	}

	public string GetBuffName()
	{
		return BuffConfig.Name ?? "";
	}

	public int GetPlies()
	{
		return Plies;
	}

	public int GetInstanceId()
	{
		return InstanceId;
	}

	public int GetConfigId()
	{
		return ConfigId;
	}
}
