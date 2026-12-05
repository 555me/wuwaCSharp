using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class CloseWalkingOverlayMontage : ActionParams
{
	private ICloseWalkingOverlayMontage Instance;

	public virtual int EntityId => Instance.EntityId;

	public static CloseWalkingOverlayMontage Create(ICloseWalkingOverlayMontage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CloseWalkingOverlayMontage
		{
			Instance = instance.Value
		};
	}
}
