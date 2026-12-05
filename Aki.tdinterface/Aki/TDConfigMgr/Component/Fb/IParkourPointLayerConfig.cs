using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IParkourPointLayerConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IParkourPointLayerConfig Instance;

	public virtual int Width => Instance.Width;

	public virtual int Length => Instance.Length;

	public static IParkourPointLayerConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IParkourPointLayerConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IParkourPointLayerConfig
		{
			Instance = instance.Value
		};
	}
}
