using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraLockParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraLockParams Instance;

	public virtual float RelativeYawHardMin => Instance.RelativeYawHardMin;

	public virtual float RelativeYawHardMax => Instance.RelativeYawHardMax;

	public virtual float RelativePitchHardMin => Instance.RelativePitchHardMin;

	public virtual float RelativePitchHardMax => Instance.RelativePitchHardMax;

	public virtual float YawSignAdaptionLockDirection => Instance.YawSignAdaptionLockDirection;

	public virtual float RelativeRotationLagYawSpeedMin => Instance.RelativeRotationLagYawSpeedMin;

	public virtual float RelativeRotationLagYawSpeedMax => Instance.RelativeRotationLagYawSpeedMax;

	public virtual float RelativeRotationLagYawAngleRange => Instance.RelativeRotationLagYawAngleRange;

	public virtual float RelativeRotationLagPitchSpeedMin => Instance.RelativeRotationLagPitchSpeedMin;

	public virtual float RelativeRotationLagPitchSpeedMax => Instance.RelativeRotationLagPitchSpeedMax;

	public virtual float RelativeRotationLagPitchAngleRange => Instance.RelativeRotationLagPitchAngleRange;

	public virtual float RelativeRotationLagRatioMin => Instance.RelativeRotationLagRatioMin;

	public virtual float RelativeRotationLagRatioMax => Instance.RelativeRotationLagRatioMax;

	public virtual float RelativeRotationLagDistanceRangeMin => Instance.RelativeRotationLagDistanceRangeMin;

	public virtual float RelativeRotationLagDistanceRangeMax => Instance.RelativeRotationLagDistanceRangeMax;

	public static ICameraLockParams Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraLockParams? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraLockParams
		{
			Instance = instance.Value
		};
	}
}
