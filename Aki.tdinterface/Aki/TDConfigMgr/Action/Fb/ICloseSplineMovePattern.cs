using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICloseSplineMovePattern
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICloseSplineMovePattern Instance;

	public virtual ESplineMovePattern Type => (ESplineMovePattern)Instance.Type;

	public virtual float? GravitySwitchAngularVelocity
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.GravitySwitchAngularVelocity;
		}
	}

	public static ICloseSplineMovePattern Create(Aki.UniverseEditor.Interface.Fbs.Action.ICloseSplineMovePattern? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICloseSplineMovePattern
		{
			Instance = instance.Value
		};
	}
}
