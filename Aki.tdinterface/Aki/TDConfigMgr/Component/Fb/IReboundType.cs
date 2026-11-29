using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IReboundType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IReboundType Instance;

	public virtual EReboundOptionType Type => (EReboundOptionType)Instance.Type;

	public static IReboundType Create(Aki.UniverseEditor.Interface.Fbs.Component.IReboundType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IReboundType
		{
			Instance = instance.Value
		};
	}
}
