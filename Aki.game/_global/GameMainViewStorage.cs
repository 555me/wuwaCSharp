using System;
using System.Collections.Generic;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;

public class GameMainViewStorage : IStaticVariableResetter
{
	private static Dictionary<EDungeonSubType, Type> MainViewInfoMap;

	private static Dictionary<EWorldDungeonSubType, Type> MainViewInfoMapWorldInstance;

	private static Dictionary<EDungeonSubType, EUiViewName> OtherMainViewInfoMap;

	static GameMainViewStorage()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		MainViewInfoMap = new Dictionary<EDungeonSubType, Type>();
		MainViewInfoMapWorldInstance = new Dictionary<EWorldDungeonSubType, Type>();
		OtherMainViewInfoMap = new Dictionary<EDungeonSubType, EUiViewName>();
	}

	public static void ResetStaticDefaultValue()
	{
		MainViewInfoMap = null;
		MainViewInfoMapWorldInstance = null;
		OtherMainViewInfoMap = null;
	}

	public static void RegisterMainViewInfo(EDungeonSubType dungeonSubType, Type viewProxy)
	{
		MainViewInfoMap[dungeonSubType] = viewProxy;
	}

	public static void RegisterMainViewInfoWorldInstance(EWorldDungeonSubType worldDungeonType, Type viewProxy)
	{
		MainViewInfoMapWorldInstance[worldDungeonType] = viewProxy;
	}

	public static void RegisterOtherMainViewInfo(EDungeonSubType dungeonSubType, EUiViewName viewName)
	{
		OtherMainViewInfoMap[dungeonSubType] = viewName;
	}

	public static Type? GetMainViewInfo(EDungeonSubType dungeonSubType, EWorldDungeonSubType worldDungeonType)
	{
		if (dungeonSubType == EDungeonSubType.WorldInstance)
		{
			if (!MainViewInfoMapWorldInstance.TryGetValue(worldDungeonType, out Type value))
			{
				return null;
			}
			return value;
		}
		if (!MainViewInfoMap.TryGetValue(dungeonSubType, out Type value2))
		{
			return null;
		}
		return value2;
	}

	public static EUiViewName GetMainViewName(EDungeonSubType dungeonSubType, EWorldDungeonSubType worldDungeonType)
	{
		if (dungeonSubType == EDungeonSubType.WorldInstance && MainViewInfoMapWorldInstance.ContainsKey(worldDungeonType))
		{
			return EUiViewName.CommonGameMainView;
		}
		EUiViewName? valueOrNull = DictionaryExtension.GetValueOrNull<EDungeonSubType, EUiViewName>((IReadOnlyDictionary<EDungeonSubType, EUiViewName>)OtherMainViewInfoMap, dungeonSubType);
		if (valueOrNull.HasValue)
		{
			return valueOrNull.Value;
		}
		if (MainViewInfoMap.ContainsKey(dungeonSubType))
		{
			return EUiViewName.CommonGameMainView;
		}
		return EUiViewName.BattleView;
	}
}
