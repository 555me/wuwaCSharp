using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public static class ActionParamsExtensions
{
	public static IReadOnlyList<ICharacterGroupNew> GetCharacterGroupNew(this ActionParams p)
	{
		if (!(p is AddTrialCharacter addTrialCharacter))
		{
			if (p is UpdateTrialCharacter updateTrialCharacter)
			{
				return updateTrialCharacter.CharacterGroupNew;
			}
			throw new NotImplementedException("获取类型:" + p.GetType().Name + "的CharacterGroupNew的字段失败");
		}
		return addTrialCharacter.CharacterGroupNew;
	}

	public static IReadOnlyList<IEnableLevelPlayConfig> GetConfigs(this ActionParams p)
	{
		if (!(p is EnableLevelPlay { Configs: var configs }))
		{
			if (!(p is ServerForceEnableLevelPlay { Configs: var configs2 }))
			{
				throw new NotImplementedException("获取类型:" + p.GetType().Name + "的Configs的字段失败");
			}
			return configs2;
		}
		return configs;
	}

	public static IReadOnlyList<IItemData> GetItems(this ActionParams p)
	{
		if (!(p is FixGetItem { Items: var items }))
		{
			if (!(p is GetItem { Items: var items2 }))
			{
				throw new NotImplementedException("获取类型:" + p.GetType().Name + "的Items的字段失败");
			}
			return items2;
		}
		return items;
	}
}
