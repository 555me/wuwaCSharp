using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public class FloroRanchEntityDefine : IStaticVariableResetter
{
	private static Dictionary<EFloroRanchEntityType, FloroRanchEntityCreateData> floroRanchEntityComponentDefine;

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
			int num = 5;
			List<(Type, Func<FloroRanchEntityComponentBase>)> list = new List<(Type, Func<FloroRanchEntityComponentBase>)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(Type, Func<FloroRanchEntityComponentBase>)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (typeof(FloroRanchEntityDataComponent), () => new FloroRanchEntityDataComponent());
			num2++;
			span[num2] = (typeof(FloroRanchCardDataComponent), () => new FloroRanchCardDataComponent());
			num2++;
			span[num2] = (typeof(FloroRanchMoveComponent), () => new FloroRanchMoveComponent());
			num2++;
			span[num2] = (typeof(FloroRanchUiPopupRewardComponent), () => new FloroRanchUiPopupRewardComponent());
			num2++;
			span[num2] = (typeof(FloroRanchUiCardComponent), () => new FloroRanchUiCardComponent());
			dictionary.Add(EFloroRanchEntityType.Card, new FloroRanchEntityCreateData(EFloroRanchEntityType.Card, list));
			num2 = 4;
			List<(Type, Func<FloroRanchEntityComponentBase>)> list2 = new List<(Type, Func<FloroRanchEntityComponentBase>)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			span = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span[num] = (typeof(FloroRanchEntityDataComponent), () => new FloroRanchEntityDataComponent());
			num++;
			span[num] = (typeof(FloroRanchTerrainDataComponent), () => new FloroRanchTerrainDataComponent());
			num++;
			span[num] = (typeof(FloroRanchUiPopupRewardComponent), () => new FloroRanchUiPopupRewardComponent());
			num++;
			span[num] = (typeof(FloroRanchUiTerrainComponent), () => new FloroRanchUiTerrainComponent());
			dictionary.Add(EFloroRanchEntityType.Terrain, new FloroRanchEntityCreateData(EFloroRanchEntityType.Terrain, list2));
			num = 4;
			List<(Type, Func<FloroRanchEntityComponentBase>)> list3 = new List<(Type, Func<FloroRanchEntityComponentBase>)>(num);
			CollectionsMarshal.SetCount(list3, num);
			span = CollectionsMarshal.AsSpan(list3);
			num2 = 0;
			span[num2] = (typeof(FloroRanchEntityDataComponent), () => new FloroRanchEntityDataComponent());
			num2++;
			span[num2] = (typeof(FloroRanchToyDataComponent), () => new FloroRanchToyDataComponent());
			num2++;
			span[num2] = (typeof(FloroRanchUiPopupRewardComponent), () => new FloroRanchUiPopupRewardComponent());
			num2++;
			span[num2] = (typeof(FloroRanchUiToyComponent), () => new FloroRanchUiToyComponent());
			dictionary.Add(EFloroRanchEntityType.Toy, new FloroRanchEntityCreateData(EFloroRanchEntityType.Toy, list3));
			num2 = 2;
			List<(Type, Func<FloroRanchEntityComponentBase>)> list4 = new List<(Type, Func<FloroRanchEntityComponentBase>)>(num2);
			CollectionsMarshal.SetCount(list4, num2);
			span = CollectionsMarshal.AsSpan(list4);
			num = 0;
			span[num] = (typeof(FloroRanchEntityDataComponent), () => new FloroRanchEntityDataComponent());
			num++;
			span[num] = (typeof(FloroRanchEmptyUiComponent), () => new FloroRanchEmptyUiComponent());
			dictionary.Add(EFloroRanchEntityType.Dungeon, new FloroRanchEntityCreateData(EFloroRanchEntityType.Dungeon, list4));
			num = 4;
			List<(Type, Func<FloroRanchEntityComponentBase>)> list5 = new List<(Type, Func<FloroRanchEntityComponentBase>)>(num);
			CollectionsMarshal.SetCount(list5, num);
			span = CollectionsMarshal.AsSpan(list5);
			num2 = 0;
			span[num2] = (typeof(FloroRanchEntityDataComponent), () => new FloroRanchEntityDataComponent());
			num2++;
			span[num2] = (typeof(FloroRanchRoleSkillDataComponent), () => new FloroRanchRoleSkillDataComponent());
			num2++;
			span[num2] = (typeof(FloroRanchUiRoleSkillComponent), () => new FloroRanchUiRoleSkillComponent());
			num2++;
			span[num2] = (typeof(FloroRanchUiPopupRewardComponent), () => new FloroRanchUiPopupRewardComponent());
			dictionary.Add(EFloroRanchEntityType.Role, new FloroRanchEntityCreateData(EFloroRanchEntityType.Role, list5));
			floroRanchEntityComponentDefine = dictionary;
		}
		return floroRanchEntityComponentDefine[entityType];
	}
}
