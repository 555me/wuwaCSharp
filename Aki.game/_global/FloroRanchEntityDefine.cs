using System;
using System.Collections.Generic;

public class FloroRanchEntityDefine : IStaticVariableResetter
{
	private static Dictionary<EFloroRanchEntityType, FloroRanchEntityCreateData>? floroRanchEntityComponentDefine;

	static FloroRanchEntityDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		floroRanchEntityComponentDefine = null;
	}

	public static void ResetStaticDefaultValue()
	{
		floroRanchEntityComponentDefine = null;
	}

	public static FloroRanchEntityCreateData GetFloroRanchEntityComponentDefine(EFloroRanchEntityType entityType)
	{
		if (floroRanchEntityComponentDefine == null)
		{
			Dictionary<EFloroRanchEntityType, FloroRanchEntityCreateData> dictionary = new Dictionary<EFloroRanchEntityType, FloroRanchEntityCreateData>();
			dictionary.Add(EFloroRanchEntityType.Card, new FloroRanchEntityCreateData(EFloroRanchEntityType.Card, new (Type, Func<FloroRanchEntityComponentBase>)[5]
			{
				(typeof(FloroRanchEntityDataComponent), () => new FloroRanchEntityDataComponent()),
				(typeof(FloroRanchCardDataComponent), () => new FloroRanchCardDataComponent()),
				(typeof(FloroRanchMoveComponent), () => new FloroRanchMoveComponent()),
				(typeof(FloroRanchUiPopupRewardComponent), () => new FloroRanchUiPopupRewardComponent()),
				(typeof(FloroRanchUiCardComponent), () => new FloroRanchUiCardComponent())
			}));
			dictionary.Add(EFloroRanchEntityType.Terrain, new FloroRanchEntityCreateData(EFloroRanchEntityType.Terrain, new (Type, Func<FloroRanchEntityComponentBase>)[4]
			{
				(typeof(FloroRanchEntityDataComponent), () => new FloroRanchEntityDataComponent()),
				(typeof(FloroRanchTerrainDataComponent), () => new FloroRanchTerrainDataComponent()),
				(typeof(FloroRanchUiPopupRewardComponent), () => new FloroRanchUiPopupRewardComponent()),
				(typeof(FloroRanchUiTerrainComponent), () => new FloroRanchUiTerrainComponent())
			}));
			dictionary.Add(EFloroRanchEntityType.Toy, new FloroRanchEntityCreateData(EFloroRanchEntityType.Toy, new (Type, Func<FloroRanchEntityComponentBase>)[4]
			{
				(typeof(FloroRanchEntityDataComponent), () => new FloroRanchEntityDataComponent()),
				(typeof(FloroRanchToyDataComponent), () => new FloroRanchToyDataComponent()),
				(typeof(FloroRanchUiPopupRewardComponent), () => new FloroRanchUiPopupRewardComponent()),
				(typeof(FloroRanchUiToyComponent), () => new FloroRanchUiToyComponent())
			}));
			dictionary.Add(EFloroRanchEntityType.Dungeon, new FloroRanchEntityCreateData(EFloroRanchEntityType.Dungeon, new (Type, Func<FloroRanchEntityComponentBase>)[2]
			{
				(typeof(FloroRanchEntityDataComponent), () => new FloroRanchEntityDataComponent()),
				(typeof(FloroRanchEmptyUiComponent), () => new FloroRanchEmptyUiComponent())
			}));
			dictionary.Add(EFloroRanchEntityType.Role, new FloroRanchEntityCreateData(EFloroRanchEntityType.Role, new (Type, Func<FloroRanchEntityComponentBase>)[4]
			{
				(typeof(FloroRanchEntityDataComponent), () => new FloroRanchEntityDataComponent()),
				(typeof(FloroRanchRoleSkillDataComponent), () => new FloroRanchRoleSkillDataComponent()),
				(typeof(FloroRanchUiRoleSkillComponent), () => new FloroRanchUiRoleSkillComponent()),
				(typeof(FloroRanchUiPopupRewardComponent), () => new FloroRanchUiPopupRewardComponent())
			}));
			floroRanchEntityComponentDefine = dictionary;
		}
		return floroRanchEntityComponentDefine[entityType];
	}
}
