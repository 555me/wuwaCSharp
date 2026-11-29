using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGuideLineCreatorScanOption
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGuideLineCreatorScanOption Instance;

	public virtual int ResponseRange => Instance.ResponseRange;

	public static IGuideLineCreatorScanOption Create(Aki.UniverseEditor.Interface.Fbs.Component.IGuideLineCreatorScanOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGuideLineCreatorScanOption
		{
			Instance = instance.Value
		};
	}
}
