using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickHack;

[Model(0)]
public class QuickHackModel : ModelBase
{
	public bool IsQuickHacking;

	public Nullable DeviceConfig;

	public Dictionary<int, QuickHackSkillInstance>? SkillInstanceMap;

	public QuickHackRamManager? RamManager;

	public QuickHackTargetSelector? TargetSelector;

	public QuickHackSkillConditionHelper? ConditionHelper;

	public IQuickHackTimeScaleManager? TimeScaleManager;

	public List<QuickHackHighlightManager>? HighlightManagerList;

	public QuickHackMarkManager? MarkManager;

	public Dictionary<int, int>? EntityIdToDisableActorHandleMap;

	public long CombatMessageId;

	public List<int>? UsedSkillIdList;

	public Dictionary<int, HashSet<int>>? TargetBeenUsedSkillRecordMap;

	public Action? OnCloseQuickHack;

	public bool CloseWhenInteractFinish = true;

	public Nullable InteractFinishGameplayEventTag;

	public int OwnerEntityId;

	public bool IsInteractFinish;

	public TimerHandle? InteractFinishTimer;

	public double DurationLimitTotalTime;

	public double DurationLimitRemainTime;

	public double DurationLimitStartTime;

	public TimerHandle? DurationLimitTimer;

	public EntityHandle? CurrentLockOnEntityHandle;

	public QuickHackSkillInstance? CurrentSelectSkill;

	public List<QuickHackSkillInstance>? CurrentSkillList;

	public bool IsCameraControlling;

	public int CameraControlDeviceId;

	public int CurrentCameraControlIndex = -1;

	public List<int>? CameraControlPbDataIdList;

	public float CameraControlMaxFov;

	public float CameraControlMinFov;

	public float CameraControlDefaultFov;

	public float CameraControlDefaultPitch;

	public float CameraControlPitchMin;

	public float CameraControlPitchMax;

	public float CameraControlDefaultYaw;

	public float CameraControlYawMin;

	public float CameraControlYawMax;

	public bool CameraControlAutoOpenQuickHack;

	public int PostProcessEffectHandle;

	private static QuickHackModel? _Instance;

	public static QuickHackModel Instance => _Instance;

	protected override bool OnChangeMode()
	{
		MarkManager?.Clear();
		MarkManager = null;
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		MarkManager?.Clear();
		MarkManager = null;
		return true;
	}

	public void ClearQuickHack()
	{
		if (HighlightManagerList != null)
		{
			foreach (QuickHackHighlightManager highlightManager in HighlightManagerList)
			{
				highlightManager.Clear();
			}
			HighlightManagerList = null;
		}
		if (SkillInstanceMap != null)
		{
			foreach (QuickHackSkillInstance value in SkillInstanceMap.Values)
			{
				value.Clear();
			}
			SkillInstanceMap = null;
		}
		IsQuickHacking = false;
		DeviceConfig = null;
		CombatMessageId = 0L;
		UsedSkillIdList = null;
		RamManager?.Clear();
		RamManager = null;
		TargetSelector?.Clear();
		TargetSelector = null;
		TimeScaleManager = null;
		ConditionHelper = null;
		CloseWhenInteractFinish = true;
		InteractFinishGameplayEventTag = null;
		OwnerEntityId = 0;
		IsInteractFinish = false;
		TimerHandle? interactFinishTimer = InteractFinishTimer;
		if (interactFinishTimer != null)
		{
			interactFinishTimer.Remove();
		}
		InteractFinishTimer = null;
		DurationLimitTotalTime = 0.0;
		DurationLimitRemainTime = 0.0;
		DurationLimitStartTime = 0.0;
		TimerHandle? durationLimitTimer = DurationLimitTimer;
		if (durationLimitTimer != null)
		{
			durationLimitTimer.Remove();
		}
		DurationLimitTimer = null;
		CurrentSelectSkill = null;
		CurrentLockOnEntityHandle = null;
		CurrentSkillList = null;
		EntityIdToDisableActorHandleMap = null;
		OnCloseQuickHack = null;
		PostProcessEffectHandle = 0;
		TargetBeenUsedSkillRecordMap = null;
	}

	public void ClearCameraControl()
	{
		IsCameraControlling = false;
		CameraControlDeviceId = 0;
		CurrentCameraControlIndex = -1;
		CameraControlPbDataIdList = null;
		CameraControlMaxFov = 0f;
		CameraControlMinFov = 0f;
		CameraControlDefaultFov = 0f;
		CameraControlPitchMin = 0f;
		CameraControlPitchMax = 0f;
		CameraControlYawMin = 0f;
		CameraControlYawMax = 0f;
		CameraControlDefaultPitch = 0f;
		CameraControlDefaultYaw = 0f;
		CameraControlAutoOpenQuickHack = false;
	}

	public static QuickHackModel GetOrCreateInstance()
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
		_Instance = new QuickHackModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QuickHackModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
