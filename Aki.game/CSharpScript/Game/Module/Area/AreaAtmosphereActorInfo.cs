using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Area;

public class AreaAtmosphereActorInfo
{
	public Nullable AreaAtmosphereInfo;

	public AActor? Actor;

	public UKuroPostProcessComponent? KuroPostProcessComponent;

	public float TargetBlendWeight;

	public float CurBlendWeight;

	public float ChangeSpeed;

	public bool IsLoadCompleted;

	public void Clear()
	{
		AreaAtmosphereInfo = null;
		if (Actor != null)
		{
			ActorSystem.Instance.Put("AreaAtmosphereActorInfo.Clear", Actor, (TClearFunction)null);
		}
		Actor = null;
		KuroPostProcessComponent = null;
	}
}
