using System;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraLoadingEffectComponent : UiCameraComponent
{
	private float Duration;

	private float Elapsed;

	private float SourceFocalDistance;

	private float TargetFocalDistance;

	private float SourceAperture;

	private float TargetAperture;

	public bool IsPlaying { get; private set; }

	public bool HasEffect { get; private set; }

	public void Play(float duration, float focalDistance, float aperture)
	{
		UiCameraDisplayComponent component = Mode.GetComponent<UiCameraDisplayComponent>();
		Duration = MathF.Max(duration / (float)TimeUtil.Instance.InverseMillisecond, 0f);
		Elapsed = 0f;
		SourceFocalDistance = component.GetManualFocusDistance();
		SourceAperture = component.GetCurrentAperture();
		TargetFocalDistance = focalDistance;
		TargetAperture = aperture;
		IsPlaying = Duration > 0f;
		HasEffect = true;
		SetInputBlocked(IsPlaying);
		if (!IsPlaying)
		{
			component.SetLoadingEffect(TargetFocalDistance, TargetAperture);
		}
	}

	public void Stop()
	{
		Duration = 0f;
		Elapsed = 0f;
		IsPlaying = false;
		HasEffect = false;
		Mode.GetComponent<UiCameraDisplayComponent>().ClearLoadingEffect();
		SetInputBlocked(blocked: false);
	}

	public override void Tick(float deltaTime)
	{
		if (IsPlaying)
		{
			Elapsed = MathF.Min(Elapsed + deltaTime, Duration);
			float alpha = ((Duration > 0f) ? (Elapsed / Duration) : 1f);
			Mode.GetComponent<UiCameraDisplayComponent>().SetLoadingEffect(Lerp(SourceFocalDistance, TargetFocalDistance, alpha), Lerp(SourceAperture, TargetAperture, alpha));
			if (Elapsed >= Duration)
			{
				Duration = 0f;
				Elapsed = 0f;
				IsPlaying = false;
				SetInputBlocked(blocked: false);
			}
		}
	}

	public override void Clear()
	{
		Stop();
	}

	private void SetInputBlocked(bool blocked)
	{
		if (Mode is UiCameraNormalMode uiCameraNormalMode)
		{
			uiCameraNormalMode.SetInputBlocked(EUiCameraInputBlockReason.Loading, blocked);
		}
	}

	private static float Lerp(float from, float to, float alpha)
	{
		return from + (to - from) * alpha;
	}
}
