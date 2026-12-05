using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[Model(0)]
public class DeadEyeModeModel : ModelBase
{
	private EDeadEyeModeType InnerType;

	private IDeadeyeEnergyConfig? EnergyConfig;

	private readonly List<EntityHandle> EntityFocusOnList = new List<EntityHandle>();

	private readonly List<Vector> TargetLocationList = new List<Vector>();

	private readonly List<EntityHandle> EntityLockedList = new List<EntityHandle>();

	public readonly Dictionary<UStaticMeshComponent, Dictionary<int, UMaterialInterface>> RevertMaterialComponentsMaps = new Dictionary<UStaticMeshComponent, Dictionary<int, UMaterialInterface>>();

	public readonly Dictionary<CharRenderingComponent, int> CharRenderingComponents = new Dictionary<CharRenderingComponent, int>();

	private EDeadEyeModeStage DeadEyeModeStage;

	private float InnerTimeScale = 0.02f;

	private int InnerMaxEnergy;

	private int InnerSubCameraTag;

	public float CurrentEnergy;

	public float TimeScaleTransitionTime;

	public long TriggerEntityCreatureDataId;

	public string? FilterEffectPath;

	public string? TargerNotLockDaPath;

	public string? TargerLockedDaPath;

	public string? FinishEvent;

	public bool HideFollowShooterWhenFinish = true;

	public float LerpElapsedTime;

	public bool ViewStartSequenceFinish;

	public UPrimaryDataAsset? DeadEyeFollowShooterConfig;

	public PD_CharacterControllerData_C? HighlightDataLockedAsset;

	public PD_CharacterControllerData_C? HighlightDataNotLockAsset;

	private static DeadEyeModeModel? _Instance;

	public EDeadEyeModeType Type => InnerType;

	public EDeadEyeModeStage CurDeadEyeModeStage => DeadEyeModeStage;

	public bool IsInDeadEyeMode
	{
		get
		{
			if (CurDeadEyeModeStage != EDeadEyeModeStage.JumpCamp)
			{
				return CurDeadEyeModeStage == EDeadEyeModeStage.AimInput;
			}
			return true;
		}
	}

	public int MaxEnergy => InnerMaxEnergy;

	public int BulletConsumption => EnergyConfig.BulletConsumption;

	public int TimeConsumption => EnergyConfig.TimeConsumption;

	public int SubCameraTag => InnerSubCameraTag;

	public float TimeScale => InnerTimeScale;

	public static DeadEyeModeModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		HighlightDataLockedAsset = null;
		return true;
	}

	public void StartDeadEyeMode(EDeadEyeModeType type, IDeadeyeEnergyConfig energyConfig, int maxEnergy, float lookAtTransitionTime, long triggerEntityCreatureDataId, float timeScale, int? subCameraTag = null, IDeadEyeEffectConfig? effectConfig = null, string? finishSendSelfEvent = null)
	{
		InnerType = type;
		EnergyConfig = energyConfig;
		InnerTimeScale = timeScale;
		InnerSubCameraTag = subCameraTag.GetValueOrDefault();
		InnerMaxEnergy = maxEnergy;
		CurrentEnergy = MaxEnergy;
		TimeScaleTransitionTime = lookAtTransitionTime;
		TriggerEntityCreatureDataId = triggerEntityCreatureDataId;
		FilterEffectPath = ((effectConfig != null) ? effectConfig.FilterEffect : null);
		TargerNotLockDaPath = ((effectConfig != null) ? effectConfig.TargetIdleMaterialDa : null);
		TargerLockedDaPath = ((effectConfig != null) ? effectConfig.TargetLockedMaterialDa : null);
		FinishEvent = finishSendSelfEvent;
		LerpElapsedTime = 0f;
		ViewStartSequenceFinish = false;
		RevertMaterialComponentsMaps.Clear();
		CharRenderingComponents.Clear();
	}

	public void EnterNextStage()
	{
		DeadEyeModeStage++;
		EventSystem.Instance.Emit(EEventName.OnDeadEyeModeStageChange);
	}

	public void EndDeadEyeMode()
	{
		DeadEyeModeStage = EDeadEyeModeStage.None;
		EntityFocusOnList.Clear();
		EntityLockedList.Clear();
		TargetLocationList.Clear();
	}

	public void AddFocusEntity(EntityHandle entityHandle)
	{
		EntityFocusOnList.Add(entityHandle);
	}

	public List<EntityHandle> GetFocusEntities()
	{
		return EntityFocusOnList;
	}

	public void AddTargetLocation(Vector location)
	{
		TargetLocationList.Add(location);
	}

	public List<Vector> GetTargetLocations()
	{
		return TargetLocationList;
	}

	public bool CheckEnergyEnoughLockTarget()
	{
		return CurrentEnergy >= (float)BulletConsumption;
	}

	public void RecordLockedTarget(EntityHandle targetEntity)
	{
		EntityLockedList.Add(targetEntity);
	}

	public List<EntityHandle> GetLockedEntities()
	{
		return EntityLockedList;
	}

	public static DeadEyeModeModel GetOrCreateInstance()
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
		_Instance = new DeadEyeModeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DeadEyeModeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
