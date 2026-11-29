using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.UiCamera;
using UnrealEngine;

[Model(0)]
public class PhotographModel : ModelBase
{
	private UiCameraPhotographerComponent? PhotographerComponent;

	public EntityHandle? PlayMontageEntity;

	public int MontageId;

	public int FilterId;

	private readonly Dictionary<EPhotoSetupValueType, float> PhotographOptionMap = new Dictionary<EPhotoSetupValueType, float>();

	private readonly Dictionary<string, APostProcessVolume> PostProcessVolumeMap = new Dictionary<string, APostProcessVolume>();

	private readonly Dictionary<int, float> FilterStrengthMap = new Dictionary<int, float>();

	private FTransformDouble SpawnTransformCache = new FTransformDouble();

	public float RightValue;

	public float UpValue;

	public float ForwardValue;

	private int? EntityDisableId = 0;

	private EntityHandle? SetDisableEntity;

	public bool IsOpenPhotograph;

	public string SavePath = "";

	public bool IsSaveButtonVisible;

	public bool IsFilterToggleOpen = true;

	public int? PlayerActionSortId;

	public Transform CameraTransformProxy = Transform.Create();

	public HashSet<string> SequenceInValidSectionSet = new HashSet<string>();

	public Dictionary<int, HashSet<string>> MontageTagSet = new Dictionary<int, HashSet<string>>();

	public HashSet<int> NpcFaceSet = new HashSet<int>();

	public double ChangeNpcFaceRangeSquared = 9000000.0;

	private static PhotographModel? _Instance;

	public static PhotographModel Instance => _Instance;

	protected override bool OnInit()
	{
		SavePath = ConfigCommonParamById.GetStringConfig("ScreenShotSavePath");
		return true;
	}

	protected override bool OnClear()
	{
		DestroyUiCamera();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		DestroyUiCamera();
		return true;
	}

	public UiCameraPhotographerComponent SpawnPhotographerComponent(FVectorDouble playerLocation, FQuat rotation, FVectorDouble scale, FVectorDouble cameraLocation)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		SpawnTransformCache.SetLocation(ref playerLocation);
		SpawnTransformCache.SetRotation(ref rotation);
		SpawnTransformCache.SetScale3D(ref scale);
		UiCameraModel instance = UiCameraModel.Instance;
		instance.SwitchMode(EUiCameraMode.Photographer);
		PhotographerComponent = instance.GetOrCreateCamera().GetMode<UiCameraPhotographerMode>().GetComponent<UiCameraPhotographerComponent>();
		PhotographerComponent.SetActorTransform(SpawnTransformCache);
		if (PhotographController.Instance.CheckIfInFightPhotographCamera())
		{
			PhotographerComponent.SetCameraArmTargetOffset(cameraLocation, isInit: true);
		}
		instance.GetOrCreateCamera().GetUiCameraComponent<UiCameraDisplayComponent>().SetCameraFocalDistance(300f);
		return PhotographerComponent;
	}

	public void DestroyUiCamera()
	{
		UiCameraModel.Instance.ClearDisplay();
		PhotographerComponent = null;
	}

	public UiCameraPhotographerComponent? GetPhotographerComponent()
	{
		return PhotographerComponent;
	}

	public void SetPhotographOption(EPhotoSetupValueType valueType, float value)
	{
		if (PhotographOptionMap.ContainsKey(valueType))
		{
			PhotographOptionMap[valueType] = value;
		}
		else
		{
			PhotographOptionMap.Add(valueType, value);
		}
	}

	public void ClearPhotographOption()
	{
		PhotographOptionMap.Clear();
	}

	public float? GetPhotographOption(EPhotoSetupValueType valueType)
	{
		if (PhotographOptionMap.TryGetValue(valueType, out var value))
		{
			return value;
		}
		return null;
	}

	public IReadOnlyDictionary<EPhotoSetupValueType, float> GetAllPhotographOption()
	{
		return PhotographOptionMap;
	}

	public void SetEntityEnable(EntityHandle handle, bool bEnable)
	{
		if (handle == null || !handle.Valid || handle.Entity == null || !((ObjectBase)handle.Entity).Valid || ((Entity)handle.Entity).Active == bEnable)
		{
			return;
		}
		if (bEnable)
		{
			if (SetDisableEntity != null && handle.Id == SetDisableEntity.Id)
			{
				((Entity)handle.Entity).Enable(EntityDisableId.Value, "PhotographModel.SetEntityEnable");
				EntityDisableId = null;
				SetDisableEntity = null;
			}
			else
			{
				ResetEntityEnable();
			}
			return;
		}
		if (SetDisableEntity != null)
		{
			ResetEntityEnable();
		}
		MontageId = 0;
		SetDisableEntity = handle;
		EntityDisableId = ((Entity)handle.Entity).Disable("[PhotographModel.SetEntityEnable] bEnable为false");
	}

	public void ResetEntityEnable()
	{
		if (SetDisableEntity != null)
		{
			WorldEntity? entity = SetDisableEntity.Entity;
			if (entity != null)
			{
				((Entity)entity).Enable(EntityDisableId.Value, "PhotographModel.ResetEntityEnable");
			}
		}
		EntityDisableId = null;
		SetDisableEntity = null;
	}

	public void SetPhotographFilter(int filterId)
	{
		FilterId = filterId;
	}

	public void ClearPhotographFilter()
	{
		ClearSelectedPhotographFilter();
		FilterStrengthMap.Clear();
		IsFilterToggleOpen = true;
	}

	public void ClearSelectedPhotographFilter()
	{
		FilterId = 0;
		PhotographController.Instance.InitPostProcessVolBlendWeight();
	}

	public int GetPhotographFilter()
	{
		return FilterId;
	}

	public void InitFilterPostProcessVolume()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		string text = "Filter";
		TArray<AActor> val = new TArray<AActor>();
		UGameplayStatics.GetAllActorsOfClassWithTag((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(APostProcessVolume.StaticClass()), FNameUtil.GetDynamicFName(text).Value, ref val);
		if (val == null || val.Num() <= 0)
		{
			return;
		}
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			AActor val2 = val.Get(i);
			APostProcessVolume val3 = (APostProcessVolume)(object)((val2 is APostProcessVolume) ? val2 : null);
			if (val3 == null)
			{
				continue;
			}
			val3.BlendWeight = 0f;
			if (((AActor)val3).Tags.Num() >= 2)
			{
				string key = ((object)((AActor)val3).Tags.Get(1)/*cast due to constrained. prefix*/).ToString();
				if (PostProcessVolumeMap.ContainsKey(key))
				{
					PostProcessVolumeMap[key] = val3;
				}
				else
				{
					PostProcessVolumeMap.Add(key, val3);
				}
			}
		}
	}

	public Dictionary<string, APostProcessVolume> GetFilterPostProcessVolumeMap()
	{
		return PostProcessVolumeMap;
	}

	public float GetFilterStrengthByFilterId(int filterId)
	{
		if (!FilterStrengthMap.TryGetValue(filterId, out var value))
		{
			return 1f;
		}
		return value;
	}

	public void SetFilterStrength(int filterId, float filterStrength)
	{
		if (FilterStrengthMap.ContainsKey(filterId))
		{
			FilterStrengthMap[filterId] = filterStrength;
		}
		else
		{
			FilterStrengthMap.Add(filterId, filterStrength);
		}
	}

	public void SetFilterToggleState(bool isOpen)
	{
		IsFilterToggleOpen = isOpen;
	}

	public bool GetFilterToggleState()
	{
		return IsFilterToggleOpen;
	}

	public void SetPhotographTimeDilation(float timeDilation)
	{
		Log.Instance.Info((ELogModule)295, (ELogAuthor)58, "SetPhotographTimeDilation", new ReadOnlySpan<(string, object)>(("timeDilation", (object)timeDilation)));
		if (timeDilation != 1f)
		{
			AudioSystem.Instance.SetState("game_sys_fightphoto", "slow", true);
			AudioSystem.Instance.PostEvent("play_ui_battlephoto_timestop");
		}
		GameModeController.Instance.SetTimeDilation(timeDilation, ETimeDilationType.Photograph);
	}

	public static PhotographModel GetOrCreateInstance()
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
		_Instance = new PhotographModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhotographModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public PhotographModel()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
	}
}
