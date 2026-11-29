namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

public class RangeComponentPolicy
{
	public RangeComponentConfigRule NeedReqEntityAccessRange = false;

	public RangeComponentConfigRule NeedReqPlayerAccessRange = false;

	public RangeComponentConfigRule NeedPendingEmitEvent = false;

	public RangeComponentConfigRule NeedDisablePassiveCollision = false;

	public RangeComponentConfigRule NeedUseFullCollisionPreset = false;
}
