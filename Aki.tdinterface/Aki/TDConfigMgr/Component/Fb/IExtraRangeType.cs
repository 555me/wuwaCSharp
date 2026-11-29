using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExtraRangeType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExtraRangeType Instance;

	public virtual EExtraRangeType Type => (EExtraRangeType)Instance.Type;

	public static IExtraRangeType Create(Aki.UniverseEditor.Interface.Fbs.Component.IExtraRangeType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExtraRangeType
		{
			Instance = instance.Value
		};
	}
}
