using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICastConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICastConfig Instance;

	public virtual int CastAngularVelocity => Instance.CastAngularVelocity;

	public virtual string CastCameraShake => Instance.CastCameraShake;

	public virtual int CastVelocity => Instance.CastVelocity;

	public static ICastConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ICastConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICastConfig
		{
			Instance = instance.Value
		};
	}
}
