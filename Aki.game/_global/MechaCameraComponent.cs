using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Module.UiCamera;
using UnrealEngine;

public class MechaCameraComponent
{
	private UUIDraggableComponent? DragItem;

	private SkeletalObserverHandle? ModelHandle;

	private readonly UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private bool InputEnabled;

	private bool InputConfigured;

	private bool IsHideUi;

	private int CurrentCameraId;

	public void Init(UUIDraggableComponent? dragItem = null)
	{
		DragItem = dragItem;
	}

	public void SetModelHandle(SkeletalObserverHandle? handle)
	{
		ModelHandle = handle;
	}

	public void SwitchCamera(int cameraId, bool blend = true, string? blendName = null, Action? onFinish = null)
	{
		SwitchCamera(CurrentCameraId, IsHideUi, cameraId, blend, blendName, onFinish);
	}

	private void SwitchCamera(int fromCameraId, bool fromHideUi, int cameraId, bool blend, string? blendName, Action? onFinish)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		CurrentCameraId = cameraId;
		if (!TryGetHandleName(cameraId, out MechaCamera cameraConfig, out string handleName))
		{
			InputConfigured = false;
			ApplyInputState();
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
			instance.PushCameraHandleByHandleName(handleName, blend, playSequence: true, blend ? GetBlendName(blendName, fromCameraId, fromHideUi, handleName) : null, checkSameHandle: false, (UiCameraDefine.IFinishData _) =>
			{
				onFinish?.Invoke();
			});
		}
		RefreshCameraInput(cameraConfig);
	}

	public bool PushViewCamera(int cameraId, string viewName, int viewId, bool blend)
	{
		UiCameraModel instance = UiCameraModel.Instance;
		foreach (UiCameraHandleData item in instance.NormalHandleStack)
		{
			if (item.GetViewId() == viewId)
			{
				return true;
			}
		}
		if (!TryGetHandleName(cameraId, out MechaCamera _, out string handleName))
		{
			return false;
		}
		UiCameraHandleData uiCameraHandleData = UiCameraUtil.CreateHandleData(handleName, viewName);
		if (uiCameraHandleData == null)
		{
			return false;
		}
		uiCameraHandleData.SetViewId(viewId);
		string text = instance.CurrentHandle?.GetViewName();
		string blendName = ((!blend || string.IsNullOrEmpty(text)) ? null : UiCameraConfig.Instance?.GetBlendName(text, viewName));
		instance.PushCameraHandle(uiCameraHandleData, blend, playSequence: true, blendName);
		return true;
	}

	private bool TryGetHandleName(int cameraId, out MechaCamera cameraConfig, out string handleName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		cameraConfig = default;
		handleName = string.Empty;
		if (cameraId <= 0)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲镜头Id无效", new ReadOnlySpan<(string, object)>(("镜头Id", (object)cameraId)));
			return false;
		}
		Nullable mechaCameraConfig = MechaSystemConfig.Instance.GetMechaCameraConfig(cameraId);
		if (!mechaCameraConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "找不到机甲镜头配置", new ReadOnlySpan<(string, object)>(("镜头Id", (object)cameraId)));
			return false;
		}
		cameraConfig = mechaCameraConfig.Value;
		handleName = (IsHideUi ? cameraConfig.OverviewUiCamera : cameraConfig.UiCamera) ?? string.Empty;
		if (string.IsNullOrEmpty(handleName))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("镜头Id", cameraId);
			buffer[1] = ("是否隐藏UI", IsHideUi);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲镜头配置没有填镜头名", (ReadOnlySpan<(string, object)>)buffer);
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

	public void SetHideUiMode(bool isHideUi)
	{
		InputEnabled = isHideUi;
		if (IsHideUi == isHideUi || CurrentCameraId <= 0)
		{
			IsHideUi = isHideUi;
			ApplyInputState();
		}
		else
		{
			bool isHideUi2 = IsHideUi;
			IsHideUi = isHideUi;
			SwitchCamera(CurrentCameraId, isHideUi2, CurrentCameraId, blend: true, null, null);
		}
	}

	private string? GetBlendName(string? blendName, int fromCameraId, bool fromHideUi, string toHandleName)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(blendName))
		{
			return blendName;
		}
		if (fromCameraId > 0)
		{
			Nullable mechaCameraConfig = MechaSystemConfig.Instance.GetMechaCameraConfig(fromCameraId);
			if (mechaCameraConfig.HasValue)
			{
				MechaCamera valueOrDefault = mechaCameraConfig.GetValueOrDefault();
				string text = (fromHideUi ? (FindBlendName(valueOrDefault.OverviewUiCameraBlendNameMapLength, (Func<int, Nullable>)((MechaCamera)(object)valueOrDefault).OverviewUiCameraBlendNameMap, toHandleName) ?? valueOrDefault.DefaultOverviewUiCameraBlendName) : (FindBlendName(valueOrDefault.UiCameraBlendNameMapLength, (Func<int, Nullable>)((MechaCamera)(object)valueOrDefault).UiCameraBlendNameMap, toHandleName) ?? valueOrDefault.DefaultUiCameraBlendName));
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				return null;
			}
		}
		return null;
	}

	private static string? FindBlendName(int length, Func<int, Nullable> getEntry, string toHandleName)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < length; i++)
		{
			Nullable val = getEntry(i);
			if (val.HasValue)
			{
				DicStringString valueOrDefault = val.GetValueOrDefault();
				if (valueOrDefault.Key == toHandleName && !string.IsNullOrEmpty(valueOrDefault.Value))
				{
					return valueOrDefault.Value;
				}
			}
		}
		return null;
	}

	public void End()
	{
		InputEnabled = false;
		InputConfigured = false;
		IsHideUi = false;
		CurrentCameraId = 0;
		CameraInputBinding.Unbind();
		ModelHandle = null;
	}

	private void RefreshCameraInput(MechaCamera cameraConfig)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UiCameraInputBindingData uiCameraInputBindingData = BuildInputData(cameraConfig);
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

	private UiCameraInputBindingData? BuildInputData(MechaCamera cameraConfig)
	{
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		UUIDraggableComponent dragItem = DragItem;
		if (dragItem == null)
		{
			return null;
		}
		if (!(IsHideUi ? cameraConfig.AllowOverviewUiCameraRotate : cameraConfig.AllowUiCameraRotate))
		{
			return null;
		}
		string text = (IsHideUi ? cameraConfig.OverviewCameraSettings : cameraConfig.UiCameraSettings);
		SUiRoleCameraSetting? sUiRoleCameraSetting = (string.IsNullOrEmpty(text) ? ((SUiRoleCameraSetting?)null) : UiRoleCameraConfig.Instance.GetRoleCameraConfig(text));
		if (!sUiRoleCameraSetting.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("镜头Id", cameraConfig.Id);
			buffer[1] = ("配置行", text);
			buffer[2] = ("是否隐藏UI", IsHideUi);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲镜头找不到旋转参数配置，不开启拖拽旋转", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		SUiRoleCameraOffsetSetting? cameraOffsetConfig = null;
		string text2 = (IsHideUi ? cameraConfig.OverviewCameraOffsetConfig : cameraConfig.UiCameraOffsetConfig);
		if (!string.IsNullOrEmpty(text2))
		{
			cameraOffsetConfig = UiRoleCameraConfig.Instance.GetRoleCameraOffsetConfig(text2);
		}
		AActor val = ModelHandle?.Model?.CheckGetComponent<UiModelActorComponent>()?.GetActor();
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
}
