using System;
using Aki.Config;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MonsterDefenseItemUtil
{
	public static bool IsEnableCurDungeon()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			int[] enableDungeonSubTypeList = BattleUiModel.Instance.MonsterExplicitAttrData.GetEnableDungeonSubTypeList();
			InstanceDungeon value = config.Value;
			return NoLinq.Contains<int>(enableDungeonSubTypeList, value.InstSubType);
		}
		return false;
	}
}
