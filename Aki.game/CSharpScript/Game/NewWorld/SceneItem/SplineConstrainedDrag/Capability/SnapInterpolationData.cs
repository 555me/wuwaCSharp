using System;
using CSharpScript.Game.Capability;

namespace CSharpScript.Game.NewWorld.SceneItem.SplineConstrainedDrag.Capability;

public class SnapInterpolationData(ICapabilityGameObject? ownerGameObject = null) : CapabilityData(ownerGameObject)
{
	public static readonly float DefaultSnapInterpDuration = 0.5f;

	public Func<float, bool, float>? SetDistanceFunc;

	public float Duration = DefaultSnapInterpDuration;

	public bool Active;

	public float StartDistance;

	public float TargetDistance;

	public float Elapsed;

	public override void OnAdded()
	{
	}

	public override void OnRemoved()
	{
		Active = false;
		Elapsed = 0f;
		SetDistanceFunc = null;
	}

	public void SetDistance(float startDistance, float targetDistance, Func<float, bool, float> setDistanceFunc, float? duration = null)
	{
		StartDistance = startDistance;
		TargetDistance = targetDistance;
		SetDistanceFunc = setDistanceFunc;
		Duration = ((duration.HasValue && duration > 0f) ? duration.Value : DefaultSnapInterpDuration);
		Elapsed = 0f;
		Active = true;
	}

	public void Clear()
	{
		Active = false;
		Elapsed = 0f;
	}
}
