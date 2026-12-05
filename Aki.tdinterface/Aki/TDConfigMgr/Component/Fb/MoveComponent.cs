using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class MoveComponent : IComponentBase
{
	private IMoveComponent Instance;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual float InitSpeed => Instance.InitSpeed;

	public static MoveComponent Create(IMoveComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new MoveComponent
		{
			Instance = instance.Value
		};
	}
}
