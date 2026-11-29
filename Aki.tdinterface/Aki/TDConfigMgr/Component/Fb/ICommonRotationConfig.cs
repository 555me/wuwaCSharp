using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICommonRotationConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICommonRotationConfig Instance;

	public virtual ERotationType Type => (ERotationType)Instance.Type;

	public virtual float Time => Instance.Time;

	public virtual float? Cd
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Cd;
		}
	}

	public virtual string? Curve => Instance.Curve;

	public static ICommonRotationConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ICommonRotationConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonRotationConfig
		{
			Instance = instance.Value
		};
	}
}
