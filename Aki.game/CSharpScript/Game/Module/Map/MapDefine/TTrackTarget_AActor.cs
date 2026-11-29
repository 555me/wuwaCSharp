using UnrealEngine;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class TTrackTarget_AActor(AActor Value) : TTrackTarget
{
	public AActor Value = Value;

	public static implicit operator AActor(TTrackTarget_AActor target)
	{
		return target.Value;
	}

	public static implicit operator TTrackTarget_AActor(AActor value)
	{
		return new TTrackTarget_AActor(value);
	}
}
