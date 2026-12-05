using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

[Model(0)]
public class UiCameraModel : ModelBase, ITickable
{
	private readonly List<UiCameraHandleData> NormalHandleStackInternal = new List<UiCameraHandleData>();

	private readonly Dictionary<EUiCameraAnimationTargetType, UiCameraTargetType> TargetTypes = new Dictionary<EUiCameraAnimationTargetType, UiCameraTargetType>();

	private readonly HashSet<string> DynamicDisabledViewNames = new HashSet<string>();

	private int NextHandleId;

	private static UiCameraModel? _Instance;

	public IReadOnlyList<UiCameraHandleData> NormalHandleStack => NormalHandleStackInternal;

	public UiCamera? Camera { get; private set; }

	public UiCameraHandleData? CurrentHandle { get; private set; }

	public UiCameraHandleData? RevertingHandle { get; private set; }

	public UiCameraDebugTool UiCameraDebugTool { get; } = new UiCameraDebugTool();

	public UiCamera? UiCamera => Camera;

	public static UiCameraModel Instance => _Instance;

	protected override bool OnInit()
	{
		RegisterTargetTypes();
		return true;
	}

	public UiCamera GetOrCreateCamera()
	{
		if (Camera != null)
		{
			return Camera;
		}
		Camera = new UiCamera();
		Camera.Initialize(this);
		return Camera;
	}

	private int GenerateHandleId()
	{
		return ++NextHandleId;
	}

	private bool PushHandleData(UiCameraHandleData handleData, bool blend = true, bool playSequence = true, string? blendName = null, Action<UiCameraDefine.IFinishData>? animationFinished = null)
	{
		if (handleData.GetHandleId() == 0)
		{
			if (!handleData.GetViewId().HasValue)
			{
				handleData.SetViewId(CurrentHandle?.GetViewId());
			}
			handleData.AssignHandleId(GenerateHandleId());
		}
		UiCameraHandleData currentHandle = CurrentHandle;
		NormalHandleStackInternal.Add(handleData);
		CurrentHandle = handleData;
		RevertingHandle = null;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("PushHandleData", handleData.ToString());
		buffer[1] = ("LastTopHandleData", currentHandle?.ToString());
		buffer[2] = ("Blend", blend);
		buffer[3] = ("BlendName", blendName);
		buffer[4] = ("StackCount", NormalHandleStackInternal.Count);
		instance.Info((ELogModule)67, (ELogAuthor)59, "镜头状态数据------入栈", (ReadOnlySpan<(string, object)>)buffer);
		UiCamera orCreateCamera = GetOrCreateCamera();
		UiCameraNormalMode mode = orCreateCamera.GetMode<UiCameraNormalMode>();
		if (!mode.RefreshHandleForActivation(handleData))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("HandleData", handleData.ToString());
			buffer2[1] = ("HandleType", handleData.GetType().Name);
			buffer2[2] = ("TargetType", handleData.GetTargetType());
			buffer2[3] = ("HasCameraSettings", (UnrealScriptStructProxy)(object)handleData.GetUiCameraAnimationConfig() != (UnrealScriptStructProxy)null);
			instance2.Warn((ELogModule)67, (ELogAuthor)59, "镜头状态数据刷新失败，保留在栈中等待重新激活", (ReadOnlySpan<(string, object)>)buffer2);
			NotifyActivateFailed(handleData);
			return true;
		}
		orCreateCamera.SwitchMode(EUiCameraMode.Normal);
		if (!mode.PushCameraHandle(handleData, currentHandle, blend, playSequence, blendName, animationFinished))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("HandleData", handleData.ToString());
			buffer3[1] = ("HandleType", handleData.GetType().Name);
			buffer3[2] = ("TargetType", handleData.GetTargetType());
			instance3.Warn((ELogModule)67, (ELogAuthor)59, "镜头状态激活失败，保留在栈中等待重新激活", (ReadOnlySpan<(string, object)>)buffer3);
			NotifyActivateFailed(handleData);
			return true;
		}
		if (handleData is UiCameraSequenceHandleData uiCameraSequenceHandleData && uiCameraSequenceHandleData.GetSequenceCameraData() != null)
		{
			CameraModel.Instance.MainModel.ResetSavedSeqCameraThings();
		}
		return true;
	}

	public UiCameraHandleData? PushCameraHandle(UiCameraHandleData? handleData, bool blend = true, bool playSequence = true, string? blendName = null, bool checkSameHandle = false, Action<UiCameraDefine.IFinishData>? callback = null)
	{
		if (handleData == null)
		{
			return null;
		}
		if (checkSameHandle && CurrentHandle != null)
		{
			UiCamera? camera = Camera;
			if (camera != null && camera.IsEntered && CurrentHandle.IsSameState(handleData))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("CurrentHandleData", CurrentHandle.ToString());
				buffer[1] = ("NewHandleData", handleData.ToString());
				instance.Info((ELogModule)67, (ELogAuthor)59, "新的镜头状态与当前镜头状态一致，跳过重复入栈和表现", (ReadOnlySpan<(string, object)>)buffer);
				return CurrentHandle;
			}
		}
		if (!PushHandleData(handleData, blend, playSequence, blendName, callback))
		{
			return null;
		}
		return handleData;
	}

	public UiCameraHandleData? PushCameraHandleByHandleName(string handleName, bool blend = true, bool playSequence = true, string? blendName = "1001", bool checkSameHandle = false, Action<UiCameraDefine.IFinishData>? callback = null)
	{
		string viewName = CurrentHandle?.GetViewName();
		UiCameraHandleData handleData = UiCameraUtil.CreateHandleData(handleName, viewName);
		return PushCameraHandle(handleData, blend, playSequence, blendName, checkSameHandle, callback);
	}

	public UiCameraHandleData? PushCameraHandleByViewName(string viewName, bool blend = true)
	{
		if (!CanPushCameraHandle(viewName))
		{
			return null;
		}
		UiCameraHandleData handleData = UiCameraUtil.CreateHandleData(GetHandleNameByView(viewName), viewName);
		return PushMappedCameraHandle(handleData, viewName, blend);
	}

	public UiCameraTransformHandleData? PushTransformCameraHandleByViewName(string viewName, Nullable transform, bool blend = true)
	{
		if (!CanPushCameraHandle(viewName))
		{
			return null;
		}
		UiCameraTransformHandleData handleData = UiCameraUtil.CreateTransformHandleData(GetHandleNameByView(viewName), transform, viewName);
		return PushMappedCameraHandle(handleData, viewName, blend) as UiCameraTransformHandleData;
	}

	private UiCameraHandleData? PushMappedCameraHandle(UiCameraHandleData? handleData, string viewName, bool blend)
	{
		if (handleData == null)
		{
			return null;
		}
		string blendName = ((CurrentHandle == null) ? null : UiCameraConfig.Instance?.GetBlendName(CurrentHandle.GetViewName(), viewName));
		return PushCameraHandle(handleData, blend, playSequence: true, blendName, checkSameHandle: true);
	}

	public UiCameraHandleData? PushCameraHandleByOpenView(string viewName, int viewId, EUiCameraHandleOperationType operationType = EUiCameraHandleOperationType.Blend)
	{
		if (operationType == EUiCameraHandleOperationType.Delete)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ViewName", viewName);
			buffer[1] = ("ViewId", viewId);
			instance.Error((ELogModule)67, (ELogAuthor)59, "PushCameraHandleByOpenView不支持Delete操作", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		if (!CanPushCameraHandle(viewName))
		{
			return null;
		}
		UiCameraHandleData currentHandle = CurrentHandle;
		if (currentHandle != null && (currentHandle.GetViewName() == viewName || currentHandle.GetViewId() == viewId))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("HandleData", currentHandle.ToString());
			buffer2[1] = ("ViewName", viewName);
			buffer2[2] = ("ViewId", viewId);
			instance2.Info((ELogModule)67, (ELogAuthor)59, "界面镜头状态已在栈顶，跳过重复入栈", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		UiCameraHandleData uiCameraHandleData = NormalHandleStackInternal.Find((UiCameraHandleData handle) => handle.GetViewId() == viewId);
		if (uiCameraHandleData != null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("HandleData", uiCameraHandleData.ToString());
			buffer3[1] = ("ViewName", viewName);
			buffer3[2] = ("ViewId", viewId);
			instance3.Info((ELogModule)67, (ELogAuthor)59, "界面镜头状态已经入栈，跳过重复Push", (ReadOnlySpan<(string, object)>)buffer3);
			return null;
		}
		string handleNameByView = GetHandleNameByView(viewName);
		bool blend = operationType == EUiCameraHandleOperationType.Blend;
		UiCameraHandleData uiCameraHandleData2 = UiCameraUtil.CreateHandleData(handleNameByView, viewName);
		if (uiCameraHandleData2 == null)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("ViewName", viewName);
			buffer4[1] = ("ViewId", viewId);
			buffer4[2] = ("HandleName", handleNameByView);
			instance4.Error((ELogModule)67, (ELogAuthor)59, "创建界面镜头状态数据失败", (ReadOnlySpan<(string, object)>)buffer4);
			return null;
		}
		uiCameraHandleData2.SetViewId(viewId);
		string blendName = ((CurrentHandle == null) ? null : UiCameraConfig.Instance?.GetBlendName(CurrentHandle.GetViewName(), viewName));
		if (!PushHandleData(uiCameraHandleData2, blend, playSequence: true, blendName))
		{
			return null;
		}
		return uiCameraHandleData2;
	}

	public UiCameraHandleData? PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType = EUiCameraHandleOperationType.Blend)
	{
		return PushCameraHandleByOpenView(viewName.ToString(), viewId, operationType);
	}

	public UiCameraHandleData? PushCameraHandleByOpenTab(EUiTabViewName viewName, bool blend = true)
	{
		string text = viewName.ToString();
		if (!CanPushCameraHandle(text))
		{
			return null;
		}
		UiCameraHandleData currentHandle = CurrentHandle;
		if (currentHandle?.GetViewName() == text)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("HandleData", currentHandle.ToString());
			buffer[1] = ("ViewName", text);
			instance.Info((ELogModule)67, (ELogAuthor)59, "页签镜头状态已在栈顶，跳过重复入栈", (ReadOnlySpan<(string, object)>)buffer);
			return currentHandle;
		}
		UiCameraHandleData uiCameraHandleData = UiCameraUtil.CreateHandleDataByView(viewName);
		if (uiCameraHandleData == null)
		{
			return null;
		}
		uiCameraHandleData.SetViewId(CurrentHandle?.GetViewId());
		string blendName = ((CurrentHandle == null) ? null : UiCameraConfig.Instance?.GetBlendName(CurrentHandle.GetViewName(), text));
		if (!PushHandleData(uiCameraHandleData, blend, playSequence: true, blendName))
		{
			return null;
		}
		return uiCameraHandleData;
	}

	private bool PopHandleData(UiCameraHandleData handleData, bool blend, string? blendName = null)
	{
		int num = NormalHandleStackInternal.LastIndexOf(handleData);
		if (num < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PopHandleData", handleData.ToString());
			buffer[1] = ("StackCount", NormalHandleStackInternal.Count);
			instance.Warn((ELogModule)67, (ELogAuthor)59, "镜头状态数据出栈失败，栈中不存在指定Handle", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		UiCameraHandleData fromHandle = CurrentHandle ?? handleData;
		UiCameraNormalMode mode = GetOrCreateCamera().GetMode<UiCameraNormalMode>();
		NormalHandleStackInternal.RemoveRange(num, NormalHandleStackInternal.Count - num);
		CurrentHandle = null;
		bool flag = false;
		if (NormalHandleStackInternal.Count > 0)
		{
			List<UiCameraHandleData> normalHandleStackInternal = NormalHandleStackInternal;
			UiCameraHandleData uiCameraHandleData = (CurrentHandle = normalHandleStackInternal[normalHandleStackInternal.Count - 1]);
			RefreshMappedHandleName(uiCameraHandleData);
			if (mode.RefreshHandleForActivation(uiCameraHandleData))
			{
				flag = true;
			}
			else
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("HandleData", uiCameraHandleData.ToString());
				buffer2[1] = ("HandleType", uiCameraHandleData.GetType().Name);
				buffer2[2] = ("TargetType", uiCameraHandleData.GetTargetType());
				instance2.Warn((ELogModule)67, (ELogAuthor)59, "出栈后栈顶镜头状态刷新失败，保留在栈中等待重新激活", (ReadOnlySpan<(string, object)>)buffer2);
				NotifyActivateFailed(uiCameraHandleData);
			}
		}
		RevertingHandle = ((CurrentHandle == null) ? fromHandle : null);
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer3 = default;
		buffer3[0] = ("PopHandleData", handleData.ToString());
		buffer3[1] = ("FromHandleData", fromHandle.ToString());
		buffer3[2] = ("TopHandleData", CurrentHandle?.ToString());
		buffer3[3] = ("Blend", blend);
		buffer3[4] = ("BlendName", blendName);
		buffer3[5] = ("StackCount", NormalHandleStackInternal.Count);
		instance3.Info((ELogModule)67, (ELogAuthor)59, "镜头状态数据------出栈", (ReadOnlySpan<(string, object)>)buffer3);
		if (CurrentHandle != null && !flag)
		{
			mode.SuspendCameraHandle(CurrentHandle);
			return true;
		}
		mode.PopCameraHandle(fromHandle, CurrentHandle, blend, blendName, () =>
		{
			FinishRevertingHandle(fromHandle);
		});
		return true;
	}

	public bool PopCameraHandle(UiCameraHandleData? handleData, string? blendName = null)
	{
		if (handleData == null)
		{
			return false;
		}
		for (int num = NormalHandleStackInternal.Count - 1; num >= 0; num--)
		{
			if (NormalHandleStackInternal[num] == handleData)
			{
				return PopHandleData(NormalHandleStackInternal[num], blend: true, blendName);
			}
		}
		return false;
	}

	public bool PopCameraHandleByCloseView(int viewId, EUiCameraHandleOperationType operationType, string? blendName = null)
	{
		if (operationType == EUiCameraHandleOperationType.Delete)
		{
			return DeleteCameraHandlesByViewId(viewId);
		}
		int num = NormalHandleStackInternal.FindIndex((UiCameraHandleData handle) => handle.GetViewId() == viewId);
		bool blend = operationType == EUiCameraHandleOperationType.Blend;
		if (num < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("ViewId", viewId);
			buffer[1] = ("OperationType", operationType);
			buffer[2] = ("StackCount", NormalHandleStackInternal.Count);
			instance.Warn((ELogModule)67, (ELogAuthor)59, "界面关闭时未找到对应的镜头状态数据", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return PopHandleData(NormalHandleStackInternal[num], blend, blendName);
	}

	private bool DeleteCameraHandlesByViewId(int viewId)
	{
		UiCameraHandleData? currentHandle = CurrentHandle;
		if (currentHandle != null && currentHandle.GetViewId() == viewId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ViewId", viewId);
			buffer[1] = ("CurrentHandleData", CurrentHandle.ToString());
			instance.Warn((ELogModule)67, (ELogAuthor)59, "不能仅删除当前界面的镜头状态数据", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		int num = NormalHandleStackInternal.RemoveAll((UiCameraHandleData handle) => handle.GetViewId() == viewId);
		if (num == 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("ViewId", viewId);
			buffer2[1] = ("StackCount", NormalHandleStackInternal.Count);
			instance2.Info((ELogModule)67, (ELogAuthor)59, "仅删除镜头状态时未找到对应界面数据", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
		buffer3[0] = ("ViewId", viewId);
		buffer3[1] = ("RemovedCount", num);
		buffer3[2] = ("TopHandleData", CurrentHandle?.ToString());
		buffer3[3] = ("StackCount", NormalHandleStackInternal.Count);
		instance3.Info((ELogModule)67, (ELogAuthor)59, "仅删除镜头状态，不做任何表现", (ReadOnlySpan<(string, object)>)buffer3);
		return true;
	}

	public bool RestoreCameraHandle()
	{
		UiCamera camera = Camera;
		UiCameraHandleData currentHandle = CurrentHandle;
		if (camera == null || currentHandle == null || camera.CurrentMode != EUiCameraMode.Normal)
		{
			return false;
		}
		if (!camera.GetMode<UiCameraNormalMode>().RestoreCameraHandle(currentHandle))
		{
			return false;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("HandleData", currentHandle.ToString());
		buffer[1] = ("HandleType", currentHandle.GetType().Name);
		instance.Info((ELogModule)67, (ELogAuthor)59, "恢复已应用的Ui镜头状态，不重新获取目标", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	public bool ReactivateCameraHandle()
	{
		if (Camera == null && CurrentHandle == null)
		{
			return false;
		}
		UiCameraHandleData reactivationHandle = GetOrCreateCamera().GetMode<UiCameraNormalMode>().GetReactivationHandle(CurrentHandle);
		if (reactivationHandle == null)
		{
			return false;
		}
		return RefreshCameraHandle(reactivationHandle, preserveTransition: true);
	}

	private bool RefreshCameraHandle(UiCameraHandleData handleData, bool preserveTransition)
	{
		UiCameraNormalMode mode = GetOrCreateCamera().GetMode<UiCameraNormalMode>();
		RefreshMappedHandleName(handleData);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("HandleData", handleData.ToString());
		buffer[1] = ("StackTopHandleData", CurrentHandle?.ToString());
		buffer[2] = ("IsStackTopHandle", handleData == CurrentHandle);
		instance.Info((ELogModule)67, (ELogAuthor)59, "重新激活镜头状态", (ReadOnlySpan<(string, object)>)buffer);
		if (!mode.RefreshHandleForActivation(handleData))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("HandleData", handleData.ToString());
			buffer2[1] = ("HandleType", handleData.GetType().Name);
			buffer2[2] = ("TargetType", handleData.GetTargetType());
			instance2.Warn((ELogModule)67, (ELogAuthor)59, "重新激活镜头状态失败，刷新HandleData失败", (ReadOnlySpan<(string, object)>)buffer2);
			NotifyActivateFailed(handleData);
			return false;
		}
		if (preserveTransition && mode.TryReactivateHandleDuringTransition(handleData))
		{
			return true;
		}
		if (!mode.PushCameraHandle(handleData, null, blend: false, playSequence: false))
		{
			Log.Instance.Warn((ELogModule)67, (ELogAuthor)59, "重新激活镜头状态失败，NormalMode激活失败", new ReadOnlySpan<(string, object)>(("HandleData", (object)handleData.ToString())));
			NotifyActivateFailed(handleData);
			return false;
		}
		return true;
	}

	public void SetDynamicDisablePushCamera(string viewName, bool disable)
	{
		if (disable)
		{
			DynamicDisabledViewNames.Add(viewName);
		}
		else
		{
			DynamicDisabledViewNames.Remove(viewName);
		}
	}

	public bool CanPushCameraHandle(string viewName)
	{
		if (DynamicDisabledViewNames.Contains(viewName))
		{
			return false;
		}
		return IsValidHandleName(UiCameraConfig.Instance?.GetDefaultHandleName(viewName));
	}

	public void ResetFightCameraRotation()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (Global.BaseCharacter != null)
		{
			FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
			if (fightCameraLogicComponent == null || fightCameraLogicComponent.CameraGuideController?.IsLockCameraInput() != true)
			{
				fightCameraLogicComponent?.SetRotation(CameraUtility.GetCameraDefaultFocusUeRotator());
				fightCameraLogicComponent?.ResetFightCameraLogic(bRestoreAdjust: false);
			}
		}
	}

	public void SwitchMode(EUiCameraMode mode)
	{
		GetOrCreateCamera().SwitchMode(mode);
	}

	public UiCameraTargetType? GetTargetType(EUiCameraAnimationTargetType targetType, SUiCameraAnimationSettings? settings)
	{
		if ((UnrealScriptStructProxy)(object)settings == (UnrealScriptStructProxy)null || !TargetTypes.TryGetValue(targetType, out UiCameraTargetType value))
		{
			return null;
		}
		value.Refresh(settings);
		return value;
	}

	public string? GetHandleNameByView(string viewName)
	{
		UiCameraConfig instance = UiCameraConfig.Instance;
		string text = instance?.GetDefaultHandleName(viewName);
		if (instance == null || !IsValidHandleName(text))
		{
			return text;
		}
		EUiCameraAnimationTargetType bodyTargetType = instance.GetBodyTargetType(viewName);
		if (bodyTargetType == EUiCameraAnimationTargetType.None || !TargetTypes.TryGetValue(bodyTargetType, out UiCameraTargetType value))
		{
			return text;
		}
		string text2 = value.RefreshBodyKey();
		if (string.IsNullOrEmpty(text2))
		{
			return text;
		}
		string bodyHandleName = instance.GetBodyHandleName(viewName, text2);
		if (!IsValidHandleName(bodyHandleName))
		{
			return text;
		}
		return bodyHandleName;
	}

	public UiCameraHandleData? GetLastHandleData()
	{
		return CurrentHandle;
	}

	public bool IsActivate()
	{
		return CurrentHandle != null;
	}

	public bool IsPlayingAnimation()
	{
		return Camera?.GetMode<UiCameraNormalMode>().IsBlending ?? false;
	}

	public bool IsPlayingBlendInSequence()
	{
		return Camera?.GetMode<UiCameraNormalMode>().IsPlayingBlendInSequence ?? false;
	}

	public UiCameraHandleData? PlayCameraAnimationFromCurrent(string handleName, string blendName)
	{
		UiCameraHandleData? currentHandle = CurrentHandle;
		PushCameraHandleByHandleName(handleName, blend: true, playSequence: true, blendName);
		return currentHandle;
	}

	public bool RefreshCurrentTransformHandle(FTransformDouble transform, bool blend = false)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!(CurrentHandle is UiCameraTransformHandleData uiCameraTransformHandleData) || !transform.IsValid())
		{
			return false;
		}
		uiCameraTransformHandleData.SetTransform(transform);
		return RefreshCameraHandle(uiCameraTransformHandleData, blend);
	}

	public void BroadUiCameraSequenceEvent(string sequenceEventName)
	{
		Camera?.GetMode<UiCameraNormalMode>().TryGetComponent<UiCameraSequenceComponent>()?.ExecuteEvent(sequenceEventName);
		EventSystem.Instance.Emit(EEventName.OnExecuteUiCameraSequenceEvent, sequenceEventName);
	}

	public UiCameraHandleData? FindHandleDataByHandleId(int handleId)
	{
		return NormalHandleStackInternal.Find((UiCameraHandleData handle) => handle.GetHandleId() == handleId);
	}

	public UiCameraHandleData? FindFirstHandleDataByViewId(int viewId)
	{
		return NormalHandleStackInternal.Find((UiCameraHandleData handle) => handle.GetViewId() == viewId);
	}

	public bool IsLoadingCameraEffectActive()
	{
		return Camera?.GetMode<UiCameraNormalMode>().GetComponent<UiCameraLoadingEffectComponent>().HasEffect ?? false;
	}

	public void DisablePlayerActor()
	{
		Camera?.GetMode<UiCameraNormalMode>().GetComponent<UiCameraActorDisplayComponent>().DisablePlayerActor();
	}

	public void EnablePlayerActor()
	{
		Camera?.GetMode<UiCameraNormalMode>().GetComponent<UiCameraActorDisplayComponent>().EnablePlayerActor();
	}

	public bool IsDisablePlayer()
	{
		if (IsActivate())
		{
			return Camera?.GetMode<UiCameraNormalMode>().GetComponent<UiCameraActorDisplayComponent>().IsPlayerDisabled ?? false;
		}
		return false;
	}

	public void DisableCustomCreatureActor(int position)
	{
		Camera?.GetMode<UiCameraNormalMode>().GetComponent<UiCameraActorDisplayComponent>().DisableCustomCreatureActor(position);
	}

	public void EnableCustomCreatureActor()
	{
		Camera?.GetMode<UiCameraNormalMode>().GetComponent<UiCameraActorDisplayComponent>().EnableCustomCreatureActor();
	}

	public void ClearDisplay()
	{
		NormalHandleStackInternal.Clear();
		CurrentHandle = null;
		RevertingHandle = null;
		Camera?.Clear();
		Camera = null;
	}

	public void Tick(float deltaTime)
	{
		float deltaTime2 = deltaTime * Time.Instance.InverseSelfCenteredTimeDilation / (float)TimeUtil.Instance.InverseMillisecond;
		Camera?.Tick(deltaTime2);
	}

	protected override bool OnClear()
	{
		UiCameraDebugTool.EndDtSync();
		ClearDisplay();
		DynamicDisabledViewNames.Clear();
		TargetTypes.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearDisplay();
		return true;
	}

	private void RegisterTargetTypes()
	{
		RegisterTargetType(new UiCameraTargetTypePlayer());
		RegisterTargetType(new UiCameraTargetTypeNpc());
		RegisterTargetType(new UiCameraTargetTypeUiSceneRole());
		RegisterTargetType(new UiCameraTargetTypeUiSceneSkeletal());
		RegisterTargetType(new UiCameraTargetTypeUiVisionHandBook());
		RegisterTargetType(new UiCameraTargetTypeUiGlider());
		RegisterTargetType(new UiCameraTargetTypeSailDock());
		RegisterTargetType(new UiCameraTargetTypeUiSceneHulu());
		RegisterTargetType(new UiCameraTargetTypeUiInfrastructure());
		RegisterTargetType(new UiCameraTargetTypeUiSceneActor());
		RegisterTargetType(new UiCameraTargetTypeUiSceneFormationRole());
	}

	private void RegisterTargetType(UiCameraTargetType targetType)
	{
		TargetTypes[targetType.TargetType] = targetType;
	}

	private void RefreshMappedHandleName(UiCameraHandleData handleData)
	{
		string viewName = handleData.GetViewName();
		if (string.IsNullOrEmpty(viewName))
		{
			return;
		}
		EUiCameraAnimationTargetType eUiCameraAnimationTargetType = UiCameraConfig.Instance?.GetBodyTargetType(viewName) ?? EUiCameraAnimationTargetType.None;
		if (eUiCameraAnimationTargetType != EUiCameraAnimationTargetType.None && TargetTypes.TryGetValue(eUiCameraAnimationTargetType, out UiCameraTargetType value) && !string.IsNullOrEmpty(value.RefreshBodyKey()))
		{
			string handleNameByView = GetHandleNameByView(viewName);
			if (IsValidHandleName(handleNameByView))
			{
				handleData.SetHandleName(handleNameByView);
			}
		}
	}

	private void FinishRevertingHandle(UiCameraHandleData handleData)
	{
		if (RevertingHandle == handleData)
		{
			RevertingHandle = null;
			ClearDisplay();
		}
	}

	private static bool IsValidHandleName(string? handleName)
	{
		if (!string.IsNullOrEmpty(handleName))
		{
			return handleName != "None";
		}
		return false;
	}

	private static void NotifyActivateFailed(UiCameraHandleData handleData)
	{
		EventSystem.Instance.Emit(EEventName.OnActivateUiCameraAnimationHandleFail, handleData);
	}

	public static UiCameraModel GetOrCreateInstance()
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
		_Instance = new UiCameraModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiCameraModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
