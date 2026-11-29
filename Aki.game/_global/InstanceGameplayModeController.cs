using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[Controller(0)]
public class InstanceGameplayModeController : ControllerBase
{
	private static InstanceGameplayModeController? _Instance;

	public static InstanceGameplayModeController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	protected override bool OnChangeMode()
	{
		ResetAll();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ResetAll();
		return true;
	}

	private void ResetAll()
	{
		if (InstanceGameplayModeModel.Instance.DefaultCameraMode == EDefaultCameraMode.FreeCamera)
		{
			ExitFreeCameraMode();
		}
		InstanceGameplayModeModel.Instance.DefaultCameraMode = EDefaultCameraMode.FightCamera;
		if (EventSystem.Instance.Has<CreatureDataComponent, EntityHandle>(EEventName.CreateEntity, OnCreateEntity))
		{
			EventSystem.Instance.Remove(EEventName.CreateEntity, (Delegate)new Action<CreatureDataComponent, EntityHandle>(OnCreateEntity));
		}
		if (EventSystem.Instance.Has<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity))
		{
			EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
	}

	private void OnWorldDone()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int num;
		if (!instanceDungeon.HasValue)
		{
			num = 0;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
			num = valueOrDefault.GameplayMode;
		}
		int num2 = num;
		if (num2 <= 0)
		{
			return;
		}
		Nullable gameplayModeConfig = InstanceDungeonConfig.Instance.GetGameplayModeConfig(num2);
		if (gameplayModeConfig.HasValue)
		{
			InstanceGameplayMode value = gameplayModeConfig.Value;
			if (value.DisableAllPlayerRole)
			{
				DisableAllPlayerRole();
			}
			value = gameplayModeConfig.Value;
			int defaultCameraMode = value.DefaultCameraMode;
			value = gameplayModeConfig.Value;
			UpdateDefaultCameraMode((EDefaultCameraMode)defaultCameraMode, value.GetCameraParamsArray());
		}
	}

	private void UpdateDefaultCameraMode(EDefaultCameraMode mode, int[] @params)
	{
		InstanceGameplayModeModel.Instance.DefaultCameraMode = mode;
		if (mode != EDefaultCameraMode.FightCamera && mode == EDefaultCameraMode.FreeCamera)
		{
			EnterFreeCameraMode(@params);
		}
	}

	private void EnterFreeCameraMode(int[] configIdList)
	{
		CameraModel.Instance.MainModel.CreateFreeCamera();
		CameraModel.Instance.MainModel.FreeCamera.LogicComponent.InitConfig(ToFloatArray(configIdList));
		CameraController.Instance.EnterCameraMode(ECustomCameraMode.Free, 0f, (EViewTargetBlendFunction)0);
	}

	private void ExitFreeCameraMode()
	{
		CameraController.Instance.ExitCameraMode(ECustomCameraMode.Free, 0f, (EViewTargetBlendFunction)0);
		CameraModel.Instance.MainModel.DestroyFreeCamera();
	}

	public void DisableAllPlayerRole()
	{
		IReadOnlyList<EntityHandle> allEntities = CreatureModel.Instance.GetAllEntities();
		if (allEntities != null)
		{
			foreach (EntityHandle item in allEntities)
			{
				if (item.Valid && item.EntityType == 0)
				{
					WorldEntity entity = item.Entity;
					if (entity != null)
					{
						long creatureDataId = item.CreatureDataId;
						((Entity)entity).DisableByKey((EEntityDisableKey)5, true);
						InstanceGameplayModeModel.Instance.DisabledCreatureSet.Add(creatureDataId);
					}
				}
			}
		}
		if (!EventSystem.Instance.Has<CreatureDataComponent, EntityHandle>(EEventName.CreateEntity, OnCreateEntity))
		{
			EventSystem.Instance.Add<CreatureDataComponent, EntityHandle>(EEventName.CreateEntity, OnCreateEntity);
		}
		if (!EventSystem.Instance.Has<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity))
		{
			EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	private void OnCreateEntity(CreatureDataComponent creatureData, EntityHandle entityHandle)
	{
		if (entityHandle.EntityType == 0)
		{
			WorldEntity entity = entityHandle.Entity;
			if (entity != null && ((ObjectBase)entity).Valid)
			{
				((Entity)entity).DisableByKey((EEntityDisableKey)5, true);
				InstanceGameplayModeModel.Instance.DisabledCreatureSet.Add(entityHandle.CreatureDataId);
			}
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle entityHandle)
	{
		if (entityHandle.EntityType == 0)
		{
			InstanceGameplayModeModel.Instance.DisabledCreatureSet.Remove(entityHandle.CreatureDataId);
		}
	}

	private static float[] ToFloatArray(int[] intArray)
	{
		float[] array = new float[intArray.Length];
		for (int i = 0; i < intArray.Length; i++)
		{
			array[i] = intArray[i];
		}
		return array;
	}

	public static InstanceGameplayModeController GetOrCreateInstance()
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
		_Instance = new InstanceGameplayModeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InstanceGameplayModeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
