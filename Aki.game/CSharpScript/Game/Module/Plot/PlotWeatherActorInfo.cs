using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

public class PlotWeatherActorInfo
{
	public Nullable WeatherConfig;

	public AActor? Actor;

	public UKuroPostProcessComponent? KuroPostProcessComponent;

	public float TargetBlendWeight;

	public float CurBlendWeight;

	public float ChangeSpeed;

	public int Priority;

	public bool IsLoadCompleted;

	public void Disable()
	{
		if (WeatherConfig.HasValue)
		{
			WeatherConfig = null;
			UKuroPostProcessComponent? kuroPostProcessComponent = KuroPostProcessComponent;
			if (kuroPostProcessComponent != null && ((UnrealObject)kuroPostProcessComponent).IsValid())
			{
				((UPostProcessComponent)KuroPostProcessComponent).bEnabled = false;
			}
			IsLoadCompleted = false;
			CurBlendWeight = 0f;
			IsLoadCompleted = false;
		}
	}

	public void Destroy()
	{
		WeatherConfig = null;
		AActor? actor = Actor;
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			ActorSystem.Instance.Put("PlotWeatherActorInfo.Destroy", Actor, (TClearFunction)null);
			Actor = null;
		}
		KuroPostProcessComponent = null;
	}
}
