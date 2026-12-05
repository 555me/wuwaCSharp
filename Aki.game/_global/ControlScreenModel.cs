using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

[Model(0)]
public class ControlScreenModel : ModelBase
{
	private float CommonRotationScreenRateInternal = 0.3f;

	private float ArmRotationScreenRateInternal = 0.3f;

	private float RotationScreenRateInternal = 0.3f;

	public float MinTouchMoveDifference;

	public float MaxTouchMoveDifference;

	public float MaxTouchMoveValue;

	public float MinTouchMoveValue;

	private Number CurrentTouchTimeStamp = Number.op_Implicit(0);

	private int CurrentTouchId;

	private Number DoubleTouchTime = Number.op_Implicit(0);

	private readonly Dictionary<EFingerIndex, TouchFingerData> TouchEmptyFingerDataMap = new Dictionary<EFingerIndex, TouchFingerData>();

	private USceneComponent? CurrentEnterComponent;

	private USceneComponent? CurrentPressComponent;

	private static ControlScreenModel? _Instance;

	public bool IsTouching => TouchEmptyFingerDataMap.Count > 0;

	public static ControlScreenModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		MinTouchMoveDifference = ConfigCommonParamById.GetIntConfig("MinTouchMoveDifference").Value;
		MaxTouchMoveDifference = ConfigCommonParamById.GetIntConfig("MaxTouchMoveDifference").Value;
		MaxTouchMoveValue = ConfigCommonParamById.GetFloatConfig("MaxTouchMoveValue").Value;
		MinTouchMoveValue = ConfigCommonParamById.GetFloatConfig("MinTouchMoveValue").Value;
		CommonRotationScreenRateInternal = ConfigCommonParamById.GetFloatConfig("CommonRotationRate").Value;
		ArmRotationScreenRateInternal = ConfigCommonParamById.GetFloatConfig("ArmRotationRate").Value;
		DoubleTouchTime = Number.op_Implicit(ConfigCommonParamById.GetIntConfig("DoubleTouchTime").Value);
		return true;
	}

	public void SetCurrentTouchTimeStamp(Number timeStamp)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CurrentTouchTimeStamp = timeStamp;
	}

	public void SetCurrentTouchId(int touchId)
	{
		CurrentTouchId = touchId;
	}

	public void SetCurrentEnterComponent(USceneComponent enterComponent)
	{
		CurrentEnterComponent = enterComponent;
	}

	public void SetCurrentPressComponent(USceneComponent pressComponent)
	{
		CurrentPressComponent = pressComponent;
	}

	public bool IsDoubleTouch(int touchId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (GetTouchEmptyFingerDataCount() != 1)
		{
			return false;
		}
		if (touchId != CurrentTouchId)
		{
			return false;
		}
		return Number.op_Implicit(TimeUtil.Instance.GetServerTimeStamp()) - CurrentTouchTimeStamp <= DoubleTouchTime;
	}

	public bool IsDoubleTouchResetCameraComponent(TouchFingerData touchFingerData, FName componentTag)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentEnterComponent == null || !((UnrealObject)CurrentEnterComponent).IsValid() || CurrentPressComponent == null || !((UnrealObject)CurrentPressComponent).IsValid())
		{
			return false;
		}
		if (!((UActorComponent)CurrentEnterComponent).ComponentHasTag(componentTag) && !((UActorComponent)CurrentPressComponent).ComponentHasTag(componentTag))
		{
			return false;
		}
		return touchFingerData.IsTouchComponentContainTag(componentTag);
	}

	public void AddTouchEmptyFingerData(TouchFingerData touchFingerData)
	{
		EFingerIndex fingerIndex = touchFingerData.GetFingerIndex();
		TouchEmptyFingerDataMap[fingerIndex] = touchFingerData;
	}

	public void RemoveTouchEmptyFingerData(TouchFingerData touchFingerData)
	{
		EFingerIndex fingerIndex = touchFingerData.GetFingerIndex();
		TouchEmptyFingerDataMap.Remove(fingerIndex);
	}

	public int GetTouchEmptyFingerDataCount()
	{
		return TouchEmptyFingerDataMap.Count;
	}

	public bool IsTouchEmpty(EFingerIndex fingerIndex)
	{
		return TouchEmptyFingerDataMap.ContainsKey(fingerIndex);
	}

	public TouchFingerData[] GetTouchEmptyFingerDataByCount(int count)
	{
		List<TouchFingerData> list = new List<TouchFingerData>();
		foreach (TouchFingerData value in TouchEmptyFingerDataMap.Values)
		{
			if (list.Count >= count)
			{
				break;
			}
			list.Add(value);
		}
		return list.ToArray();
	}

	public void SetCommonRotationScreenRate(float rate)
	{
		CommonRotationScreenRateInternal = rate;
	}

	public void SetArmRotationScreenRate(float rate)
	{
		ArmRotationScreenRateInternal = rate;
	}

	public void RefreshRotationScreenRate()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			RotationScreenRateInternal = CommonRotationScreenRateInternal;
			return;
		}
		CharacterUnifiedStateComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterUnifiedStateComponent>();
		if (component == null)
		{
			RotationScreenRateInternal = CommonRotationScreenRateInternal;
		}
		else if (component.DirectionState == ECharDirectionState.AimDirection)
		{
			RotationScreenRateInternal = ArmRotationScreenRateInternal;
		}
		else
		{
			RotationScreenRateInternal = CommonRotationScreenRateInternal;
		}
	}

	public float GetRotationScreenRate()
	{
		return RotationScreenRateInternal;
	}

	public static ControlScreenModel GetOrCreateInstance()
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
		_Instance = new ControlScreenModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ControlScreenModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public ControlScreenModel()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
	}
}
