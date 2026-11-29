using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrastructureLimitTaskData
{
	public int ConfigId;

	public int Current;

	public int Target = 1;

	public int Index;

	public ActivityTaskState Status;

	private InfrActivityTask Config
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			return InfrastructureConfig.Instance.GetInfrActivityTaskConfig(ConfigId).Value;
		}
	}

	public int TaskReward
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			InfrActivityTask config = Config;
			return config.TaskReward;
		}
	}

	public int JumpId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			InfrActivityTask config = Config;
			return config.JumpId;
		}
	}

	public InfrastructureLimitTaskData(int configId)
	{
		ConfigId = configId;
	}

	public void UpdateData(ActivityTask data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Current = data.Current;
		Target = data.Target;
		Status = data.Status;
	}
}
