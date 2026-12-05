using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryItemCollectionData
{
	private readonly HonamiStoryItemCollection Config;

	private EHonamiStoryCollectState StateInternal;

	public EHonamiStoryCollectState State => StateInternal;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryItemCollection config = Config;
			return config.ItemId;
		}
	}

	public string Name
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryItemCollection config = Config;
			return config.Name;
		}
	}

	public string Desc
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryItemCollection config = Config;
			return config.Desc;
		}
	}

	public int DropId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryItemCollection config = Config;
			return config.DropId;
		}
	}

	public HonamiStoryItemCollection GetConfig
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return Config;
		}
	}

	public HonamiStoryItemCollectionData(HonamiStoryItemCollection config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void UpdateData(HonamiStoryItemCollectionInfo areaSecretInfo)
	{
		StateInternal = (EHonamiStoryCollectState)areaSecretInfo.Status;
	}

	public void UpdateState(EHonamiStoryCollectState state)
	{
		StateInternal = state;
	}
}
