using System;
using Aki.Config;
using AkiClient.Game.Aki.Render.Data.Weather;
using UnrealEngine;

namespace CSharpScript.Game.Module.Weather;

public class WeatherActor
{
	private BP_Weather_C? WeatherActorInternal;

	private readonly WeatherComponent WeatherComponent1 = new WeatherComponent();

	private readonly WeatherComponent WeatherComponent2 = new WeatherComponent();

	private WeatherComponent? CurrentComponent;

	private WeatherComponent? TargetComponent;

	private float Timer1StartValue;

	private float Timer2StartValue;

	private float Timer1EndValue;

	private float Timer2EndValue;

	private float CurrentRunningTime;

	private float TweenTime;

	private bool BanState;

	private int Ticker = -1;

	private bool CurrentState;

	private int CurrentLoadTask;

	private bool ForbidWeather;

	private float WeatherScalar = 1f;

	private float ExternalWeightScale = 1f;

	public bool IsWeatherForbidden => ForbidWeather;

	private void CheckActorExistThenInit()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		BP_Weather_C? weatherActorInternal = WeatherActorInternal;
		if (weatherActorInternal == null || !((UnrealObject)weatherActorInternal).IsValid())
		{
			WeatherActorInternal = ActorSystem.Instance.Get(BP_Weather_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as BP_Weather_C;
			((AActor)WeatherActorInternal).OnDestroyed.Add((Action<AActor>)OnActorDestroy);
			WeatherComponent1.Component = WeatherActorInternal.KuroPostProcess_1;
			WeatherComponent1.BlendWeightNonScale = 1f;
			WeatherComponent2.Component = WeatherActorInternal.KuroPostProcess_2;
			WeatherComponent2.BlendWeightNonScale = 0f;
			ApplyWeight(WeatherComponent1);
			ApplyWeight(WeatherComponent2);
		}
	}

	public void BanWeather()
	{
		Destroy();
		BanState = !BanState;
	}

	public void SetActorState(bool state)
	{
		if (CurrentState != state)
		{
			BP_Weather_C? weatherActorInternal = WeatherActorInternal;
			if (weatherActorInternal != null && ((UnrealObject)weatherActorInternal).IsValid())
			{
				((AActor)WeatherActorInternal).SetActorHiddenInGame(!state);
			}
			CurrentState = state;
		}
	}

	private void CancelCurrentLoadTask()
	{
		if (CurrentLoadTask != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(CurrentLoadTask);
			CurrentLoadTask = 0;
		}
	}

	public void ChangeWeather(int targetId, float tweenTime)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		ClearTimer();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("targetId", targetId);
		buffer[1] = ("tweentime", tweenTime);
		instance.Info((ELogModule)165, (ELogAuthor)28, "改变天气", (ReadOnlySpan<(string, object)>)buffer);
		if (BanState)
		{
			return;
		}
		Nullable weatherConfig = WeatherModuleConfig.Instance.GetWeatherConfig(targetId);
		if (!weatherConfig.HasValue)
		{
			return;
		}
		Weather value = weatherConfig.Value;
		string dAPath = value.DAPath;
		CheckActorExistThenInit();
		if (WeatherComponent1.BlendWeightNonScale >= WeatherComponent2.BlendWeightNonScale)
		{
			CurrentComponent = WeatherComponent1;
			TargetComponent = WeatherComponent2;
		}
		else
		{
			CurrentComponent = WeatherComponent2;
			TargetComponent = WeatherComponent1;
		}
		CancelCurrentLoadTask();
		CurrentLoadTask = ResourceSystem.Instance.LoadAsync<UKuroWeatherDataAsset>(dAPath, (Action<UKuroWeatherDataAsset, string>)((UKuroWeatherDataAsset? dataAsset, string path) =>
		{
			if (dataAsset != null && ((UnrealObject)dataAsset).IsValid() && TargetComponent != null && TargetComponent.Component != null)
			{
				CurrentLoadTask = 0;
				TargetComponent.Component.WeatherDataAsset = dataAsset;
			}
		}), (EResourceLoadPriority)100, "Ui.WeatherUi");
		if (tweenTime == 0f)
		{
			OnTweenCurrentUpdate(0f);
			OnTweenTargetUpdate(1f);
			return;
		}
		Timer1StartValue = CurrentComponent.BlendWeightNonScale;
		Timer1EndValue = 0f;
		Timer2StartValue = TargetComponent.BlendWeightNonScale;
		Timer2EndValue = 1f;
		TweenTime = tweenTime;
		CurrentRunningTime = 0f;
		if (Ticker == -1)
		{
			Ticker = TickSystem.Instance.Add((Action<float>)OnTick, "WeatherActor", (ETickingGroup)0, false, 0, false).Id;
		}
	}

	public void SetWeatherForbidden(bool bForbidWeather)
	{
		ForbidWeather = bForbidWeather;
		if (Ticker == -1)
		{
			Ticker = TickSystem.Instance.Add((Action<float>)OnTick, "WeatherActor", (ETickingGroup)0, false, 0, false).Id;
		}
	}

	public void SetWeatherForbiddenImmediately(bool bForbidWeather)
	{
		ForbidWeather = bForbidWeather;
		WeatherScalar = (bForbidWeather ? 0f : 1f);
		ApplyWeight(CurrentComponent);
		ApplyWeight(TargetComponent);
	}

	private void ClearTimer()
	{
		if (Ticker != -1)
		{
			TickSystem.Instance.Remove(Ticker);
			Ticker = -1;
		}
	}

	private void OnTick(float _)
	{
		CurrentRunningTime += Time.Instance.DeltaTime;
		float num = CurrentRunningTime / (TweenTime * 1000f);
		num = MathUtils.Instance.Clamp(num, 0f, 1f);
		float value = MathUtils.Instance.Lerp(Timer1StartValue, Timer1EndValue, num);
		float value2 = MathUtils.Instance.Lerp(Timer2StartValue, Timer2EndValue, num);
		float deltaTimeSeconds = Time.Instance.DeltaTimeSeconds;
		WeatherScalar = (ForbidWeather ? (WeatherScalar - deltaTimeSeconds) : (WeatherScalar + deltaTimeSeconds));
		WeatherScalar = MathUtils.Instance.Clamp(WeatherScalar, 0f, 1f);
		OnTweenCurrentUpdate(value);
		OnTweenTargetUpdate(value2);
		if (num >= 1f && ((ForbidWeather && WeatherScalar <= 0f) || (!ForbidWeather && WeatherScalar >= 1f)))
		{
			ClearTimer();
		}
	}

	private void OnTweenCurrentUpdate(float value)
	{
		if (CurrentComponent != null)
		{
			CurrentComponent.BlendWeightNonScale = value;
			ApplyWeight(CurrentComponent);
		}
	}

	private void OnTweenTargetUpdate(float value)
	{
		if (TargetComponent != null)
		{
			TargetComponent.BlendWeightNonScale = value;
			ApplyWeight(TargetComponent);
		}
	}

	private void OnActorDestroy(AActor? _)
	{
		ClearTimer();
		CurrentComponent = null;
		TargetComponent = null;
		WeatherActorInternal = null;
	}

	public void Destroy()
	{
		BP_Weather_C? weatherActorInternal = WeatherActorInternal;
		if (weatherActorInternal != null && ((UnrealObject)weatherActorInternal).IsValid())
		{
			((AActor)WeatherActorInternal).K2_DestroyActor();
		}
		CurrentState = false;
		WeatherActorInternal = null;
	}

	public void SuppressPostProcessWeight()
	{
		SetExternalWeightScale(0f);
	}

	public void RestorePostProcessWeight()
	{
		SetExternalWeightScale(1f);
	}

	private void SetExternalWeightScale(float scale)
	{
		ExternalWeightScale = scale;
		ApplyWeight(CurrentComponent);
		ApplyWeight(TargetComponent);
		Log.Instance.Info((ELogModule)165, (ELogAuthor)72, "世界天气后处理权重外部倍率变更", new ReadOnlySpan<(string, object)>(("scale", (object)scale)));
	}

	private void ApplyWeight(WeatherComponent? component)
	{
		if (component?.Component != null)
		{
			((UPostProcessComponent)component.Component).BlendWeight = component.BlendWeightNonScale * WeatherScalar * ExternalWeightScale;
		}
	}
}
