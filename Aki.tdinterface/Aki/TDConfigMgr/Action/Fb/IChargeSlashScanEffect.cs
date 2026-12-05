using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChargeSlashScanEffect : ISpecificScanEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChargeSlashScanEffect Instance;

	public override ESpecificScanType Type => (ESpecificScanType)Instance.Type;

	public virtual int TriggerPosEntityId => Instance.TriggerPosEntityId;

	public static IChargeSlashScanEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IChargeSlashScanEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChargeSlashScanEffect
		{
			Instance = instance.Value
		};
	}
}
