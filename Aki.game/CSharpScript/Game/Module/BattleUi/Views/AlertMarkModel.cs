using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

[Model(0)]
public class AlertMarkModel : ModelBase
{
	public bool AlertMarkInit;

	public readonly Dictionary<int, (AActor trackActor, EAlertnessType type, float showDist)> PendingMarkInfos = new Dictionary<int, (AActor, EAlertnessType, float)>();

	private static AlertMarkModel? _Instance;

	public static AlertMarkModel Instance => _Instance;

	public void AddPendingMarkInfo(int id, AActor trackActor, EAlertnessType type, float showDist)
	{
		PendingMarkInfos[id] = (trackActor, type, showDist);
	}

	public static AlertMarkModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AlertMarkModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AlertMarkModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
