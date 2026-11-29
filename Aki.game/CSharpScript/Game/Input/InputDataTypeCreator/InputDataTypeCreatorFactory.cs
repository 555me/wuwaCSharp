using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AdventureGuide;

namespace CSharpScript.Game.Input.InputDataTypeCreator;

public class InputDataTypeCreatorFactory : IStaticVariableResetter
{
	private static Dictionary<EDungeonSubType, InputDataTypeCreator> InputDataCreatorMap;

	private static Dictionary<EWorldDungeonSubType, InputDataTypeCreator> WorldInstanceInputDataCreatorMap;

	private static InputDataTypeCreator DefaultInputDataCreator;

	static InputDataTypeCreatorFactory()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void Initialize()
	{
		InputDataCreatorMap[EDungeonSubType.TowerDefenseEvent] = new TrapDefenseInputDataTypeCreator();
		InputDataCreatorMap[EDungeonSubType.Survivors] = new SurvivorsRogueInputDataTypeCreator();
		InputDataCreatorMap[EDungeonSubType.PinballBattle] = new PinballBattleInputDataTypeCreator();
		WorldInstanceInputDataCreatorMap[EWorldDungeonSubType.SpringManorWorld] = new SpringManorInputDataTypeCreator();
	}

	public static InputDataTypeCreator GetInputDataCreator(EDungeonSubType dungeonSubType, EWorldDungeonSubType worldDungeonSubType)
	{
		InputDataTypeCreator inputDataTypeCreator = null;
		InputDataTypeCreator value2;
		if (dungeonSubType == EDungeonSubType.WorldInstance)
		{
			if (WorldInstanceInputDataCreatorMap.TryGetValue(worldDungeonSubType, out InputDataTypeCreator value))
			{
				inputDataTypeCreator = value;
			}
		}
		else if (InputDataCreatorMap.TryGetValue(dungeonSubType, out value2))
		{
			inputDataTypeCreator = value2;
		}
		if (inputDataTypeCreator != null)
		{
			return inputDataTypeCreator;
		}
		return DefaultInputDataCreator;
	}

	public static void CreateStaticDefaultValue()
	{
		InputDataCreatorMap = new Dictionary<EDungeonSubType, InputDataTypeCreator>();
		WorldInstanceInputDataCreatorMap = new Dictionary<EWorldDungeonSubType, InputDataTypeCreator>();
		DefaultInputDataCreator = new NormalWorldInputDataTypeCreator();
	}

	public static void ResetStaticDefaultValue()
	{
		InputDataCreatorMap = null;
		WorldInstanceInputDataCreatorMap = null;
		DefaultInputDataCreator = null;
	}
}
