using System;
using UnrealEngine;

public class UiModelFadeComponent : UiModelComponentBase
{
	private UiModelDataComponent? ModelDataComponent;

	private float StartValue;

	private float EndValue;

	private float ElapseTime;

	private float Duration;

	private UCurveFloat? Curve;

	private bool Destroyed;

	private int HandleId = -1;

	protected Action? FadeFinishCallBack;

	protected override void OnCreate()
	{
		Destroyed = false;
	}

	protected override void OnInit()
	{
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
	}

	protected override void OnEnd()
	{
		if (NeedTick)
		{
			ModelDataComponent?.SetDitherEffect(EndValue);
		}
		Destroyed = true;
		Reset();
	}

	public void Fade(float startValue, float endValue, float duration, string curveId, Action? finishCallback = null)
	{
		if (Destroyed)
		{
			return;
		}
		Reset();
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(curveId);
		HandleId = ResourceSystem.Instance.LoadAsync<UCurveFloat>(resourcePath, (Action<UCurveFloat, string>)((UCurveFloat? curve, string path) =>
		{
			if (curve != null)
			{
				FadeInternal(startValue, endValue, duration, curve, finishCallback);
			}
		}), 100, "Ui.UiSceneModel");
	}

	private void FadeInternal(float startValue, float endValue, float duration, UCurveFloat curve, Action? finishCallback = null)
	{
		if (!Destroyed)
		{
			StartValue = startValue;
			EndValue = endValue;
			Duration = duration;
			Curve = curve;
			ElapseTime = 0f;
			NeedTick = true;
			FadeFinishCallBack = finishCallback;
			ModelDataComponent?.SetDitherEffect(startValue);
		}
	}

	public override void Tick(float deltaTime)
	{
		ElapseTime += deltaTime * 1000f;
		if (Curve != null)
		{
			float ditherEffect = Curve.GetFloatValue(ElapseTime / Duration) * (EndValue - StartValue) + StartValue;
			ModelDataComponent?.SetDitherEffect(ditherEffect);
		}
		if (ElapseTime >= Duration)
		{
			FadeFinishCallBack?.Invoke();
			Reset();
		}
	}

	public void StopFade()
	{
		Reset();
	}

	private void CancelLoad()
	{
		if (HandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(HandleId);
		}
		HandleId = -1;
	}

	private void Reset()
	{
		StartValue = 0f;
		EndValue = 0f;
		Duration = 0f;
		Curve = null;
		ElapseTime = 0f;
		NeedTick = false;
		FadeFinishCallBack = null;
		CancelLoad();
	}
}
