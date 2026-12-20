using System;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class SeparateCameraLayout(CameraModelInstance cameraModeInstance)
{
	[StaticVariableRuleIgnore]
	public static bool Debug;

	public Vector2D TargetViewLocation = Vector2D.Create();

	public Vector2D TargetViewSize = Vector2D.Create();

	public float BlendTime;

	public UCurveFloat? BlendCurve;

	public Action? FinishCallback;

	public Vector2D StartViewLocation = Vector2D.Create();

	public Vector2D StartViewSize = Vector2D.Create();

	public Vector2D CurrentViewLocation = Vector2D.Create();

	public Vector2D CurrentViewSize = Vector2D.Create();

	public float CurrentBlendTime;

	public ESeparateBlendState CurrentBlendState;

	public bool EnableScissorOffset;

	public Action? OnBlendStopped;

	private readonly Vector2D TmpVector2D = Vector2D.Create();

	public CameraModelInstance CameraModeInstance { get; } = cameraModeInstance;

	public void SetViewInfo(Vector2D viewLocation, Vector2D viewSize, bool enableScissorOffset)
	{
		bool flag = CurrentBlendState == ESeparateBlendState.Blend;
		CurrentBlendState = ESeparateBlendState.Stay;
		UpdateViewLocation(viewLocation);
		UpdateViewSize(viewSize);
		UpdateScissorOffset(enableScissorOffset);
		if (flag)
		{
			OnBlendStopped?.Invoke();
		}
		if (Debug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Name", CameraModeInstance.CameraName);
			buffer[1] = ("ViewLocation", GetFormatVector2D(CurrentViewLocation));
			buffer[2] = ("ViewSize", GetFormatVector2D(CurrentViewSize));
			instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]设置分屏信息", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void SetTargetViewInfo(float blendTime, Vector2D targetViewLocation, Vector2D targetViewSize, bool enableScissorOffset, UCurveFloat? curveFloat, Action? callback = null)
	{
		BlendTime = blendTime;
		TargetViewLocation.DeepCopy(targetViewLocation);
		TargetViewSize.DeepCopy(targetViewSize);
		UpdateScissorOffset(enableScissorOffset);
		BlendCurve = curveFloat;
		FinishCallback = callback;
		CurrentBlendState = ESeparateBlendState.Blend;
		StartViewLocation.DeepCopy(CurrentViewLocation);
		StartViewSize.DeepCopy(CurrentViewSize);
		CurrentBlendTime = 0f;
		if (Debug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("Name", CameraModeInstance.CameraName);
			buffer[1] = ("BlendTime", BlendTime);
			buffer[2] = ("ViewLocation(from)", GetFormatVector2D(CurrentViewLocation));
			buffer[3] = ("ViewSize(from)", GetFormatVector2D(CurrentViewSize));
			buffer[4] = ("ViewLocation(to)", GetFormatVector2D(TargetViewLocation));
			buffer[5] = ("ViewSize(to)", GetFormatVector2D(TargetViewSize));
			instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]开始插值分屏信息", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void BlendToTarget(float deltaTime)
	{
		if (CurrentBlendState == ESeparateBlendState.Blend)
		{
			CurrentBlendTime += deltaTime * 0.001f;
			float num = ((BlendTime <= 0f) ? 1f : Math.Min(CurrentBlendTime / BlendTime, 1f));
			float num2 = num;
			if (BlendCurve != null)
			{
				num2 = MathUtils.Instance.Clamp(BlendCurve.GetFloatValue(num), 0f, 1f);
			}
			double num3 = MathUtils.Instance.Lerp(StartViewLocation.X, TargetViewLocation.X, (double)num2);
			double num4 = MathUtils.Instance.Lerp(StartViewLocation.Y, TargetViewLocation.Y, (double)num2);
			TmpVector2D.Set(num3, num4);
			UpdateViewLocation(TmpVector2D);
			double num5 = MathUtils.Instance.Lerp(StartViewSize.X, TargetViewSize.X, (double)num2);
			double num6 = MathUtils.Instance.Lerp(StartViewSize.Y, TargetViewSize.Y, (double)num2);
			TmpVector2D.Set(num5, num6);
			UpdateViewSize(TmpVector2D);
			if (num >= 1f)
			{
				CurrentBlendState = ESeparateBlendState.Stay;
				FinishCallback?.Invoke();
				OnBlendStopped?.Invoke();
			}
			if (Debug)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray10<(string, object)> buffer = default;
				buffer[0] = ("Name", CameraModeInstance.CameraName);
				buffer[1] = ("Alpha", $"{num:F2}");
				buffer[2] = ("Ratio", $"{num2:F2}");
				buffer[3] = ("State", CurrentBlendState);
				buffer[4] = ("ViewLocation(current)", GetFormatVector2D(CurrentViewLocation));
				buffer[5] = ("ViewSize(current)", GetFormatVector2D(CurrentViewSize));
				buffer[6] = ("ViewLocation(from)", GetFormatVector2D(StartViewLocation));
				buffer[7] = ("ViewSize(from)", GetFormatVector2D(StartViewSize));
				buffer[8] = ("ViewLocation(to)", GetFormatVector2D(TargetViewLocation));
				buffer[9] = ("ViewSize(to)", GetFormatVector2D(TargetViewSize));
				instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]插值分屏信息", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void UpdateViewLocation(Vector2D viewLocation)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		CurrentViewLocation.DeepCopy(viewLocation);
		CameraModeInstance.PlayerCameraManager.ViewPointOverride = viewLocation.ToUeVector2D(false);
	}

	private void UpdateViewSize(Vector2D viewSize)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		CurrentViewSize.DeepCopy(viewSize);
		CameraModeInstance.PlayerCameraManager.ViewSizeOverride = viewSize.ToUeVector2D(false);
	}

	private void UpdateScissorOffset(bool enableScissorOffset)
	{
		EnableScissorOffset = enableScissorOffset;
		if (CameraModeInstance.CurrentCameraComponent != null && ((UnrealObject)CameraModeInstance.CurrentCameraComponent).IsValid())
		{
			CameraModeInstance.CurrentCameraComponent.bEnableScissorOffCenter = enableScissorOffset;
		}
	}

	private string GetFormatVector2D(Vector2D vector)
	{
		return $"{vector.X:F4},{vector.Y:F4}";
	}
}
