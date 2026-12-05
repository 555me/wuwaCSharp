using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using UnrealEngine;

[Controller(0)]
[TickController(0)]
public class SceneOpacityController : ControllerBase
{
	private readonly List<UStaticMeshComponent> PendingRemoveComponents = new List<UStaticMeshComponent>();

	private static SceneOpacityController? _Instance;

	public static SceneOpacityController Instance => _Instance;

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
		return true;
	}

	protected override void OnTick(float delta)
	{
		SceneOpacityModel instance = SceneOpacityModel.Instance;
		if (instance == null)
		{
			return;
		}
		Dictionary<UStaticMeshComponent, float> currentOpacityMap = instance.CurrentOpacityMap;
		PendingRemoveComponents.Clear();
		foreach (var (val2, num2) in currentOpacityMap)
		{
			if (val2 == null || !((UnrealObject)val2).IsValid())
			{
				PendingRemoveComponents.Add(val2);
				continue;
			}
			float num3 = num2;
			num3 = ((!instance.IsAffected(val2)) ? Math.Min(1f, num2 + 0.001f * delta) : Math.Max(0.2f, num2 - 0.001f * delta));
			if (num3 >= 1f)
			{
				((UPrimitiveComponent)val2).SetKuroOpacity(1f);
				((UPrimitiveComponent)val2).SetUseKuroOpacity(false);
				PendingRemoveComponents.Add(val2);
			}
			else
			{
				((UPrimitiveComponent)val2).SetUseKuroOpacity(true);
				((UPrimitiveComponent)val2).SetKuroOpacity(num3);
				currentOpacityMap[val2] = num3;
			}
		}
		foreach (UStaticMeshComponent pendingRemoveComponent in PendingRemoveComponents)
		{
			currentOpacityMap.Remove(pendingRemoveComponent);
			instance.OpacityComponentMap.Remove(pendingRemoveComponent);
		}
		PendingRemoveComponents.Clear();
		if (currentOpacityMap.Count == 0)
		{
			((ControllerBase)this).PauseTick();
		}
	}

	public void SetOpacity(UStaticMeshComponent component, int entityId, bool enable)
	{
		if (enable)
		{
			if (SceneOpacityModel.Instance.OpacityComponentMap.Count == 0)
			{
				((ControllerBase)this).ResumeTick();
			}
			SceneOpacityModel.Instance.AddOpacityEntity(component, entityId);
		}
		else
		{
			SceneOpacityModel.Instance.RemoveOpacityEntity(component, entityId);
		}
	}

	public static SceneOpacityController GetOrCreateInstance()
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
		_Instance = new SceneOpacityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneOpacityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
