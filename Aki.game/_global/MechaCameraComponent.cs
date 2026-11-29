using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Module.UiCamera;
using UnrealEngine;

public class MechaCameraComponent
{
	private UUIDraggableComponent? DragItem;

	private readonly UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private bool InputEnabled;

	private bool InputConfigured;

	public void Init(UUIDraggableComponent? dragItem = null)
	{
		DragItem = dragItem;
	}

	public void SwitchCamera(int modelId, EMechaStateType state, bool isOverview = false, bool blend = true, string? blendName = null, Action? onFinish = null)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (!TryGetHandleName(modelId, state, isOverview, out MechaCamera cameraConfig, out string handleName))
		{
			return;
		}
		UiCameraModel instance = UiCameraModel.Instance;
		UiCamera? camera = instance.Camera;
		if (camera != null && camera.IsEntered && instance.CurrentHandle?.GetHandleName() == handleName)
		{
			onFinish?.Invoke();
		}
		else
		{
			instance.PushCameraHandleByHandleName(handleName, blend, playSequence: true, blend ? GetBlendName(blendName) : null, checkSameHandle: false, (UiCameraDefine.IFinishData _) =>
			{
				onFinish?.Invoke();
			});
		}
		RefreshCameraInput(cameraConfig, isOverview);
	}

	public bool PushViewCamera(int modelId, EMechaStateType state, bool isOverview, string viewName, int viewId, bool blend)
	{
		UiCameraModel instance = UiCameraModel.Instance;
		foreach (UiCameraHandleData item in instance.NormalHandleStack)
		{
			if (item.GetViewId() == viewId)
			{
				return true;
			}
		}
		if (!TryGetHandleName(modelId, state, isOverview, out MechaCamera _, out string handleName))
		{
			return false;
		}
		UiCameraHandleData uiCameraHandleData = UiCameraUtil.CreateHandleData(handleName, viewName);
		if (uiCameraHandleData == null)
		{
			return false;
		}
		uiCameraHandleData.SetViewId(viewId);
		instance.PushCameraHandle(uiCameraHandleData, blend, playSequence: true, blend ? GetBlendName(null) : null);
		return true;
	}

	private bool TryGetHandleName(int modelId, EMechaStateType state, bool isOverview, out MechaCamera cameraConfig, out string handleName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		cameraConfig = default;
		handleName = string.Empty;
		int cameraId = GetCameraId(modelId, state);
		if (cameraId <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("机甲Id", modelId);
			buffer[1] = ("状态", state);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲状态没有配置镜头Id", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Nullable mechaCameraConfig = MechaSystemConfig.Instance.GetMechaCameraConfig(cameraId);
		if (!mechaCameraConfig.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("机甲Id", modelId);
			buffer2[1] = ("状态", state);
			buffer2[2] = ("镜头Id", cameraId);
			instance2.Error((ELogModule)357, (ELogAuthor)98, "找不到机甲镜头配置", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		cameraConfig = mechaCameraConfig.Value;
		if (isOverview)
		{
			Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(modelId);
			object obj;
			if (!mechaModelConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				MechaModel valueOrDefault = mechaModelConfig.GetValueOrDefault();
				obj = valueOrDefault.OverviewUiCamera;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			handleName = (string)obj;
			if (string.IsNullOrEmpty(handleName))
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("机甲Id", modelId);
				buffer3[1] = ("状态", state);
				instance3.Error((ELogModule)357, (ELogAuthor)98, "机体没有配置总览镜头", (ReadOnlySpan<(string, object)>)buffer3);
				return false;
			}
			return true;
		}
		handleName = cameraConfig.UiCamera ?? string.Empty;
		if (string.IsNullOrEmpty(handleName))
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("机甲Id", modelId);
			buffer4[1] = ("状态", state);
			buffer4[2] = ("镜头Id", cameraId);
			instance4.Error((ELogModule)357, (ELogAuthor)98, "机甲镜头配置没有填镜头名", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		return true;
	}

	public void SetInputEnabled(bool isEnabled)
	{
		InputEnabled = isEnabled;
		ApplyInputState();
	}

	public bool IsInputEnabled()
	{
		return InputEnabled;
	}

	private string GetBlendName(string? blendName)
	{
		if (!string.IsNullOrEmpty(blendName))
		{
			return blendName;
		}
		return "1001";
	}

	public void End()
	{
		InputEnabled = false;
		InputConfigured = false;
		CameraInputBinding.Unbind();
	}

	private void RefreshCameraInput(MechaCamera cameraConfig, bool isOverview)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UiCameraInputBindingData uiCameraInputBindingData = BuildInputData(cameraConfig, isOverview);
		InputConfigured = uiCameraInputBindingData != null;
		if (uiCameraInputBindingData != null)
		{
			CameraInputBinding.Configure(uiCameraInputBindingData);
		}
		ApplyInputState();
	}

	private void ApplyInputState()
	{
		if (InputEnabled && InputConfigured)
		{
			CameraInputBinding.Bind();
		}
		else
		{
			CameraInputBinding.Unbind();
		}
	}

	private UiCameraInputBindingData? BuildInputData(MechaCamera cameraConfig, bool isOverview)
	{
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		UUIDraggableComponent dragItem = DragItem;
		if (dragItem == null)
		{
			return null;
		}
		string text = (isOverview ? cameraConfig.OverviewCameraSettings : cameraConfig.UiCameraSettings);
		SUiRoleCameraSetting? sUiRoleCameraSetting = (string.IsNullOrEmpty(text) ? ((SUiRoleCameraSetting?)null) : UiRoleCameraConfig.Instance.GetRoleCameraConfig(text));
		if (!sUiRoleCameraSetting.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("镜头Id", cameraConfig.Id);
			buffer[1] = ("配置行", text);
			buffer[2] = ("是否总览", isOverview);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲镜头找不到旋转参数配置，不开启拖拽旋转", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		SUiRoleCameraOffsetSetting? cameraOffsetConfig = null;
		string text2 = (isOverview ? cameraConfig.OverviewCameraOffsetConfig : cameraConfig.UiCameraOffsetConfig);
		if (!string.IsNullOrEmpty(text2))
		{
			cameraOffsetConfig = UiRoleCameraConfig.Instance.GetRoleCameraOffsetConfig(text2);
		}
		AActor val = MechaSystemUtil.GetMechaModel()?.CheckGetComponent<UiModelActorComponent>()?.GetActor();
		if (val == null)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲Actor不存在，不开启拖拽旋转", new ReadOnlySpan<(string, object)>(("镜头Id", (object)cameraConfig.Id)));
			return null;
		}
		UiCameraInputBindingData uiCameraInputBindingData = new UiCameraInputBindingData
		{
			DragComponent = dragItem,
			CameraSettingConfig = sUiRoleCameraSetting.Value,
			CameraOffsetConfig = cameraOffsetConfig
		};
		FVectorDouble val2 = val.D_K2_GetActorLocation();
		uiCameraInputBindingData.SourceLocation = FVectorDouble.op_Implicit(ref val2);
		return uiCameraInputBindingData;
	}

	private int GetCameraId(int modelId, EMechaStateType state)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(modelId);
		if (!mechaModelConfig.HasValue)
		{
			return 0;
		}
		MechaModel value;
		switch (state)
		{
		case EMechaStateType.MechaIdle:
			value = mechaModelConfig.Value;
			return value.PreviewUiCamera;
		case EMechaStateType.MechaDiy:
			value = mechaModelConfig.Value;
			return value.DiyUiCamera;
		default:
		{
			EMechaPartType? partType = GetPartType(state);
			if (!partType.HasValue)
			{
				return 0;
			}
			int num = 0;
			while (true)
			{
				int num2 = num;
				value = mechaModelConfig.Value;
				if (num2 >= value.PartUiCameraLength)
				{
					break;
				}
				value = mechaModelConfig.Value;
				Nullable val = value.PartUiCamera(num);
				if (val.HasValue)
				{
					DicIntInt value2 = val.Value;
					if (value2.Key == (int)partType.Value)
					{
						value2 = val.Value;
						return value2.Value;
					}
				}
				num++;
			}
			return 0;
		}
		}
	}

	private EMechaPartType? GetPartType(EMechaStateType state)
	{
		return state switch
		{
			EMechaStateType.MechaPartHead => (EMechaPartType?)EMechaPartType.Head, 
			EMechaStateType.MechaPartUpperBody => EMechaPartType.UpperBody, 
			EMechaStateType.MechaPartLowerBody => EMechaPartType.LowerBody, 
			EMechaStateType.MechaPartWeapon => EMechaPartType.Weapon, 
			EMechaStateType.MechaPartPropeller => EMechaPartType.Propeller, 
			_ => null, 
		};
	}
}
