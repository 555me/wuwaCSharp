using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrLimitTaskData
{
	public int ConfigId;

	public int Current;

	public int Target = 1;

	public int Index;

	public ConditionTaskState Status;

	private InfrV2Reward Config
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			return VillageInfrConfig.Instance.GetInfrActivityTaskConfig(ConfigId).Value;
		}
	}

	public int TaskReward
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			InfrV2Reward config = Config;
			return config.DropId;
		}
	}

	public VillageInfrLimitTaskData(int configId)
	{
		ConfigId = configId;
	}

	public void UpdateData(ConditionTask data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Current = data.Current;
		Target = data.Target;
		Status = data.Status;
	}

	public bool CanReceive()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Status == 1;
	}
}
