using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInformationViewConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInformationViewConfig Instance;

	public virtual int? InfoDisplayGroup
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.InfoDisplayGroup;
		}
	}

	public static IInformationViewConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IInformationViewConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInformationViewConfig
		{
			Instance = instance.Value
		};
	}
}
