using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;

public class AdventureGuideSort : CommonSort<EAdventureGuideSortType>
{
	private int SortDanger(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!(a is MonsterDetectionRecord monsterDetectionRecord))
		{
			return 0;
		}
		if (!(b is MonsterDetectionRecord monsterDetectionRecord2))
		{
			return 0;
		}
		if (monsterDetectionRecord != monsterDetectionRecord2)
		{
			MonsterDetection conf = monsterDetectionRecord.Conf;
			int dangerType = conf.DangerType;
			conf = monsterDetectionRecord2.Conf;
			return (dangerType - conf.DangerType) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EAdventureGuideSortType.Danger, SortDanger);
	}
}
