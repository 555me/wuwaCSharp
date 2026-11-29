namespace Aki.TDConfigMgr.Component;

public class ItemFoundation_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public IAdsortTransform AdsorptionPoint;

	public IEntityMatch AdsorptionMatch;

	public IEntityMatch ActiveMatch;

	public bool IsSilent;

	public bool IsDestroy;

	public IItemChangeAdsorbateState? ChangeAdsorbateState;
}
