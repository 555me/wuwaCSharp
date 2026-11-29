using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlyingFeatherScanEffect : ISpecificScanEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlyingFeatherScanEffect Instance;

	public override ESpecificScanType Type => (ESpecificScanType)Instance.Type;

	public virtual int TriggerPosEntityId => Instance.TriggerPosEntityId;

	public static IFlyingFeatherScanEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlyingFeatherScanEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlyingFeatherScanEffect
		{
			Instance = instance.Value
		};
	}
}
