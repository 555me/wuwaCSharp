using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;

public static class AdventureGuideControllerHelper
{
	public static int silentAreasSortFunc(SilentAreaDetectionRecord a, SilentAreaDetectionRecord b)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		SilentAreaDetection conf = a.Conf;
		int dangerType = conf.DangerType;
		conf = b.Conf;
		if (dangerType != conf.DangerType)
		{
			conf = b.Conf;
			int dangerType2 = conf.DangerType;
			conf = a.Conf;
			return dangerType2 - conf.DangerType;
		}
		conf = a.Conf;
		int secondary = conf.Secondary;
		conf = b.Conf;
		if (secondary != conf.Secondary)
		{
			conf = b.Conf;
			int secondary2 = conf.Secondary;
			conf = a.Conf;
			return secondary2 - conf.Secondary;
		}
		conf = a.Conf;
		int id = conf.Id;
		conf = b.Conf;
		return id - conf.Id;
	}

	public static int monsterSortFunc(MonsterDetectionRecord a, MonsterDetectionRecord b)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		MonsterDetection conf = a.Conf;
		int dangerType = conf.DangerType;
		conf = b.Conf;
		if (dangerType != conf.DangerType)
		{
			conf = b.Conf;
			int dangerType2 = conf.DangerType;
			conf = a.Conf;
			return dangerType2 - conf.DangerType;
		}
		conf = a.Conf;
		int typeDescription = conf.TypeDescription2;
		conf = b.Conf;
		if (typeDescription != conf.TypeDescription2)
		{
			conf = b.Conf;
			int typeDescription2 = conf.TypeDescription2;
			conf = a.Conf;
			return typeDescription2 - conf.TypeDescription2;
		}
		conf = b.Conf;
		int id = conf.Id;
		conf = a.Conf;
		return id - conf.Id;
	}
}
