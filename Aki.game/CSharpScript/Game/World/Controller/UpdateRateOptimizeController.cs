using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.World.Controller;

[TickController(0)]
public class UpdateRateOptimizeController : ControllerBase
{
	private const int RAYTRACING_URO_CHECK_DISTANCE = 120000;

	private const int DELAY_ENABLE_URO_TIME = 3000;

	protected bool IsEnableRayTraceReflection;

	protected int CurIndex;

	protected List<HashSet<EntityHandle>> EntityHandlesCache;

	protected Dictionary<EntityHandle, float> PendingEnableEntityHandles;

	protected List<EntityHandle> TempEntities;

	private static UpdateRateOptimizeController? _Instance;

	protected HashSet<EntityHandle> CurFrameValidEntityHandles => EntityHandlesCache[CurIndex];

	protected HashSet<EntityHandle> LastFrameValidEntityHandles => EntityHandlesCache[1 - CurIndex];

	public static UpdateRateOptimizeController Instance => _Instance;

	protected override bool OnInit()
	{
		IsEnableRayTraceReflection = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.RayTracedReflection) != 0;
		EventSystem.Instance.Add<bool>(EEventName.UpdateRayTraceReflection, UpdateRayTraceReflection);
		return ((ControllerBase)this).OnInit();
	}

	protected override void OnTick(float delta)
	{
		if (!IsEnableRayTraceReflection)
		{
			EnableUpdateRateOptimizationForSet(enable: true, LastFrameValidEntityHandles);
			EnableUpdateRateOptimizationForMap(enable: true, PendingEnableEntityHandles);
			ResetState();
			return;
		}
		TempEntities.Clear();
		if (UKuroRenderingRuntimeBPPluginBPLibrary.GetDisableNPCOptAsRayTracing((UObject)(object)GlobalData.World))
		{
			CreatureModel.Instance.GetEntitiesInRange(120000f, (EEntityTypeQuery)496, TempEntities);
		}
		EnableUpdateRateOptimizationForArray(enable: false, TempEntities, (EntityHandle handle) =>
		{
			CurFrameValidEntityHandles.Add(handle);
			LastFrameValidEntityHandles.Remove(handle);
			PendingEnableEntityHandles.Remove(handle);
		});
		foreach (EntityHandle lastFrameValidEntityHandle in LastFrameValidEntityHandles)
		{
			PendingEnableEntityHandles[lastFrameValidEntityHandle] = 0f;
		}
		LastFrameValidEntityHandles.Clear();
		TempEntities.Clear();
		foreach (var (entityHandle2, num2) in PendingEnableEntityHandles)
		{
			if (entityHandle2.Valid && num2 < 3000f)
			{
				PendingEnableEntityHandles[entityHandle2] = num2 + delta;
				continue;
			}
			TempEntities.Add(entityHandle2);
			PendingEnableEntityHandles.Remove(entityHandle2);
		}
		EnableUpdateRateOptimizationForArray(enable: true, TempEntities);
		CurIndex = 1 - CurIndex;
	}

	protected override bool OnClear()
	{
		ResetState();
		EventSystem.Instance.Remove<bool>(EEventName.UpdateRayTraceReflection, UpdateRayTraceReflection);
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ResetState();
		return true;
	}

	protected void ResetState()
	{
		TempEntities.Clear();
		CurFrameValidEntityHandles.Clear();
		LastFrameValidEntityHandles.Clear();
		PendingEnableEntityHandles.Clear();
	}

	protected void UpdateRayTraceReflection(bool enable)
	{
		if (IsEnableRayTraceReflection != enable)
		{
			IsEnableRayTraceReflection = enable;
		}
	}

	protected void EnableUpdateRateOptimizationForArray(bool enable, List<EntityHandle> entityHandles, Action<EntityHandle>? action = null)
	{
		if (entityHandles.Count == 0)
		{
			return;
		}
		foreach (EntityHandle entityHandle in entityHandles)
		{
			ApplyOptimizationToEntity(enable, entityHandle, action);
		}
	}

	protected void EnableUpdateRateOptimizationForSet(bool enable, HashSet<EntityHandle> entityHandles, Action<EntityHandle>? action = null)
	{
		if (entityHandles.Count == 0)
		{
			return;
		}
		foreach (EntityHandle entityHandle in entityHandles)
		{
			ApplyOptimizationToEntity(enable, entityHandle, action);
		}
	}

	protected void EnableUpdateRateOptimizationForMap(bool enable, Dictionary<EntityHandle, float> entityHandlesMap, Action<EntityHandle>? action = null)
	{
		if (entityHandlesMap.Count == 0)
		{
			return;
		}
		foreach (EntityHandle key in entityHandlesMap.Keys)
		{
			ApplyOptimizationToEntity(enable, key, action);
		}
	}

	private static void ApplyOptimizationToEntity(bool enable, EntityHandle eHandle, Action<EntityHandle>? action = null)
	{
		if (eHandle.EntityType != 10)
		{
			WorldEntity? entity = eHandle.Entity;
			BaseAnimationComponent baseAnimationComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseAnimationComponent>() : null);
			if (baseAnimationComponent == null)
			{
				return;
			}
			if (enable)
			{
				baseAnimationComponent.CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.RayTrace);
			}
			else
			{
				baseAnimationComponent.StartForceDisableAnimOptimization2(EForceDisableAnimOptimization.RayTrace);
			}
		}
		else
		{
			WorldEntity? entity2 = eHandle.Entity;
			VehicleAnimationComponent vehicleAnimationComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<VehicleAnimationComponent>() : null);
			if (vehicleAnimationComponent == null)
			{
				return;
			}
			if (enable)
			{
				vehicleAnimationComponent.CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.RayTrace);
			}
			else
			{
				vehicleAnimationComponent.StartForceDisableAnimOptimization2(EForceDisableAnimOptimization.RayTrace);
			}
		}
		action?.Invoke(eHandle);
	}

	public static UpdateRateOptimizeController GetOrCreateInstance()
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
		_Instance = new UpdateRateOptimizeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UpdateRateOptimizeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public UpdateRateOptimizeController()
	{
		int num = 2;
		List<HashSet<EntityHandle>> list = new List<HashSet<EntityHandle>>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<HashSet<EntityHandle>> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = new HashSet<EntityHandle>();
		num2++;
		span[num2] = new HashSet<EntityHandle>();
		EntityHandlesCache = list;
		PendingEnableEntityHandles = new Dictionary<EntityHandle, float>();
		TempEntities = new List<EntityHandle>();
		((ControllerBase)this)._002Ector();
	}
}
