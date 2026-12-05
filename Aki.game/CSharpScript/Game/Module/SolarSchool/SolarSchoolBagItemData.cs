using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolBagItemData(SolarSchoolItem config, int count)
{
	public readonly SolarSchoolItem Config = config;

	public readonly int Count = count;

	public int ItemId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			SolarSchoolItem config = Config;
			return config.Id;
		}
	}

	public ESolarSchoolItemType ItemType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			SolarSchoolItem config = Config;
			return (ESolarSchoolItemType)config.ItemType;
		}
	}
}
