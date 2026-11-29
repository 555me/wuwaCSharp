using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDrawConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDrawConfig Instance;

	public virtual int DrawDelay => Instance.DrawDelay;

	public virtual int DrawTime => Instance.DrawTime;

	public virtual int DrawAlignTime => Instance.DrawAlignTime;

	public virtual int DrawAlignHeight => Instance.DrawAlignHeight;

	public virtual string DrawCameraShake => Instance.DrawCameraShake;

	public static IDrawConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IDrawConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDrawConfig
		{
			Instance = instance.Value
		};
	}
}
