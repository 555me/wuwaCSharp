using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITempleGuid
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITempleGuid Instance;

	public virtual int TempleGuid => Instance.TempleGuid;

	public static ITempleGuid Create(Aki.UniverseEditor.Interface.Fbs.Component.ITempleGuid? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITempleGuid
		{
			Instance = instance.Value
		};
	}
}
