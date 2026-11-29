using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.AI.AIFunctionCommon.KFCS_WandersData;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.UI.Framework;
using UnrealEngine;

public class FightLibrary
{
	public static void Init()
	{
		TArray<SCamp> val = DataTableUtil_C.LoadAllCampConfigs((UObject?)(object)GlobalData.GameInstance);
		CampUtils.Camp.Clear();
		for (int i = 0; i < val.Num(); i++)
		{
			SCamp sCamp = val.Get(i);
			List<ERelation> list = new List<ERelation>();
			CampUtils.Camp.Add(list);
			for (int j = 0; j < sCamp.Value.Num(); j++)
			{
				list.Add(sCamp.Value.Get(j) switch
				{
					1 => ERelation.Friend, 
					0 => ERelation.Enemy, 
					_ => ERelation.None, 
				});
			}
		}
	}

	public static SHitMapping? GetHitMapConfig(int mapId)
	{
		bool found = false;
		SHitMapping result = new SHitMapping();
		DataTableUtil_C.LoadHitMapConfig(mapId, (UObject?)(object)GlobalData.GameInstance, ref result, ref found);
		if (!found)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)4, "找不到受击映射配置", new ReadOnlySpan<(string, object)>(("selfCamp:", (object)mapId.ToString())));
			return null;
		}
		return result;
	}
}
