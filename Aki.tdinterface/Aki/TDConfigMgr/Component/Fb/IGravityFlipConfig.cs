using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGravityFlipConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGravityFlipConfig Instance;

	public virtual EGravityFlipType Type => (EGravityFlipType)Instance.Type;

	public virtual int LocationEntityId => Instance.LocationEntityId;

	public static IGravityFlipConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IGravityFlipConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGravityFlipConfig
		{
			Instance = instance.Value
		};
	}
}
