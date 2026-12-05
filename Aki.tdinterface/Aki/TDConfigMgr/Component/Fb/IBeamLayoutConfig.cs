using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBeamLayoutConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBeamLayoutConfig Instance;

	public virtual EBeamLayoutType Type => (EBeamLayoutType)Instance.Type;

	public static IBeamLayoutConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IBeamLayoutConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBeamLayoutConfig
		{
			Instance = instance.Value
		};
	}
}
