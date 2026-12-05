using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IChantConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IChantConfig Instance;

	public virtual int ChantTime => Instance.ChantTime;

	public virtual string ChantCameraShake => Instance.ChantCameraShake;

	public virtual string ChantCameraStateTag => Instance.ChantCameraStateTag;

	public static IChantConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IChantConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChantConfig
		{
			Instance = instance.Value
		};
	}
}
