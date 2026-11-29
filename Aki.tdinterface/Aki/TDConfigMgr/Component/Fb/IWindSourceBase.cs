using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWindSourceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWindSourceBase Instance;

	public virtual EWindSourceType Type => (EWindSourceType)Instance.Type;

	public static IWindSourceBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IWindSourceBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWindSourceBase
		{
			Instance = instance.Value
		};
	}
}
