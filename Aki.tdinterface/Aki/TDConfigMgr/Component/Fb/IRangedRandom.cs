using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRangedRandom
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRangedRandom Instance;

	public virtual float Left => Instance.Left;

	public virtual float Right => Instance.Right;

	public static IRangedRandom Create(Aki.UniverseEditor.Interface.Fbs.Component.IRangedRandom? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRangedRandom
		{
			Instance = instance.Value
		};
	}
}
