using System.Collections.Generic;
using CSharpScript.Game.Capability;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.SplineConstrainedDrag.Capability;

public class SnapInterpolationCapability : CSharpScript.Game.Capability.Capability
{
	public SnapInterpolationCapability(ICapabilityGameObject? ownerGameObject = null)
		: base(ownerGameObject)
	{
	}

	protected override ICapabilityConfig GetDefaultConfig()
	{
		return new CapabilityConfig
		{
			Tags = new List<int>(),
			TickGroup = (ETickingGroup)0,
			TickGroupOrder = 100,
			InterruptsTags = new List<int>()
		};
	}

	public override void Setup()
	{
	}

	public override void PreTick(float deltaMilliseconds)
	{
	}

	public override bool ShouldActivate()
	{
		ICapabilityGameObject? ownerGameObject = OwnerGameObject;
		if (ownerGameObject == null)
		{
			return false;
		}
		return ownerGameObject.GetCapabilityData<SnapInterpolationData>(typeof(SnapInterpolationData))?.Active == true;
	}

	public override bool ShouldDeactivate()
	{
		ICapabilityGameObject? ownerGameObject = OwnerGameObject;
		if (ownerGameObject == null)
		{
			return true;
		}
		return ownerGameObject.GetCapabilityData<SnapInterpolationData>(typeof(SnapInterpolationData))?.Active != true;
	}

	public override void OnActivated()
	{
	}

	public override void OnDeactivated()
	{
	}

	public override void TickActive(float deltaMilliseconds)
	{
		SnapInterpolationData snapInterpolationData = OwnerGameObject?.GetCapabilityData<SnapInterpolationData>(typeof(SnapInterpolationData));
		if (snapInterpolationData != null && snapInterpolationData.Active && snapInterpolationData.SetDistanceFunc != null)
		{
			snapInterpolationData.Elapsed += deltaMilliseconds * 0.001f;
			float duration = snapInterpolationData.Duration;
			float num = ((duration > 0f) ? MathUtils.Instance.Clamp(snapInterpolationData.Elapsed / duration, 0f, 1f) : 1f);
			float arg = MathUtils.Instance.Lerp(snapInterpolationData.StartDistance, snapInterpolationData.TargetDistance, num);
			snapInterpolationData.SetDistanceFunc(arg, arg2: false);
			if (num >= 1f)
			{
				snapInterpolationData.Active = false;
				snapInterpolationData.Elapsed = 0f;
			}
		}
	}
}
