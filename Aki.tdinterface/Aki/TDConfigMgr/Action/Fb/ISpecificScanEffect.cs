using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISpecificScanEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISpecificScanEffect Instance;

	public virtual ESpecificScanType Type => (ESpecificScanType)Instance.Type;

	public static ISpecificScanEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.ISpecificScanEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpecificScanEffect
		{
			Instance = instance.Value
		};
	}
}
