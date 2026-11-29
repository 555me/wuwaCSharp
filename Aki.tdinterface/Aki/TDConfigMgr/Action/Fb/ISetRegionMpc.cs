using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetRegionMpc : SetRegionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetRegionMpc Instance;

	public override ERegionConfigType Type => (ERegionConfigType)Instance.Type;

	public virtual int RegionMpcId => Instance.RegionMpcId;

	public static ISetRegionMpc Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetRegionMpc? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetRegionMpc
		{
			Instance = instance.Value
		};
	}
}
