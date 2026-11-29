using Aki.Config;

public class HonamiStoryTechNodeData
{
	private HonamiStoryTalent Config;

	private ENodeStatus NodeStatus;

	public ENodeStatus GetNodeStatus => NodeStatus;

	public bool PreNodeIsActive
	{
		get
		{
			int[] array = Config.PreId();
			foreach (int id in array)
			{
				HonamiStoryTechNodeData techNodeData = HonamiStoryModel.Instance.GetTechNodeData(id);
				if (techNodeData == null || techNodeData.GetNodeStatus != ENodeStatus.IsActive)
				{
					return false;
				}
			}
			return true;
		}
	}

	public int Id => Config.Id;

	public HonamiStoryTalent GetConfig
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return Config;
		}
	}

	public HonamiStoryTechNodeData(HonamiStoryTalent config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void SetNodeStatus(int status)
	{
		switch (status)
		{
		case 1:
			NodeStatus = ENodeStatus.CanActive;
			break;
		case 2:
			NodeStatus = ENodeStatus.IsActive;
			break;
		}
	}
}
