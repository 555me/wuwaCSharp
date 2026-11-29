using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRenderStateRadiusConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRenderStateRadiusConfig Instance;

	public virtual string State => Instance.State;

	public virtual float Radius => Instance.Radius;

	public static IRenderStateRadiusConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IRenderStateRadiusConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRenderStateRadiusConfig
		{
			Instance = instance.Value
		};
	}
}
