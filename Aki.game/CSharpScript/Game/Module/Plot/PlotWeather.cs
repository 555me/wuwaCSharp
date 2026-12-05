using System;
using Aki.Config;
using CSharpScript.Game.Module.Weather;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

public class PlotWeather
{
	private const int PLOT_WEATHER_PRIORITY = 100;

	private int WeatherId;

	private bool IsInherit;

	private PlotWeatherActorInfo? CurActorInfo;

	private PlotWeatherActorInfo? LastActorInfo;

	public void Init()
	{
		WeatherId = 0;
		IsInherit = false;
	}

	public void Clear()
	{
		WeatherId = 0;
		IsInherit = false;
		ClearAllWeather();
	}

	public void OnPlotEnd()
	{
		if (IsInherit)
		{
			IsInherit = false;
			WeatherController.Instance.RequestChangeWeather(WeatherId);
		}
		ClearAllWeather();
	}

	public void StopAllWeather()
	{
		if (IsInherit)
		{
			CurActorInfo?.Disable();
			LastActorInfo?.Disable();
		}
	}

	private void ClearAllWeather()
	{
		CurActorInfo?.Destroy();
		CurActorInfo = null;
		LastActorInfo?.Destroy();
		LastActorInfo = null;
	}

	public void OnTick(float delta)
	{
		UpdateBlendWeight(LastActorInfo, delta);
		UpdateBlendWeight(CurActorInfo, delta);
	}

	private void UpdateBlendWeight(PlotWeatherActorInfo? actorInfo, float delta)
	{
		if (actorInfo == null || !actorInfo.IsLoadCompleted || MathUtils.Instance.IsNearlyEqual((double)actorInfo.CurBlendWeight, (double)actorInfo.TargetBlendWeight, (double?)null))
		{
			return;
		}
		float curBlendWeight = actorInfo.CurBlendWeight;
		if (MathUtils.Instance.IsNearlyEqual((double)actorInfo.ChangeSpeed, 0.0, (double?)null))
		{
			actorInfo.CurBlendWeight = actorInfo.TargetBlendWeight;
		}
		else
		{
			if (!(delta > 0f))
			{
				return;
			}
			if (actorInfo.TargetBlendWeight > actorInfo.CurBlendWeight)
			{
				actorInfo.CurBlendWeight += delta * actorInfo.ChangeSpeed;
				actorInfo.CurBlendWeight = Math.Min(actorInfo.CurBlendWeight, actorInfo.TargetBlendWeight);
			}
			else
			{
				actorInfo.CurBlendWeight -= delta * actorInfo.ChangeSpeed;
				actorInfo.CurBlendWeight = Math.Max(actorInfo.CurBlendWeight, actorInfo.TargetBlendWeight);
			}
		}
		((UPostProcessComponent)actorInfo.KuroPostProcessComponent).BlendWeight = actorInfo.CurBlendWeight;
		if (curBlendWeight == 0f && actorInfo.CurBlendWeight > 0f)
		{
			((UPostProcessComponent)actorInfo.KuroPostProcessComponent).bEnabled = true;
		}
		if (curBlendWeight > 0f && MathUtils.Instance.IsNearlyEqual((double)actorInfo.CurBlendWeight, 0.0, (double?)null))
		{
			((UPostProcessComponent)actorInfo.KuroPostProcessComponent).bEnabled = false;
		}
	}

	public void ChangeWeather(int weatherId, bool isInherit, float tweenTime, int priority = 100)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		WeatherId = weatherId;
		IsInherit = isInherit;
		if (CurActorInfo != null)
		{
			CurActorInfo.TargetBlendWeight = 0f;
		}
		Nullable weatherConfig = WeatherModuleConfig.Instance.GetWeatherConfig(weatherId);
		if (!weatherConfig.HasValue)
		{
			return;
		}
		if (CurActorInfo == null)
		{
			CurActorInfo = new PlotWeatherActorInfo();
			UpdateCurWeatherActorInfo(weatherConfig.Value, tweenTime);
			UpdateCurPriority(priority);
			CreateWeatherActor();
			return;
		}
		ref Nullable weatherConfig2 = ref CurActorInfo.WeatherConfig;
		int? num;
		Weather val;
		if (!weatherConfig2.HasValue)
		{
			num = null;
		}
		else
		{
			val = weatherConfig2.GetValueOrDefault();
			num = val.Id;
		}
		int? num2 = num;
		val = weatherConfig.Value;
		if (num2 == val.Id)
		{
			CurActorInfo.TargetBlendWeight = 1f;
			UpdateBlendWeight(CurActorInfo, 0f);
			UpdateCurActorTransform();
			UpdateCurWeatherActorInfo(weatherConfig.Value, tweenTime);
			UpdateCurPriority(priority);
			return;
		}
		if (LastActorInfo == null)
		{
			LastActorInfo = CurActorInfo;
			CurActorInfo = new PlotWeatherActorInfo();
			UpdateCurWeatherActorInfo(weatherConfig.Value, tweenTime);
			UpdateCurPriority(priority);
			CreateWeatherActor();
			return;
		}
		PlotWeatherActorInfo curActorInfo = CurActorInfo;
		PlotWeatherActorInfo lastActorInfo = LastActorInfo;
		LastActorInfo = curActorInfo;
		CurActorInfo = lastActorInfo;
		ref Nullable weatherConfig3 = ref CurActorInfo.WeatherConfig;
		int? num3;
		if (!weatherConfig3.HasValue)
		{
			num3 = null;
		}
		else
		{
			val = weatherConfig3.GetValueOrDefault();
			num3 = val.Id;
		}
		num2 = num3;
		val = weatherConfig.Value;
		if (num2 == val.Id)
		{
			CurActorInfo.TargetBlendWeight = 1f;
			UpdateBlendWeight(CurActorInfo, 0f);
			UpdateCurActorTransform();
			UpdateCurWeatherActorInfo(weatherConfig.Value, tweenTime);
			UpdateCurPriority(priority);
		}
		else
		{
			UpdateCurWeatherActorInfo(weatherConfig.Value, tweenTime);
			UpdateAtmosphereActor();
			UpdateCurPriority(priority);
		}
	}

	private void UpdateCurWeatherActorInfo(Weather weatherConfig, float tweenTime)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		CurActorInfo.WeatherConfig = weatherConfig;
		if (tweenTime > 0f)
		{
			CurActorInfo.ChangeSpeed = 1f / (tweenTime * (float)TimeUtil.Instance.InverseMillisecond);
		}
		else
		{
			CurActorInfo.ChangeSpeed = 0f;
		}
		if (LastActorInfo != null)
		{
			LastActorInfo.ChangeSpeed = CurActorInfo.ChangeSpeed;
		}
	}

	private void UpdateCurActorTransform()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (CurActorInfo != null)
		{
			AActor? actor = CurActorInfo.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid() && Global.BaseCharacter != null)
			{
				CurActorInfo.Actor.D_K2_SetActorLocation(((AActor)Global.BaseCharacter).D_K2_GetActorLocation(), false, ref WorldGlobal.SweepHitResult, true);
			}
		}
	}

	private void CreateWeatherActor()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		Nullable val = null;
		val = ((Global.BaseCharacter == null) ? new Nullable(new FTransformDouble()) : new Nullable(((AActor)Global.BaseCharacter).D_GetTransform()));
		AActor val2 = ActorSystem.Instance.Get(AActor.StaticClass(), val.Value, (AActor)null, true);
		UKuroPostProcessComponent val3 = (UKuroPostProcessComponent)val2.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroPostProcessComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
		((UPostProcessComponent)val3).bUnbound = true;
		((UPostProcessComponent)val3).BlendWeight = 0f;
		((UPostProcessComponent)val3).bEnabled = false;
		CurActorInfo.Actor = val2;
		CurActorInfo.KuroPostProcessComponent = val3;
		CurActorInfo.TargetBlendWeight = 1f;
		CurActorInfo.CurBlendWeight = 0f;
		CurActorInfo.IsLoadCompleted = false;
		LoadDaAsset();
	}

	private void UpdateAtmosphereActor()
	{
		UKuroPostProcessComponent? kuroPostProcessComponent = CurActorInfo.KuroPostProcessComponent;
		CurActorInfo.TargetBlendWeight = 1f;
		CurActorInfo.CurBlendWeight = 0f;
		CurActorInfo.IsLoadCompleted = false;
		kuroPostProcessComponent.PPTODDataAsset = null;
		kuroPostProcessComponent.WeatherDataAsset = null;
		((UPostProcessComponent)kuroPostProcessComponent).BlendWeight = 0f;
		((UPostProcessComponent)kuroPostProcessComponent).bEnabled = false;
		UpdateCurActorTransform();
		LoadDaAsset();
	}

	private void LoadDaAsset()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable weatherConfig = CurActorInfo.WeatherConfig;
		UKuroPostProcessComponent kuroPostProcessComponent = CurActorInfo.KuroPostProcessComponent;
		ResourceSystem instance = ResourceSystem.Instance;
		Weather value = weatherConfig.Value;
		instance.LoadAsync<UKuroWeatherDataAsset>(value.DAPath, (Action<UKuroWeatherDataAsset, string>)((UKuroWeatherDataAsset? dataAsset, string _) =>
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			if (dataAsset != null && ((UnrealObject)dataAsset).IsValid())
			{
				ref Nullable weatherConfig2 = ref CurActorInfo.WeatherConfig;
				int? num;
				Weather val;
				if (!weatherConfig2.HasValue)
				{
					num = null;
				}
				else
				{
					val = weatherConfig2.GetValueOrDefault();
					num = val.Id;
				}
				int? num2 = num;
				val = weatherConfig.Value;
				if (num2 == val.Id)
				{
					kuroPostProcessComponent.WeatherDataAsset = dataAsset;
					((UPostProcessComponent)kuroPostProcessComponent).SetPriority((float)CurActorInfo.Priority);
					CurActorInfo.IsLoadCompleted = true;
					UpdateBlendWeight(CurActorInfo, 0f);
				}
			}
		}), 100, "js_undefined");
	}

	private void UpdateCurPriority(int priority)
	{
		if (CurActorInfo == null || CurActorInfo.Priority == priority)
		{
			return;
		}
		CurActorInfo.Priority = priority;
		if (CurActorInfo.IsLoadCompleted)
		{
			UKuroPostProcessComponent? kuroPostProcessComponent = CurActorInfo.KuroPostProcessComponent;
			if (kuroPostProcessComponent != null && ((UnrealObject)kuroPostProcessComponent).IsValid())
			{
				((UPostProcessComponent)CurActorInfo.KuroPostProcessComponent).SetPriority((float)priority);
			}
		}
	}
}
