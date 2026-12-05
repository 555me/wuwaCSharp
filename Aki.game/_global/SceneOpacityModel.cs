using System;
using System.Collections.Generic;
using UnrealEngine;

[Model(0)]
public class SceneOpacityModel : ModelBase
{
	public const float MIN_OPACITY = 0.2f;

	public const float OPACITY_SPEED = 0.001f;

	public const float MAX_OPACITY = 1f;

	public readonly Dictionary<UStaticMeshComponent, HashSet<int>> OpacityComponentMap = new Dictionary<UStaticMeshComponent, HashSet<int>>();

	public readonly Dictionary<UStaticMeshComponent, float> CurrentOpacityMap = new Dictionary<UStaticMeshComponent, float>();

	private static SceneOpacityModel? _Instance;

	public static SceneOpacityModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		OpacityComponentMap.Clear();
		CurrentOpacityMap.Clear();
		return true;
	}

	public void AddOpacityEntity(UStaticMeshComponent component, int entityId)
	{
		if (!OpacityComponentMap.TryGetValue(component, out HashSet<int> value))
		{
			value = new HashSet<int>();
			OpacityComponentMap[component] = value;
		}
		value.Add(entityId);
		if (!CurrentOpacityMap.ContainsKey(component))
		{
			CurrentOpacityMap[component] = 1f;
		}
	}

	public void RemoveOpacityEntity(UStaticMeshComponent component, int entityId)
	{
		if (OpacityComponentMap.TryGetValue(component, out HashSet<int> value))
		{
			value.Remove(entityId);
			if (value.Count == 0)
			{
				OpacityComponentMap.Remove(component);
			}
		}
	}

	public bool IsAffected(UStaticMeshComponent component)
	{
		if (OpacityComponentMap.TryGetValue(component, out HashSet<int> value))
		{
			return value.Count > 0;
		}
		return false;
	}

	public static SceneOpacityModel GetOrCreateInstance()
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
		_Instance = new SceneOpacityModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneOpacityModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
